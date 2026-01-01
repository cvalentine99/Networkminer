# NetworkMiner Avalonia - Fixes and Architecture Documentation

## Table of Contents
1. [Application Architecture](#application-architecture)
2. [Fixes Applied](#fixes-applied)
3. [Feature Implementations](#feature-implementations)

---

## Application Architecture

### High-Level Topology

```
┌─────────────────────────────────────────────────────────────────────────────┐
│                           NetworkMiner.Avalonia                              │
│                         (Cross-Platform GUI Layer)                           │
├─────────────────────────────────────────────────────────────────────────────┤
│                                                                              │
│  ┌──────────────────────┐    ┌──────────────────────┐                       │
│  │   MainWindow.axaml   │◄───│ MainWindowViewModel  │                       │
│  │   (Avalonia XAML)    │    │  (MVVM ViewModel)    │                       │
│  │                      │    │                      │                       │
│  │  - TabControl        │    │  - Observable        │                       │
│  │  - DataGrids         │    │    Collections       │                       │
│  │  - TreeViews         │    │  - Relay Commands    │                       │
│  │  - Menus             │    │  - Filtering Logic   │                       │
│  └──────────────────────┘    └──────────┬───────────┘                       │
│                                         │                                    │
│                                         ▼                                    │
│  ┌──────────────────────────────────────────────────────────────────────┐   │
│  │                         Services Layer                                │   │
│  ├──────────────────────────────────────────────────────────────────────┤   │
│  │                                                                       │   │
│  │  ┌─────────────────┐  ┌─────────────────┐  ┌─────────────────┐       │   │
│  │  │ PacketController│  │JA4DatabaseService│  │ AdTrackerDetector│       │   │
│  │  │                 │  │                 │  │                 │       │   │
│  │  │ - Event Handlers│  │ - CSV Download  │  │ - EasyList Parse│       │   │
│  │  │ - UI Dispatch   │  │ - FP Lookup     │  │ - URL Matching  │       │   │
│  │  │ - Data Transform│  │ - Cache Mgmt    │  │                 │       │   │
│  │  └────────┬────────┘  └─────────────────┘  └─────────────────┘       │   │
│  │           │                                                           │   │
│  │  ┌────────┴────────┐  ┌─────────────────┐  ┌─────────────────┐       │   │
│  │  │ Network Receivers│  │  UpdateService  │  │  ExportService  │       │   │
│  │  │                 │  │                 │  │                 │       │   │
│  │  │ - PcapOverIP    │  │ - Version Check │  │ - CSV/JSON      │       │   │
│  │  │ - TZSP          │  │ - GitHub API    │  │ - Data Export   │       │   │
│  │  │ - Named Pipe    │  │                 │  │                 │       │   │
│  │  └─────────────────┘  └─────────────────┘  └─────────────────┘       │   │
│  │                                                                       │   │
│  └──────────────────────────────────────────────────────────────────────┘   │
│                                                                              │
└──────────────────────────────────────────────────────────────────────────────┘
                                         │
                                         ▼
┌─────────────────────────────────────────────────────────────────────────────┐
│                        PacketHandlerFramework                                │
│                      (Core Packet Processing Library)                        │
├─────────────────────────────────────────────────────────────────────────────┤
│                                                                              │
│  ┌─────────────────┐    ┌─────────────────┐    ┌─────────────────┐          │
│  │  PacketHandler  │    │  NetworkHost    │    │ FileStreamAssmblr│          │
│  │                 │    │                 │    │                 │          │
│  │ - Event System  │    │ - IP/MAC        │    │ - File Reconst. │          │
│  │ - Protocol Hdlrs│    │ - Hostnames     │    │ - MIME Handling │          │
│  │ - Queue Mgmt    │    │ - User-Agents   │    │                 │          │
│  └────────┬────────┘    │ - Sessions      │    └─────────────────┘          │
│           │             │ - JA3/JA4       │                                  │
│           ▼             └─────────────────┘                                  │
│  ┌─────────────────────────────────────────┐                                │
│  │         Protocol Handlers               │                                │
│  │  - HttpPacketHandler                    │                                │
│  │  - Http2PacketHandler                   │                                │
│  │  - DnsPacketHandler                     │                                │
│  │  - TlsPacketHandler (JA3/JA4)           │                                │
│  │  - SipPacketHandler                     │                                │
│  │  - SmtpPacketHandler                    │                                │
│  │  - etc.                                 │                                │
│  └─────────────────────────────────────────┘                                │
│                                                                              │
└──────────────────────────────────────────────────────────────────────────────┘
                                         │
                                         ▼
┌─────────────────────────────────────────────────────────────────────────────┐
│                            PacketParser                                      │
│                     (Low-Level Packet Parsing)                               │
├─────────────────────────────────────────────────────────────────────────────┤
│                                                                              │
│  ┌─────────────────┐    ┌─────────────────┐    ┌─────────────────┐          │
│  │  Frame Parser   │    │  Packet Types   │    │   Utilities     │          │
│  │                 │    │                 │    │                 │          │
│  │ - Ethernet      │    │ - IPv4Packet    │    │ - ByteConverter │          │
│  │ - IPv4/IPv6     │    │ - TcpPacket     │    │ - StringMangler │          │
│  │ - TCP/UDP       │    │ - HttpPacket    │    │ - CRC/Checksum  │          │
│  │                 │    │ - QuicPacket    │    │                 │          │
│  └─────────────────┘    │ - TlsPacket     │    └─────────────────┘          │
│                         └─────────────────┘                                  │
│                                                                              │
└──────────────────────────────────────────────────────────────────────────────┘
                                         │
                                         ▼
┌─────────────────────────────────────────────────────────────────────────────┐
│                            NetworkWrapper                                    │
│                    (PCAP/Network Interface Abstraction)                      │
├─────────────────────────────────────────────────────────────────────────────┤
│                                                                              │
│  ┌─────────────────┐    ┌─────────────────┐    ┌─────────────────┐          │
│  │  PcapFileReader │    │ SocketSniffer   │    │  PcapWriter     │          │
│  │                 │    │                 │    │                 │          │
│  │ - PCAP files    │    │ - Live capture  │    │ - Save PCAP     │          │
│  │ - PCAPNG files  │    │ - Raw sockets   │    │                 │          │
│  └─────────────────┘    └─────────────────┘    └─────────────────┘          │
│                                                                              │
└──────────────────────────────────────────────────────────────────────────────┘
```

### Data Flow

```
PCAP File / Live Capture / Network Receiver
                    │
                    ▼
         ┌──────────────────┐
         │  NetworkWrapper  │  (reads raw packets)
         └────────┬─────────┘
                  │
                  ▼
         ┌──────────────────┐
         │  PacketParser    │  (parses frames & packets)
         └────────┬─────────┘
                  │
                  ▼
         ┌──────────────────┐
         │ PacketHandler    │  (protocol analysis, events)
         │                  │
         │  Fires Events:   │
         │  - HostDetected  │
         │  - FileReconst.  │
         │  - Parameters    │
         │  - Credentials   │
         │  - DNS Records   │
         │  - Sessions      │
         └────────┬─────────┘
                  │
                  ▼
         ┌──────────────────┐
         │ PacketController │  (transforms to ViewModels)
         └────────┬─────────┘
                  │
                  ▼
         ┌──────────────────┐
         │ ViewModel        │  (ObservableCollections)
         │ Collections      │
         └────────┬─────────┘
                  │
                  ▼
         ┌──────────────────┐
         │ Avalonia UI      │  (DataGrids, TreeViews)
         └──────────────────┘
```

### Key Components

| Component | Location | Purpose |
|-----------|----------|---------|
| `MainWindow.axaml` | Views/ | Main UI layout with tabs |
| `MainWindowViewModel.cs` | ViewModels/ | MVVM ViewModel with all data collections |
| `PacketController.cs` | Services/ | Bridge between PacketHandler events and ViewModel |
| `JA4DatabaseService.cs` | Services/ | Downloads/caches JA4 fingerprint database |
| `AdTrackerDetector.cs` | Services/ | Detects ads/trackers using EasyList |
| `PcapOverIpReceiver.cs` | Services/ | Receives PCAP-over-IP streams |
| `TzspReceiver.cs` | Services/ | Receives TZSP encapsulated packets |
| `NamedPipeReceiver.cs` | Services/ | Receives packets via named pipe |

---

## Fixes Applied

### 1. Host Statistics Showing 0 Packets/Sessions

**Problem:** After loading a PCAP, host statistics displayed 0 for packet counts and session counts.

**Root Cause:** The UI was reading from the `HostNode` (view model) before the `NetworkHost` (data model) had been fully updated with all packets.

**Fix Location:** `Services/PacketController.cs`

**Solution:**
```csharp
// Added RefreshAllHostStats() method
public void RefreshAllHostStats() {
    foreach (var kvp in hostsByIp) {
        var host = this.packetHandler.NetworkHostList.GetNetworkHost(
            System.Net.IPAddress.Parse(kvp.Key));
        if (host != null) {
            kvp.Value.SentPackets = host.SentPackets.ToString();
            kvp.Value.ReceivedPackets = host.ReceivedPackets.ToString();
            kvp.Value.SentBytes = host.SentBytes.ToString();
            kvp.Value.ReceivedBytes = host.ReceivedBytes.ToString();
            // ... more stats
        }
    }
}
```

Called after packet queue drains in `BackgroundLoadPcapAsync()`.

---

### 2. JA4 Database Download Failure

**Problem:** JA4 database failed to download on startup with HTTP errors.

**Root Cause:** Wrong URL was being used. The original URL was invalid.

**Fix Location:** `Services/JA4DatabaseService.cs:40`

**Solution:**
```csharp
// Changed from invalid URL to correct FoxIO repository
private const string JA4MappingUrl =
    "https://raw.githubusercontent.com/FoxIO-LLC/ja4/main/ja4plus-mapping.csv";
```

---

### 3. JA4 CSV Parsing Wrong Columns

**Problem:** JA4 fingerprints weren't being extracted correctly from the CSV.

**Root Cause:** CSV format is `Application,Library,Device,OS,ja4,ja4s,...` but parser assumed fingerprint was column 0.

**Fix Location:** `Services/JA4DatabaseService.cs:182-238`

**Solution:**
```csharp
private void ParseJA4MappingCsv(string csvContent) {
    // Columns: 0=Application, 1=Library, 2=Device, 3=OS, 4=ja4, 5=ja4s
    string application = parts[0].Trim();
    string ja4 = parts.Count > 4 ? parts[4].Trim() : string.Empty;  // Fixed index
    string ja4s = parts.Count > 5 ? parts[5].Trim() : string.Empty;
    // ... rest of parsing
}
```

---

### 4. QUIC Packet Duplicate Key Crash

**Problem:** App crashed when loading PCAPs with QUIC traffic: `ArgumentException: An item with the same key has already been added`.

**Root Cause:** `QuicPacket.cs` used `SortedDictionary.Add()` which throws on duplicate keys. QUIC retransmissions can have duplicate stream offsets.

**Fix Location:** `/PacketParser/Packets/QuicPacket.cs:702-708`

**Solution:**
```csharp
// Before (crashed on duplicates):
foreach ((ulong streamOffset, byte[] data) in initial.GetSegments())
    dataStream.Add(streamOffset, data);

// After (skips duplicates, keeps first occurrence):
foreach ((ulong streamOffset, byte[] data) in initial.GetSegments())
    if (!dataStream.ContainsKey(streamOffset))
        dataStream.Add(streamOffset, data);
```

**Note:** Initially tried using indexer `dataStream[key] = value` which caused data loss by overwriting. The `ContainsKey` approach preserves first occurrence.

---

### 5. Browsers Tab Empty

**Problem:** Browsers tab showed no data even when PCAP contained HTTP traffic.

**Root Cause:** The `HttpTransactionDetected` event is never fired in the free version - it's a hook for the Pro version's `IHttpTransactionTreeNodeHandler`. The event handler was waiting for an event that never comes.

**Fix Location:** `Services/PacketController.cs:363-446`

**Solution:** Extract browser data from HTTP Parameters instead:
```csharp
private void OnParametersDetected(object sender, ParametersEventArgs e) {
    // ... existing parameter handling ...

    // Extract browser data from HTTP request parameters
    // HTTP requests show up as GET/POST/PUT with the URL as value
    if ((name == "GET" || name == "POST" || name == "PUT" || name == "HEAD") &&
        !string.IsNullOrEmpty(value) && e.SourceHost != null) {

        // Get User-Agent from host's details
        var hostDetails = e.SourceHost.GetHostDetailCollection();
        // ... extract User-Agent ...

        // Build BrowserItem from HTTP request data
        browserItem = new BrowserItem {
            ClientHost = e.SourceHost.IPAddress?.ToString(),
            ServerHost = serverHost,
            UserAgent = userAgent,
            Url = url,
            Timestamp = e.Timestamp.ToString("u")
        };
    }
}
```

---

### 6. Network Receivers Not Connected

**Problem:** PCAP-over-IP, TZSP, and Named Pipe receivers existed as services but weren't connected to packet processing.

**Fix Location:**
- `Services/PacketController.cs` - Added `InjectPacket()` method
- `ViewModels/MainWindowViewModel.cs` - Connected receiver events

**Solution:**
```csharp
// In PacketController.cs
internal void InjectPacket(byte[] data, DateTimeOffset timestamp, int linkType) {
    if (PacketReceivedEventArgs.TryGetPacketType((uint)linkType, out var packetType)) {
        var args = new PacketReceivedEventArgs(data, timestamp.DateTime, packetType);
        this.packetHandler.TryEnqueueReceivedPacket(this, args);
    }
}

// In MainWindowViewModel.cs
private void OnPcapOverIpPacketReceived(object sender, PcapPacketEventArgs e) {
    controller?.InjectPacket(e.Data, e.Timestamp, e.LinkType);
}
```

---

## Feature Implementations

### JA4 Enrichment
- Downloads JA4+ fingerprint database from FoxIO GitHub repository
- Caches locally in `~/.local/share/NetworkMiner/JA4Database/`
- 7-day cache expiry with automatic refresh
- Displays `Ja4Summary` (application name + fingerprint) in host details

### Network Receivers
- **PCAP-over-IP:** Receives PCAP streams over TCP socket
- **TZSP:** Receives TaZmen Sniffer Protocol encapsulated packets (UDP 37008)
- **Named Pipe:** Receives packets via `\\.\pipe\NetworkMiner` (Windows) or `/tmp/NetworkMiner.pipe` (Linux)

### Ad/Tracker Detection
- Downloads EasyList from official source
- Parses filter rules for domain blocking
- Marks files from ad/tracker domains in Files tab

---

## File Summary

| File | Changes |
|------|---------|
| `PacketController.cs` | Added `InjectPacket()`, `RefreshAllHostStats()`, browser extraction from parameters |
| `JA4DatabaseService.cs` | Fixed URL, fixed CSV column parsing |
| `QuicPacket.cs` | Fixed duplicate key crash with `ContainsKey` check |
| `MainWindowViewModel.cs` | Connected network receiver events, JA4 enrichment |
| `MainWindow.axaml` | Changed `Ja4Display` to `Ja4Summary` binding |

---

*Documentation generated: 2026-01-01*
