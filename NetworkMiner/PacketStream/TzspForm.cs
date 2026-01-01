using PacketHandlerFramework;
using PacketParser;
using SharedUtils.Pcap;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NetworkMiner.PacketStream {
    public partial class TzspForm : Form, IDisposable {

        private PacketHandlerFramework.PacketHandler packetHandler;
        private NetworkMinerForm parentForm;
        //private CancellationTokenSource cts;

        private int receivedFrames = 0;
        private System.Net.IPEndPoint remoteEndPoint = null;

        private UdpClient udpClient;
        //private PcapFileWriter pcapFileWriter = null;
        public TzspForm(PacketHandlerFramework.PacketHandler packetHandler, NetworkMinerForm parentForm) {
            
            this.InitializeComponent();
            this.packetHandler = packetHandler;
            this.parentForm = parentForm;
            this.Disposed += this.CloseUdpListener;
            this.FormClosing += this.CloseUdpListener;

            var guiUpdateTimer = new System.Windows.Forms.Timer();
            guiUpdateTimer.Tick += new EventHandler(UpdateGui);
            guiUpdateTimer.Interval = 500; // in miliseconds
            guiUpdateTimer.Start();
        }



        private void TzspForm_Load(object sender, EventArgs e) {

        }

        private async Task StartAsyncSnifferLoop(object sender, EventArgs e) {
            

            string filename = Tools.GenerateCaptureFileName(DateTime.Now);
            string fileFullPath = this.parentForm.OutputDirectory.FullName + "Captures" + System.IO.Path.DirectorySeparatorChar + filename;
            PcapFrame.DataLinkTypeEnum dataLinkType = PcapFrame.DataLinkTypeEnum.WTAP_ENCAP_TZSP;
            using (var pcapFileWriter = new PcapFileWriter(fileFullPath, dataLinkType)) {
                this.parentForm.AddPcapFileToCasePanel(fileFullPath, filename);

                ushort port = (ushort)this.udpPortNumber.Value;
                this.udpClient = new UdpClient(port);

                using (var cts = new CancellationTokenSource()) {
                    while (this.udpClient != null) {
                        try {
                            Frame frame = await this.ReceiveTzspFrameAsync();
                            this.receivedFrames++;
                            packetHandler.AddFrameToFrameParsingQueue(frame);
                            PcapFrame pcapFrame = new PcapFrame(frame.Timestamp, frame.Data, dataLinkType);
                            await pcapFileWriter?.WriteFrameAsync(pcapFrame, cts.Token);
                        }
                        catch {
                            //someone might have clicked "Stop" or there was a network error
                            break;
                        }
                    }
                }
            }
            
        }

        private void UpdateGui(object sender, EventArgs e) {
            this.frameCountLabel.Text = receivedFrames.ToString();
            if (this.udpClient == null) {
                this.connectionLabel.Text = "Closed";
            }
            else if (this.remoteEndPoint == null) {
                this.connectionLabel.Text = "Waiting for a connection";
            }
            else {
                this.connectionLabel.Text = "Receiving from " + this.remoteEndPoint.ToString();
            }
            
        }

        private void CloseUdpListener(object sender, EventArgs e) {
            try {
                this.remoteEndPoint = null;
                this.udpClient?.Close();
            }
            finally {
                this.udpClient = null;
                
            }
        }

        private async Task<Frame> ReceiveTzspFrameAsync() {
            UdpReceiveResult result = await this.udpClient.ReceiveAsync();
            this.remoteEndPoint = result.RemoteEndPoint;
            Frame frame = this.packetHandler.GetFrame(DateTime.UtcNow, result.Buffer, SharedUtils.Pcap.PcapFrame.DataLinkTypeEnum.WTAP_ENCAP_TZSP);
            //packetHandler.AddFrameToFrameParsingQueue(frame);
            return frame;
        }

        private void stopButton_Click(object sender, EventArgs e) {
            this.startButton.Enabled = true;
            this.CloseUdpListener(sender, e);
            this.stopButton.Enabled = false;
        }

        private void startButton_Click(object sender, EventArgs e) {
            this.stopButton.Enabled = true;
            StartAsyncSnifferLoop(sender, e);
            this.startButton.Enabled = false;
        }
    }
}
