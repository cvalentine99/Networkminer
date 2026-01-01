using System;
using System.Collections.Generic;
using System.Text;

namespace NetworkMiner.ToolInterfaces {

    [Obsolete]
    public interface IPcapOverIpReceiverFactory {

        void GetPcapOverIp(PacketHandlerFramework.PacketHandler packetHandler, NetworkMinerForm.AddCaseFileCallback addCaseFileCallback, SharedUtils.Pcap.PcapFileReader.CaseFileLoadedCallback caseFileLoadedCallback, System.ComponentModel.RunWorkerCompletedEventHandler completedEventHandler, System.Windows.Forms.IWin32Window owner);
    }
}
