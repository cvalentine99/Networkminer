using System;
using System.Buffers.Binary;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace NetworkMiner.Services;

/// <summary>
/// Receives TZSP (TaZmen Sniffer Protocol) packets over UDP.
/// Used by Mikrotik routers and other network devices for remote packet capture.
/// Default port: 37008
/// </summary>
public sealed class TzspReceiver : IDisposable
{
    public const int DefaultPort = 37008;

    private UdpClient _udpClient;
    private CancellationTokenSource _cts;
    private Task _receiveTask;
    private bool _disposed;

    public event EventHandler<TzspPacketEventArgs> PacketReceived;
    public event EventHandler<string> StatusChanged;
    public event EventHandler<Exception> ErrorOccurred;

    public int Port { get; private set; }
    public bool IsListening { get; private set; }
    public long PacketsReceived { get; private set; }
    public long BytesReceived { get; private set; }

    // TZSP header constants
    private const byte TzspVersion = 1;
    private const byte TzspTypePacket = 0;
    private const byte TzspTypeHeartbeat = 1;
    private const byte TzspTypeEnd = 1;
    private const byte TzspTagPadding = 0;
    private const byte TzspTagEnd = 1;

    // TZSP encapsulation types
    public enum TzspEncapsulation : ushort
    {
        Ethernet = 1,
        TokenRing = 2,
        Slip = 3,
        Ppp = 4,
        Fddi = 5,
        Raw = 7,  // Raw IP
        Ieee80211 = 18,
        Ieee80211Prism = 119,
        Ieee80211Avs = 127
    }

    public TzspReceiver()
    {
    }

    public Task StartAsync(int port = DefaultPort, CancellationToken cancellationToken = default)
    {
        if (IsListening)
            throw new InvalidOperationException("Receiver is already listening");

        Port = port;
        _cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

        try
        {
            _udpClient = new UdpClient(port);
            _udpClient.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);

            IsListening = true;
            OnStatusChanged($"TZSP receiver listening on UDP port {port}");

            _receiveTask = ReceiveLoopAsync(_cts.Token);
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
        _udpClient?.Close();

        if (_receiveTask != null)
        {
            try
            {
                await _receiveTask.ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                // Expected
            }
        }

        IsListening = false;
        OnStatusChanged($"TZSP receiver stopped. Total: {PacketsReceived} packets, {BytesReceived} bytes");
    }

    private async Task ReceiveLoopAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                var result = await _udpClient.ReceiveAsync(cancellationToken).ConfigureAwait(false);
                ProcessDatagram(result.Buffer, result.RemoteEndPoint);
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

    private void ProcessDatagram(byte[] data, IPEndPoint source)
    {
        if (data.Length < 4)
            return; // Too short for TZSP header

        BytesReceived += data.Length;

        // Parse TZSP header
        // Byte 0: Version (should be 1)
        // Byte 1: Type (0=packet, 1=heartbeat)
        // Bytes 2-3: Encapsulated protocol (big-endian)
        // Followed by tagged fields until TAG_END (1)
        // Then the actual encapsulated packet

        byte version = data[0];
        byte type = data[1];
        ushort encapsulation = BinaryPrimitives.ReadUInt16BigEndian(data.AsSpan(2));

        if (version != TzspVersion)
        {
            OnStatusChanged($"Unknown TZSP version: {version} from {source}");
            return;
        }

        if (type == TzspTypeHeartbeat)
        {
            // Heartbeat packet, ignore
            return;
        }

        if (type != TzspTypePacket)
        {
            return;
        }

        // Parse tagged fields
        int offset = 4;
        int signalStrength = 0;
        int noiseLevel = 0;
        int dataRate = 0;
        int channel = 0;

        while (offset < data.Length)
        {
            byte tag = data[offset++];

            if (tag == TzspTagEnd)
                break;

            if (tag == TzspTagPadding)
                continue;

            if (offset >= data.Length)
                break;

            byte tagLen = data[offset++];
            if (offset + tagLen > data.Length)
                break;

            // Parse known tags
            switch (tag)
            {
                case 10: // Signal strength (dBm)
                    if (tagLen >= 1)
                        signalStrength = (sbyte)data[offset];
                    break;
                case 11: // Noise level (dBm)
                    if (tagLen >= 1)
                        noiseLevel = (sbyte)data[offset];
                    break;
                case 12: // Data rate (Mbps * 2)
                    if (tagLen >= 1)
                        dataRate = data[offset] / 2;
                    break;
                case 13: // Channel
                    if (tagLen >= 1)
                        channel = data[offset];
                    break;
                case 40: // Raw RSSI
                    // Mikrotik-specific
                    break;
                case 41: // SNR
                    break;
                case 42: // Data rate 2
                    break;
                case 43: // Timestamp
                    break;
            }

            offset += tagLen;
        }

        // Remaining data is the encapsulated packet
        if (offset >= data.Length)
            return;

        int packetLen = data.Length - offset;
        var packetData = new byte[packetLen];
        Array.Copy(data, offset, packetData, 0, packetLen);

        PacketsReceived++;

        OnPacketReceived(new TzspPacketEventArgs
        {
            Timestamp = DateTimeOffset.Now,
            Data = packetData,
            Encapsulation = (TzspEncapsulation)encapsulation,
            Source = source,
            SignalStrength = signalStrength,
            NoiseLevel = noiseLevel,
            DataRate = dataRate,
            Channel = channel
        });
    }

    private void OnPacketReceived(TzspPacketEventArgs e) => PacketReceived?.Invoke(this, e);
    private void OnStatusChanged(string status) => StatusChanged?.Invoke(this, status);
    private void OnErrorOccurred(Exception ex) => ErrorOccurred?.Invoke(this, ex);

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        _cts?.Cancel();
        _udpClient?.Dispose();
        _cts?.Dispose();
    }
}

public class TzspPacketEventArgs : EventArgs
{
    public DateTimeOffset Timestamp { get; set; }
    public byte[] Data { get; set; }
    public TzspReceiver.TzspEncapsulation Encapsulation { get; set; }
    public IPEndPoint Source { get; set; }
    public int SignalStrength { get; set; }
    public int NoiseLevel { get; set; }
    public int DataRate { get; set; }
    public int Channel { get; set; }
}
