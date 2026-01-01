namespace NetworkMiner.PacketStream {
    partial class TzspForm {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            this.udpPortNumber = new System.Windows.Forms.NumericUpDown();
            this.startButton = new System.Windows.Forms.Button();
            this.stopButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.connectionLabel = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.frameCountLabel = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.udpPortNumber)).BeginInit();
            this.SuspendLayout();
            // 
            // udpPortNumber
            // 
            this.udpPortNumber.Location = new System.Drawing.Point(73, 11);
            this.udpPortNumber.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.udpPortNumber.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udpPortNumber.Name = "udpPortNumber";
            this.udpPortNumber.Size = new System.Drawing.Size(83, 20);
            this.udpPortNumber.TabIndex = 0;
            this.udpPortNumber.Value = new decimal(new int[] {
            37008,
            0,
            0,
            0});
            // 
            // startButton
            // 
            this.startButton.Location = new System.Drawing.Point(13, 39);
            this.startButton.Name = "startButton";
            this.startButton.Size = new System.Drawing.Size(115, 23);
            this.startButton.TabIndex = 1;
            this.startButton.Text = "Start";
            this.startButton.UseVisualStyleBackColor = true;
            this.startButton.Click += new System.EventHandler(this.startButton_Click);
            // 
            // stopButton
            // 
            this.stopButton.Enabled = false;
            this.stopButton.Location = new System.Drawing.Point(142, 39);
            this.stopButton.Name = "stopButton";
            this.stopButton.Size = new System.Drawing.Size(115, 23);
            this.stopButton.TabIndex = 2;
            this.stopButton.Text = "Stop";
            this.stopButton.UseVisualStyleBackColor = true;
            this.stopButton.Click += new System.EventHandler(this.stopButton_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(54, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "UDP port:";
            // 
            // connectionLabel
            // 
            this.connectionLabel.AutoSize = true;
            this.connectionLabel.Location = new System.Drawing.Point(83, 65);
            this.connectionLabel.Name = "connectionLabel";
            this.connectionLabel.Size = new System.Drawing.Size(39, 13);
            this.connectionLabel.TabIndex = 4;
            this.connectionLabel.Text = "Closed";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(13, 87);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(44, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Frames:";
            // 
            // frameCountLabel
            // 
            this.frameCountLabel.AutoSize = true;
            this.frameCountLabel.Location = new System.Drawing.Point(83, 87);
            this.frameCountLabel.Name = "frameCountLabel";
            this.frameCountLabel.Size = new System.Drawing.Size(13, 13);
            this.frameCountLabel.TabIndex = 6;
            this.frameCountLabel.Text = "0";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(13, 65);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(64, 13);
            this.label5.TabIndex = 7;
            this.label5.Text = "Connection:";
            // 
            // TzspForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(282, 112);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.frameCountLabel);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.connectionLabel);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.stopButton);
            this.Controls.Add(this.startButton);
            this.Controls.Add(this.udpPortNumber);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TzspForm";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "TZSP Streaming Server";
            this.Load += new System.EventHandler(this.TzspForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.udpPortNumber)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.NumericUpDown udpPortNumber;
        private System.Windows.Forms.Button startButton;
        private System.Windows.Forms.Button stopButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label connectionLabel;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label frameCountLabel;
        private System.Windows.Forms.Label label5;
    }
}