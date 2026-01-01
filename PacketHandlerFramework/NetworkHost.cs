//  Copyright: Erik Hjelmvik, NETRESEC
//
//  NetworkMiner is free software; you can redistribute it and/or modify it
//  under the terms of the GNU General Public License
//

using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Text;
using System.Net;
using System.Net.NetworkInformation;
using System.Xml;
using System.Xml.Schema;

using System.ComponentModel;
using System.Linq;
using PacketParser;
using PacketHandlerFramework.Fingerprints;
using SharedUtils;

namespace PacketHandlerFramework {
    public class NetworkHost : IComparable, System.Xml.Serialization.IXmlSerializable {

        public enum OperatingSystemID { Unknown, Windows, Linux, UNIX, FreeBSD, NetBSD, Solaris, MacOS, Apple_iOS, Cisco, Android, BlackBerry, PlayStation, Nintendo, ICS_device, ABB, Siemens, Other }
        public enum ExtraDetailType { PublicIP, SnmpParameter, User }

        public static Func<string, string, string, IEnumerable<(string name, string value)>> HostnameExtraDetailsFunc = null;
        private static readonly System.Text.RegularExpressions.Regex NETBIOS_TRAILER_TAG = new System.Text.RegularExpressions.Regex("<[0-9]{2}>$");//matches trailing <nn> from NetBIOS hostname like PC-NAME<20>

        public static OperatingSystemID GetOS(string osName) {
            if (Enum.TryParse<OperatingSystemID>(osName, true, out var osID))
                return osID;
            else if (osName.ToLower().Contains("windows"))
                return OperatingSystemID.Windows;
            else if (osName.ToLower().Contains("linux"))
                return OperatingSystemID.Linux;
            else if (osName.ToLower().Contains("unix"))
                return OperatingSystemID.UNIX;
            else if (osName.ToLower().Contains("freebsd") || osName.ToLower().Contains("free bsd"))
                return OperatingSystemID.FreeBSD;
            else if (osName.ToLower().Contains("netbsd") || osName.ToLower().Contains("net bsd"))
                return OperatingSystemID.NetBSD;
            else if (osName.ToLower().Contains("solaris"))
                return OperatingSystemID.Solaris;
            else if (osName.ToLower().Contains("macos") || osName.ToLower().Contains("mac os") || osName.Contains("OSX") || osName.Contains("OS X"))
                return OperatingSystemID.MacOS;
            else if (osName.ToLower().Contains("apple") || osName.Contains("iOS"))//Case sensitive "iOS" to avoid confusion with Cisco IOS
                return OperatingSystemID.Apple_iOS;
            else if (osName.ToLower().Contains("cisco") || osName.Contains("IOS"))//Case sensitive "IOS" to avoid confusion with Apple iOS
                return OperatingSystemID.Cisco;
            else if (osName.ToLower().Contains("android"))
                return OperatingSystemID.Android;
            else if (osName.ToLower().Contains("blackberry"))
                return OperatingSystemID.BlackBerry;
            else if (osName.ToLower().Contains("nintendo"))
                return OperatingSystemID.Nintendo;
            else if (osName.ToLower().Contains("playstation"))
                return OperatingSystemID.PlayStation;
            else if (osName.Contains("ABB"))
                return OperatingSystemID.ABB;
            else if (osName.ToLower().Contains("siemens"))
                return OperatingSystemID.Siemens;
            else if (osName.Contains("ICS"))
                return OperatingSystemID.ICS_device;
            else if (osName.Contains("PLC"))
                return OperatingSystemID.ICS_device;
            else
                return OperatingSystemID.Other;
        }

        #region Comparators for extended sorting
        public class MacAddressComparer : IComparer<NetworkHost> {

            public int Compare(NetworkHost x, NetworkHost y) {
                //make sure large senders are sorted first
                string xMac = "";
                if (x.MacAddress != null)
                    xMac = x.MacAddress.ToString();
                string yMac = "";
                if (y.MacAddress != null)
                    yMac = y.MacAddress.ToString();

                return string.Compare(xMac, yMac);
            }
        }
        public class HostNameComparer : IComparer<NetworkHost> {

            public int Compare(NetworkHost x, NetworkHost y) {
                //make sure large senders are sorted first
                return string.Compare(x.HostName, y.HostName);
            }
        }
        public class SentPacketsComparer : IComparer<NetworkHost> {

            public int Compare(NetworkHost x, NetworkHost y) {
                //make sure large senders are sorted first
                return y.SentPackets.Count - x.SentPackets.Count;
            }
        }
        public class ReceivedPacketsComparer : IComparer<NetworkHost> {

            public int Compare(NetworkHost x, NetworkHost y) {
                //make sure large senders are sorted first
                return y.ReceivedPackets.Count - x.ReceivedPackets.Count;
            }
        }
        public class SentBytesComparer : IComparer<NetworkHost> {

            public int Compare(NetworkHost x, NetworkHost y) {
                //make sure large senders are sorted first
                return (int)(y.SentPackets.TotalBytes - x.SentPackets.TotalBytes);
            }
        }
        public class ReceivedBytesComparer : IComparer<NetworkHost> {

            public int Compare(NetworkHost x, NetworkHost y) {
                //make sure large senders are sorted first
                return (int)(y.ReceivedPackets.TotalBytes - x.ReceivedPackets.TotalBytes);
            }
        }
        public class OpenTcpPortsCountComparer : IComparer<NetworkHost> {

            public int Compare(NetworkHost x, NetworkHost y) {
                return y.OpenTcpPorts.Length - x.OpenTcpPorts.Length;
            }
        }
        public class OperatingSystemComparer : IComparer<NetworkHost> {

            public int Compare(NetworkHost x, NetworkHost y) {
                return string.Compare(x.OS.ToString(), y.OS.ToString());
            }
        }
        public class TimeToLiveDistanceComparer : IComparer<NetworkHost> {

            public int Compare(NetworkHost x, NetworkHost y) {
                return x.TtlDistance - y.TtlDistance;
            }
        }
        public class LatencyComparer : IComparer<NetworkHost> {
            public int Compare(NetworkHost x, NetworkHost y) {
                //zero latency means we don't know the latency, treat them as large numbers instead
                var xLatency = x.GetLatency();
                var yLatency = y.GetLatency();
                if (xLatency == yLatency)
                    return 0;
                else if (xLatency == TimeSpan.Zero)
                    return int.MaxValue - (int)yLatency.Ticks;
                else if (yLatency == TimeSpan.Zero)
                    return (int)xLatency.Ticks - int.MaxValue;
                else
                    return (int)(xLatency.Ticks - yLatency.Ticks);
            }
        }
        #endregion

        private const int MAX_JA3_HASHES = 20;//Chrome browser can generate new "randomish" JA3 hashes for every new handshake, this will fill up the JA3 list after some time

        private PhysicalAddress macAddress;//the MAC address the host is behind
        private readonly PopularityList<string, PhysicalAddress> recentMacAdresses;
        private readonly ConcurrentDictionary<string, byte> hostNameList;//DNS, NetBIOS, HTTP-GET-host-value or similar
        private readonly ConcurrentDictionary<ushort, byte> openTcpPortList;//I shouldn't really need this since the networkServiceList has almost the same information
        private readonly ConcurrentDictionary<byte, int> ttlCount;//TTL values from host packets
        private readonly ConcurrentDictionary<byte, int> ttlDistanceCount;//the guessed distance to the host
        private readonly ConcurrentDictionary<Fingerprints.IOsFingerprinterInfo, ConcurrentDictionary<string, double>> fingerprinterOsCounterList;
        private KeyValuePair<double, string> fingerprintedDeviceCategory;
        private KeyValuePair<double, string> fingerprintedDeviceFamily;
        private readonly ConcurrentDictionary<ushort, byte> vlanIdList;
        private readonly ConcurrentDictionary<string, string> ja3Hashes;
        private readonly ConcurrentDictionary<string, byte> ja3sHashes;
        private readonly ConcurrentDictionary<string, byte> ja4fingerprints;
        private OperatingSystemID? cachedOs = OperatingSystemID.Unknown;

        private readonly ConcurrentDictionary<IPAddress, byte> queriedIpList;
        private readonly ConcurrentDictionary<string, byte> domainNameList;
        private readonly ConcurrentDictionary<string, byte> queriedNetBiosNameList;
        private readonly ConcurrentDictionary<string, byte> queriedDnsNameList;
        private readonly ConcurrentDictionary<string, byte> httpUserAgentBannerList;
        private readonly ConcurrentDictionary<string, byte> httpServerBannerList;
        private readonly ConcurrentDictionary<string, byte> ftpServerBannerList;
        private readonly ConcurrentDictionary<string, byte> dhcpVendorCodeList;
        private List<string> acceptedSmbDialectsList;
        private string preferredSmbDialect;
        

        public IEnumerable<string> HostNames { get { return this.hostNameList.Keys; } }

        public PhysicalAddress MacAddress {
            get { return this.macAddress; }
            set {
                this.macAddress = value;

                if (value != null)
                    lock (this.recentMacAdresses)
                        this.recentMacAdresses.Add(value.ToString(), value);
            }
        }

        public IPAddress IPAddress { get; }

        public string HostName {
            get {
                StringBuilder sb = new StringBuilder("");
                foreach (string hostname in this.hostNameList.Keys)
                    sb.Append(hostname + ", ");
                
                //remove the last ", "
                if (sb.Length >= 2)
                    sb.Remove(sb.Length - 2, 2);
                return sb.ToString();
            }
        }

        [Browsable(false)]
        public ushort[] OpenTcpPorts {
            get {
                return openTcpPortList.Keys.ToArray();
            }
        }
        [Browsable(false)]
        public NetworkPacketList SentPackets { get; }
        [Browsable(false)]
        public NetworkPacketList ReceivedPackets { get; }
        [Browsable(false)]
        public List<NetworkTcpSession> IncomingSessionList { get; }
        [Browsable(false)]
        public List<NetworkTcpSession> OutgoingSessionList { get; }
        [Browsable(false)]
        public SortedList<ushort, NetworkServiceMetadata> NetworkServiceMetadataList { get; }
        [Browsable(false)]
        public SortedList<string, string> UniversalPlugAndPlayFieldList { get; set; }

        //public string FaviconKey = null;
        [Browsable(false)]
        public string FaviconKey { get; set; }

        [Browsable(false)]
        public System.Collections.Concurrent.ConcurrentDictionary<string, string> FaviconPerHost { get; }

        public List<string> Ja3Hashes {
            get {
                return ja3Hashes.Keys.ToList();
            }
        }
        public List<string> Ja3sHashes {
            get {
                return this.ja3sHashes.Keys.ToList();
            }
        }
        public List<string> Ja4Fingerprints {
            get {
                return this.ja4fingerprints.Keys.ToList();
            }
        }

        public System.Collections.Specialized.NameValueCollection GetHostDetailCollection() {

            System.Collections.Specialized.NameValueCollection details = new System.Collections.Specialized.NameValueCollection();
            foreach (ushort vlan in this.vlanIdList.Keys)
                details.Add("VLAN", vlan.ToString());
            
            if (this.FaviconPerHost.Count > 1) {
                foreach (var icon in this.FaviconPerHost)
                    details.Add("favicon " + icon.Key, icon.Value);
            }
            else if (this.FaviconKey != null) details.Add("favicon", this.FaviconKey);
            
            if (this.queriedIpList.Count > 0) {
                StringBuilder queriedIPs = new StringBuilder();
                foreach (IPAddress ip in this.queriedIpList.Keys)
                    details.Add("Queried IP Addresses", ip.ToString());
            }
            
            if (this.queriedNetBiosNameList.Count > 0) {
                StringBuilder queriedNames = new StringBuilder();
                foreach (string name in this.queriedNetBiosNameList.Keys)
                    details.Add("Queried NetBIOS names", name);
            }
            if (this.queriedDnsNameList.Count > 0) {
                StringBuilder queriedNames = new StringBuilder();
                foreach (string name in this.queriedDnsNameList.Keys)
                    details.Add("Queried DNS names", name);
            }
            
            int i = 0;
            foreach(string domain in this.domainNameList.Keys)
                details.Add("Domain Name " + (++i), domain);

            i = 0;
            foreach(string banner in this.httpUserAgentBannerList.Keys)
                details.Add("Web Browser User-Agent " + (++i), banner);

            i = 0;
            foreach(string banner in this.httpServerBannerList.Keys)
                details.Add("Web Server Banner " + (++i), banner);

            i = 0;
            foreach(string banner in this.ftpServerBannerList.Keys)
                details.Add("FTP Server Banner " + (++i), banner);

            i = 0;
            foreach(string code in this.dhcpVendorCodeList.Keys)
                details.Add("DHCP Vendor Code " + (++i), code);

            if (this.UniversalPlugAndPlayFieldList != null) {
                lock (this.UniversalPlugAndPlayFieldList) {
                    foreach (string field in this.UniversalPlugAndPlayFieldList.Values) {
                        if (field.Contains(":"))
                            details.Add("UPnP field : " + field.Substring(0, field.LastIndexOf(':')), field.Substring(field.LastIndexOf(':') + 1));
                        else
                            details.Add("UPnP field", field);
                    }
                }
            }
            if (this.acceptedSmbDialectsList != null) {
                lock (this.acceptedSmbDialectsList) {
                    foreach (string dialectName in this.acceptedSmbDialectsList)
                        details.Add("Accepted SMB dialects", dialectName);
                }
            }
            if (this.preferredSmbDialect != null)
                details.Add("Preferred SMB dialect", this.preferredSmbDialect);

            if (this.DeviceFamily.Length > 0)
                details.Add("Device Family", this.DeviceFamily);
            if (this.DeviceCategory.Length > 0)
                details.Add("Device Category", this.DeviceCategory);
            
            if (this.ja3Hashes.Count > 0) {
                string[] keys = this.ja3Hashes.Keys.ToArray();
                for (int j = 0; j < keys.Length; j++) {
                    string fingerprint = this.ja3Hashes[keys[j]];
                    if (string.IsNullOrEmpty(fingerprint))
                        details.Add("JA3 Hash " + (j + 1), keys[j]);
                    else
                        details.Add("JA3 Hash " + (j + 1), keys[j] + " = " + fingerprint);
                }
            }

            if (this.ja3sHashes.Count > 0) {
                string[] hashes = this.ja3sHashes.Keys.ToArray();
                for (int j = 0; j < hashes.Length; j++) details.Add("JA3S Hash " + (j + 1), hashes[j]);
            }

            if (this.ja4fingerprints.Count > 0) {
                string[] fingerprints = this.ja4fingerprints.Keys.ToArray();
                for (int j = 0; j < fingerprints.Length; j++) details.Add("JA4 Fingerprint " + (j + 1), fingerprints[j]);
            }

            foreach (KeyValuePair<string, string> keyValue in ExtraDetailsList) details.Add(keyValue.Key, keyValue.Value);
            return details;

        }

        [Browsable(false)]
        public bool IpIsMulticast {
            get {
                byte[] ip = this.IPAddress.GetAddressBytes();
                if (ip.Length == 4)                     //http://en.wikipedia.org/wiki/Multicast_address
                    if (ip[0] >= 224 && ip[0] <= 239)
                        return true;
                return false;
            }
        }
        [Browsable(false)]
        public bool IpIsBroadcast {//this one isn't 100% correct, since we don't know the subnet mask
            get {
                if (this.SentPackets.Count == 0) {
                    byte[] ip = this.IPAddress.GetAddressBytes();
                    //let's assume we need a subnet mask of 6 bits or more
                    byte mask = 0x3f;
                    if ((ip[ip.Length - 1] & mask) == mask)
                        return true;
                }
                return false;
            }
        }
        [Browsable(false)]
        public bool IpIsReserved {//IANA Reserved IP
            get {
                return PacketParser.Utils.IpAddressUtil.IsIanaReserved(this.IPAddress);
            }
        }



        public string DeviceCategory {
            get {
                if (this.fingerprintedDeviceCategory.Value == null)
                    return "";
                else
                    return this.fingerprintedDeviceCategory.Value;
            }
        }
        public string DeviceFamily {
            get {
                if (this.fingerprintedDeviceFamily.Value == null)
                    return "";
                else
                    return this.fingerprintedDeviceFamily.Value;
            }
        }

        public OperatingSystemID OS {//there is something called System.PlatformID, but it isn't good enough
            get {
                if (this.cachedOs.HasValue)
                    return this.cachedOs.Value;
                else {
                    Dictionary<OperatingSystemID, double> totalOsCount = new Dictionary<OperatingSystemID, double>();

                    foreach (var fingerprinter in this.fingerprinterOsCounterList.Keys) {
                        ConcurrentDictionary<string, double> operatingSystemCount = this.fingerprinterOsCounterList[fingerprinter];
                        Dictionary<OperatingSystemID, double> fingerprinterOsCount = new Dictionary<OperatingSystemID, double>();
                        foreach (string os in operatingSystemCount.Keys) {
                            OperatingSystemID osID = GetOS(os);
                            if (!fingerprinterOsCount.ContainsKey(osID))
                                fingerprinterOsCount.Add(osID, operatingSystemCount[os]);
                            else
                                fingerprinterOsCount[osID] += operatingSystemCount[os];

                        }

                        //done with this particular fingerprinter
                        double totalCount = 0.0;
                        foreach (double count in fingerprinterOsCount.Values)
                            totalCount += count;
                        if (totalCount > 0.0) {
                            foreach (KeyValuePair<OperatingSystemID, double> kvp in fingerprinterOsCount) {
                                if (totalOsCount.ContainsKey(kvp.Key))
                                    totalOsCount[kvp.Key] += fingerprinter.Confidence * kvp.Value / totalCount;
                                else
                                    totalOsCount.Add(kvp.Key, fingerprinter.Confidence * kvp.Value / totalCount);
                            }
                        }
                    }
                    
                    //we now have counted all the OS's and want to get the one with best count
                    OperatingSystemID probableOS = OperatingSystemID.Unknown;
                    double bestOsCount = 0.0;
                    foreach (OperatingSystemID os in totalOsCount.Keys)
                        if (totalOsCount[os] > bestOsCount) {
                            probableOS = os;
                            bestOsCount = totalOsCount[os];
                        }
                    this.cachedOs = probableOS;
                    return probableOS;
                }
            }
        }

        //public IList<string> OsCounterNames {
        public IList<Fingerprints.IOsFingerprinterInfo> OsFingerprinters {
            get {
                return this.fingerprinterOsCounterList.Keys.ToList();
            }
        }



        /// <summary>
        /// 
        /// </summary>
        /// <param name="osCounterName">for example "p0f" or "Ettercap"</param>
        /// <returns></returns>
        public string GetOsDetails(Fingerprints.IOsFingerprinterInfo fingerprinter, bool showPercent = false) {
            
            if (!this.fingerprinterOsCounterList.ContainsKey(fingerprinter))
                return "";
            
            ConcurrentDictionary<string, double> operatingSystemCount = this.fingerprinterOsCounterList[fingerprinter];

            if (operatingSystemCount.Count == 0)
                return "";
            else {
                
                double totalOsCount = 0.0;

                foreach (string os in operatingSystemCount.Keys) totalOsCount += operatingSystemCount[os];
                if (totalOsCount == 0)//just an extra check to avoid zero division
                    return "";
                else {
                    string[] osNames = new string[operatingSystemCount.Count];
                    double[] percentages = new double[operatingSystemCount.Count];

                    operatingSystemCount.Keys.CopyTo(osNames, 0);
                    operatingSystemCount.Values.CopyTo(percentages, 0);

                    Array.Sort(percentages, osNames);


                    if (showPercent) {
                        StringBuilder osStringBuilder = new StringBuilder("");
                        for (int i = osNames.Length - 1; i >= 0; i--)
                            osStringBuilder.Append(osNames[i] + " (" + ((double)(percentages[i] / totalOsCount)).ToString("p") + ") ");
                        return osStringBuilder.ToString();
                    }
                    else {
                        return string.Join(", ", osNames);
                    }
                }
            }
            
        }
        public byte Ttl {
            get {
                lock (this.ttlCount) {
                    if (ttlCount.Count == 0)
                        return byte.MinValue;
                    else {
                        int bestTtlCount = 0;
                        byte bestTtl = 0x00;
                        foreach (byte ttl in ttlCount.Keys) {
                            int count = ttlCount[ttl];
                            if (count > bestTtlCount) {
                                bestTtl = ttl;
                                bestTtlCount = count;
                            }
                        }
                        return bestTtl;
                    }
                }
            }
        }
        public byte TtlDistance {
            get {
                lock (this.ttlDistanceCount) {
                    if (ttlDistanceCount.Count == 0)
                        return byte.MaxValue;
                    else {
                        int bestTtlDistanceCount = 0;
                        byte bestTtlDistance = 0x00;
                        foreach (byte ttlDistance in ttlDistanceCount.Keys) {
                            int count = ttlDistanceCount[ttlDistance];
                            if (count >= bestTtlDistanceCount) {//if several are of equal value, I wan the largest TTL Distance
                                bestTtlDistance = ttlDistance;
                                bestTtlDistanceCount = count;
                            }
                        }
                        return bestTtlDistance;
                    }
                }
            }
        }
        [Browsable(false)]
        public List<string> AcceptedSmbDialectsList { get { return this.acceptedSmbDialectsList; } set { this.acceptedSmbDialectsList = value; } }
        [Browsable(false)]
        public string PreferredSmbDialect { get { return this.preferredSmbDialect; } set { this.preferredSmbDialect = value; } }

        /// <summary>
        /// Use AddNumberedExtraDetail to add info to this list
        /// </summary>
        [Browsable(false)]
        public ConcurrentDictionary<string, string> ExtraDetailsList { get; }

        private NetworkHost() { throw new NotImplementedException(); }//for serialization purposes

        public NetworkHost(IPAddress ipAddress) {
            this.IPAddress = ipAddress;
            this.macAddress = null;
            this.recentMacAdresses = new PopularityList<string, PhysicalAddress>(255);
            this.ttlCount = new ConcurrentDictionary<byte, int>();
            this.ttlDistanceCount = new ConcurrentDictionary<byte, int>();
            //this.operatingSystemCounterList=new SortedList<string, SortedList<string, double>>();
            this.fingerprinterOsCounterList = new ConcurrentDictionary<Fingerprints.IOsFingerprinterInfo, ConcurrentDictionary<string, double>>();
            this.fingerprintedDeviceCategory = new KeyValuePair<double, string>(0.0, "");
            this.fingerprintedDeviceFamily = new KeyValuePair<double, string>(0.0, "");
            this.hostNameList = new ConcurrentDictionary<string, byte>();
            this.domainNameList = new ConcurrentDictionary<string, byte>();
            this.openTcpPortList = new ConcurrentDictionary<ushort, byte>();
            this.NetworkServiceMetadataList = new SortedList<ushort, NetworkServiceMetadata>();
            this.vlanIdList = new ConcurrentDictionary<ushort, byte>();
            this.ja3Hashes = new ConcurrentDictionary<string, string>();
            this.ja3sHashes = new ConcurrentDictionary<string, byte>();
            this.ja4fingerprints = new ConcurrentDictionary<string, byte>();

            this.SentPackets = new NetworkPacketList();
            this.ReceivedPackets = new NetworkPacketList();
            this.IncomingSessionList = new List<NetworkTcpSession>();
            this.OutgoingSessionList = new List<NetworkTcpSession>();
            this.queriedIpList = new ConcurrentDictionary<IPAddress, byte>();
            this.queriedNetBiosNameList = new ConcurrentDictionary<string, byte>();
            this.queriedDnsNameList = new ConcurrentDictionary<string, byte>();
            this.httpUserAgentBannerList = new ConcurrentDictionary<string, byte>();
            this.httpServerBannerList = new ConcurrentDictionary<string, byte>();
            this.ftpServerBannerList = new ConcurrentDictionary<string, byte>();
            this.dhcpVendorCodeList = new ConcurrentDictionary<string, byte>();
            this.ExtraDetailsList = new ConcurrentDictionary<string, string>();

            this.FaviconPerHost = new System.Collections.Concurrent.ConcurrentDictionary<string, string>();

            this.UniversalPlugAndPlayFieldList = null;//I could just as well set this to null 'cause it is not often used. I'll initialize it when it is needed.
            this.acceptedSmbDialectsList = null;
            this.preferredSmbDialect = null;
        }

        public override int GetHashCode() {
            return IPAddress.GetHashCode();
            //return base.GetHashCode();

        }

        [Obsolete("Use explicit ToString(bool includeOS) instead")]
        public override string ToString() {
#if DEBUG
            System.Diagnostics.Debugger.Break();
#endif
            return this.ToString(false);
        }

        public TimeSpan GetLatency() {
            List<TimeSpan> lanencyMeasurements = new List<TimeSpan>();
            foreach (var session in this.IncomingSessionList) {
                lanencyMeasurements.Add(session.LatencyServer);
            }
            foreach (var session in this.OutgoingSessionList) {
                lanencyMeasurements.Add(session.LatencyClient);
            }
            //get median measurement
            SortedSet<TimeSpan> nonZeroValues = new SortedSet<TimeSpan>(lanencyMeasurements.Where(span => span.Ticks > 0));
            if (nonZeroValues.Count > 0)
                return nonZeroValues.ElementAt((nonZeroValues.Count - 1) / 2);
            else
                return TimeSpan.Zero;
        }

        public string ToString(bool includeOS) {
            StringBuilder str = new StringBuilder(this.IPAddress.ToString());
            lock (this.hostNameList) {
                foreach (string hostname in this.hostNameList.Keys) {
                    str.Append(" [");
                    str.Append(hostname);
                    str.Append("]");
                }
            }
            
            if (includeOS && this.fingerprinterOsCounterList.Count > 0) {
                str.Append(" (");
                str.Append(this.OS);
                str.Append(")");
            }

            return str.ToString();
        }

        internal void AddProbableDeviceCategory(string deviceCategory, IOsFingerprinterInfo fingerprinter, double probability) {
            double p = fingerprinter.Confidence * probability;
            if (p > this.fingerprintedDeviceCategory.Key && deviceCategory != null && deviceCategory.Length > 0)
                this.fingerprintedDeviceCategory = new KeyValuePair<double, string>(p, deviceCategory);
        }
        internal void AddProbableDeviceFamily(string deviceFamily, IOsFingerprinterInfo fingerprinter, double probability) {
            double p = fingerprinter.Confidence * probability;
            if (p > this.fingerprintedDeviceFamily.Key && deviceFamily != null && deviceFamily.Length > 0)
                this.fingerprintedDeviceFamily = new KeyValuePair<double, string>(p, deviceFamily);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="operatingSystem"></param>
        /// <param name="probability">A number between 0.0 and 1.0</param>
        //internal void AddProbableOs(string fingerprinterName, string operatingSystem, double probability) {
        internal void AddProbableOs(string operatingSystem, IOsFingerprinterInfo fingerprinter, double probability) {

            var operatingSystemCount = this.fingerprinterOsCounterList.GetOrAdd(fingerprinter, _ => new ConcurrentDictionary<string, double>());
            operatingSystemCount.AddOrUpdate(operatingSystem, probability, (key, oldValue) => oldValue + probability);

            this.cachedOs = null;
            
        }
        internal double GetFingerprinterTotalMatches(IOsFingerprinterInfo fingerprinter) {
            double total = 0.0;
            if (this.fingerprinterOsCounterList.ContainsKey(fingerprinter))
                foreach (double p in this.fingerprinterOsCounterList[fingerprinter].Values)
                    total += p;
            return total;
        }

        internal void AddVlanID(ushort vlanID) {
            this.vlanIdList.TryAdd(vlanID, 0);
        }

        internal void AddJA3Hash(string ja3Hash, string fingerprintDetails = null) {
            if (!this.ja3Hashes.ContainsKey(ja3Hash)) {
                if (this.ja3Hashes.Count < MAX_JA3_HASHES)
                    this.ja3Hashes.TryAdd(ja3Hash, fingerprintDetails);
                else
                    Logger.Log("JA3 hash limit (" + MAX_JA3_HASHES + ") reached for " + this.IPAddress.ToString(), Logger.EventLogEntryType.Debug);
            }
        }
        internal void AddJA3SHash(string ja3sHash) {
            this.ja3sHashes.TryAdd(ja3sHash, 0);
        }

        internal void AddJA4Fingerprint(string ja4) {
            this.ja4fingerprints.TryAdd(ja4, 0);
        }

        internal void AddTtl(byte ttl) {
            this.ttlCount.AddOrUpdate(ttl, 1, (key, oldValue) => oldValue + 1);
        }
        internal void AddProbableTtlDistance(byte ttlDistance) {
            this.ttlDistanceCount.AddOrUpdate(ttlDistance, 1, (key, oldValue) => oldValue + 1);
        }

        /// <summary>
        /// Adds a host name of some form
        /// </summary>
        /// <param name="hostname">DNS address, NetBIOS name or simiar</param>
        internal void AddHostName(string hostname, string packetTypeDescription, string type = null) {
            if (!string.IsNullOrEmpty(hostname)) {
                if (NETBIOS_TRAILER_TAG.IsMatch(hostname))
                    hostname = hostname.Substring(0, hostname.Length - 4);
                
                if (!this.hostNameList.ContainsKey(hostname)) {
                    //ignore host's own IP as hostname
                    if (!IPAddress.TryParse(hostname, out IPAddress ip) || !this.IPAddress.Equals(ip)) {
                        if (this.hostNameList.TryAdd(hostname, 0)) {
                            if (HostnameExtraDetailsFunc != null)
                                foreach ((string name, string value) in HostnameExtraDetailsFunc.Invoke(hostname, packetTypeDescription, type))
                                    this.AddNumberedExtraDetail(name, value);
                        }
                    }
                }
            }
        }
        internal void AddDomainName(string domainName) {
            this.domainNameList.TryAdd(domainName, 0);
        }
        internal void AddQueriedIP(IPAddress ip) {
            this.queriedIpList.TryAdd(ip, 0);
        }
        internal void AddQueriedNetBiosName(string netBiosName) {
            this.queriedNetBiosNameList.TryAdd(netBiosName, 0);
        }
        internal void AddQueriedDnsName(string dnsName) {
            this.queriedDnsNameList.TryAdd(dnsName, 0);
        }
        internal void AddHttpUserAgentBanner(string banner) {
            this.httpUserAgentBannerList.TryAdd(banner, 0);
        }
        internal void AddHttpServerBanner(string banner, ushort serverTcpPort) {
            this.httpServerBannerList.TryAdd("TCP " + serverTcpPort + " : " + banner, 0);
        }
        internal void AddFtpServerBanner(string banner, ushort serverTcpPort) {
            this.ftpServerBannerList.TryAdd("TCP " + serverTcpPort + " : " + banner, 0);
        }
        internal void AddDhcpVendorCode(string vendorCode) {
            this.dhcpVendorCodeList.TryAdd(vendorCode, 0);
        }

        internal void AddNumberedExtraDetail(ExtraDetailType detailType, string value) {
            if (detailType == ExtraDetailType.PublicIP)
                this.AddNumberedExtraDetail("Public IP address", value);
            else if (detailType == ExtraDetailType.SnmpParameter)
                this.AddNumberedExtraDetail("SNMP parameter", value);
            else if (detailType == ExtraDetailType.User)
                this.AddNumberedExtraDetail("User", value);
            else
                throw new Exception("Type not supported: " + detailType);
        }

        internal void AddNumberedExtraDetail(string name, string value) {
            for (int i = 1; i < 100; i++) {
                string numberText = " " + i.ToString();
                string key = name + numberText;
                
                string existingValue = this.ExtraDetailsList.GetOrAdd(key, value);
                
                if (existingValue.Equals(value, StringComparison.InvariantCultureIgnoreCase))
                    break; // The value is already stored or was just added
                
                // If we are here, the key existed with a DIFFERENT value.
                // Loop to try next number.
            }
        }

        internal void AddOpenTcpPort(ushort port) {
            this.openTcpPortList.TryAdd(port, 0);
        }
        internal bool TcpPortIsOpen(ushort port) {
            return this.openTcpPortList.ContainsKey(port);
        }

        internal bool IsRecentMacAddress(PhysicalAddress macAddress) {
            return this.recentMacAdresses.ContainsKey(macAddress.ToString());
        }



        #region IComparable Members

        public int CompareTo(NetworkHost host) {

            if (this.IPAddress.Equals(host.IPAddress))
                return 0;
            else {
                byte[] localBytes = this.IPAddress.GetAddressBytes();
                byte[] remoteBytes = host.IPAddress.GetAddressBytes();
                if (localBytes.Length != remoteBytes.Length)
                    return localBytes.Length - remoteBytes.Length;
                for (int i = 0; i < localBytes.Length && i < remoteBytes.Length; i++) {
                    if (localBytes[i] != remoteBytes[i])
                        return localBytes[i] - remoteBytes[i];
                }

                return 0;
            }
        }

        public int CompareTo(object obj) {
            NetworkHost host = (NetworkHost)obj;
            return CompareTo(host);
        }
        #endregion

        public XmlSchema GetSchema() {
            return null;
        }

        public void ReadXml(XmlReader reader) {
            throw new NotImplementedException();
        }

        public void WriteXml(XmlWriter writer) {
            writer.WriteElementString("IPAddress", this.IPAddress.ToString());
            if (this.MacAddress != null)
                writer.WriteElementString("MacAddress", this.MacAddress.ToString());
            
            foreach (string hostname in this.hostNameList.Keys)
                writer.WriteElementString("HostName", hostname);
            
            if (this.OS != OperatingSystemID.Unknown)
                writer.WriteElementString("OS", this.OS.ToString());
            if (!string.IsNullOrEmpty(this.DeviceCategory))
                writer.WriteElementString("DeviceCategory", this.DeviceCategory);
            if (!string.IsNullOrEmpty(this.DeviceFamily))
                writer.WriteElementString("DeviceFamily", this.DeviceFamily);
            writer.WriteElementString("TTL", this.Ttl.ToString());
            writer.WriteElementString("TTL-distance", this.TtlDistance.ToString());
            
            foreach (ushort port in this.openTcpPortList.Keys)
                writer.WriteElementString("OpenTcpPort", port.ToString());
            
            foreach (string dns in this.queriedDnsNameList.Keys)
                writer.WriteElementString("QueriedDnsName", dns);
            
        }


    }
}
