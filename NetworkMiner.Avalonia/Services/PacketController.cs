using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using NetworkMiner.ViewModels;
using NetworkWrapper;
using PacketHandlerFramework;
using PacketHandlerFramework.Events;
using PacketHandlerFramework.FileTransfer;
using SharedUtils.Pcap;

namespace NetworkMiner.Services {
    public class PacketController : IDisposable {
        // Configuration constants
        private const int BUFFER_LOADING_THRESHOLD_PERCENT = 60;

        private readonly MainWindowViewModel viewModel;
        private readonly PacketHandler packetHandler;
        private readonly ConcurrentDictionary<string, HostNode> hostsByIp = new ConcurrentDictionary<string, HostNode>();
        private readonly ConcurrentDictionary<string, VoipCallItem> voipCallsByCallId = new ConcurrentDictionary<string, VoipCallItem>();
        private readonly ConcurrentDictionary<string, AudioStream> audioStreamsByKey = new ConcurrentDictionary<string, AudioStream>();

        // Lock objects for thread-safe UI collection updates
        private readonly object hostsLock = new object();
        private readonly object filesLock = new object();

        private CancellationTokenSource? pcapLoadCts;
        private PcapSniffer? sniffer;
        private bool disposed;

        internal PacketController(MainWindowViewModel vm) {
            this.viewModel = vm;
            this.packetHandler = new PacketHandler(
                AppContext.BaseDirectory,
                GetOutputDirectory(),
                null,
                true,
                dt => dt.ToUniversalTime().ToString("u"),
                true,
                false,
                vm.MaxVncFramesPerSecond,
                null);

            HookEvents();
            this.packetHandler.StartBackgroundThreads();
        }

        private static string GetOutputDirectory() {
            string baseDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "NetworkMiner");
            Directory.CreateDirectory(baseDir);
            return baseDir + Path.DirectorySeparatorChar;
        }

        private void HookEvents() {
            this.packetHandler.NetworkHostDetected += OnHostDetected;
            this.packetHandler.FileReconstructed += OnFileReconstructed;
            this.packetHandler.KeywordDetected += OnKeywordDetected;
            this.packetHandler.CredentialDetected += OnCredentialDetected;
            this.packetHandler.SessionDetected += OnSessionDetected;
            this.packetHandler.DnsRecordDetected += OnDnsRecordDetected;
            this.packetHandler.MessageDetected += OnMessageDetected;
            this.packetHandler.ParametersDetected += OnParametersDetected;
            this.packetHandler.BufferUsageChanged += OnBufferUsageChanged;
            this.packetHandler.AudioDetected += OnAudioDetected;
            this.packetHandler.VoipCallDetected += OnVoipCallDetected;
            this.packetHandler.HttpTransactionDetected += OnHttpTransactionDetected;
        }

        private void OnBufferUsageChanged(object sender, BufferUsageEventArgs e) {
            Dispatcher.UIThread.Post(() => {
                viewModel.BufferUsagePercent = e.BufferUsagePercent;
                viewModel.IsLoading = e.BufferUsagePercent > BUFFER_LOADING_THRESHOLD_PERCENT;
            });
        }

        private void OnHostDetected(object sender, NetworkHostEventArgs e) {
            try {
                if (e.Host?.IPAddress == null) {
                    SharedUtils.Logger.Log("OnHostDetected: Host or IPAddress is null", SharedUtils.Logger.EventLogEntryType.Warning);
                    return;
                }

                string key = e.Host.IPAddress.ToString();

                HostNode node = hostsByIp.GetOrAdd(key, _ => {
                    var newNode = new HostNode {
                        DisplayName = key,
                        Details = e.Host.OS.ToString()
                    };

                    // Enrich with GeoIP data
                    try {
                        var geoResult = GeoIpService.Instance.Lookup(e.Host.IPAddress);
                        if (!geoResult.IsEmpty) {
                            newNode.Country = geoResult.Country ?? string.Empty;
                            newNode.CountryCode = geoResult.CountryIsoCode ?? string.Empty;
                            newNode.City = geoResult.City ?? string.Empty;
                            newNode.AsnInfo = geoResult.AsnDisplay ?? string.Empty;
                            newNode.GeoSummary = geoResult.ToString();
                        }
                    }
                    catch (Exception geoEx) {
                        SharedUtils.Logger.Log($"GeoIP lookup failed for {key}: {geoEx.Message}", SharedUtils.Logger.EventLogEntryType.Warning);
                    }

                    return newNode;
                });
                node.Details = e.Host.OS.ToString();

                // Update detected protocols from service metadata
                var serviceList = e.Host.NetworkServiceMetadataList;
                if (serviceList != null && serviceList.Count > 0) {
                    var protocols = new HashSet<string>();
                    lock (serviceList) {
                        foreach (var svc in serviceList.Values) {
                            if (svc.ApplicationLayerProtocol != PacketParser.ApplicationLayerProtocol.Unknown)
                                protocols.Add(svc.ApplicationLayerProtocol.ToString());
                        }
                    }
                    if (protocols.Count > 0)
                        node.Protocols = string.Join(", ", protocols);
                }

                // Update JA3/JA4 TLS fingerprints from backend
                if (e.Host.Ja3Hashes?.Count > 0)
                    node.Ja3Hash = string.Join(",", e.Host.Ja3Hashes);
                if (e.Host.Ja3sHashes?.Count > 0)
                    node.Ja3sHash = string.Join(",", e.Host.Ja3sHashes);
                if (e.Host.Ja4Fingerprints?.Count > 0)
                    node.Ja4Fingerprint = string.Join(",", e.Host.Ja4Fingerprints);

                // Populate host children (for tree expand)
                UpdateHostChildren(node, e.Host);

                // Update sorting properties on parent node
                node.Hostname = e.Host.HostName ?? string.Empty;
                node.MacAddress = e.Host.MacAddress?.ToString() ?? string.Empty;
                node.SentPackets = e.Host.SentPackets?.Count ?? 0;
                node.SentBytes = e.Host.SentPackets?.TotalBytes ?? 0;
                node.ReceivedPackets = e.Host.ReceivedPackets?.Count ?? 0;
                node.ReceivedBytes = e.Host.ReceivedPackets?.TotalBytes ?? 0;
                node.OpenTcpPorts = e.Host.OpenTcpPorts?.Length ?? 0;
                node.OperatingSystem = e.Host.OS.ToString();
                node.TtlDistance = e.Host.TtlDistance;

                Dispatcher.UIThread.Post(() => {
                    try {
                        // Thread-safe check-then-add pattern for ObservableCollection
                        // The lock ensures atomicity of the Contains+Add operation
                        lock (hostsLock) {
                            if (!viewModel.Hosts.Contains(node))
                                viewModel.Hosts.Add(node);
                            viewModel.HostCount = viewModel.Hosts.Count;
                        }
                    }
                    catch (Exception uiEx) {
                        SharedUtils.Logger.Log($"UI update failed for host {key}: {uiEx.Message}", SharedUtils.Logger.EventLogEntryType.Error);
                    }
                });
            }
            catch (Exception ex) {
                SharedUtils.Logger.Log($"OnHostDetected failed: {ex.Message}\n{ex.StackTrace}", SharedUtils.Logger.EventLogEntryType.Error);
            }
        }

        private void UpdateHostChildren(HostNode node, PacketHandlerFramework.NetworkHost host) {
            // Build child nodes matching original NetworkMiner tree structure
            var children = new List<HostNode>();

            // IP Address
            children.Add(new HostNode { DisplayName = $"IP: {host.IPAddress}", Icon = "📍" });

            // MAC Address
            if (host.MacAddress != null) {
                string macStr = host.MacAddress.ToString();
                // Format MAC with colons
                if (macStr.Length == 12) {
                    macStr = string.Join(":", Enumerable.Range(0, 6).Select(i => macStr.Substring(i * 2, 2)));
                }
                children.Add(new HostNode { DisplayName = $"MAC: {macStr}", Icon = "🔗" });

                // NIC Vendor lookup
                try {
                    var macCollection = PacketHandlerFramework.Fingerprints.MacCollection.GetMacCollection(AppContext.BaseDirectory);
                    if (macCollection != null && macCollection.TryGetMacVendor(host.MacAddress, out string vendor) && !string.IsNullOrEmpty(vendor))
                        children.Add(new HostNode { DisplayName = $"NIC Vendor: {vendor}", Icon = "🏭" });
                }
                catch (Exception ex) {
                    SharedUtils.Logger.Log($"MAC vendor lookup failed: {ex.Message}", SharedUtils.Logger.EventLogEntryType.Warning);
                }
            }

            // Hostname
            string hostname = host.HostName;
            if (!string.IsNullOrEmpty(hostname))
                children.Add(new HostNode { DisplayName = $"Hostname: {hostname}", Icon = "🏷️" });
            else
                children.Add(new HostNode { DisplayName = "Hostname:", Icon = "🏷️" });

            // OS
            children.Add(new HostNode { DisplayName = $"OS: {host.OS}", Icon = "💻" });

            // TTL
            if (host.Ttl > 0)
                children.Add(new HostNode { DisplayName = $"TTL: {host.Ttl} (distance: {host.TtlDistance})", Icon = "⏱️" });

            // Open TCP Ports with Protocol Detection
            var openPorts = host.OpenTcpPorts;
            var serviceMetadata = host.NetworkServiceMetadataList;
            if (openPorts != null && openPorts.Length > 0) {
                // Build port string with protocols
                var portStrings = new List<string>();
                if (serviceMetadata != null) {
                    lock (serviceMetadata) {
                        foreach (var port in openPorts) {
                            string portStr = port.ToString();
                            if (serviceMetadata.TryGetValue((ushort)port, out var svc) &&
                                svc.ApplicationLayerProtocol != PacketParser.ApplicationLayerProtocol.Unknown) {
                                portStr += $" ({svc.ApplicationLayerProtocol})";
                            }
                            portStrings.Add(portStr);
                        }
                    }
                }
                else {
                    foreach (var port in openPorts) {
                        portStrings.Add(port.ToString());
                    }
                }
                var portsNode = new HostNode { DisplayName = $"Open TCP Ports: {string.Join(", ", portStrings)}", Icon = "🚪" };

                // Add detailed service nodes as children
                if (serviceMetadata != null && serviceMetadata.Count > 0) {
                    lock (serviceMetadata) {
                        foreach (var kvp in serviceMetadata) {
                            var svc = kvp.Value;
                            string svcText = $"TCP {svc.TcpPort}";
                            if (svc.ApplicationLayerProtocol != PacketParser.ApplicationLayerProtocol.Unknown)
                                svcText += $" ({svc.ApplicationLayerProtocol})";
                            svcText += $" - Entropy: {svc.IncomingTraffic.CalculateEntropy():F1}% / {svc.OutgoingTraffic.CalculateEntropy():F1}%";
                            portsNode.Children.Add(new HostNode { DisplayName = svcText, Icon = "📡" });
                        }
                    }
                }
                children.Add(portsNode);
            }
            else {
                children.Add(new HostNode { DisplayName = "Open TCP Ports:", Icon = "🚪" });
            }

            // Sent packets
            long sentCount = host.SentPackets?.Count ?? 0;
            long sentBytes = host.SentPackets?.TotalBytes ?? 0;
            children.Add(new HostNode {
                DisplayName = $"Sent: {sentCount} packets ({FormatBytes(sentBytes)})",
                Icon = "📤"
            });

            // Received packets
            long recvCount = host.ReceivedPackets?.Count ?? 0;
            long recvBytes = host.ReceivedPackets?.TotalBytes ?? 0;
            children.Add(new HostNode {
                DisplayName = $"Received: {recvCount} packets ({FormatBytes(recvBytes)})",
                Icon = "📥"
            });

            // Sessions
            int incomingSessions = host.IncomingSessionList?.Count ?? 0;
            int outgoingSessions = host.OutgoingSessionList?.Count ?? 0;
            children.Add(new HostNode { DisplayName = $"Incoming sessions: {incomingSessions}", Icon = "⬇️" });
            children.Add(new HostNode { DisplayName = $"Outgoing sessions: {outgoingSessions}", Icon = "⬆️" });

            // Host Details (expandable section with additional metadata)
            var hostDetails = host.GetHostDetailCollection();
            if (hostDetails != null && hostDetails.Count > 0) {
                var detailsNode = new HostNode { DisplayName = "Host Details", Icon = "📋" };
                foreach (string key in hostDetails.AllKeys) {
                    string[] values = hostDetails.GetValues(key);
                    if (values != null) {
                        foreach (string val in values) {
                            detailsNode.Children.Add(new HostNode {
                                DisplayName = $"{key}: {val}",
                                Icon = "•"
                            });
                        }
                    }
                }
                if (detailsNode.Children.Count > 0)
                    children.Add(detailsNode);
            }

            // Update on UI thread
            Dispatcher.UIThread.Post(() => {
                node.Children.Clear();
                foreach (var child in children)
                    node.Children.Add(child);
            });
        }

        private static string FormatBytes(long bytes) {
            if (bytes < 1024) return $"{bytes} Bytes";
            if (bytes < 1024 * 1024) return $"{bytes / 1024.0:F1} KB";
            if (bytes < 1024 * 1024 * 1024) return $"{bytes / (1024.0 * 1024):F1} MB";
            return $"{bytes / (1024.0 * 1024 * 1024):F1} GB";
        }

        private void OnMessageDetected(object sender, MessageEventArgs e) {
            var item = new MessageItem {
                From = e.From,
                To = e.To,
                Subject = e.Subject,
                Protocol = e.Protocol.ToString(),
                Timestamp = e.StartTimestamp.ToString("u")
            };

            Dispatcher.UIThread.Post(() => viewModel.Messages.Add(item));
        }

        private void OnDnsRecordDetected(object sender, DnsRecordEventArgs e) {
            var item = new DnsRecord {
                Client = e.DnsClient?.IPAddress?.ToString() ?? string.Empty,
                Server = e.DnsServer?.IPAddress?.ToString() ?? string.Empty,
                Query = e.Record?.DNS ?? string.Empty,
                RecordType = e.Record?.Type.ToString() ?? string.Empty,
                Answer = e.Record?.IP?.ToString() ?? e.Record?.PrimaryName ?? string.Empty,
                TTL = e.Record?.TimeToLive.ToString() ?? string.Empty,
                Timestamp = e.Record?.ParentPacket?.ParentFrame.Timestamp.ToString("u") ?? string.Empty
            };

            Dispatcher.UIThread.Post(() => viewModel.DnsRecords.Add(item));
        }

        private void OnSessionDetected(object sender, SessionEventArgs e) {
            var item = new SessionItem {
                Client = e.Client?.IPAddress?.ToString() ?? string.Empty,
                Server = e.Server?.IPAddress?.ToString() ?? string.Empty,
                ServerHostname = e.Server?.HostName?.TrimEnd(',', ' ') ?? string.Empty,  // SNI or DNS hostname
                Protocol = e.Protocol.ToString(),
                StartTime = e.StartTimestamp.ToString("u"),
                Duration = string.Empty,
                ClientPort = e.Flow?.FiveTuple?.ClientPort.ToString() ?? string.Empty,
                ServerPort = e.Flow?.FiveTuple?.ServerPort.ToString() ?? string.Empty
            };
            Dispatcher.UIThread.Post(() => viewModel.Sessions.Add(item));
        }

        private void OnCredentialDetected(object sender, CredentialEventArgs e) {
            var item = new CredentialItem {
                Protocol = e.Credential.ProtocolString,
                Server = e.Credential.Server.IPAddress.ToString(),
                Username = e.Credential.Username,
                Password = e.Credential.Password,
                Client = e.Credential.Client.IPAddress.ToString(),
                Timestamp = e.Credential.LoginTimestamp.ToString("u")
            };
            Dispatcher.UIThread.Post(() => viewModel.Credentials.Add(item));
        }

        private void OnKeywordDetected(object sender, KeywordEventArgs e) {
            string keyword = PacketParser.Utils.StringManglerUtil.GetReadableContextString(e.Frame.Data, e.KeywordIndex, e.KeywordLength);
            var item = new KeywordMatch {
                Keyword = keyword,
                Context = keyword,
                Source = e.SourceHost?.IPAddress?.ToString() ?? string.Empty,
                Timestamp = e.Frame.Timestamp.ToString("u")
            };
            Dispatcher.UIThread.Post(() => viewModel.KeywordMatches.Add(item));
        }

        private void OnParametersDetected(object sender, ParametersEventArgs e) {
            if (e.Parameters == null)
                return;

            var items = new List<ParameterItem>();
            BrowserItem browserItem = null;

            foreach (string name in e.Parameters.AllKeys) {
                if (string.IsNullOrEmpty(name))
                    continue;

                string value = e.Parameters[name] ?? string.Empty;

                items.Add(new ParameterItem {
                    SourceHost = e.SourceHost?.IPAddress?.ToString() ?? string.Empty,
                    DestinationHost = e.DestinationHost?.IPAddress?.ToString() ?? string.Empty,
                    Name = name,
                    Value = value,
                    Timestamp = e.Timestamp.ToString("u")
                });

                // Extract browser data from HTTP request parameters
                // HTTP requests show up as GET/POST/PUT with the URL as value
                if ((name == "GET" || name == "POST" || name == "PUT" || name == "HEAD") &&
                    !string.IsNullOrEmpty(value) && e.SourceHost != null) {

                    // Get User-Agent from host's details
                    string userAgent = string.Empty;
                    try {
                        var hostDetails = e.SourceHost.GetHostDetailCollection();
                        for (int i = 1; i <= 10; i++) {
                            string key = "Web Browser User-Agent " + i;
                            if (hostDetails[key] != null) {
                                userAgent = hostDetails[key];
                                break;
                            }
                        }
                    }
                    catch { /* Ignore errors getting host details */ }

                    // Build full URL from destination host and path
                    string serverHost = e.DestinationHost?.IPAddress?.ToString() ?? string.Empty;
                    string url = value;

                    // If Details contains the host, use that for a better URL
                    if (!string.IsNullOrEmpty(e.Details)) {
                        // Details format: "HTTP Request to example.com" or "HTTP QueryString to example.com"
                        if (e.Details.Contains(" to ")) {
                            int idx = e.Details.LastIndexOf(" to ");
                            if (idx >= 0 && idx + 4 < e.Details.Length) {
                                string host = e.Details.Substring(idx + 4).Trim();
                                if (!string.IsNullOrEmpty(host)) {
                                    serverHost = host;
                                    url = host + value;
                                }
                            }
                        }
                    }

                    browserItem = new BrowserItem {
                        ClientHost = e.SourceHost.IPAddress?.ToString() ?? string.Empty,
                        ServerHost = serverHost,
                        UserAgent = userAgent,
                        Url = url,
                        Timestamp = e.Timestamp.ToString("u")
                    };
                }
            }

            if (items.Count > 0 || browserItem != null) {
                var browser = browserItem; // Capture for closure
                Dispatcher.UIThread.Post(() => {
                    foreach (var item in items)
                        viewModel.Parameters.Add(item);

                    // Add browser item if we detected an HTTP request
                    if (browser != null) {
                        // Avoid duplicates
                        if (!viewModel.Browsers.Any(b => b.ClientHost == browser.ClientHost && b.Url == browser.Url))
                            viewModel.Browsers.Add(browser);
                    }
                });
            }
        }

        private void OnFileReconstructed(object sender, FileEventArgs e) {
            var file = e.File;
            var item = new FileItem {
                Filename = file.Filename,
                Extension = Path.GetExtension(file.Filename)?.Trim('.'),
                Size = file.FileSizeString,
                SourceHost = file.SourceHost.IPAddress.ToString(),
                DestinationHost = file.DestinationHost.IPAddress.ToString(),
                SourcePort = file.SourcePortString,
                DestinationPort = file.DestinationPortString,
                Protocol = file.FileStreamType.ToString(),
                Timestamp = file.Timestamp.ToString("u"),
                FilePath = file.FilePath,
                Url = file.Details ?? string.Empty
            };

            Dispatcher.UIThread.Post(() => {
                // Thread-safe file collection update
                lock (filesLock) {
                    viewModel.Files.Add(item);
                    viewModel.FileCount = viewModel.Files.Count;
                }

                if (file.IsImage()) {
                    try {
                        var imageItem = new ImageItem {
                            Filename = file.Filename,
                            Thumbnail = File.Exists(file.FilePath) ? new Bitmap(file.FilePath) : null
                        };
                        lock (filesLock) {
                            viewModel.Images.Add(imageItem);
                        }
                    }
                    catch (Exception ex) {
                        // Skip thumbnail errors on unsupported platforms or invalid image formats
                        SharedUtils.Logger.Log($"Failed to create thumbnail for {file.Filename}: {ex.Message}", SharedUtils.Logger.EventLogEntryType.Warning);
                    }
                }
            });
        }

        private void OnAudioDetected(AudioStream audioStream) {
            if (audioStream == null)
                return;

            // Create a key for this audio stream based on the five-tuple
            string key = audioStream.FiveTuple?.GetHashCode().ToString() ?? Guid.NewGuid().ToString();
            audioStreamsByKey.TryAdd(key, audioStream);

            // Try to assemble the WAV file - it will be saved to output directory
            string wavFilePath = string.Empty;
            try {
                var assembler = audioStream.AssembleAsWavFile();
                // Construct expected file path based on pattern used by WavFileAssembler
                string outputDir = GetOutputDirectory();
                string expectedFilename = $"AudioStream-{audioStream.FiveTuple?.GetHashCode()}.wav";
                string possiblePath = Path.Combine(outputDir, PacketHandlerFramework.FileTransfer.FileStreamAssembler.ASSMEBLED_FILES_DIRECTORY, expectedFilename);
                if (File.Exists(possiblePath)) {
                    wavFilePath = possiblePath;
                }
            }
            catch {
                // WAV assembly may fail for unsupported codecs
            }

            var item = new VoipCallItem {
                From = audioStream.SourceHost?.IPAddress?.ToString() ?? "Unknown",
                To = audioStream.DestinationHost?.IPAddress?.ToString() ?? "Unknown",
                StartTime = audioStream.StartTime.ToString("u"),
                Duration = audioStream.Duration.ToString(@"hh\:mm\:ss"),
                Codec = audioStream.Format.ToString(),
                CallId = key,
                SourceHost = audioStream.SourceHost?.IPAddress?.ToString() ?? string.Empty,
                DestinationHost = audioStream.DestinationHost?.IPAddress?.ToString() ?? string.Empty,
                WavFilePath = wavFilePath
            };

            Dispatcher.UIThread.Post(() => {
                // Check if we already have this call (by key)
                var existing = viewModel.VoipCalls.FirstOrDefault(v => v.CallId == key);
                if (existing == null) {
                    viewModel.VoipCalls.Add(item);
                }
            });
        }

        private void OnHttpTransactionDetected(object sender, PacketHandlerFramework.Events.HttpClientEventArgs e) {
            if (e?.Host == null)
                return;

            try {
                string clientIp = e.Host.IPAddress?.ToString() ?? "Unknown";
                string httpClientId = e.HttpClientId ?? string.Empty;

                // Extract user agent from the host's HTTP User-Agent banners
                var hostDetails = e.Host.GetHostDetailCollection();
                string userAgent = string.Empty;
                for (int i = 1; i <= 10; i++) {
                    string key = "Web Browser User-Agent " + i;
                    if (hostDetails[key] != null) {
                        userAgent = hostDetails[key];
                        break;
                    }
                }

                var item = new BrowserItem {
                    ClientHost = clientIp,
                    UserAgent = userAgent,
                    Url = httpClientId,
                    Timestamp = DateTime.UtcNow.ToString("u")
                };

                Dispatcher.UIThread.Post(() => {
                    // Only add if not already present (avoid duplicates)
                    if (!viewModel.Browsers.Any(b => b.ClientHost == item.ClientHost && b.Url == item.Url))
                        viewModel.Browsers.Add(item);
                });
            }
            catch (Exception ex) {
                SharedUtils.Logger.Log($"OnHttpTransactionDetected failed: {ex.Message}", SharedUtils.Logger.EventLogEntryType.Warning);
            }
        }

        private void OnVoipCallDetected(IPAddress ipA, ushort portA, IPAddress ipB, ushort portB, string callId, string from, string to) {
            if (string.IsNullOrEmpty(callId))
                return;

            // Update existing VoIP call with SIP metadata (From/To)
            var item = voipCallsByCallId.GetOrAdd(callId, _ => new VoipCallItem {
                CallId = callId,
                From = from ?? string.Empty,
                To = to ?? string.Empty,
                SourceHost = ipA?.ToString() ?? string.Empty,
                DestinationHost = ipB?.ToString() ?? string.Empty,
                StartTime = DateTime.UtcNow.ToString("u")
            });

            // Update with SIP metadata
            if (!string.IsNullOrEmpty(from))
                item.From = from;
            if (!string.IsNullOrEmpty(to))
                item.To = to;

            Dispatcher.UIThread.Post(() => {
                var existing = viewModel.VoipCalls.FirstOrDefault(v => v.CallId == callId);
                if (existing == null) {
                    viewModel.VoipCalls.Add(item);
                }
                else {
                    // Update existing entry with SIP metadata
                    existing.From = item.From;
                    existing.To = item.To;
                }
            });
        }

        internal bool StartCapture(string adapterName, out string errorMessage) {
            errorMessage = null;
            if (string.IsNullOrWhiteSpace(adapterName)) {
                errorMessage = "No adapter specified";
                return false;
            }

            StopCapture();

            SharedUtils.Logger.Log($"StartCapture requested for '{adapterName}'", SharedUtils.Logger.EventLogEntryType.Information);

            // Refresh adapter list to pick up newly created monitor interfaces
            SharpPcap.CaptureDeviceList.Instance.Refresh();

            var adapter = ResolveAdapter(adapterName);
            
            if (adapter != null)
            {
                 SharedUtils.Logger.Log($"Resolved adapter to: Name='{adapter.DeviceName}' Desc='{adapter.Description}'", SharedUtils.Logger.EventLogEntryType.Information);
            }
            else
            {
                 var available = string.Join(", ", PcapAdapter.GetAdapters().Select(a => $"'{a.DeviceName}'"));
                 SharedUtils.Logger.Log($"Failed to resolve adapter '{adapterName}'. Available: {available}", SharedUtils.Logger.EventLogEntryType.Warning);
            }

            try {
                this.sniffer = new PcapSniffer(adapter);
                // Use instance event (not static) to prevent memory leaks
                this.sniffer.PacketReceived += OnPacketReceived;
                this.sniffer.StartSniffing();
                return true;
            }
            catch (Exception ex) {
                errorMessage = ex.Message;
                SharedUtils.Logger.Log($"Failed to start capture on '{adapterName}' (resolved to '{adapter.DeviceName}'): {ex}",
                    SharedUtils.Logger.EventLogEntryType.Error);
                return false;
            }
        }

        private static string NormalizeAdapterName(string adapterName) {
            if (string.IsNullOrWhiteSpace(adapterName))
                return adapterName;

            // Strip any state annotations like "wlp5s0 [Up, Running]" to get the raw device name
            int idx = adapterName.IndexOfAny(new[] { ' ', '[', '(' });
            if (idx > 0)
                return adapterName.Substring(0, idx);

            return adapterName.Trim();
        }

        private static PcapAdapter ResolveAdapter(string adapterName) {
            var adapters = PcapAdapter.GetAdapters();
            string normalized = NormalizeAdapterName(adapterName);

            // Exact matches on device name or description
            var adapter = adapters.FirstOrDefault(a =>
                string.Equals(a.DeviceName, adapterName, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(a.Description, adapterName, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(a.ToString(), adapterName, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(a.DeviceName, normalized, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(a.Description, normalized, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(a.ToString(), normalized, StringComparison.OrdinalIgnoreCase));

            if (adapter != null)
                return adapter;

            // Fuzzy: the dropdown text may include extra details; try contains matches
            adapter = adapters.FirstOrDefault(a =>
                (!string.IsNullOrEmpty(a.DeviceName) && adapterName.Contains(a.DeviceName, StringComparison.OrdinalIgnoreCase)) ||
                (!string.IsNullOrEmpty(a.Description) && adapterName.Contains(a.Description, StringComparison.OrdinalIgnoreCase)));

            if (adapter != null)
                return adapter;

            SharedUtils.Logger.Log($"Adapter '{adapterName}' not found, using normalized '{normalized}'", SharedUtils.Logger.EventLogEntryType.Warning);
            return new PcapAdapter(normalized, adapterName);
        }

        internal void StopCapture() {
            if (this.sniffer != null) {
                // Use instance event (not static) to prevent memory leaks
                this.sniffer.PacketReceived -= OnPacketReceived;
                try { this.sniffer.StopSniffing(); }
                catch (Exception ex) {
                    SharedUtils.Logger.Log($"Error stopping capture: {ex.Message}", SharedUtils.Logger.EventLogEntryType.Warning);
                }
                this.sniffer.Dispose();
                this.sniffer = null;
            }
        }

        internal int GetFrameCount() => this.packetHandler.FramesInQueue;

        private void OnPacketReceived(object sender, PacketReceivedEventArgs e) {
            this.packetHandler.TryEnqueueReceivedPacket(sender, e);
        }

        internal async Task LoadPcapFileAsync(string filePath) {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("Capture file not found", filePath);

            pcapLoadCts?.Cancel();
            pcapLoadCts = new CancellationTokenSource();
            var token = pcapLoadCts.Token;

            await Task.Run(() => {
                using var reader = new PcapFileReader(filePath, PacketHandler.RECEIVED_PACKETS_QUEUE_MAX_SIZE / 4, null);
                foreach (var frame in reader.PacketEnumerator()) {
                    if (token.IsCancellationRequested)
                        break;

                    if (PacketReceivedEventArgs.TryGetPacketType((uint)frame.DataLinkType, out var packetType)) {
                        var args = new PacketReceivedEventArgs(frame.Data, frame.Timestamp, packetType);
                        this.packetHandler.TryEnqueueReceivedPacket(this, args);
                    }
                }
            }, token);

            // Wait for packet processing to complete, then refresh host stats
            await WaitForProcessingAndRefreshHostsAsync(token);
        }

        private async Task WaitForProcessingAndRefreshHostsAsync(CancellationToken token) {
            // Wait for packet queue to drain (processing to complete)
            int maxWaitMs = 10000;
            int waited = 0;
            while (this.packetHandler.FramesInQueue > 0 && waited < maxWaitMs && !token.IsCancellationRequested) {
                await Task.Delay(100, token);
                waited += 100;
            }

            // Refresh all host statistics from the backend
            RefreshAllHostStats();
        }

        /// <summary>
        /// Refreshes all host statistics from the PacketHandler's NetworkHostList.
        /// Call this after loading completes to get accurate packet/byte counts.
        /// </summary>
        internal void RefreshAllHostStats() {
            var hostList = this.packetHandler.NetworkHostList;
            if (hostList == null)
                return;

            foreach (var kvp in hostsByIp) {
                string ip = kvp.Key;
                HostNode node = kvp.Value;

                if (System.Net.IPAddress.TryParse(ip, out var ipAddr)) {
                    var backendHost = hostList.GetNetworkHost(ipAddr);
                    if (backendHost != null) {
                        // Update sorting properties
                        node.Hostname = backendHost.HostName ?? string.Empty;
                        node.MacAddress = backendHost.MacAddress?.ToString() ?? string.Empty;
                        node.SentPackets = backendHost.SentPackets?.Count ?? 0;
                        node.SentBytes = backendHost.SentPackets?.TotalBytes ?? 0;
                        node.ReceivedPackets = backendHost.ReceivedPackets?.Count ?? 0;
                        node.ReceivedBytes = backendHost.ReceivedPackets?.TotalBytes ?? 0;
                        node.OpenTcpPorts = backendHost.OpenTcpPorts?.Length ?? 0;
                        node.OperatingSystem = backendHost.OS.ToString();
                        node.TtlDistance = backendHost.TtlDistance;

                        // Refresh children with updated stats
                        var hostRef = backendHost;
                        var nodeRef = node;
                        Dispatcher.UIThread.Post(() => UpdateHostChildren(nodeRef, hostRef));
                    }
                }
            }
        }

        /// <summary>
        /// Updates the keyword list for real-time packet content search.
        /// Keywords are searched for in packet payloads as packets are processed.
        /// </summary>
        /// <param name="keywords">Collection of keyword strings to search for</param>
        internal void UpdateKeywords(IEnumerable<string> keywords) {
            byte[][] keywordByteArray = PacketParser.Utils.StringManglerUtil.ConvertStringsToByteArrayArray(keywords);
            this.packetHandler.KeywordList = keywordByteArray;
            SharedUtils.Logger.Log($"Updated keyword search list: {keywordByteArray.Length} keywords active",
                SharedUtils.Logger.EventLogEntryType.Information);
        }

        /// <summary>
        /// Injects a raw packet from external sources (PCAP-over-IP, TZSP, Named Pipe).
        /// </summary>
        /// <param name="data">Raw packet data</param>
        /// <param name="timestamp">Packet timestamp</param>
        /// <param name="linkType">Data link type (1=Ethernet, 105=802.11, etc.)</param>
        internal void InjectPacket(byte[] data, DateTimeOffset timestamp, int linkType) {
            if (data == null || data.Length == 0)
                return;

            // Map common link types to PacketReceivedEventArgs.PacketTypes
            if (PacketReceivedEventArgs.TryGetPacketType((uint)linkType, out var packetType)) {
                var args = new PacketReceivedEventArgs(data, timestamp.DateTime, packetType);
                this.packetHandler.TryEnqueueReceivedPacket(this, args);
            }
        }

        /// <summary>
        /// Injects multiple packets efficiently (for batch processing).
        /// </summary>
        internal void InjectPackets(IEnumerable<(byte[] Data, DateTimeOffset Timestamp, int LinkType)> packets) {
            foreach (var (data, timestamp, linkType) in packets) {
                InjectPacket(data, timestamp, linkType);
            }
        }

        public void Dispose() {
            if (this.disposed)
                return;

            this.disposed = true;
            StopCapture();
            pcapLoadCts?.Cancel();
            this.packetHandler.AbortBackgroundThreads();
        }
    }
}
