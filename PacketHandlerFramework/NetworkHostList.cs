//  Copyright: Erik Hjelmvik, NETRESEC
//
//  NetworkMiner is free software; you can redistribute it and/or modify it
//  under the terms of the GNU General Public License
//

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace PacketHandlerFramework {
    public class NetworkHostList {
        private readonly ConcurrentDictionary<IPAddress, NetworkHost> networkHostDictionary;

        public int Count {
            get {
                return networkHostDictionary.Count;
            }
        }
        public ICollection<NetworkHost> Hosts {
            get {
                return networkHostDictionary.Values;
            }
        }

        internal NetworkHostList() {
            this.networkHostDictionary = new ConcurrentDictionary<IPAddress, NetworkHost>();
        }

        internal void Clear() {
            this.networkHostDictionary.Clear();
        }

        internal bool ContainsIP(IPAddress ip) {
            return networkHostDictionary.ContainsKey(ip);
        }

        internal bool Add(NetworkHost host) {
            return this.networkHostDictionary.TryAdd(host.IPAddress, host);
        }

        public NetworkHost GetNetworkHost(IPAddress ip) {
            if (this.networkHostDictionary.TryGetValue(ip, out NetworkHost host))
                return host;
            return null;
        }
    }
}