//  Copyright: Erik Hjelmvik, NETRESEC
//  Modified for cross-platform support using SharpPcap
//
//  NetworkMiner is free software; you can redistribute it and/or modify it
//  under the terms of the GNU General Public License

using System;
using System.Collections.Generic;
using System.Threading;
using SharpPcap;
using SharpPcap.LibPcap;

namespace NetworkWrapper
{
    /// <summary>
    /// Cross-platform packet capture wrapper using SharpPcap
    /// </summary>
    public class PcapWrapper : IDisposable
    {
        private ILiveDevice captureDevice;
        private ICaptureDevice fileDevice;
        private bool disposed = false;
        private bool isListening = false;
        private string lastError = string.Empty;
        private int dataLink = 0;

        /// <summary>
        /// Event delegate for packet arrival
        /// </summary>
        public delegate void PacketArrivalEventHandler(object sender, PcapHeader header, byte[] data);

        /// <summary>
        /// Event delegate for end of capture
        /// </summary>
        public delegate void EndCaptureEventHandler(object sender);

        /// <summary>
        /// Event for the arrival of a packet
        /// </summary>
        public event PacketArrivalEventHandler PacketArrival;

        /// <summary>
        /// Event for the end of capture
        /// </summary>
        public event EndCaptureEventHandler EndCapture;

        public string AttachedDevice { get; private set; }

        public int DataLink => dataLink;

        public string LastError => lastError;

        public bool IsListening => isListening;

        public bool IsOpen => captureDevice != null || fileDevice != null;

        /// <summary>
        /// Find all available network devices
        /// </summary>
        public static List<Device> FindAllDevs()
        {
            var deviceList = new List<Device>();

            try
            {
                var devices = CaptureDeviceList.Instance;

                foreach (var dev in devices)
                {
                    var device = new Device
                    {
                        Name = dev.Name,
                        Description = dev.Description ?? dev.Name
                    };

                    // Try to get IP address if available
                    if (dev is LibPcapLiveDevice libPcapDev)
                    {
                        foreach (var addr in libPcapDev.Addresses)
                        {
                            if (addr.Addr?.ipAddress != null)
                            {
                                device.Address = addr.Addr.ipAddress.ToString();
                                if (addr.Netmask?.ipAddress != null)
                                {
                                    device.Netmask = addr.Netmask.ipAddress.ToString();
                                }
                                break;
                            }
                        }
                    }

                    deviceList.Add(device);
                }
            }
            catch (Exception ex)
            {
                SharedUtils.Logger.Log("Error enumerating devices: " + ex.Message,
                    SharedUtils.Logger.EventLogEntryType.Error);
            }

            return deviceList;
        }

        /// <summary>
        /// Open a capture device
        /// </summary>
        public bool Open(string source, int snaplen, int flags, int readTimeout)
        {
            try
            {
                if (captureDevice != null || fileDevice != null)
                {
                    throw new AlreadyOpenException();
                }

                // Check if source is a file or device
                if (System.IO.File.Exists(source))
                {
                    return OpenFile(source);
                }

                var devices = CaptureDeviceList.Instance;
                foreach (var dev in devices)
                {
                    if (dev.Name == source || dev.Description == source)
                    {
                        captureDevice = dev as ILiveDevice;
                        if (captureDevice != null)
                        {
                            var config = new DeviceConfiguration
                            {
                                Mode = (flags & 1) == 1 ? DeviceModes.Promiscuous : DeviceModes.None,
                                ReadTimeout = readTimeout,
                                Snaplen = snaplen
                            };

                            captureDevice.Open(config);
                            AttachedDevice = source;
                            dataLink = (int)captureDevice.LinkType;
                            return true;
                        }
                    }
                }

                lastError = "Device not found: " + source;
                return false;
            }
            catch (Exception ex)
            {
                lastError = ex.Message;
                return false;
            }
        }

        /// <summary>
        /// Open a pcap file for reading
        /// </summary>
        public bool OpenFile(string filename)
        {
            try
            {
                if (captureDevice != null || fileDevice != null)
                {
                    throw new AlreadyOpenException();
                }

                fileDevice = new CaptureFileReaderDevice(filename);
                fileDevice.Open();
                AttachedDevice = filename;
                dataLink = (int)fileDevice.LinkType;
                return true;
            }
            catch (Exception ex)
            {
                lastError = ex.Message;
                return false;
            }
        }

        /// <summary>
        /// Start listening for packets
        /// </summary>
        public void StartListen()
        {
            if (captureDevice != null)
            {
                captureDevice.OnPacketArrival += OnPacketArrival;
                captureDevice.StartCapture();
                isListening = true;
            }
            else if (fileDevice != null)
            {
                fileDevice.OnPacketArrival += OnPacketArrival;
                fileDevice.StartCapture();
                isListening = true;
            }
        }

        /// <summary>
        /// Stop listening for packets
        /// </summary>
        public void StopListen()
        {
            try
            {
                if (captureDevice != null)
                {
                    captureDevice.StopCapture();
                    captureDevice.OnPacketArrival -= OnPacketArrival;
                }
                else if (fileDevice != null)
                {
                    fileDevice.StopCapture();
                    fileDevice.OnPacketArrival -= OnPacketArrival;
                }
            }
            catch { }

            isListening = false;
        }

        private void OnPacketArrival(object sender, PacketCapture e)
        {
            try
            {
                var rawPacket = e.GetPacket();
                var header = new PcapHeader
                {
                    CaptureLength = rawPacket.Data.Length,
                    PacketLength = rawPacket.Data.Length,
                    Seconds = (int)(rawPacket.Timeval.Seconds),
                    MicroSeconds = (int)(rawPacket.Timeval.MicroSeconds)
                };

                PacketArrival?.Invoke(this, header, rawPacket.Data);
            }
            catch (Exception ex)
            {
                SharedUtils.Logger.Log("Packet processing error: " + ex.Message,
                    SharedUtils.Logger.EventLogEntryType.Warning);
            }
        }

        /// <summary>
        /// Read next packet (synchronous)
        /// </summary>
        public PCAP_NEXT_EX_STATE ReadNext(out PcapHeader header, out byte[] packetData)
        {
            header = null;
            packetData = null;

            try
            {
                var device = (ICaptureDevice)captureDevice ?? fileDevice;
                if (device == null)
                {
                    lastError = "No device open";
                    return PCAP_NEXT_EX_STATE.ERROR;
                }

                var result = device.GetNextPacket(out var packet);

                switch (result)
                {
                    case GetPacketStatus.PacketRead:
                        var rawPacket = packet.GetPacket();
                        header = new PcapHeader
                        {
                            CaptureLength = rawPacket.Data.Length,
                            PacketLength = rawPacket.Data.Length,
                            Seconds = (int)rawPacket.Timeval.Seconds,
                            MicroSeconds = (int)rawPacket.Timeval.MicroSeconds
                        };
                        packetData = rawPacket.Data;
                        return PCAP_NEXT_EX_STATE.SUCCESS;

                    case GetPacketStatus.ReadTimeout:
                        return PCAP_NEXT_EX_STATE.TIMEOUT;

                    case GetPacketStatus.NoRemainingPackets:
                        EndCapture?.Invoke(this);
                        return PCAP_NEXT_EX_STATE.EOF;

                    default:
                        return PCAP_NEXT_EX_STATE.ERROR;
                }
            }
            catch (Exception ex)
            {
                lastError = ex.Message;
                return PCAP_NEXT_EX_STATE.ERROR;
            }
        }

        /// <summary>
        /// Close the capture device
        /// </summary>
        public void Close()
        {
            StopListen();

            try
            {
                captureDevice?.Close();
                fileDevice?.Close();
            }
            catch { }

            captureDevice = null;
            fileDevice = null;
            AttachedDevice = null;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposed)
            {
                if (disposing)
                {
                    Close();
                }
                disposed = true;
            }
        }
    }

    /// <summary>
    /// Packet capture states
    /// </summary>
    public enum PCAP_NEXT_EX_STATE
    {
        SUCCESS,
        TIMEOUT,
        ERROR,
        EOF,
        UNKNOWN
    }

    /// <summary>
    /// Exception thrown when device is already open
    /// </summary>
    public class AlreadyOpenException : Exception
    {
        public override string Message => "Device attached to object already open. Close first before reopening";
    }

    /// <summary>
    /// Represents a network capture device
    /// </summary>
    public class Device
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Address { get; set; }
        public string Netmask { get; set; }

        public override string ToString()
        {
            if (!string.IsNullOrEmpty(Description))
                return Description;
            return Name ?? "Unknown Device";
        }
    }

    /// <summary>
    /// Packet header information
    /// </summary>
    public class PcapHeader
    {
        public int Seconds { get; set; }
        public int MicroSeconds { get; set; }
        public int PacketLength { get; set; }
        public int CaptureLength { get; set; }

        public DateTime TimeStamp
        {
            get
            {
                return SharedUtils.DateTimeUtils.EpochToDateTime(
                    (uint)Seconds,
                    (SharedUtils.Pcap.PcapParser.TimestampResolition.microsecond, (uint)MicroSeconds));
            }
        }
    }
}
