using System;
using System.Collections.Generic;
using System.Text;

namespace NetworkMiner.PacketStream {
    class PcapOverIpReceiverFactory {

        private static ushort nextPortNumber = 57012;

        public static void GetPcapOverIp(PacketHandlerFramework.PacketHandler packetHandler, NetworkMiner.NetworkMinerForm.AddCaseFileCallback addCaseFileCallback, SharedUtils.Pcap.PcapFileReader.CaseFileLoadedCallback caseFileLoadedCallback, System.ComponentModel.RunWorkerCompletedEventHandler completedEventHandler, System.Windows.Forms.IWin32Window owner) {
            ReceivePcapOverTcpForm receiveForm = new ReceivePcapOverTcpForm(packetHandler, addCaseFileCallback, caseFileLoadedCallback, completedEventHandler, nextPortNumber++);
            receiveForm.Show(owner);
        }

    }
}
