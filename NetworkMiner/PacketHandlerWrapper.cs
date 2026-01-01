//  Copyright: Erik Hjelmvik, NETRESEC
//
//  NetworkMiner is free software; you can redistribute it and/or modify it
//  under the terms of the GNU General Public License
//

using System;
using System.Net;
using System.Collections.Generic;
using System.Text;
using SharedUtils.Pcap;

namespace NetworkMiner {

    internal delegate void NewNetworkHostHandler(PacketHandlerFramework.NetworkHost host);

    public class PacketHandlerWrapper {

        private NetworkMinerForm parentForm;
        private PcapFileWriter pcapWriter;


        private PacketHandlerFramework.PacketHandler packetHandler;


        public PacketHandlerFramework.PacketHandler PacketHandler { get { return this.packetHandler; } }
        public PcapFileWriter PcapWriter { get { return this.pcapWriter; } set { this.pcapWriter=value; } }


        internal PacketHandlerWrapper(NetworkMinerForm parentForm, bool useRelativePathIfAvailable, List<PacketHandlerFramework.Fingerprints.IOsFingerprinter> preloadedFingerprints = null)
            : this(parentForm, NetworkMinerForm.GetDefaultOutputDirectory(), useRelativePathIfAvailable, preloadedFingerprints) {
        }

        internal PacketHandlerWrapper(NetworkMinerForm parentForm, System.IO.DirectoryInfo outputDirectory, bool useRelativePathIfAvailable, List<PacketHandlerFramework.Fingerprints.IOsFingerprinter> preloadedFingerprints) {

            this.parentForm = parentForm;
            this.pcapWriter = null;
            string exePath = System.IO.Path.GetFullPath(System.Windows.Forms.Application.ExecutablePath);
            if (this.parentForm == null || this.parentForm.GuiProperties == null)
                this.packetHandler = new PacketHandlerFramework.PacketHandler(exePath, outputDirectory.FullName, preloadedFingerprints, false, NetworkMiner.GuiProperties.ToDefaultTimeZoneString, useRelativePathIfAvailable, this.parentForm.VerifyX509Certificates, NetworkMiner.GuiProperties.MAX_FRAMES_PER_SECOND_VNC_DEFAULT, this.parentForm.Ja4Database);
            else
                this.packetHandler = new PacketHandlerFramework.PacketHandler(exePath, outputDirectory.FullName, preloadedFingerprints, false, this.parentForm.GuiProperties.ToCustomTimeZoneString, useRelativePathIfAvailable, this.parentForm.VerifyX509Certificates, parentForm.GuiProperties.MaxFramesPerSecondVNC, this.parentForm.Ja4Database);

            this.PacketHandler.BufferUsageChanged += new PacketHandlerFramework.BufferUsageEventHandler(this.BufferUsageChanged);
            this.packetHandler.CredentialDetected += new PacketHandlerFramework.CredentialEventHandler(this.CredentialDetected);
            this.packetHandler.DnsRecordDetected += new PacketHandlerFramework.DnsRecordEventHandler(this.packetHandler_DnsRecordDetected);
            this.packetHandler.FileReconstructed += new PacketHandlerFramework.FileEventHandler(this.packetHandler_FileReconstructed);
            this.packetHandler.KeywordDetected += new PacketHandlerFramework.KeywordEventHandler(this.packetHandler_KeywordDetected);
            this.packetHandler.NetworkHostDetected += new PacketHandlerFramework.NetworkHostEventHandler(this.packetHandler_NetworkHostDetected);
            this.packetHandler.HttpTransactionDetected += new PacketHandlerFramework.HttpClientEventHandler(this.packetHandler_HttpTransactionDetected);
            this.packetHandler.ParametersDetected += new PacketHandlerFramework.ParameterEventHandler(this.packetHandler_ParametersDetected);
            this.packetHandler.SessionDetected += new PacketHandlerFramework.SessionEventHandler(this.packetHandler_SessionDetected);
            this.packetHandler.MessageDetected += new PacketHandlerFramework.MessageEventHandler(this.packetHandler_MessageDetected);
            this.packetHandler.AudioDetected += this.PacketHandler_AudioDetected;
            this.packetHandler.VoipCallDetected += this.PacketHandler_VoipCallDetected;

            this.packetHandler.MessageAttachmentDetected += new PacketHandlerFramework.FileTransfer.FileStreamAssembler.FileReconstructedEventHandler(parentForm.ShowMessageAttachment);
            this.packetHandler.InsufficientWritePermissionsDetected += delegate (string path) {
                this.parentForm.BeginInvoke((System.Windows.Forms.MethodInvoker)delegate {
                    System.Windows.Forms.MessageBox.Show(parentForm, "User is unauthorized to access the following file:" + System.Environment.NewLine + path + System.Environment.NewLine + System.Environment.NewLine + "File(s) will not be extracted!", "Insufficient Write Permissions");
                });
            };

        }

        private void PacketHandler_VoipCallDetected(System.Net.IPAddress ipA, ushort portA, System.Net.IPAddress ipB, ushort portB, string callId, string from, string to) {
            if (this.parentForm.GuiProperties.UseVoipTab)
                if (this.parentForm.VoipCallHandler != null)
                    this.parentForm.VoipCallHandler.PacketHandler_VoipCallDetected(ipA, portA, ipB, portB, callId, from, to);
                //parentForm.VoipCallQueue.Enqueue(new Tuple<System.Net.IPAddress, ushort, System.Net.IPAddress, ushort, string, string, string>(ipA, portA, ipB, portB, callId, from, to));
        }

        private void PacketHandler_AudioDetected(PacketHandlerFramework.AudioStream audioStream) {
            if (this.parentForm.GuiProperties.UseVoipTab)
                if (this.parentForm.VoipCallHandler != null)
                    this.parentForm.VoipCallHandler.PacketHandler_AudioDetected(audioStream);
                //parentForm.AudioStreamQueue.Enqueue(audioStream);
                //parentForm.ShowVoipSession(audioStream);//TODO: remove this call
        }

        void packetHandler_HttpTransactionDetected(object sender, PacketHandlerFramework.Events.HttpClientEventArgs he) {
            if (this.parentForm.GuiProperties.UseBrowsersTab)
                //parentForm.ShowHttpClient(he.HttpClientId, he.Host);
                this.parentForm.HttpClientQueue.Enqueue(he);
        }


        void packetHandler_MessageDetected(object sender, PacketHandlerFramework.Events.MessageEventArgs me) {
            if (this.parentForm.GuiProperties.UseMessagesTab)
                //parentForm.ShowMessage(me.Protocol, me.SourceHost, me.DestinationHost, me.StartFrameNumber, me.StartTimestamp, me.From, me.To, me.Subject, me.Message, me.MessageEncoding, me.Attributes);
                parentForm.MessageQueue.Enqueue(me);
        }

        void packetHandler_SessionDetected(object sender, PacketHandlerFramework.Events.SessionEventArgs se) {
            if (this.parentForm.GuiProperties.UseSessionsTab)
                this.parentForm.SessionQueue.Enqueue(se);
                //parentForm.ShowSession(se.Protocol, se.Client, se.Server, se.ClientPort, se.ServerPort, se.Tcp, se.StartFrameNumber, se.StartTimestamp);
        }

        void packetHandler_ParametersDetected(object sender, PacketHandlerFramework.Events.ParametersEventArgs pe) {
            if (this.parentForm.GuiProperties.UseParametersTab)
                //parentForm.ShowParameters(pe.FrameNumber, pe.SourceHost, pe.DestinationHost, pe.SourcePort, pe.DestinationPort, pe.Parameters, pe.Timestamp, pe.Details);
                this.parentForm.ParametersQueue.Enqueue(pe);
        }

        void packetHandler_NetworkHostDetected(object sender, PacketHandlerFramework.Events.NetworkHostEventArgs he) {
            if (this.parentForm.GuiProperties.UseHostsTab)
                //parentForm.ShowDetectedHost(he.Host);
                this.parentForm.HostQueue.Enqueue(he.Host);
        }

        void packetHandler_KeywordDetected(object sender, PacketHandlerFramework.Events.KeywordEventArgs ke) {
            if (this.parentForm.GuiProperties.UseKeywordsTab)
                //parentForm.ShowDetectedKeyword(ke.Frame, ke.KeywordIndex, ke.KeywordLength, ke.SourceHost, ke.DestinationHost, ke.SourcePort, ke.DestinationPort);
                this.parentForm.KeywordQueue.Enqueue(ke);
        }

        void packetHandler_FileReconstructed(object sender, PacketHandlerFramework.Events.FileEventArgs fe) {
            if (this.parentForm.GuiProperties.UseFilesTab)
                //parentForm.ShowReconstructedFile(fe.File);
                this.parentForm.FileQueue.Enqueue(fe.File);
        }

        void packetHandler_DnsRecordDetected(object sender, PacketHandlerFramework.Events.DnsRecordEventArgs de) {
            if (this.parentForm.GuiProperties.UseDnsTab)
                this.parentForm.DnsQueue.Enqueue(de);
            //parentForm.ShowDnsRecord(de.Record, de.DnsServer, de.DnsClient, de.IpPakcet, de.UdpPacket);
        }



        private void CredentialDetected(object sender, PacketHandlerFramework.Events.CredentialEventArgs credential) {
            if (this.parentForm.GuiProperties.UseCredentialsTab)
                //parentForm.ShowCredential(credential.Credential);
                this.parentForm.CredentialQueue.Enqueue(credential.Credential);
        }

        private void BufferUsageChanged(object sender, PacketHandlerFramework.Events.BufferUsageEventArgs bufferUsage) {
            this.parentForm.SnifferBufferToolStripProgressBarNewValue = bufferUsage.BufferUsagePercent;
            //parentForm.SetBufferUsagePercent(bufferUsage.BufferUsagePercent);
        }

        internal void ResetCapturedData(bool removeExtractedFilesFromDisk) {
            if(this.pcapWriter!=null && this.pcapWriter.IsOpen)
                this.pcapWriter.Close();
            this.pcapWriter=null;
            this.packetHandler.ResetCapturedData(removeExtractedFilesFromDisk);

        }

        /*
        internal void SetKeywords(byte[][] keywordList) {
            this.packetHandler.KeywordList=keywordList;
        }*/

        public void StartBackgroundThreads() {
            this.packetHandler.StartBackgroundThreads();
            

        }

        public void AbortBackgroundThreads() {
            this.packetHandler.AbortBackgroundThreads();
        }


        //public void UpdateKeywords(IEnumerable<string> keywords) {
        public void UpdateKeywords(System.Collections.IEnumerable keywords) {
            byte[][] keywordByteArray = PacketParser.Utils.StringManglerUtil.ConvertStringsToByteArrayArray(keywords);
            packetHandler.KeywordList = keywordByteArray;
        }
        

        /// <summary>
        /// Callback method to receive packets from a sniffer
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="packet"></param>
        internal void SnifferPacketReceived(object sender, SharedUtils.Pcap.PacketReceivedEventArgs packet) {
            if(this.packetHandler.TryEnqueueReceivedPacket(sender, packet)) {
                //add frame to pcap file
                if(this.pcapWriter!=null)
                    this.pcapWriter.WriteFrame(new SharedUtils.Pcap.PcapFrame(packet.Timestamp, packet.Data, pcapWriter.DataLinkType));
            }
                
        }


    }
}
