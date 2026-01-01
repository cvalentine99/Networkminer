using NetworkWrapper;
using PacketParser.Packets;
using SharedUtils.Pcap;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;

namespace NetworkMiner {
    internal class LoadingPcapWindow : LoadingWindow {
        private PcapFileReader pcapReader;
        private BackgroundWorker worker;
        private CaseFile caseFile;

        public BackgroundWorker Worker { get { return this.worker; } set { this.worker = value; } }
        public PcapFileReader PcapReader { get { return this.pcapReader; } }
        public CaseFile CaseFile { get { return this.caseFile; } }

        public LoadingPcapWindow(PcapFileReader pcapReader, CaseFile caseFile) : base(caseFile.Filename) {
            this.caseFile = caseFile;
            this.pcapReader = pcapReader;
            this.Text = "Processing Packets";

            this.FormClosing += (s, e) => {
                pcapReader?.AbortFileRead();
                this.worker?.CancelAsync();
            };

            this.FormClosed += (s, e) => {
                if (this.pcapReader != null) {
                    try {
                        this.pcapReader?.Dispose();
                    }
                    catch { }
                }
            };
            
        }
    }
}
