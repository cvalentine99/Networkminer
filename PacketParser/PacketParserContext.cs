using System;
using System.Collections.Generic;
using PacketParser.Packets;

namespace PacketParser
{
    public class PacketParserContext
    {
        public PopularityList<string, List<IPv4Packet>> Ipv4Fragments { get; } = new PopularityList<string, List<IPv4Packet>>(1024);
    }
}
