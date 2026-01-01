using PacketParser;
using System;
using System.Collections.Generic;
using System.Text;

namespace PacketHandlerFramework {
    public class PortProtocolFinderFactory : ISessionProtocolFinderFactory {

        public PacketHandler PacketHandler { get; set; }

        private bool pipiEnabled = false;

        public bool PortIndependentProtocolIdentificationEnabled {
            get {
                return pipiEnabled;
            }

            set {
                pipiEnabled = value;
                if (value && UdpPortProtocolFinder.PipiInstance == null) {
                    // Initialize PIPI instance if not already set
                    UdpPortProtocolFinder.PipiInstance = new UdpPayloadProtocolFinder();
                }
            }
        }

        public PortProtocolFinderFactory(PacketHandler packetHandler) {
            this.PacketHandler = packetHandler;
            // Enable PIPI by default
            this.PortIndependentProtocolIdentificationEnabled = true;
        }

        public ISessionProtocolFinder CreateProtocolFinder(NetworkFlow flow, long startFrameNumber) {
            if (flow.FiveTuple.Transport == FiveTuple.TransportProtocol.TCP)
                return new TcpSessionProtocolFinder(flow, startFrameNumber, this.PacketHandler);
            else
                throw new Exception("There is only a protocol finder for TCP");
        }

        public void Reset() { }

    }
}
