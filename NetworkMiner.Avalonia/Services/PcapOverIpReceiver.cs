using System;
using System.Buffers.Binary;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace NetworkMiner.Services;

/// <summary>
/// Receives PCAP data over TCP/IP connection.
/// Supports standard pcap file format header followed by packet records.
/// </summary>
public sealed class PcapOverIpReceiver : IDisposable
{
    private TcpListener _listener;
    private CancellationTokenSource _cts;
    private Task _listenTask;
    private bool _disposed;

    public event EventHandler<PcapPacketEventArgs> PacketReceived;
    public event EventHandler<string> StatusChanged;
    public event EventHandler<Exception> ErrorOccurred;

    public int Port { get; private set; }
    public bool IsListening { get; private set; }
    private int _connectedClients;
    public int ConnectedClients => _connectedClients;

    public PcapOverIpReceiver()
    {
    }

    public Task StartAsync(int port, CancellationToken cancellationToken = default)
    {
        if (IsListening)
            throw new InvalidOperationException("Receiver is already listening");

        Port = port;
        _cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

        _listener = new TcpListener(IPAddress.Any, port);
        _listener.Server.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);

        try
        {
            _listener.Start();
            IsListening = true;
            OnStatusChanged($"PCAP-over-IP listening on port {port}");

            _listenTask = AcceptClientsAsync(_cts.Token);
        }
        catch (SocketException ex)
        {
            IsListening = false;
            OnErrorOccurred(ex);
            throw;
        }
        return Task.CompletedTask;
    }

    public async Task StopAsync()
    {
        if (!IsListening)
            return;

        _cts?.Cancel();
        _listener?.Stop();

        if (_listenTask != null)
        {
            try
            {
                await _listenTask.ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                // Expected on cancellation
            }
        }

        IsListening = false;
        OnStatusChanged("PCAP-over-IP receiver stopped");
    }

    private async Task AcceptClientsAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                var client = await _listener.AcceptTcpClientAsync(cancellationToken).ConfigureAwait(false);
                Interlocked.Increment(ref _connectedClients);

                var endpoint = client.Client.RemoteEndPoint as IPEndPoint;
                OnStatusChanged($"Client connected from {endpoint?.Address}:{endpoint?.Port}");

                // Handle client in background
                _ = HandleClientAsync(client, cancellationToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (ObjectDisposedException)
            {
                break;
            }
            catch (SocketException ex)
            {
                OnErrorOccurred(ex);
            }
        }
    }

    private async Task HandleClientAsync(TcpClient client, CancellationToken cancellationToken)
    {
        try
        {
            using (client)
            await using (var stream = client.GetStream())
            {
                // Read pcap global header (24 bytes)
                var globalHeader = new byte[24];
                var bytesRead = await ReadExactAsync(stream, globalHeader, cancellationToken).ConfigureAwait(false);
                if (bytesRead < 24)
                {
                    OnStatusChanged("Invalid PCAP header - connection closed");
                    return;
                }

                // Parse magic number to determine byte order
                uint magic = BinaryPrimitives.ReadUInt32LittleEndian(globalHeader);
                bool swapBytes = magic == 0xD4C3B2A1; // Big endian pcap
                bool isNanoseconds = magic == 0xA1B23C4D || magic == 0x4D3CB2A1;

                if (magic != 0xA1B2C3D4 && magic != 0xD4C3B2A1 &&
                    magic != 0xA1B23C4D && magic != 0x4D3CB2A1)
                {
                    OnStatusChanged($"Invalid PCAP magic number: 0x{magic:X8}");
                    return;
                }

                // Extract snaplen from header
                uint snapLen = swapBytes
                    ? BinaryPrimitives.ReadUInt32BigEndian(globalHeader.AsSpan(16))
                    : BinaryPrimitives.ReadUInt32LittleEndian(globalHeader.AsSpan(16));

                uint linkType = swapBytes
                    ? BinaryPrimitives.ReadUInt32BigEndian(globalHeader.AsSpan(20))
                    : BinaryPrimitives.ReadUInt32LittleEndian(globalHeader.AsSpan(20));

                OnStatusChanged($"PCAP stream: snaplen={snapLen}, linktype={linkType}");

                // Read packet records
                var packetHeader = new byte[16];
                while (!cancellationToken.IsCancellationRequested)
                {
                    bytesRead = await ReadExactAsync(stream, packetHeader, cancellationToken).ConfigureAwait(false);
                    if (bytesRead < 16)
                        break;

                    // Parse packet header
                    uint tsSec, tsUsec, inclLen, origLen;
                    if (swapBytes)
                    {
                        tsSec = BinaryPrimitives.ReadUInt32BigEndian(packetHeader);
                        tsUsec = BinaryPrimitives.ReadUInt32BigEndian(packetHeader.AsSpan(4));
                        inclLen = BinaryPrimitives.ReadUInt32BigEndian(packetHeader.AsSpan(8));
                        origLen = BinaryPrimitives.ReadUInt32BigEndian(packetHeader.AsSpan(12));
                    }
                    else
                    {
                        tsSec = BinaryPrimitives.ReadUInt32LittleEndian(packetHeader);
                        tsUsec = BinaryPrimitives.ReadUInt32LittleEndian(packetHeader.AsSpan(4));
                        inclLen = BinaryPrimitives.ReadUInt32LittleEndian(packetHeader.AsSpan(8));
                        origLen = BinaryPrimitives.ReadUInt32LittleEndian(packetHeader.AsSpan(12));
                    }

                    if (inclLen > snapLen || inclLen > 65535)
                    {
                        OnStatusChanged($"Invalid packet length: {inclLen}");
                        break;
                    }

                    // Read packet data
                    var packetData = new byte[inclLen];
                    bytesRead = await ReadExactAsync(stream, packetData, cancellationToken).ConfigureAwait(false);
                    if (bytesRead < inclLen)
                        break;

                    // Calculate timestamp
                    var timestamp = DateTimeOffset.FromUnixTimeSeconds(tsSec)
                        .AddTicks(isNanoseconds ? tsUsec / 100 : tsUsec * 10);

                    OnPacketReceived(new PcapPacketEventArgs
                    {
                        Timestamp = timestamp,
                        Data = packetData,
                        OriginalLength = (int)origLen,
                        LinkType = (int)linkType
                    });
                }
            }
        }
        catch (OperationCanceledException)
        {
            // Expected
        }
        catch (IOException)
        {
            // Connection closed
        }
        catch (Exception ex)
        {
            OnErrorOccurred(ex);
        }
        finally
        {
            Interlocked.Decrement(ref _connectedClients);
            OnStatusChanged("PCAP client disconnected");
        }
    }

    private static async Task<int> ReadExactAsync(NetworkStream stream, byte[] buffer, CancellationToken cancellationToken)
    {
        int totalRead = 0;
        while (totalRead < buffer.Length)
        {
            int read = await stream.ReadAsync(buffer.AsMemory(totalRead, buffer.Length - totalRead), cancellationToken)
                .ConfigureAwait(false);
            if (read == 0)
                return totalRead; // End of stream
            totalRead += read;
        }
        return totalRead;
    }

    private void OnPacketReceived(PcapPacketEventArgs e) => PacketReceived?.Invoke(this, e);
    private void OnStatusChanged(string status) => StatusChanged?.Invoke(this, status);
    private void OnErrorOccurred(Exception ex) => ErrorOccurred?.Invoke(this, ex);

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        _cts?.Cancel();
        _listener?.Stop();
        _cts?.Dispose();
    }
}

public class PcapPacketEventArgs : EventArgs
{
    public DateTimeOffset Timestamp { get; set; }
    public byte[] Data { get; set; }
    public int OriginalLength { get; set; }
    public int LinkType { get; set; }
}
