using System;
using System.Buffers.Binary;
using System.IO;
using System.IO.Pipes;
using System.Threading;
using System.Threading.Tasks;

namespace NetworkMiner.Services;

/// <summary>
/// Reads packet data from named pipes.
/// Can operate in server mode (listening) or client mode (connecting).
/// Expects PCAP packet format: 16-byte header followed by packet data.
/// </summary>
public sealed class NamedPipeReader : IDisposable
{
    private PipeStream _pipeStream;
    private CancellationTokenSource _cts;
    private Task _readTask;
    private bool _disposed;
    private readonly bool _isServer;

    public event EventHandler<PcapPacketEventArgs> PacketReceived;
    public event EventHandler<string> StatusChanged;
    public event EventHandler<Exception> ErrorOccurred;

    public string PipeName { get; private set; }
    public bool IsConnected { get; private set; }
    public long PacketsReceived { get; private set; }

    /// <summary>
    /// Creates a named pipe reader in server mode (listening for connections).
    /// </summary>
    public static NamedPipeReader CreateServer(string pipeName)
    {
        return new NamedPipeReader(pipeName, true);
    }

    /// <summary>
    /// Creates a named pipe reader in client mode (connecting to existing pipe).
    /// </summary>
    public static NamedPipeReader CreateClient(string pipeName)
    {
        return new NamedPipeReader(pipeName, false);
    }

    private NamedPipeReader(string pipeName, bool isServer)
    {
        PipeName = pipeName;
        _isServer = isServer;
    }

    public async Task StartAsync(CancellationToken cancellationToken = default)
    {
        if (IsConnected)
            throw new InvalidOperationException("Pipe reader is already running");

        _cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

        try
        {
            if (_isServer)
            {
                await StartServerAsync(_cts.Token).ConfigureAwait(false);
            }
            else
            {
                await StartClientAsync(_cts.Token).ConfigureAwait(false);
            }
        }
        catch (Exception ex)
        {
            OnErrorOccurred(ex);
            throw;
        }
    }

    private async Task StartServerAsync(CancellationToken cancellationToken)
    {
        OnStatusChanged($"Creating named pipe server: {PipeName}");

        var serverStream = new NamedPipeServerStream(
            PipeName,
            PipeDirection.In,
            1, // maxNumberOfServerInstances
            PipeTransmissionMode.Byte,
            PipeOptions.Asynchronous);

        _pipeStream = serverStream;

        OnStatusChanged($"Waiting for client connection on pipe: {PipeName}");

        await serverStream.WaitForConnectionAsync(cancellationToken).ConfigureAwait(false);

        IsConnected = true;
        OnStatusChanged($"Client connected to pipe: {PipeName}");

        _readTask = ReadLoopAsync(cancellationToken);
    }

    private async Task StartClientAsync(CancellationToken cancellationToken)
    {
        OnStatusChanged($"Connecting to named pipe: {PipeName}");

        var clientStream = new NamedPipeClientStream(
            ".",  // Local machine
            PipeName,
            PipeDirection.In,
            PipeOptions.Asynchronous);

        _pipeStream = clientStream;

        // Try to connect with timeout
        using var timeoutCts = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timeoutCts.Token);

        try
        {
            await clientStream.ConnectAsync(linkedCts.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (timeoutCts.IsCancellationRequested)
        {
            throw new TimeoutException($"Connection to pipe '{PipeName}' timed out");
        }

        IsConnected = true;
        OnStatusChanged($"Connected to pipe: {PipeName}");

        _readTask = ReadLoopAsync(cancellationToken);
    }

    private async Task ReadLoopAsync(CancellationToken cancellationToken)
    {
        var headerBuffer = new byte[16];

        try
        {
            while (!cancellationToken.IsCancellationRequested && _pipeStream.IsConnected)
            {
                // Read 16-byte packet header (same format as PCAP packet record)
                int bytesRead = await ReadExactAsync(_pipeStream, headerBuffer, cancellationToken).ConfigureAwait(false);
                if (bytesRead < 16)
                    break;

                // Parse header (little-endian)
                uint tsSec = BinaryPrimitives.ReadUInt32LittleEndian(headerBuffer);
                uint tsUsec = BinaryPrimitives.ReadUInt32LittleEndian(headerBuffer.AsSpan(4));
                uint inclLen = BinaryPrimitives.ReadUInt32LittleEndian(headerBuffer.AsSpan(8));
                uint origLen = BinaryPrimitives.ReadUInt32LittleEndian(headerBuffer.AsSpan(12));

                // Validate length
                if (inclLen > 65535)
                {
                    OnStatusChanged($"Invalid packet length: {inclLen}");
                    break;
                }

                // Read packet data
                var packetData = new byte[inclLen];
                bytesRead = await ReadExactAsync(_pipeStream, packetData, cancellationToken).ConfigureAwait(false);
                if (bytesRead < inclLen)
                    break;

                PacketsReceived++;

                var timestamp = tsSec == 0 && tsUsec == 0
                    ? DateTimeOffset.Now
                    : DateTimeOffset.FromUnixTimeSeconds(tsSec).AddTicks(tsUsec * 10);

                OnPacketReceived(new PcapPacketEventArgs
                {
                    Timestamp = timestamp,
                    Data = packetData,
                    OriginalLength = (int)origLen,
                    LinkType = 1 // Assume Ethernet
                });
            }
        }
        catch (OperationCanceledException)
        {
            // Expected
        }
        catch (IOException)
        {
            // Pipe closed
        }
        catch (Exception ex)
        {
            OnErrorOccurred(ex);
        }
        finally
        {
            IsConnected = false;
            OnStatusChanged($"Pipe disconnected. Received {PacketsReceived} packets.");
        }
    }

    private static async Task<int> ReadExactAsync(Stream stream, byte[] buffer, CancellationToken cancellationToken)
    {
        int totalRead = 0;
        while (totalRead < buffer.Length)
        {
            int read = await stream.ReadAsync(buffer.AsMemory(totalRead, buffer.Length - totalRead), cancellationToken)
                .ConfigureAwait(false);
            if (read == 0)
                return totalRead;
            totalRead += read;
        }
        return totalRead;
    }

    public async Task StopAsync()
    {
        if (!IsConnected && _pipeStream == null)
            return;

        _cts?.Cancel();

        if (_readTask != null)
        {
            try
            {
                await _readTask.ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                // Expected
            }
        }

        _pipeStream?.Dispose();
        _pipeStream = null;
        IsConnected = false;

        OnStatusChanged("Named pipe reader stopped");
    }

    private void OnPacketReceived(PcapPacketEventArgs e) => PacketReceived?.Invoke(this, e);
    private void OnStatusChanged(string status) => StatusChanged?.Invoke(this, status);
    private void OnErrorOccurred(Exception ex) => ErrorOccurred?.Invoke(this, ex);

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        _cts?.Cancel();
        _pipeStream?.Dispose();
        _cts?.Dispose();
    }
}
