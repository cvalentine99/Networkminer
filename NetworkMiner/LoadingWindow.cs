using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using SharedUtils.Pcap;


namespace NetworkMiner {
    public partial class LoadingWindow : Form {

        private int percent;
        private bool isAborted;

        private Timer guiUpdateTimer;

        internal delegate void SetLoadingProcessValue(int percent);
        internal delegate void ShowLoadingProcess();

        public bool IsAborted { get { return this.isAborted; } }

        public int Percent {
            get { return this.percent; }
            set {
                if(value>=0 && value<=100) {
                    this.percent=value;
                }
            }
        }

        public LoadingWindow(string text)
            : this() {

            this.textLabel.Text = text;
            this.progressBar1.Value=0;
            this.percent=0;
            this.percentLabel.Text=""+percent+" %";
            this.isAborted=false;
        }


        private LoadingWindow() {
            this.InitializeComponent();
            this.guiUpdateTimer = new Timer();
            this.guiUpdateTimer.Interval = NetworkMinerForm.GUI_UPDATE_INTERVAL_MS;
            this.guiUpdateTimer.Tick += this.GuiUpdateTimer_Tick;
            this.guiUpdateTimer.Start();
        }

        private void GuiUpdateTimer_Tick(object sender, EventArgs e) {
            if (this.Visible && this.IsHandleCreated) {
                if (this.progressBar1.Value != this.percent) {
                    this.percentLabel.Text = "" + percent + "%";
                    this.progressBar1.Value = this.percent;
                }
            }
        }

        internal void LoadingProcess_FormClosing(object sender, FormClosingEventArgs e) {
            this.isAborted=true;
            this.guiUpdateTimer.Stop();
        }

        public new void Close() {
            base.Close();
        }
    }
}