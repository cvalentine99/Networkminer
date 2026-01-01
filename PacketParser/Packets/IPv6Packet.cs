using System;
using System.Collections.Generic;
using System.Text;

namespace PacketParser.Packets {

    //http://en.wikipedia.org/wiki/IPv6
    public class IPv6Packet : AbstractPacket, IIPPacket {

        private ushort payloadLength;
        private byte nextHeader;
        private byte hopLimit;
        private System.Net.IPAddress sourceIP, destinationIP;

        public System.Net.IPAddress SourceIPAddress { get { return this.sourceIP; } }
        public System.Net.IPAddress DestinationIPAddress { get { return destinationIP; } }
        public int PayloadLength { get { return this.payloadLength; } }
        public byte HopLimit { get { return this.hopLimit; } }
        public byte HeaderLength { get { return 40; } }
        public byte NextRFC1700Protocol { get { return this.nextHeader; } }

        internal IPv6Packet(Frame parentFrame, int packetStartIndex, int packetEndIndex)
            : base(parentFrame, packetStartIndex, packetEndIndex, "IPv6") {

            if (!this.ParentFrame.QuickParse)
                if((parentFrame.Data[packetStartIndex]>>4)!=0x06)
                    parentFrame.Errors.Add(new Frame.Error(parentFrame, packetStartIndex, packetStartIndex, "IP Version!=6 ("+(parentFrame.Data[packetStartIndex]>>4)+")"));
            //skip traffic class
            //skip flow label

            //get payload length
            this.payloadLength = Utils.ByteConverter.ToUInt16(parentFrame.Data, packetStartIndex + 4);
            this.nextHeader=parentFrame.Data[this.PacketStartIndex +6];
            if (!this.ParentFrame.QuickParse)
                this.Attributes.Add("Next Header", "0x"+nextHeader.ToString("X2"));
            this.hopLimit=parentFrame.Data[this.PacketStartIndex +7];
            if (!this.ParentFrame.QuickParse)
                this.Attributes.Add("Hop Limit", hopLimit.ToString());

            //source (offset=8)
            this.sourceIP=new System.Net.IPAddress(parentFrame.GetDataSlice(packetStartIndex+8, 16));
            if (!this.ParentFrame.QuickParse)
                this.Attributes.Add("Source IP", sourceIP.ToString());
            //destination (offset=8+16=24)
            this.destinationIP=new System.Net.IPAddress(parentFrame.GetDataSlice(packetStartIndex+24, 16));
            if (!this.ParentFrame.QuickParse)
                this.Attributes.Add("Destination IP", destinationIP.ToString());

        }

        public override IEnumerable<AbstractPacket> GetSubPackets(bool includeSelfReference) {
            if(includeSelfReference)
                yield return this;
            if(this.PacketStartIndex +40< this.PacketEndIndex) {
                AbstractPacket packet;
                try {
                    if(this.nextHeader==(byte)RFC1700Protocol.TCP) {
                        //TCP packet
                        if (this.PacketStartIndex + 40 + 20 > this.PacketEndIndex + 1)
                            yield break;//too little room for a TCP packet
                        else
                            packet =new TcpPacket(this.ParentFrame, this.PacketStartIndex +40, this.PacketEndIndex);//bugg?                   
                    }
                    else if(this.nextHeader==(byte)RFC1700Protocol.UDP) {
                        //UDP packet
                        if (this.PacketStartIndex + 40 + 8 > this.PacketEndIndex + 1)
                            yield break;//too little room for a UDP packet
                        else
                            packet =new UdpPacket(this.ParentFrame, this.PacketStartIndex +40, this.PacketEndIndex);
                    }
                    else if (this.nextHeader == (byte)RFC1700Protocol.SCTP) {
                        //SCTP packet
                        packet = new SctpPacket(this.ParentFrame, this.PacketStartIndex + 40, this.PacketEndIndex);
                    }
                    else if (this.nextHeader == (byte)RFC1700Protocol.IPv4) {
                        packet = new IPv4Packet(this.ParentFrame, this.PacketStartIndex + 40, this.PacketEndIndex);
                    }
                    else if (this.nextHeader == (byte)RFC1700Protocol.IPv6) {
                        packet = new IPv6Packet(this.ParentFrame, this.PacketStartIndex + 40, this.PacketEndIndex);
                    }
                    else if (this.nextHeader == (byte)RFC1700Protocol.GRE) {
                        //GRE packet
                        packet = new GrePacket(this.ParentFrame, this.PacketStartIndex + 40, this.PacketEndIndex);
                    }
                    else if(this.nextHeader == (byte)RFC1700Protocol.ICMPv6) {
                        packet = new Icmpv6Packet(this.ParentFrame, this.PacketStartIndex + 40, this.PacketEndIndex);
                    }
                    else {
                        packet=new RawPacket(this.ParentFrame, this.PacketStartIndex +40, this.PacketEndIndex);
                    }
                }
                catch(Exception e) {
                    SharedUtils.Logger.Log("Error parsing packet in IPv6 payload in " + this.ParentFrame.ToString() + ". " + e.ToString(), SharedUtils.Logger.EventLogEntryType.Warning);
                    packet = new RawPacket(this.ParentFrame, this.PacketStartIndex + 40, this.PacketEndIndex);
                }
                yield return packet;
                foreach(AbstractPacket subPacket in packet.GetSubPackets(false))
                    yield return subPacket;
            }
        }


    }
}
