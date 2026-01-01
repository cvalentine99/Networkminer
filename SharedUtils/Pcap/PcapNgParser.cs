using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SharedUtils.Pcap {
    /// <summary>
    /// Parser for PcapNg (PCAP Next Generation) file format.
    /// Supports Section Header Block, Interface Description Block, and Enhanced Packet Block.
    /// </summary>
    public class PcapNgParser : IPcapParser {

        // PcapNg magic number (Section Header Block type)
        public const uint PCAPNG_MAGIC = 0x0A0D0D0A;
        public const uint BYTE_ORDER_MAGIC = 0x1A2B3C4D;
        public const uint BYTE_ORDER_MAGIC_SWAPPED = 0x4D3C2B1A;

        // Block types
        private const uint BLOCK_TYPE_SHB = 0x0A0D0D0A;  // Section Header Block
        private const uint BLOCK_TYPE_IDB = 0x00000001;  // Interface Description Block
        private const uint BLOCK_TYPE_EPB = 0x00000006;  // Enhanced Packet Block
        private const uint BLOCK_TYPE_SPB = 0x00000003;  // Simple Packet Block
        private const uint BLOCK_TYPE_PB = 0x00000002;   // Packet Block (obsolete)
        private const uint BLOCK_TYPE_NRB = 0x00000004;  // Name Resolution Block
        private const uint BLOCK_TYPE_ISB = 0x00000005;  // Interface Statistics Block

        private readonly IPcapStreamReader pcapStreamReader;
        private readonly List<InterfaceDescription> interfaces = new List<InterfaceDescription>();
        private readonly List<KeyValuePair<string, string>> metadata = new List<KeyValuePair<string, string>>();

        private bool littleEndian = true;
        private bool initialized = false;

        public List<KeyValuePair<string, string>> Metadata => this.metadata;

        public IList<PcapFrame.DataLinkTypeEnum> DataLinkTypes {
            get {
                var types = new List<PcapFrame.DataLinkTypeEnum>();
                foreach (var iface in interfaces) {
                    if (!types.Contains(iface.LinkType))
                        types.Add(iface.LinkType);
                }
                return types.Count > 0 ? types : new List<PcapFrame.DataLinkTypeEnum> { PcapFrame.DataLinkTypeEnum.WTAP_ENCAP_ETHERNET };
            }
        }

        public PcapNgParser(IPcapStreamReader pcapStreamReader) {
            this.pcapStreamReader = pcapStreamReader;
        }

        public PcapNgParser(IPcapStreamReader pcapStreamReader, byte[] firstFourBytes) : this(pcapStreamReader) {
            // First four bytes already read (block type for SHB)
            if (firstFourBytes != null && firstFourBytes.Length == 4) {
                uint blockType = BitConverter.ToUInt32(firstFourBytes, 0);
                if (blockType != BLOCK_TYPE_SHB && SwapBytes(blockType) != BLOCK_TYPE_SHB) {
                    throw new InvalidDataException("Not a valid PcapNg file - expected Section Header Block");
                }
            }
            Initialize(firstFourBytes);
        }

        private void Initialize(byte[] firstFourBytes = null) {
            if (initialized) return;

            try {
                // Read Section Header Block
                ReadSectionHeaderBlock(firstFourBytes);
                initialized = true;
            }
            catch (Exception ex) {
                throw new InvalidDataException("Failed to parse PcapNg header: " + ex.Message, ex);
            }
        }

        private void ReadSectionHeaderBlock(byte[] firstFourBytes) {
            byte[] buffer = new byte[4];

            // Block Type (already read if firstFourBytes provided)
            if (firstFourBytes == null) {
                buffer = pcapStreamReader.BlockingRead(4);
            }

            // Block Total Length
            byte[] lengthBytes = pcapStreamReader.BlockingRead(4);

            // Byte-Order Magic
            byte[] bomBytes = pcapStreamReader.BlockingRead(4);
            uint bom = BitConverter.ToUInt32(bomBytes, 0);

            if (bom == BYTE_ORDER_MAGIC) {
                littleEndian = true;
            }
            else if (bom == BYTE_ORDER_MAGIC_SWAPPED) {
                littleEndian = false;
            }
            else {
                throw new InvalidDataException("Invalid byte order magic in PcapNg file");
            }

            uint blockLength = ToUInt32(lengthBytes);
            metadata.Add(new KeyValuePair<string, string>("Format", "PcapNg"));
            metadata.Add(new KeyValuePair<string, string>("Endianness", littleEndian ? "Little Endian" : "Big Endian"));

            // Major Version (2 bytes)
            byte[] versionBytes = pcapStreamReader.BlockingRead(2);
            ushort majorVersion = ToUInt16(versionBytes);

            // Minor Version (2 bytes)
            versionBytes = pcapStreamReader.BlockingRead(2);
            ushort minorVersion = ToUInt16(versionBytes);
            metadata.Add(new KeyValuePair<string, string>("Version", $"{majorVersion}.{minorVersion}"));

            // Section Length (8 bytes) - can be -1 for unknown
            pcapStreamReader.BlockingRead(8);

            // Skip remaining options and trailing block length
            // We've consumed: 4 (type via firstFourBytes) + 4 (length) + 4 (BOM) + 2 (major) + 2 (minor) + 8 (section len) = 24 bytes
            int remaining = (int)blockLength - 24;
            if (remaining > 0) {
                pcapStreamReader.BlockingRead(remaining);
            }
        }

        private void ReadInterfaceDescriptionBlock(uint blockLength) {
            // Link Type (2 bytes)
            byte[] linkTypeBytes = pcapStreamReader.BlockingRead(2);
            ushort linkType = ToUInt16(linkTypeBytes);

            // Reserved (2 bytes)
            pcapStreamReader.BlockingRead(2);

            // SnapLen (4 bytes)
            byte[] snapLenBytes = pcapStreamReader.BlockingRead(4);
            uint snapLen = ToUInt32(snapLenBytes);

            var iface = new InterfaceDescription {
                LinkType = (PcapFrame.DataLinkTypeEnum)linkType,
                SnapLen = snapLen,
                TimestampResolution = 6 // Default: microseconds (10^-6)
            };

            // Parse options
            // We've consumed: 8 (type+length in caller) + 2 (linktype) + 2 (reserved) + 4 (snaplen) = 16 bytes
            int remaining = (int)blockLength - 16;
            if (remaining > 4) {
                // Read options (everything except trailing block length)
                byte[] optionsData = pcapStreamReader.BlockingRead(remaining - 4);
                ParseInterfaceOptions(optionsData, iface);
                // Skip trailing block length
                pcapStreamReader.BlockingRead(4);
            }
            else if (remaining > 0) {
                pcapStreamReader.BlockingRead(remaining);
            }

            interfaces.Add(iface);
        }

        private void ParseInterfaceOptions(byte[] data, InterfaceDescription iface) {
            int offset = 0;
            while (offset + 4 <= data.Length) {
                ushort optionCode = ToUInt16(data, offset);
                ushort optionLength = ToUInt16(data, offset + 2);
                offset += 4;

                if (optionCode == 0) break; // End of options

                if (offset + optionLength > data.Length) break;

                if (optionCode == 9 && optionLength >= 1) {
                    // if_tsresol - timestamp resolution
                    byte tsresol = data[offset];
                    if ((tsresol & 0x80) == 0) {
                        // Power of 10
                        iface.TimestampResolution = tsresol;
                    }
                    else {
                        // Power of 2 - convert to approximate power of 10
                        int power = tsresol & 0x7F;
                        iface.TimestampResolution = (byte)Math.Min(9, power / 3);
                    }
                }

                // Align to 4-byte boundary
                offset += optionLength;
                offset = (offset + 3) & ~3;
            }
        }

        public PcapFrame ReadPcapPacketBlocking() {
            if (!initialized) Initialize();

            while (true) {
                byte[] blockTypeBytes;
                try {
                    blockTypeBytes = pcapStreamReader.BlockingRead(4);
                }
                catch {
                    return null; // End of stream
                }

                if (blockTypeBytes == null || blockTypeBytes.Length < 4)
                    return null;

                uint blockType = ToUInt32(blockTypeBytes);

                byte[] blockLengthBytes = pcapStreamReader.BlockingRead(4);
                uint blockLength = ToUInt32(blockLengthBytes);

                if (blockLength < 12) {
                    throw new InvalidDataException($"Invalid block length: {blockLength}");
                }

                switch (blockType) {
                    case BLOCK_TYPE_SHB:
                        // Another section - re-read header (skip minus what we read)
                        int remaining = (int)blockLength - 8;
                        if (remaining > 0)
                            pcapStreamReader.BlockingRead(remaining);
                        interfaces.Clear();
                        break;

                    case BLOCK_TYPE_IDB:
                        ReadInterfaceDescriptionBlock(blockLength);
                        break;

                    case BLOCK_TYPE_EPB:
                        return ReadEnhancedPacketBlock(blockLength);

                    case BLOCK_TYPE_SPB:
                        return ReadSimplePacketBlock(blockLength);

                    case BLOCK_TYPE_PB:
                        return ReadPacketBlock(blockLength);

                    default:
                        // Skip unknown blocks
                        int skip = (int)blockLength - 8;
                        if (skip > 0)
                            pcapStreamReader.BlockingRead(skip);
                        break;
                }
            }
        }

        private PcapFrame ReadEnhancedPacketBlock(uint blockLength) {
            // Interface ID (4 bytes)
            byte[] ifaceBytes = pcapStreamReader.BlockingRead(4);
            uint interfaceId = ToUInt32(ifaceBytes);

            // Timestamp High (4 bytes)
            byte[] tsHighBytes = pcapStreamReader.BlockingRead(4);
            uint tsHigh = ToUInt32(tsHighBytes);

            // Timestamp Low (4 bytes)
            byte[] tsLowBytes = pcapStreamReader.BlockingRead(4);
            uint tsLow = ToUInt32(tsLowBytes);

            // Captured Packet Length (4 bytes)
            byte[] capLenBytes = pcapStreamReader.BlockingRead(4);
            uint capturedLength = ToUInt32(capLenBytes);

            // Original Packet Length (4 bytes)
            byte[] origLenBytes = pcapStreamReader.BlockingRead(4);
            uint originalLength = ToUInt32(origLenBytes);

            // Validate length
            if (capturedLength > PcapStreamReader.MAX_FRAME_SIZE) {
                throw new InvalidDataException($"Packet too large: {capturedLength}");
            }

            // Packet Data (padded to 4 bytes)
            int paddedLength = (int)((capturedLength + 3) & ~3u);
            byte[] packetData = pcapStreamReader.BlockingRead(paddedLength);

            // Skip options and trailing block length
            // We've consumed: 8 (type+length in caller) + 4 (iface) + 4 (ts high) + 4 (ts low) + 4 (cap len) + 4 (orig len) + paddedLength = 28 + paddedLength
            int remaining = (int)blockLength - 28 - paddedLength;
            if (remaining > 0)
                pcapStreamReader.BlockingRead(remaining);

            // Calculate timestamp
            InterfaceDescription iface = interfaceId < interfaces.Count ? interfaces[(int)interfaceId] : null;
            DateTime timestamp = CalculateTimestamp(tsHigh, tsLow, iface?.TimestampResolution ?? 6);

            // Get link type
            var linkType = iface?.LinkType ?? PcapFrame.DataLinkTypeEnum.WTAP_ENCAP_ETHERNET;

            // Trim packet data to actual captured length
            if (packetData.Length > capturedLength) {
                byte[] trimmed = new byte[capturedLength];
                Array.Copy(packetData, trimmed, capturedLength);
                packetData = trimmed;
            }

            return new PcapFrame(timestamp, packetData, linkType);
        }

        private PcapFrame ReadSimplePacketBlock(uint blockLength) {
            // Original Packet Length (4 bytes)
            byte[] origLenBytes = pcapStreamReader.BlockingRead(4);
            uint originalLength = ToUInt32(origLenBytes);

            // Packet data length is block length - 16 (header + trailer)
            int dataLength = (int)blockLength - 16;
            if (dataLength < 0 || dataLength > PcapStreamReader.MAX_FRAME_SIZE) {
                throw new InvalidDataException($"Invalid packet data length: {dataLength}");
            }

            byte[] packetData = pcapStreamReader.BlockingRead(dataLength);

            // Skip trailing block length
            pcapStreamReader.BlockingRead(4);

            var linkType = interfaces.Count > 0 ? interfaces[0].LinkType : PcapFrame.DataLinkTypeEnum.WTAP_ENCAP_ETHERNET;

            return new PcapFrame(DateTime.UtcNow, packetData, linkType);
        }

        private PcapFrame ReadPacketBlock(uint blockLength) {
            // Interface ID (2 bytes)
            byte[] ifaceBytes = pcapStreamReader.BlockingRead(2);
            ushort interfaceId = ToUInt16(ifaceBytes);

            // Drops Count (2 bytes)
            pcapStreamReader.BlockingRead(2);

            // Timestamp High (4 bytes)
            byte[] tsHighBytes = pcapStreamReader.BlockingRead(4);
            uint tsHigh = ToUInt32(tsHighBytes);

            // Timestamp Low (4 bytes)
            byte[] tsLowBytes = pcapStreamReader.BlockingRead(4);
            uint tsLow = ToUInt32(tsLowBytes);

            // Captured Len (4 bytes)
            byte[] capLenBytes = pcapStreamReader.BlockingRead(4);
            uint capturedLength = ToUInt32(capLenBytes);

            // Original Len (4 bytes)
            pcapStreamReader.BlockingRead(4);

            if (capturedLength > PcapStreamReader.MAX_FRAME_SIZE) {
                throw new InvalidDataException($"Packet too large: {capturedLength}");
            }

            int paddedLength = (int)((capturedLength + 3) & ~3u);
            byte[] packetData = pcapStreamReader.BlockingRead(paddedLength);

            // Skip remaining
            // We've consumed: 8 (type+length in caller) + 2 (iface) + 2 (drops) + 4 (ts high) + 4 (ts low) + 4 (cap len) + 4 (orig len) + paddedLength = 28 + paddedLength
            // Note: For PB, header is same size as EPB (28 bytes consumed)
            int remaining = (int)blockLength - 28 - paddedLength;
            if (remaining > 0)
                pcapStreamReader.BlockingRead(remaining);

            InterfaceDescription iface = interfaceId < interfaces.Count ? interfaces[interfaceId] : null;
            DateTime timestamp = CalculateTimestamp(tsHigh, tsLow, iface?.TimestampResolution ?? 6);
            var linkType = iface?.LinkType ?? PcapFrame.DataLinkTypeEnum.WTAP_ENCAP_ETHERNET;

            if (packetData.Length > capturedLength) {
                byte[] trimmed = new byte[capturedLength];
                Array.Copy(packetData, trimmed, capturedLength);
                packetData = trimmed;
            }

            return new PcapFrame(timestamp, packetData, linkType);
        }

        private DateTime CalculateTimestamp(uint high, uint low, byte resolution) {
            // Combine high and low into 64-bit timestamp
            ulong timestamp = ((ulong)high << 32) | low;

            // Convert based on resolution (power of 10)
            double seconds;
            switch (resolution) {
                case 0: seconds = timestamp; break;
                case 3: seconds = timestamp / 1000.0; break;          // milliseconds
                case 6: seconds = timestamp / 1000000.0; break;       // microseconds (default)
                case 9: seconds = timestamp / 1000000000.0; break;    // nanoseconds
                default: seconds = timestamp / Math.Pow(10, resolution); break;
            }

            try {
                return DateTime.UnixEpoch.AddSeconds(seconds);
            }
            catch {
                return DateTime.UtcNow;
            }
        }

        public async Task<PcapFrame> ReadPcapPacketAsync(CancellationToken cancellationToken) {
            return await Task.Run(() => ReadPcapPacketBlocking(), cancellationToken);
        }

        private uint ToUInt32(byte[] bytes) {
            if (littleEndian)
                return BitConverter.ToUInt32(bytes, 0);
            else
                return (uint)((bytes[0] << 24) | (bytes[1] << 16) | (bytes[2] << 8) | bytes[3]);
        }

        private uint ToUInt32(byte[] bytes, int offset) {
            if (littleEndian)
                return BitConverter.ToUInt32(bytes, offset);
            else
                return (uint)((bytes[offset] << 24) | (bytes[offset + 1] << 16) | (bytes[offset + 2] << 8) | bytes[offset + 3]);
        }

        private ushort ToUInt16(byte[] bytes) {
            if (littleEndian)
                return BitConverter.ToUInt16(bytes, 0);
            else
                return (ushort)((bytes[0] << 8) | bytes[1]);
        }

        private ushort ToUInt16(byte[] bytes, int offset) {
            if (littleEndian)
                return BitConverter.ToUInt16(bytes, offset);
            else
                return (ushort)((bytes[offset] << 8) | bytes[offset + 1]);
        }

        private static uint SwapBytes(uint value) {
            return ((value & 0xFF) << 24) | ((value & 0xFF00) << 8) |
                   ((value & 0xFF0000) >> 8) | ((value & 0xFF000000) >> 24);
        }

        private class InterfaceDescription {
            public PcapFrame.DataLinkTypeEnum LinkType { get; set; }
            public uint SnapLen { get; set; }
            public byte TimestampResolution { get; set; } = 6; // Default: microseconds
        }
    }
}
