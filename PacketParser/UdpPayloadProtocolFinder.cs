using System;
using System.Collections.Concurrent;
using System.Net;
using System.Text;

namespace PacketParser {
    /// <summary>
    /// Port Independent Protocol Identification (PIPI) for UDP packets.
    /// Identifies application layer protocols by analyzing packet payload content
    /// rather than relying on port numbers.
    /// </summary>
    public class UdpPayloadProtocolFinder : IUdpPayloadProtocolFinder {

        // Cache for learned protocol mappings (source:port -> dest:port -> protocol)
        private readonly ConcurrentDictionary<string, ApplicationLayerProtocol> learnedProtocols
            = new ConcurrentDictionary<string, ApplicationLayerProtocol>();

        public ApplicationLayerProtocol GetApplicationLayerProtocol(Packets.UdpPacket udpPacket) {
            // UDP header is 8 bytes, payload starts at PacketStartIndex + 8
            int payloadStart = udpPacket.PacketStartIndex + 8;
            int payloadLength = udpPacket.PacketEndIndex - payloadStart + 1;

            if (payloadLength < 2)
                return ApplicationLayerProtocol.Unknown;

            // Extract payload from parent frame
            byte[] payload = new byte[payloadLength];
            Array.Copy(udpPacket.ParentFrame.Data, payloadStart, payload, 0, payloadLength);

            if (payload.Length < 2)
                return ApplicationLayerProtocol.Unknown;

            // Check cache first
            string flowKey = GetFlowKey(udpPacket);
            if (learnedProtocols.TryGetValue(flowKey, out var cachedProtocol))
                return cachedProtocol;

            // Try to identify protocol by payload signatures
            var protocol = IdentifyByPayload(payload);

            // Cache successful identification
            if (protocol != ApplicationLayerProtocol.Unknown) {
                learnedProtocols.TryAdd(flowKey, protocol);
            }

            return protocol;
        }

        public void SetPayload(IPAddress sourceIP, ushort sourcePort, IPAddress destinationIP, ushort destinationPort, ApplicationLayerProtocol protocol) {
            string key = $"{sourceIP}:{sourcePort}->{destinationIP}:{destinationPort}";
            learnedProtocols[key] = protocol;
        }

        private string GetFlowKey(Packets.UdpPacket udpPacket) {
            return $"{udpPacket.SourcePort}->{udpPacket.DestinationPort}";
        }

        private ApplicationLayerProtocol IdentifyByPayload(byte[] payload) {
            if (payload.Length < 2)
                return ApplicationLayerProtocol.Unknown;

            // DNS: First 2 bytes are transaction ID, then flags
            // Flags byte typically has QR bit, Opcode, etc.
            if (payload.Length >= 12) {
                // DNS queries typically have flags 0x0100 (standard query) or 0x0000
                // DNS responses have 0x8000+ (QR bit set)
                ushort flags = (ushort)((payload[2] << 8) | payload[3]);
                ushort qdcount = (ushort)((payload[4] << 8) | payload[5]);
                if ((flags & 0x7800) == 0 && qdcount > 0 && qdcount < 100) {
                    // Likely DNS - standard query/response with reasonable question count
                    if (IsDnsPayload(payload))
                        return ApplicationLayerProtocol.DNS;
                }
            }

            // SIP: Starts with "SIP/", "INVITE", "REGISTER", "OPTIONS", "ACK", "BYE", "CANCEL", etc.
            if (payload.Length >= 4) {
                string start = Encoding.ASCII.GetString(payload, 0, Math.Min(payload.Length, 10)).ToUpperInvariant();
                if (start.StartsWith("SIP/") || start.StartsWith("INVITE ") || start.StartsWith("REGISTER ") ||
                    start.StartsWith("OPTIONS ") || start.StartsWith("ACK ") || start.StartsWith("BYE ") ||
                    start.StartsWith("CANCEL ") || start.StartsWith("NOTIFY ") || start.StartsWith("SUBSCRIBE "))
                    return ApplicationLayerProtocol.SIP;
            }

            // DHCP: Starts with op (1 or 2), htype (1 for Ethernet), hlen (6 for MAC)
            if (payload.Length >= 240 && (payload[0] == 1 || payload[0] == 2) &&
                payload[1] == 1 && payload[2] == 6) {
                // Check for magic cookie at offset 236
                if (payload.Length >= 240 && payload[236] == 0x63 && payload[237] == 0x82 &&
                    payload[238] == 0x53 && payload[239] == 0x63)
                    return ApplicationLayerProtocol.DHCP;
            }

            // SNMP: ASN.1 SEQUENCE tag (0x30) followed by length
            if (payload.Length >= 4 && payload[0] == 0x30) {
                // Check for SNMP version field
                if (payload.Length > 5 && payload[2] == 0x02 && payload[3] == 0x01) {
                    byte version = payload[4];
                    if (version <= 3) // SNMPv1, v2c, v3
                        return ApplicationLayerProtocol.SNMP;
                }
            }

            // Syslog: Typically starts with "<" followed by priority number
            if (payload.Length >= 3 && payload[0] == '<') {
                // Check if followed by digits and ">"
                int i = 1;
                while (i < payload.Length && i < 5 && payload[i] >= '0' && payload[i] <= '9')
                    i++;
                if (i > 1 && i < payload.Length && payload[i] == '>')
                    return ApplicationLayerProtocol.Syslog;
            }

            // NetBIOS Name Service: First 2 bytes transaction ID, then flags
            if (payload.Length >= 12) {
                ushort flags = (ushort)((payload[2] << 8) | payload[3]);
                ushort opcode = (ushort)((flags >> 11) & 0x0F);
                if (opcode <= 7) { // Valid NetBIOS opcodes
                    ushort qdcount = (ushort)((payload[4] << 8) | payload[5]);
                    ushort ancount = (ushort)((payload[6] << 8) | payload[7]);
                    if ((qdcount + ancount) > 0 && (qdcount + ancount) < 20) {
                        // Could be NetBIOS - check if it looks like encoded name
                        if (payload.Length > 12 && payload[12] == 0x20) // Encoded name length
                            return ApplicationLayerProtocol.NetBiosNameService;
                    }
                }
            }

            // TFTP: Opcode in first 2 bytes (1=RRQ, 2=WRQ, 3=DATA, 4=ACK, 5=ERROR)
            if (payload.Length >= 4) {
                ushort opcode = (ushort)((payload[0] << 8) | payload[1]);
                if (opcode >= 1 && opcode <= 5) {
                    if (opcode == 1 || opcode == 2) {
                        // RRQ/WRQ should have null-terminated filename and mode
                        bool hasNull = false;
                        for (int i = 2; i < Math.Min(payload.Length, 100); i++) {
                            if (payload[i] == 0) { hasNull = true; break; }
                        }
                        if (hasNull)
                            return ApplicationLayerProtocol.TFTP;
                    }
                }
            }

            // RTP: Version 2, payload type, sequence number, timestamp, SSRC
            if (payload.Length >= 12) {
                byte version = (byte)((payload[0] >> 6) & 0x03);
                byte payloadType = (byte)(payload[1] & 0x7F);
                if (version == 2 && payloadType < 128) {
                    // RTP payload types 0-34 are well-defined, 96-127 are dynamic
                    if (payloadType <= 34 || (payloadType >= 96 && payloadType <= 127))
                        return ApplicationLayerProtocol.RTP;
                }
            }

            // Note: STUN detection removed - protocol not in enum
            // Could be added in future if ApplicationLayerProtocol.STUN is added

            return ApplicationLayerProtocol.Unknown;
        }

        private bool IsDnsPayload(byte[] payload) {
            if (payload.Length < 12)
                return false;

            // Check question count is reasonable
            ushort qdcount = (ushort)((payload[4] << 8) | payload[5]);
            if (qdcount == 0 || qdcount > 50)
                return false;

            // Try to parse the first question
            int offset = 12;
            while (offset < payload.Length - 4) {
                byte labelLen = payload[offset];
                if (labelLen == 0) {
                    // End of name, next should be QTYPE (2 bytes) and QCLASS (2 bytes)
                    if (offset + 5 <= payload.Length) {
                        ushort qtype = (ushort)((payload[offset + 1] << 8) | payload[offset + 2]);
                        ushort qclass = (ushort)((payload[offset + 3] << 8) | payload[offset + 4]);
                        // Common QTYPEs: A=1, NS=2, CNAME=5, SOA=6, PTR=12, MX=15, TXT=16, AAAA=28
                        // QCLASS: IN=1, CH=3, HS=4, ANY=255
                        if (qtype >= 1 && qtype <= 65535 && (qclass == 1 || qclass == 255))
                            return true;
                    }
                    break;
                }
                else if ((labelLen & 0xC0) == 0xC0) {
                    // Compression pointer
                    offset += 2;
                    break;
                }
                else if (labelLen > 63) {
                    // Invalid label length
                    return false;
                }
                else {
                    offset += labelLen + 1;
                }
            }

            return false;
        }
    }
}
