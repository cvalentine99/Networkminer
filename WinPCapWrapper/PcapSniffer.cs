//  Copyright: Erik Hjelmvik, NETRESEC
//  Modified for cross-platform support using SharpPcap
//
//  NetworkMiner is free software; you can redistribute it and/or modify it
//  under the terms of the GNU General Public License

using System;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using SharedUtils.Pcap;
using SharpPcap;
using SharpPcap.LibPcap;

namespace NetworkWrapper
{
    /// <summary>
    /// Cross-platform packet sniffer using SharpPcap (works on Windows, Linux, macOS)
    /// </summary>
    public class PcapSniffer : ISniffer
    {
        private ILiveDevice captureDevice;
        private int packetsReceived;
        private PacketReceivedEventArgs.PacketTypes basePacketType;
        private bool disposedValue;

        public PacketReceivedEventArgs.PacketTypes BasePacketType => this.basePacketType;

        // Changed from static to instance-based to prevent memory leaks (handlers accumulate on static events)
        public event PacketReceivedHandler PacketReceived;

        /// <summary>
        /// Constructor for cross-platform packet sniffing
        /// </summary>
        /// <param name="adapter">Network adapter to capture from</param>
        public PcapSniffer(PcapAdapter adapter)
        {
            this.packetsReceived = 0;

            var devices = CaptureDeviceList.Instance;
            foreach (var dev in devices)
            {
                if (DeviceMatches(dev, adapter))
                {
                    captureDevice = dev as ILiveDevice;
                    break;
                }
            }

            if (captureDevice == null)
            {
                var available = string.Join(", ", devices.Select(d => $"{d.Name} ({d.Description})"));
                throw new Exception($"Device not found for '{adapter.DeviceName}'/'{adapter}'; available: {available}");
            }

            var config = new DeviceConfiguration
            {
                Mode = DeviceModes.Promiscuous,
                ReadTimeout = 1000,
                Snaplen = 65536
            };

            try
            {
                captureDevice.Open(config);
            }
            catch (Exception ex)
            {
                var message = $"Failed to open device '{captureDevice.Name}': {ex.Message}.";
                if (ex.Message.Contains("permission", StringComparison.OrdinalIgnoreCase) || ex.Message.Contains("access", StringComparison.OrdinalIgnoreCase))
                {
                    message += " Try running with sudo or 'setcap cap_net_raw+ep <path_to_dotnet_or_app>'.";
                }
                SharedUtils.Logger.Log(message, SharedUtils.Logger.EventLogEntryType.Error);
                throw new Exception(message, ex);
            }
            captureDevice.OnPacketArrival += ReceivePacketListener;

            // Determine base packet type from link type
            if (!PacketReceivedEventArgs.TryGetPacketType((uint)captureDevice.LinkType, out basePacketType))
            {
                if (adapter.ToString().ToLower().Contains("airpcap") ||
                    adapter.ToString().ToLower().Contains("wifi") ||
                    adapter.ToString().ToLower().Contains("wireless"))
                {
                    this.basePacketType = PacketReceivedEventArgs.PacketTypes.IEEE_802_11Packet;
                }
                else
                {
                    this.basePacketType = PacketReceivedEventArgs.PacketTypes.Ethernet2Packet;
                }
            }
        }

        private static bool DeviceMatches(ICaptureDevice dev, PcapAdapter adapter)
        {
            string normalizedAdapter = Normalize(adapter.DeviceName) ?? Normalize(adapter.ToString());
            string devName = Normalize(dev?.Name);
            string devDesc = Normalize(dev?.Description);

            bool Equals(string a, string b) => !string.IsNullOrEmpty(a) && !string.IsNullOrEmpty(b) &&
                string.Equals(a, b, StringComparison.OrdinalIgnoreCase);

            bool Contains(string haystack, string needle) => !string.IsNullOrEmpty(haystack) && !string.IsNullOrEmpty(needle) &&
                haystack.Contains(needle, StringComparison.OrdinalIgnoreCase);

            return Equals(dev?.Name, adapter.DeviceName) ||
                   Equals(dev?.Description, adapter.DeviceName) ||
                   Equals(dev?.Name, adapter.ToString()) ||
                   Equals(dev?.Description, adapter.ToString()) ||
                   Equals(devName, normalizedAdapter) ||
                   Equals(devDesc, normalizedAdapter) ||
                   Contains(dev?.Name, adapter.DeviceName) ||
                   Contains(dev?.Description, adapter.DeviceName) ||
                   Contains(dev?.Name, normalizedAdapter) ||
                   Contains(dev?.Description, normalizedAdapter);
        }

        private static string Normalize(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return value;

            int idx = value.IndexOfAny(new[] { ' ', '[', '(' });
            if (idx > 0)
                return value.Substring(0, idx);
            return value.Trim();
        }


        private void ReceivePacketListener(object sender, PacketCapture e)
        {
            packetsReceived++;

            try
            {
                var rawPacket = e.GetPacket();
                var timestamp = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                    .AddSeconds(rawPacket.Timeval.Seconds)
                    .AddMicroseconds(rawPacket.Timeval.MicroSeconds);

                var eventArgs = new PacketReceivedEventArgs(rawPacket.Data, timestamp, this.basePacketType);
                PacketReceived?.Invoke(this, eventArgs);
            }
            catch (Exception ex)
            {
                SharedUtils.Logger.Log("Packet receive error: " + ex.Message,
                    SharedUtils.Logger.EventLogEntryType.Warning);
            }
        }

        public void StartSniffing()
        {
            captureDevice?.StartCapture();
        }

        public void StopSniffing()
        {
            try
            {
                captureDevice?.StopCapture();
            }
            catch (Exception ex)
            {
                SharedUtils.Logger.Log($"Error stopping capture: {ex.Message}", SharedUtils.Logger.EventLogEntryType.Warning);
            }
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!this.disposedValue)
            {
                if (disposing)
                {
                    try
                    {
                        captureDevice?.StopCapture();
                        captureDevice?.Close();
                    }
                    catch (Exception ex)
                    {
                        SharedUtils.Logger.Log($"Error disposing capture device: {ex.Message}", SharedUtils.Logger.EventLogEntryType.Warning);
                    }
                }
                this.disposedValue = true;
            }
        }

        public void Dispose()
        {
            this.Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }

    /// <summary>
    /// Cross-platform network adapter representation
    /// </summary>
    public class PcapAdapter : IAdapter
    {
        public string DeviceName { get; }
        public string Description { get; }
        public string Address { get; }
        public string Netmask { get; }

        public PcapAdapter(string deviceName, string description, string address = null, string netmask = null)
        {
            DeviceName = deviceName;
            Description = description;
            Address = address;
            Netmask = netmask;
        }

        public override string ToString()
        {
            if (!string.IsNullOrEmpty(Description))
                return Description;
            return DeviceName ?? "Unknown Adapter";
        }

        // Interface patterns that cannot be used for standard packet capture
        private static readonly string[] UncapturablePatterns = new[]
        {
            "bluetooth-monitor",
            "nflog",
            "nfqueue",
            "usbmon",
            "dbus-system",
            "dbus-session"
        };

        /// <summary>
        /// Check if this is a wireless adapter (Linux: wl*/wlan*)
        /// </summary>
        public bool IsWirelessAdapter()
        {
            if (string.IsNullOrEmpty(DeviceName))
                return false;

            string lowerName = DeviceName.ToLowerInvariant();
            return lowerName.StartsWith("wl") || lowerName.StartsWith("wlan");
        }

        /// <summary>
        /// Get the monitor interface name for this adapter
        /// </summary>
        public string GetMonitorInterfaceName()
        {
            return DeviceName + "mon";
        }

        /// <summary>
        /// Create a monitor mode interface for wireless capture (Linux only)
        /// Requires root/sudo or CAP_NET_ADMIN capability
        /// </summary>
        public static (bool Success, string MonitorInterface, string Error) CreateMonitorInterface(string wirelessInterface)
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                return (false, null, "Monitor mode only supported on Linux");

            string monInterface = wirelessInterface + "mon";

            try
            {
                // First try to remove existing monitor interface if any
                RunCommand("iw", $"dev {monInterface} del", out _, out _);

                // Create monitor interface
                if (!RunCommand("iw", $"dev {wirelessInterface} interface add {monInterface} type monitor", out _, out string createErr))
                {
                    return (false, null, $"Failed to create monitor interface: {createErr}");
                }

                // Bring interface up
                if (!RunCommand("ip", $"link set {monInterface} up", out _, out string upErr))
                {
                    // Cleanup on failure
                    RunCommand("iw", $"dev {monInterface} del", out _, out _);
                    return (false, null, $"Failed to bring up monitor interface: {upErr}");
                }

                SharedUtils.Logger.Log($"Created monitor interface: {monInterface}", SharedUtils.Logger.EventLogEntryType.Information);
                return (true, monInterface, null);
            }
            catch (Exception ex)
            {
                return (false, null, ex.Message);
            }
        }

        /// <summary>
        /// Remove a monitor mode interface (Linux only)
        /// </summary>
        public static bool RemoveMonitorInterface(string monitorInterface)
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                return false;

            try
            {
                // Bring interface down first
                RunCommand("ip", $"link set {monitorInterface} down", out _, out _);

                // Remove the interface
                if (RunCommand("iw", $"dev {monitorInterface} del", out _, out _))
                {
                    SharedUtils.Logger.Log($"Removed monitor interface: {monitorInterface}", SharedUtils.Logger.EventLogEntryType.Information);
                    return true;
                }
            }
            catch (Exception ex)
            {
                SharedUtils.Logger.Log($"Error removing monitor interface: {ex.Message}", SharedUtils.Logger.EventLogEntryType.Warning);
            }

            return false;
        }

        /// <summary>
        /// Run a shell command and capture output
        /// </summary>
        private static bool RunCommand(string command, string args, out string stdout, out string stderr)
        {
            stdout = stderr = string.Empty;

            try
            {
                var psi = new ProcessStartInfo(command, args)
                {
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using (var process = Process.Start(psi))
                {
                    if (process == null)
                    {
                        stderr = "Failed to start process";
                        return false;
                    }

                    stdout = process.StandardOutput.ReadToEnd();
                    stderr = process.StandardError.ReadToEnd();
                    process.WaitForExit(5000);

                    return process.ExitCode == 0;
                }
            }
            catch (Exception ex)
            {
                stderr = ex.Message;
                return false;
            }
        }

        /// <summary>
        /// Check if an adapter name represents a capturable interface
        /// </summary>
        private static bool IsCapturableAdapter(string name, string description)
        {
            if (string.IsNullOrEmpty(name))
                return false;

            string lowerName = name.ToLowerInvariant();
            string lowerDesc = (description ?? "").ToLowerInvariant();

            foreach (var pattern in UncapturablePatterns)
            {
                if (lowerName.Contains(pattern) || lowerDesc.Contains(pattern))
                    return false;
            }

            return true;
        }

        /// <summary>
        /// Get all available network adapters
        /// </summary>
        public static PcapAdapter[] GetAdapters()
        {
            var adapters = new System.Collections.Generic.List<PcapAdapter>();

            try
            {
                var devices = CaptureDeviceList.Instance;
                foreach (var dev in devices)
                {
                    // Skip uncapturable interfaces
                    if (!IsCapturableAdapter(dev.Name, dev.Description))
                        continue;

                    string address = null;
                    string netmask = null;

                    if (dev is LibPcapLiveDevice libPcapDev)
                    {
                        foreach (var addr in libPcapDev.Addresses)
                        {
                            if (addr.Addr?.ipAddress != null)
                            {
                                address = addr.Addr.ipAddress.ToString();
                                if (addr.Netmask?.ipAddress != null)
                                {
                                    netmask = addr.Netmask.ipAddress.ToString();
                                }
                                break;
                            }
                        }
                    }

                    adapters.Add(new PcapAdapter(dev.Name, dev.Description ?? dev.Name, address, netmask));
                }
            }
            catch (Exception ex)
            {
                SharedUtils.Logger.Log("Error enumerating adapters: " + ex.Message,
                    SharedUtils.Logger.EventLogEntryType.Error);
            }

            return adapters.ToArray();
        }
    }
}
