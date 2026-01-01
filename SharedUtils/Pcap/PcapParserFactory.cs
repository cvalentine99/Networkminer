using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace SharedUtils.Pcap {
    class PcapParserFactory : IPcapParserFactory {

        private readonly bool isRunningOnMono = SystemHelper.IsRunningOnMono();

        public string[] SupportedExtensions {
            get {
                if (this.isRunningOnMono)
                    return new[] { "pcap", "pcapng", "cap", "dump", "dmp", "eth", "log" };
                else
                    return new[] { "pcap", "pcapng", "cap", "dump", "dmp", "eth", "log", "etl" };
            }
        }

        public Func<string, IEnumerable<string>, string, string> FactoryFunc {
            get {
                throw new NotImplementedException();
            }

            set {
                throw new NotImplementedException();
            }
        }

        public IPcapParser CreatePcapParser(IPcapStreamReader pcapStreamReader) {
            // Read first 4 bytes to detect format
            byte[] magicBytes = pcapStreamReader.BlockingRead(4);

            // Check for PcapNg (Section Header Block)
            uint magic = BitConverter.ToUInt32(magicBytes, 0);
            if (magic == PcapNgParser.PCAPNG_MAGIC || SwapBytes(magic) == PcapNgParser.PCAPNG_MAGIC) {
                return new PcapNgParser(pcapStreamReader, magicBytes);
            }

            // Check for standard PCAP magic numbers
            if (PcapParser.PCAP_MAGIC_NUMBERS.Contains(magic) || PcapParser.PCAP_MAGIC_NUMBERS.Contains(SwapBytes(magic))) {
                return new PcapParser(pcapStreamReader, magicBytes);
            }

            // Fallback - try standard parser
            return new PcapParser(pcapStreamReader, magicBytes);
        }

        public IPcapParser CreatePcapParser(IPcapStreamReader pcapStreamReader, Func<IEnumerable<string>, string, string> _) {
            return CreatePcapParser(pcapStreamReader);
        }

        private static uint SwapBytes(uint value) {
            return ((value & 0xFF) << 24) | ((value & 0xFF00) << 8) |
                   ((value & 0xFF0000) >> 8) | ((value & 0xFF000000) >> 24);
        }
    }
}
