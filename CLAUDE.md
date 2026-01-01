# NetworkMiner 3.0

## Project
C# network forensics application. .NET 8.0. Avalonia + WinForms UI.

## Build
```bash
~/.dotnet/dotnet build
```

## Workflow
1. Check environment: `~/.dotnet/dotnet --version`
2. Make ONE change
3. Build and verify
4. If build fails, revert immediately - do not fix forward
5. Only proceed to next fix after green build

## Critical Fixes (Execute In Order)

### B4: FileStreamAssembler.cs lines 535-538, 562-564
String.Replace result discarded.
```csharp
// Bug
filename.Replace(c, '_');
// Fix
filename = filename.Replace(c, '_');
```

### B3: IPv4Packet.cs line ~175
Size check after allocation causes OOM.
```csharp
// Bug
reassembledIpFrameData = new byte[this.HeaderLength + completeIpPacketPayloadLength];
if (reassembledIpFrameData.Length > UInt16.MaxValue) { ... }
// Fix - check BEFORE allocation
if (this.HeaderLength + completeIpPacketPayloadLength > UInt16.MaxValue) {
    ipv4Fragments.Remove(fragmentID);
    yield break;
}
reassembledIpFrameData = new byte[this.HeaderLength + completeIpPacketPayloadLength];
```

### B6: NetworkCredential.cs lines 36-49
XXE vulnerability in XML parsing.
```csharp
// Bug
XmlDocument xmlDoc = new XmlDocument();
xmlDoc.LoadXml(parameters[key]);
// Fix
var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null };
using var reader = XmlReader.Create(new StringReader(parameters[key]), settings);
var xmlDoc = new XmlDocument { XmlResolver = null };
xmlDoc.Load(reader);
```

### B7: PacketHandler.cs lines 997-1001
Race condition - check-then-act not atomic.
```csharp
// Bug
if (this.networkTcpSessionList.ContainsKey(sessionHash))
    this.networkTcpSessionList[sessionHash] = session;
else
    this.networkTcpSessionList.Add(sessionHash, session);
// Fix
lock (this.networkTcpSessionList) {
    this.networkTcpSessionList[sessionHash] = session;
}
```

### B1: PacketHandler.cs lines 307-310
Thread.Abort() crashes on Linux/macOS.
```csharp
// Bug
this.packetQueueConsumerThread.Abort();
// Fix - use CancellationToken
private CancellationTokenSource _cts = new();
public void StopBackgroundThreads() { _cts.Cancel(); }
// Update loops to check _cts.Token.IsCancellationRequested
```

### B5: PacketController.cs lines 117, 213, 261
UI iterates collections without locks.
```csharp
// Bug
foreach (var svc in e.Host.NetworkServiceMetadataList.Values) { ... }
// Fix
lock (e.Host.NetworkServiceMetadataList) {
    foreach (var svc in e.Host.NetworkServiceMetadataList.Values) { ... }
}
```

### B2: NetworkHostList.cs
IPv6 addresses truncated to 64-bit ulong.
```csharp
// Bug
ConcurrentDictionary<ulong, NetworkHost>
// Fix
ConcurrentDictionary<IPAddress, NetworkHost>
```

### B8: WinPCapSniffer.cs, SocketSniffer.cs
Incomplete disposal - implement full Dispose(bool) pattern.
