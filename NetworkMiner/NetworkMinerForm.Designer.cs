using System.Windows.Forms;

namespace NetworkMiner {
    partial class NetworkMinerForm {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if(disposing && (components != null)) {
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NetworkMinerForm));
            System.Windows.Forms.TreeNode treeNode1 = new System.Windows.Forms.TreeNode("Web browsing tree view is only available in NetworkMiner Professional");
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.snifferBufferToolStripProgressBar = new System.Windows.Forms.ToolStripProgressBar();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.receivePcapOverIPToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.receiveTZSPStreamToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.readFromNamedPipeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.readFromPacketCacheToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.closeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
            this.exportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.credentialsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dnsRecordsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.fileInfosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.hostsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.keywordsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.messagesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.parametersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sessionsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.voIPToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.printReportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.settingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.downloadRIPEDBToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.downloadJA4DatabaseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.startCapturingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.stopCapturingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.clearGUIToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.resetCapturedDataToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.getUpgradeCodeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.signWithLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.checkForUpdatesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.aboutNetworkMinerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.hostMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.expandAllToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.collapseAllToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.copyLineTextToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.copyValueToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.selectHostColorMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.removeHostColorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.parametersContextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.copyParameterNameToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.copyParameterValueToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.submitParameterToCyberChefToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.networkAdaptersComboBox = new System.Windows.Forms.ComboBox();
            this.dataSet1 = new System.Data.DataSet();
            this.openPcapFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.caseFileContextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.showMetadataToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openParentFolderToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.removeCaseFileMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.removeSelectedFilesAndReloadCaseFilesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            this.exportDataToFileDialog = new System.Windows.Forms.SaveFileDialog();
            this.openTextFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.browsersMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.setAdvertismentColorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.setInternetTrackerColorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.collapseAllToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.collapseAllButThisToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.expandAllToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.findNextToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.selectParentNodeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.stopButton = new System.Windows.Forms.Button();
            this.startButton = new System.Windows.Forms.Button();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabPageDetectedHosts = new System.Windows.Forms.TabPage();
            this.networkHostTreeView = new System.Windows.Forms.TreeView();
            this.hostsMasterSortingPanel = new System.Windows.Forms.Panel();
            this.hostsSortingPanel = new System.Windows.Forms.Panel();
            this.hostSortOrderComboBox = new System.Windows.Forms.ComboBox();
            this.hostSortingLabel = new System.Windows.Forms.Label();
            this.detectedHostsTreeRebuildButton = new System.Windows.Forms.Button();
            this.hostsFilterPanel = new System.Windows.Forms.Panel();
            this.hostsFilterInnerPanel = new System.Windows.Forms.Panel();
            this.hostsFilterTextBox = new System.Windows.Forms.TextBox();
            this.hostsFilterComboBox = new System.Windows.Forms.ComboBox();
            this.hostsFilterClearButton = new System.Windows.Forms.Button();
            this.hostsFilterButton = new System.Windows.Forms.Button();
            this.tabPageBrowsers = new System.Windows.Forms.TabPage();
            this.browsersSplitContainer = new System.Windows.Forms.SplitContainer();
            this.httpTransactionTreeView = new System.Windows.Forms.TreeView();
            this.httpTransactionPropertyGrid = new System.Windows.Forms.PropertyGrid();
            this.panel4 = new System.Windows.Forms.Panel();
            this.panel7 = new System.Windows.Forms.Panel();
            this.findHttpTransactionTextBox = new System.Windows.Forms.TextBox();
            this.findHttpTransactionCaseSensitiveCheckBox = new System.Windows.Forms.CheckBox();
            this.findHttpTransactionButton = new System.Windows.Forms.Button();
            this.tabPageFiles = new System.Windows.Forms.TabPage();
            this.filesListView = new System.Windows.Forms.ListView();
            this.reconstructedFileInitialFrameNumber = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.filenameHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.extensionHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.fileSizeHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.sourceHostHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.sourcePortHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.destinationHostHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.destinationPortHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.protocolHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.reconstructedFileTimestampColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.reconstructedFilePathHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.detailsHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.filesListViewFilterControl = new NetworkMiner.ListViewFilterControl();
            this.tabPageImagesFiltered = new System.Windows.Forms.TabPage();
            this.imagesFilteredListView = new System.Windows.Forms.ListView();
            this.imagesFilterPanel = new System.Windows.Forms.Panel();
            this.imagesFilterInnerPanel = new System.Windows.Forms.Panel();
            this.imagesFilenameKeywordTextBox = new System.Windows.Forms.TextBox();
            this.minPixelCountLabel = new System.Windows.Forms.Label();
            this.imageMinPixelCountNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.imageIconSizeLabel = new System.Windows.Forms.Label();
            this.imageIconSizeComboBox = new System.Windows.Forms.ComboBox();
            this.imagesClearButton = new System.Windows.Forms.Button();
            this.imagesApplyButton = new System.Windows.Forms.Button();
            this.tabPageMessages = new System.Windows.Forms.TabPage();
            this.messagesSplitContainer = new System.Windows.Forms.SplitContainer();
            this.messagesListView = new System.Windows.Forms.ListView();
            this.messageFrameColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.messageSourceHostColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.messageDestinationHostColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.messageFromColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.messageToColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.messageSubjectColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.messageProtocolColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.messageTimestampColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.messageSizeColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.messagesListViewFilterControl = new NetworkMiner.ListViewFilterControl();
            this.splitContainer3 = new System.Windows.Forms.SplitContainer();
            this.messageAttributeListView = new System.Windows.Forms.ListView();
            this.attributeNameColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.attributeValueColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.splitContainer4 = new System.Windows.Forms.SplitContainer();
            this.messageTextBox = new System.Windows.Forms.TextBox();
            this.messageAttachmentListView = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.messageEncodingComboBox = new System.Windows.Forms.ComboBox();
            this.tabPageCredentials = new System.Windows.Forms.TabPage();
            this.credentialsListView = new System.Windows.Forms.ListView();
            this.loggedInClientHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.serverHostHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.protocolStringHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.usernameHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.passwordHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.validHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.firstLogin = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.credentialsListViewFilterControl = new NetworkMiner.ListViewFilterControl();
            this.credentialsCheckBoxPanel = new System.Windows.Forms.Panel();
            this.maskPasswordsCheckBox = new System.Windows.Forms.CheckBox();
            this.includeNtlmSspCheckBox = new System.Windows.Forms.CheckBox();
            this.includeCookiesCheckBox = new System.Windows.Forms.CheckBox();
            this.tabPageVoIP = new System.Windows.Forms.TabPage();
            this.voipDataGridView = new System.Windows.Forms.DataGridView();
            this.VoipPlayColumn = new System.Windows.Forms.DataGridViewImageColumn();
            this.VoipStopColumn = new System.Windows.Forms.DataGridViewImageColumn();
            this.VoipFromColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VoipToColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VoipStartColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VoipDurationColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VoipEncodingColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VoipCallIDColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VoipSourceColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VoipDestinationColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VoipSaveWavColumn = new System.Windows.Forms.DataGridViewButtonColumn();
            this.tabPageSessions = new System.Windows.Forms.TabPage();
            this.sessionsListView = new System.Windows.Forms.ListView();
            this.sessionFrameNrColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.sessionClientHostColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.sessionClientPortColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.sessionServerHostColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.sessionServerPortColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.sessionProtocolColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.sessionStartTimeColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.sessionsListViewFilterControl = new NetworkMiner.ListViewFilterControl();
            this.tabPageDns = new System.Windows.Forms.TabPage();
            this.dnsListView = new System.Windows.Forms.ListView();
            this.columnHeaderDnsFrameNumber = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderDnsTimestamp = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderDnsClient = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderDnsClientPort = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderDnsServer = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderDnsServerPort = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderDnsIpTtl = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderDnsDnsTtl = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderDnsTransactionId = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderDnsRecordType = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderDnsQuery = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderDnsAnswer = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderTop1MDomain = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.dnsListViewFilterControl = new NetworkMiner.ListViewFilterControl();
            this.tabPageParameters = new System.Windows.Forms.TabPage();
            this.parametersListView = new System.Windows.Forms.ListView();
            this.parameterName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.parameterValue = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.parameterFrameNumber = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.parameterSourceHost = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.parameterSourcePort = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.parameterDestinationHost = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.parameterDestinationPort = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.parameterTimestamp = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.parameterDetails = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.parametersListViewFilterControl = new NetworkMiner.ListViewFilterControl();
            this.tabPageKeywords = new System.Windows.Forms.TabPage();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.keywordListBox = new System.Windows.Forms.ListBox();
            this.panel5 = new System.Windows.Forms.Panel();
            this.addKeywordsFromFileButton = new System.Windows.Forms.Button();
            this.addKeywordButton = new System.Windows.Forms.Button();
            this.keywordTextBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.removeKeywordButton = new System.Windows.Forms.Button();
            this.detectedKeywordsListView = new System.Windows.Forms.ListView();
            this.columnHeaderFrameNr = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderTimestamp = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderKeyword = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderContext = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderSourceHost = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderSourcePort = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnDestinationHost = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderDestinationPort = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.casePanelBox = new System.Windows.Forms.GroupBox();
            this.casePanelFileListView = new System.Windows.Forms.ListView();
            this.caseFilenameColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.caseMd5Column = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.reloadCaseFilesButton = new System.Windows.Forms.Button();
            this.liveSniffingPanel = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.BottomToolStripPanel = new System.Windows.Forms.ToolStripPanel();
            this.TopToolStripPanel = new System.Windows.Forms.ToolStripPanel();
            this.RightToolStripPanel = new System.Windows.Forms.ToolStripPanel();
            this.LeftToolStripPanel = new System.Windows.Forms.ToolStripPanel();
            this.ContentPanel = new System.Windows.Forms.ToolStripContentPanel();
            this.statusStrip1.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.hostMenuStrip.SuspendLayout();
            this.parametersContextMenuStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet1)).BeginInit();
            this.caseFileContextMenuStrip.SuspendLayout();
            this.browsersMenuStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.tabControl.SuspendLayout();
            this.tabPageDetectedHosts.SuspendLayout();
            this.hostsMasterSortingPanel.SuspendLayout();
            this.hostsSortingPanel.SuspendLayout();
            this.hostsFilterPanel.SuspendLayout();
            this.hostsFilterInnerPanel.SuspendLayout();
            this.tabPageBrowsers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.browsersSplitContainer)).BeginInit();
            this.browsersSplitContainer.Panel1.SuspendLayout();
            this.browsersSplitContainer.Panel2.SuspendLayout();
            this.browsersSplitContainer.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel7.SuspendLayout();
            this.tabPageFiles.SuspendLayout();
            this.tabPageImagesFiltered.SuspendLayout();
            this.imagesFilterPanel.SuspendLayout();
            this.imagesFilterInnerPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imageMinPixelCountNumericUpDown)).BeginInit();
            this.tabPageMessages.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.messagesSplitContainer)).BeginInit();
            this.messagesSplitContainer.Panel1.SuspendLayout();
            this.messagesSplitContainer.Panel2.SuspendLayout();
            this.messagesSplitContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).BeginInit();
            this.splitContainer3.Panel1.SuspendLayout();
            this.splitContainer3.Panel2.SuspendLayout();
            this.splitContainer3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer4)).BeginInit();
            this.splitContainer4.Panel1.SuspendLayout();
            this.splitContainer4.Panel2.SuspendLayout();
            this.splitContainer4.SuspendLayout();
            this.tabPageCredentials.SuspendLayout();
            this.credentialsCheckBoxPanel.SuspendLayout();
            this.tabPageVoIP.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.voipDataGridView)).BeginInit();
            this.tabPageSessions.SuspendLayout();
            this.tabPageDns.SuspendLayout();
            this.tabPageParameters.SuspendLayout();
            this.tabPageKeywords.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            this.panel5.SuspendLayout();
            this.casePanelBox.SuspendLayout();
            this.liveSniffingPanel.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1,
            this.snifferBufferToolStripProgressBar});
            this.statusStrip1.Location = new System.Drawing.Point(0, 425);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(690, 22);
            this.statusStrip1.TabIndex = 0;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(141, 17);
            this.toolStripStatusLabel1.Text = "Buffered Frames to Parse:";
            // 
            // snifferBufferToolStripProgressBar
            // 
            this.snifferBufferToolStripProgressBar.ForeColor = System.Drawing.Color.Purple;
            this.snifferBufferToolStripProgressBar.Name = "snifferBufferToolStripProgressBar";
            this.snifferBufferToolStripProgressBar.Size = new System.Drawing.Size(200, 16);
            this.snifferBufferToolStripProgressBar.Step = 1;
            this.snifferBufferToolStripProgressBar.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.toolsToolStripMenuItem,
            this.helpToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(690, 24);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.openToolStripMenuItem,
            this.receivePcapOverIPToolStripMenuItem,
            this.receiveTZSPStreamToolStripMenuItem,
            this.readFromNamedPipeToolStripMenuItem,
            this.readFromPacketCacheToolStripMenuItem,
            this.closeToolStripMenuItem,
            this.toolStripSeparator6,
            this.exportToolStripMenuItem,
            this.printReportToolStripMenuItem,
            this.exitToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileToolStripMenuItem.Text = "&File";
            // 
            // openToolStripMenuItem
            // 
            this.openToolStripMenuItem.Image = global::NetworkMiner.Properties.Resources.openHS;
            this.openToolStripMenuItem.Name = "openToolStripMenuItem";
            this.openToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
            this.openToolStripMenuItem.Size = new System.Drawing.Size(227, 22);
            this.openToolStripMenuItem.Text = "&Open";
            this.openToolStripMenuItem.Click += new System.EventHandler(this.openToolStripMenuItem_Click);
            // 
            // receivePcapOverIPToolStripMenuItem
            // 
            this.receivePcapOverIPToolStripMenuItem.Name = "receivePcapOverIPToolStripMenuItem";
            this.receivePcapOverIPToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.R)));
            this.receivePcapOverIPToolStripMenuItem.Size = new System.Drawing.Size(227, 22);
            this.receivePcapOverIPToolStripMenuItem.Text = "&Receive PCAP over IP";
            this.receivePcapOverIPToolStripMenuItem.Click += new System.EventHandler(this.receivePcapOverIPToolStripMenuItem_Click);
            // 
            // receiveTZSPStreamToolStripMenuItem
            // 
            this.receiveTZSPStreamToolStripMenuItem.Name = "receiveTZSPStreamToolStripMenuItem";
            this.receiveTZSPStreamToolStripMenuItem.Size = new System.Drawing.Size(227, 22);
            this.receiveTZSPStreamToolStripMenuItem.Text = "Receive T&ZSP Stream";
            this.receiveTZSPStreamToolStripMenuItem.Click += new System.EventHandler(this.receiveTZSPStreamToolStripMenuItem_Click);
            // 
            // readFromNamedPipeToolStripMenuItem
            // 
            this.readFromNamedPipeToolStripMenuItem.Name = "readFromNamedPipeToolStripMenuItem";
            this.readFromNamedPipeToolStripMenuItem.Size = new System.Drawing.Size(227, 22);
            this.readFromNamedPipeToolStripMenuItem.Text = "Read from &Named Pipe";
            this.readFromNamedPipeToolStripMenuItem.Click += new System.EventHandler(this.readFromNamedPipeToolStripMenuItem_Click);
            // 
            // readFromPacketCacheToolStripMenuItem
            // 
            this.readFromPacketCacheToolStripMenuItem.Enabled = false;
            this.readFromPacketCacheToolStripMenuItem.Image = global::NetworkMiner.Properties.Resources.PacketCache_16x16;
            this.readFromPacketCacheToolStripMenuItem.Name = "readFromPacketCacheToolStripMenuItem";
            this.readFromPacketCacheToolStripMenuItem.Size = new System.Drawing.Size(227, 22);
            this.readFromPacketCacheToolStripMenuItem.Text = "Read from Packet&Cache";
            this.readFromPacketCacheToolStripMenuItem.Visible = false;
            this.readFromPacketCacheToolStripMenuItem.Click += new System.EventHandler(this.readFromPacketCacheToolStripMenuItem_Click);
            // 
            // closeToolStripMenuItem
            // 
            this.closeToolStripMenuItem.Name = "closeToolStripMenuItem";
            this.closeToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.W)));
            this.closeToolStripMenuItem.Size = new System.Drawing.Size(227, 22);
            this.closeToolStripMenuItem.Text = "&Close";
            this.closeToolStripMenuItem.Click += new System.EventHandler(this.closeToolStripMenuItem_Click);
            // 
            // toolStripSeparator6
            // 
            this.toolStripSeparator6.Name = "toolStripSeparator6";
            this.toolStripSeparator6.Size = new System.Drawing.Size(224, 6);
            // 
            // exportToolStripMenuItem
            // 
            this.exportToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.credentialsToolStripMenuItem,
            this.dnsRecordsToolStripMenuItem,
            this.fileInfosToolStripMenuItem,
            this.hostsToolStripMenuItem,
            this.keywordsToolStripMenuItem,
            this.messagesToolStripMenuItem,
            this.parametersToolStripMenuItem,
            this.sessionsToolStripMenuItem,
            this.voIPToolStripMenuItem});
            this.exportToolStripMenuItem.Enabled = false;
            this.exportToolStripMenuItem.Name = "exportToolStripMenuItem";
            this.exportToolStripMenuItem.Size = new System.Drawing.Size(227, 22);
            this.exportToolStripMenuItem.Text = "&Export to File";
            this.exportToolStripMenuItem.Visible = false;
            // 
            // credentialsToolStripMenuItem
            // 
            this.credentialsToolStripMenuItem.Name = "credentialsToolStripMenuItem";
            this.credentialsToolStripMenuItem.Size = new System.Drawing.Size(146, 22);
            this.credentialsToolStripMenuItem.Text = "Credentials";
            this.credentialsToolStripMenuItem.Click += new System.EventHandler(this.credentialsToolStripMenuItem_Click);
            // 
            // dnsRecordsToolStripMenuItem
            // 
            this.dnsRecordsToolStripMenuItem.Name = "dnsRecordsToolStripMenuItem";
            this.dnsRecordsToolStripMenuItem.Size = new System.Drawing.Size(146, 22);
            this.dnsRecordsToolStripMenuItem.Text = "DNS";
            this.dnsRecordsToolStripMenuItem.Click += new System.EventHandler(this.dnsRecordsToolStripMenuItem_Click);
            // 
            // fileInfosToolStripMenuItem
            // 
            this.fileInfosToolStripMenuItem.Name = "fileInfosToolStripMenuItem";
            this.fileInfosToolStripMenuItem.Size = new System.Drawing.Size(146, 22);
            this.fileInfosToolStripMenuItem.Text = "File MetaData";
            this.fileInfosToolStripMenuItem.Click += new System.EventHandler(this.fileInfosToolStripMenuItem_Click);
            // 
            // hostsToolStripMenuItem
            // 
            this.hostsToolStripMenuItem.Name = "hostsToolStripMenuItem";
            this.hostsToolStripMenuItem.Size = new System.Drawing.Size(146, 22);
            this.hostsToolStripMenuItem.Text = "Hosts";
            this.hostsToolStripMenuItem.Click += new System.EventHandler(this.hostsToolStripMenuItem_Click);
            // 
            // keywordsToolStripMenuItem
            // 
            this.keywordsToolStripMenuItem.Name = "keywordsToolStripMenuItem";
            this.keywordsToolStripMenuItem.Size = new System.Drawing.Size(146, 22);
            this.keywordsToolStripMenuItem.Text = "Keywords";
            this.keywordsToolStripMenuItem.Click += new System.EventHandler(this.keywordsToolStripMenuItem_Click);
            // 
            // messagesToolStripMenuItem
            // 
            this.messagesToolStripMenuItem.Name = "messagesToolStripMenuItem";
            this.messagesToolStripMenuItem.Size = new System.Drawing.Size(146, 22);
            this.messagesToolStripMenuItem.Text = "Messages";
            this.messagesToolStripMenuItem.Click += new System.EventHandler(this.messagesToolStripMenuItem_Click);
            // 
            // parametersToolStripMenuItem
            // 
            this.parametersToolStripMenuItem.Name = "parametersToolStripMenuItem";
            this.parametersToolStripMenuItem.Size = new System.Drawing.Size(146, 22);
            this.parametersToolStripMenuItem.Text = "Parameters";
            this.parametersToolStripMenuItem.Click += new System.EventHandler(this.parametersToolStripMenuItem_Click);
            // 
            // sessionsToolStripMenuItem
            // 
            this.sessionsToolStripMenuItem.Name = "sessionsToolStripMenuItem";
            this.sessionsToolStripMenuItem.Size = new System.Drawing.Size(146, 22);
            this.sessionsToolStripMenuItem.Text = "Sessions";
            this.sessionsToolStripMenuItem.Click += new System.EventHandler(this.sessionsToolStripMenuItem_Click);
            // 
            // voIPToolStripMenuItem
            // 
            this.voIPToolStripMenuItem.Name = "voIPToolStripMenuItem";
            this.voIPToolStripMenuItem.Size = new System.Drawing.Size(146, 22);
            this.voIPToolStripMenuItem.Text = "VoIP";
            this.voIPToolStripMenuItem.Click += new System.EventHandler(this.voIPToolStripMenuItem_Click);
            // 
            // printReportToolStripMenuItem
            // 
            this.printReportToolStripMenuItem.Name = "printReportToolStripMenuItem";
            this.printReportToolStripMenuItem.Size = new System.Drawing.Size(227, 22);
            this.printReportToolStripMenuItem.Text = "&Print Report";
            this.printReportToolStripMenuItem.Visible = false;
            this.printReportToolStripMenuItem.Click += new System.EventHandler(this.printReportToolStripMenuItem_Click);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F4)));
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(227, 22);
            this.exitToolStripMenuItem.Text = "E&xit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // toolsToolStripMenuItem
            // 
            this.toolsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.settingsToolStripMenuItem,
            this.downloadRIPEDBToolStripMenuItem,
            this.downloadJA4DatabaseToolStripMenuItem,
            this.toolStripSeparator2,
            this.startCapturingToolStripMenuItem,
            this.stopCapturingToolStripMenuItem,
            this.toolStripSeparator3,
            this.clearGUIToolStripMenuItem,
            this.resetCapturedDataToolStripMenuItem});
            this.toolsToolStripMenuItem.Name = "toolsToolStripMenuItem";
            this.toolsToolStripMenuItem.Size = new System.Drawing.Size(46, 20);
            this.toolsToolStripMenuItem.Text = "&Tools";
            // 
            // settingsToolStripMenuItem
            // 
            this.settingsToolStripMenuItem.Enabled = false;
            this.settingsToolStripMenuItem.Name = "settingsToolStripMenuItem";
            this.settingsToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.settingsToolStripMenuItem.Text = "&Settings";
            this.settingsToolStripMenuItem.Visible = false;
            // 
            // downloadRIPEDBToolStripMenuItem
            // 
            this.downloadRIPEDBToolStripMenuItem.Enabled = false;
            this.downloadRIPEDBToolStripMenuItem.Name = "downloadRIPEDBToolStripMenuItem";
            this.downloadRIPEDBToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.downloadRIPEDBToolStripMenuItem.Text = "Download RIPE DB";
            this.downloadRIPEDBToolStripMenuItem.Visible = false;
            // 
            // downloadJA4DatabaseToolStripMenuItem
            // 
            this.downloadJA4DatabaseToolStripMenuItem.Enabled = false;
            this.downloadJA4DatabaseToolStripMenuItem.Name = "downloadJA4DatabaseToolStripMenuItem";
            this.downloadJA4DatabaseToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.downloadJA4DatabaseToolStripMenuItem.Text = "Download JA4 Database";
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(234, 6);
            this.toolStripSeparator2.Visible = false;
            // 
            // startCapturingToolStripMenuItem
            // 
            this.startCapturingToolStripMenuItem.Enabled = false;
            this.startCapturingToolStripMenuItem.Image = global::NetworkMiner.Properties.Resources.PlayHS;
            this.startCapturingToolStripMenuItem.Name = "startCapturingToolStripMenuItem";
            this.startCapturingToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F5;
            this.startCapturingToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.startCapturingToolStripMenuItem.Text = "&Start Capturing";
            this.startCapturingToolStripMenuItem.Click += new System.EventHandler(this.startButton_Click);
            // 
            // stopCapturingToolStripMenuItem
            // 
            this.stopCapturingToolStripMenuItem.Image = global::NetworkMiner.Properties.Resources.StopHS;
            this.stopCapturingToolStripMenuItem.Name = "stopCapturingToolStripMenuItem";
            this.stopCapturingToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F8;
            this.stopCapturingToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.stopCapturingToolStripMenuItem.Text = "S&top Capturing";
            this.stopCapturingToolStripMenuItem.Click += new System.EventHandler(this.stopButton_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(234, 6);
            // 
            // clearGUIToolStripMenuItem
            // 
            this.clearGUIToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("clearGUIToolStripMenuItem.Image")));
            this.clearGUIToolStripMenuItem.Name = "clearGUIToolStripMenuItem";
            this.clearGUIToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N)));
            this.clearGUIToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.clearGUIToolStripMenuItem.Text = "Clear GUI";
            this.clearGUIToolStripMenuItem.Click += new System.EventHandler(this.clearGUIToolStripMenuItem_Click);
            // 
            // resetCapturedDataToolStripMenuItem
            // 
            this.resetCapturedDataToolStripMenuItem.Image = global::NetworkMiner.Properties.Resources.DeleteFolderHS;
            this.resetCapturedDataToolStripMenuItem.Name = "resetCapturedDataToolStripMenuItem";
            this.resetCapturedDataToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Delete)));
            this.resetCapturedDataToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.resetCapturedDataToolStripMenuItem.Text = "&Delete Captured Data";
            this.resetCapturedDataToolStripMenuItem.ToolTipText = "Clears the GUI and removes all files in AssembledFiles and Captures directories";
            this.resetCapturedDataToolStripMenuItem.Click += new System.EventHandler(this.resetCapturedDataToolStripMenuItem_Click);
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.getUpgradeCodeToolStripMenuItem,
            this.signWithLicenseToolStripMenuItem,
            this.toolStripSeparator1,
            this.checkForUpdatesToolStripMenuItem,
            this.toolStripSeparator5,
            this.aboutNetworkMinerToolStripMenuItem});
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(44, 20);
            this.helpToolStripMenuItem.Text = "&Help";
            // 
            // getUpgradeCodeToolStripMenuItem
            // 
            this.getUpgradeCodeToolStripMenuItem.Enabled = false;
            this.getUpgradeCodeToolStripMenuItem.Name = "getUpgradeCodeToolStripMenuItem";
            this.getUpgradeCodeToolStripMenuItem.Size = new System.Drawing.Size(186, 22);
            this.getUpgradeCodeToolStripMenuItem.Text = "Get &Upgrade Code";
            this.getUpgradeCodeToolStripMenuItem.Visible = false;
            this.getUpgradeCodeToolStripMenuItem.Click += new System.EventHandler(this.getUpgradeCodeToolStripMenuItem_Click);
            // 
            // signWithLicenseToolStripMenuItem
            // 
            this.signWithLicenseToolStripMenuItem.Enabled = false;
            this.signWithLicenseToolStripMenuItem.Name = "signWithLicenseToolStripMenuItem";
            this.signWithLicenseToolStripMenuItem.Size = new System.Drawing.Size(186, 22);
            this.signWithLicenseToolStripMenuItem.Text = "&Authenticate";
            this.signWithLicenseToolStripMenuItem.Visible = false;
            this.signWithLicenseToolStripMenuItem.Click += new System.EventHandler(this.signWithLicenseToolStripMenuItem_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(183, 6);
            this.toolStripSeparator1.Visible = false;
            // 
            // checkForUpdatesToolStripMenuItem
            // 
            this.checkForUpdatesToolStripMenuItem.Name = "checkForUpdatesToolStripMenuItem";
            this.checkForUpdatesToolStripMenuItem.Size = new System.Drawing.Size(186, 22);
            this.checkForUpdatesToolStripMenuItem.Text = "&Check for Updates";
            this.checkForUpdatesToolStripMenuItem.Click += new System.EventHandler(this.checkForUpdatesToolStripMenuItem_Click);
            // 
            // toolStripSeparator5
            // 
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new System.Drawing.Size(183, 6);
            // 
            // aboutNetworkMinerToolStripMenuItem
            // 
            this.aboutNetworkMinerToolStripMenuItem.Name = "aboutNetworkMinerToolStripMenuItem";
            this.aboutNetworkMinerToolStripMenuItem.Size = new System.Drawing.Size(186, 22);
            this.aboutNetworkMinerToolStripMenuItem.Text = "About &NetworkMiner";
            this.aboutNetworkMinerToolStripMenuItem.Click += new System.EventHandler(this.aboutNetworkMinerToolStripMenuItem_Click);
            // 
            // hostMenuStrip
            // 
            this.hostMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.expandAllToolStripMenuItem,
            this.collapseAllToolStripMenuItem,
            this.copyLineTextToolStripMenuItem,
            this.copyValueToolStripMenuItem,
            this.selectHostColorMenuItem,
            this.removeHostColorToolStripMenuItem});
            this.hostMenuStrip.Name = "hostColorMenuStrip";
            this.hostMenuStrip.Size = new System.Drawing.Size(178, 136);
            this.hostMenuStrip.Closing += new System.Windows.Forms.ToolStripDropDownClosingEventHandler(this.hostMenuStrip_Closing);
            this.hostMenuStrip.Opening += new System.ComponentModel.CancelEventHandler(this.hostColorMenuStrip_Opening);
            // 
            // expandAllToolStripMenuItem
            // 
            this.expandAllToolStripMenuItem.Name = "expandAllToolStripMenuItem";
            this.expandAllToolStripMenuItem.Size = new System.Drawing.Size(177, 22);
            this.expandAllToolStripMenuItem.Text = "Expand All";
            this.expandAllToolStripMenuItem.Click += new System.EventHandler(this.expandAllToolStripMenuItem_Click);
            // 
            // collapseAllToolStripMenuItem
            // 
            this.collapseAllToolStripMenuItem.Name = "collapseAllToolStripMenuItem";
            this.collapseAllToolStripMenuItem.Size = new System.Drawing.Size(177, 22);
            this.collapseAllToolStripMenuItem.Text = "Collapse All";
            this.collapseAllToolStripMenuItem.Click += new System.EventHandler(this.collapseAllToolStripMenuItem_Click);
            // 
            // copyLineTextToolStripMenuItem
            // 
            this.copyLineTextToolStripMenuItem.Name = "copyLineTextToolStripMenuItem";
            this.copyLineTextToolStripMenuItem.Size = new System.Drawing.Size(177, 22);
            this.copyLineTextToolStripMenuItem.Text = "Copy Line";
            this.copyLineTextToolStripMenuItem.Click += new System.EventHandler(this.copyTextToolStripMenuItem_Click);
            // 
            // copyValueToolStripMenuItem
            // 
            this.copyValueToolStripMenuItem.Name = "copyValueToolStripMenuItem";
            this.copyValueToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.C)));
            this.copyValueToolStripMenuItem.Size = new System.Drawing.Size(177, 22);
            this.copyValueToolStripMenuItem.Text = "Copy Value";
            this.copyValueToolStripMenuItem.Click += new System.EventHandler(this.copyValueToolStripMenuItem_Click);
            // 
            // selectHostColorMenuItem
            // 
            this.selectHostColorMenuItem.Name = "selectHostColorMenuItem";
            this.selectHostColorMenuItem.Size = new System.Drawing.Size(177, 22);
            this.selectHostColorMenuItem.Text = "Set Host Color";
            this.selectHostColorMenuItem.Click += new System.EventHandler(this.selectHostColorMenuItem_Click);
            // 
            // removeHostColorToolStripMenuItem
            // 
            this.removeHostColorToolStripMenuItem.Enabled = false;
            this.removeHostColorToolStripMenuItem.Name = "removeHostColorToolStripMenuItem";
            this.removeHostColorToolStripMenuItem.Size = new System.Drawing.Size(177, 22);
            this.removeHostColorToolStripMenuItem.Text = "Remove Host Color";
            this.removeHostColorToolStripMenuItem.Click += new System.EventHandler(this.removeHostColorToolStripMenuItem_Click);
            // 
            // parametersContextMenuStrip
            // 
            this.parametersContextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.copyParameterNameToolStripMenuItem,
            this.copyParameterValueToolStripMenuItem,
            this.submitParameterToCyberChefToolStripMenuItem});
            this.parametersContextMenuStrip.Name = "parametersContextMenuStrip";
            this.parametersContextMenuStrip.Size = new System.Drawing.Size(217, 70);
            // 
            // copyParameterNameToolStripMenuItem
            // 
            this.copyParameterNameToolStripMenuItem.Name = "copyParameterNameToolStripMenuItem";
            this.copyParameterNameToolStripMenuItem.Size = new System.Drawing.Size(216, 22);
            this.copyParameterNameToolStripMenuItem.Text = "Copy parameter names";
            this.copyParameterNameToolStripMenuItem.Click += new System.EventHandler(this.copyParameterNameToolStripMenuItem_Click);
            // 
            // copyParameterValueToolStripMenuItem
            // 
            this.copyParameterValueToolStripMenuItem.Name = "copyParameterValueToolStripMenuItem";
            this.copyParameterValueToolStripMenuItem.Size = new System.Drawing.Size(216, 22);
            this.copyParameterValueToolStripMenuItem.Text = "Copy parameter values";
            this.copyParameterValueToolStripMenuItem.Click += new System.EventHandler(this.copyParameterValueToolStripMenuItem_Click);
            // 
            // submitParameterToCyberChefToolStripMenuItem
            // 
            this.submitParameterToCyberChefToolStripMenuItem.Name = "submitParameterToCyberChefToolStripMenuItem";
            this.submitParameterToCyberChefToolStripMenuItem.Size = new System.Drawing.Size(216, 22);
            this.submitParameterToCyberChefToolStripMenuItem.Text = "Submit value to CyberChef";
            this.submitParameterToCyberChefToolStripMenuItem.Click += new System.EventHandler(this.submitParameterToCyberChefToolStripMenuItem_Click);
            // 
            // networkAdaptersComboBox
            // 
            this.networkAdaptersComboBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.networkAdaptersComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.networkAdaptersComboBox.FormattingEnabled = true;
            this.networkAdaptersComboBox.Location = new System.Drawing.Point(3, 3);
            this.networkAdaptersComboBox.Name = "networkAdaptersComboBox";
            this.networkAdaptersComboBox.Size = new System.Drawing.Size(580, 21);
            this.networkAdaptersComboBox.TabIndex = 7;
            this.networkAdaptersComboBox.DropDown += new System.EventHandler(this.networkAdaptersComboBox_DropDown);
            this.networkAdaptersComboBox.SelectedIndexChanged += new System.EventHandler(this.networkAdaptersComboBox_SelectedIndexChanged);
            // 
            // dataSet1
            // 
            this.dataSet1.DataSetName = "NewDataSet";
            // 
            // openPcapFileDialog
            // 
            this.openPcapFileDialog.FileName = "openPcapFileDialog";
            this.openPcapFileDialog.FileOk += new System.ComponentModel.CancelEventHandler(this.openFileDialog1_FileOk);
            // 
            // caseFileContextMenuStrip
            // 
            this.caseFileContextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.showMetadataToolStripMenuItem,
            this.openParentFolderToolStripMenuItem,
            this.removeCaseFileMenuItem,
            this.removeSelectedFilesAndReloadCaseFilesToolStripMenuItem});
            this.caseFileContextMenuStrip.Name = "caseFileContextMenuStrip";
            this.caseFileContextMenuStrip.Size = new System.Drawing.Size(355, 92);
            // 
            // showMetadataToolStripMenuItem
            // 
            this.showMetadataToolStripMenuItem.Name = "showMetadataToolStripMenuItem";
            this.showMetadataToolStripMenuItem.Size = new System.Drawing.Size(354, 22);
            this.showMetadataToolStripMenuItem.Text = "Show Metadata";
            this.showMetadataToolStripMenuItem.Click += new System.EventHandler(this.showMetadataToolStripMenuItem_Click);
            // 
            // openParentFolderToolStripMenuItem
            // 
            this.openParentFolderToolStripMenuItem.Name = "openParentFolderToolStripMenuItem";
            this.openParentFolderToolStripMenuItem.Size = new System.Drawing.Size(354, 22);
            this.openParentFolderToolStripMenuItem.Text = "Open parent folder";
            this.openParentFolderToolStripMenuItem.Click += new System.EventHandler(this.openParentFolderToolStripMenuItem_Click);
            // 
            // removeCaseFileMenuItem
            // 
            this.removeCaseFileMenuItem.Name = "removeCaseFileMenuItem";
            this.removeCaseFileMenuItem.ShortcutKeys = System.Windows.Forms.Keys.Delete;
            this.removeCaseFileMenuItem.Size = new System.Drawing.Size(354, 22);
            this.removeCaseFileMenuItem.Text = "Remove selected files from Case";
            this.removeCaseFileMenuItem.Click += new System.EventHandler(this.removeCaseFileMenuItem_Click);
            // 
            // removeSelectedFilesAndReloadCaseFilesToolStripMenuItem
            // 
            this.removeSelectedFilesAndReloadCaseFilesToolStripMenuItem.Name = "removeSelectedFilesAndReloadCaseFilesToolStripMenuItem";
            this.removeSelectedFilesAndReloadCaseFilesToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Delete)));
            this.removeSelectedFilesAndReloadCaseFilesToolStripMenuItem.Size = new System.Drawing.Size(354, 22);
            this.removeSelectedFilesAndReloadCaseFilesToolStripMenuItem.Text = "Remove selected files and Reload Case Files";
            this.removeSelectedFilesAndReloadCaseFilesToolStripMenuItem.Click += new System.EventHandler(this.removeSelectedFilesAndReloadCaseFilesToolStripMenuItem_Click);
            // 
            // exportDataToFileDialog
            // 
            this.exportDataToFileDialog.FileName = "export.json";
            this.exportDataToFileDialog.Filter = "CSV (comma-separated values)|*.csv|JSON (CASE/UCO)|*.json|XML|*.xml|All files|*.*" +
    "";
            this.exportDataToFileDialog.Title = "Export to CASE, CSV or XML file";
            // 
            // openTextFileDialog
            // 
            this.openTextFileDialog.DefaultExt = "*.txt";
            this.openTextFileDialog.FileName = "*.txt";
            this.openTextFileDialog.Filter = "Text files|*.txt|All files|*.*";
            // 
            // browsersMenuStrip
            // 
            this.browsersMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.setAdvertismentColorToolStripMenuItem,
            this.setInternetTrackerColorToolStripMenuItem,
            this.toolStripSeparator4,
            this.collapseAllToolStripMenuItem1,
            this.collapseAllButThisToolStripMenuItem,
            this.expandAllToolStripMenuItem1,
            this.findNextToolStripMenuItem,
            this.selectParentNodeToolStripMenuItem});
            this.browsersMenuStrip.Name = "browsersMenuStrip";
            this.browsersMenuStrip.Size = new System.Drawing.Size(224, 164);
            // 
            // setAdvertismentColorToolStripMenuItem
            // 
            this.setAdvertismentColorToolStripMenuItem.Name = "setAdvertismentColorToolStripMenuItem";
            this.setAdvertismentColorToolStripMenuItem.Size = new System.Drawing.Size(223, 22);
            this.setAdvertismentColorToolStripMenuItem.Text = "Set Advertisment Color";
            this.setAdvertismentColorToolStripMenuItem.Click += new System.EventHandler(this.setAdvertismentColorToolStripMenuItem_Click);
            // 
            // setInternetTrackerColorToolStripMenuItem
            // 
            this.setInternetTrackerColorToolStripMenuItem.Name = "setInternetTrackerColorToolStripMenuItem";
            this.setInternetTrackerColorToolStripMenuItem.Size = new System.Drawing.Size(223, 22);
            this.setInternetTrackerColorToolStripMenuItem.Text = "Set Internet Tracker Color";
            this.setInternetTrackerColorToolStripMenuItem.Click += new System.EventHandler(this.setInternetTrackerColorToolStripMenuItem_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(220, 6);
            // 
            // collapseAllToolStripMenuItem1
            // 
            this.collapseAllToolStripMenuItem1.Name = "collapseAllToolStripMenuItem1";
            this.collapseAllToolStripMenuItem1.Size = new System.Drawing.Size(223, 22);
            this.collapseAllToolStripMenuItem1.Text = "Collapse All";
            this.collapseAllToolStripMenuItem1.Click += new System.EventHandler(this.collapseAllToolStripMenuItem1_Click);
            // 
            // collapseAllButThisToolStripMenuItem
            // 
            this.collapseAllButThisToolStripMenuItem.Name = "collapseAllButThisToolStripMenuItem";
            this.collapseAllButThisToolStripMenuItem.Size = new System.Drawing.Size(223, 22);
            this.collapseAllButThisToolStripMenuItem.Text = "Collapse All But Selected";
            this.collapseAllButThisToolStripMenuItem.Click += new System.EventHandler(this.collapseAllButThisToolStripMenuItem_Click);
            // 
            // expandAllToolStripMenuItem1
            // 
            this.expandAllToolStripMenuItem1.Name = "expandAllToolStripMenuItem1";
            this.expandAllToolStripMenuItem1.Size = new System.Drawing.Size(223, 22);
            this.expandAllToolStripMenuItem1.Text = "Expand All";
            this.expandAllToolStripMenuItem1.Click += new System.EventHandler(this.expandAllToolStripMenuItem1_Click);
            // 
            // findNextToolStripMenuItem
            // 
            this.findNextToolStripMenuItem.Name = "findNextToolStripMenuItem";
            this.findNextToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F3;
            this.findNextToolStripMenuItem.Size = new System.Drawing.Size(223, 22);
            this.findNextToolStripMenuItem.Text = "Find Next";
            this.findNextToolStripMenuItem.Click += new System.EventHandler(this.findNextToolStripMenuItem_Click);
            // 
            // selectParentNodeToolStripMenuItem
            // 
            this.selectParentNodeToolStripMenuItem.Name = "selectParentNodeToolStripMenuItem";
            this.selectParentNodeToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Up)));
            this.selectParentNodeToolStripMenuItem.Size = new System.Drawing.Size(223, 22);
            this.selectParentNodeToolStripMenuItem.Text = "Select Parent Node";
            this.selectParentNodeToolStripMenuItem.Click += new System.EventHandler(this.selectParentNodeToolStripMenuItem_Click);
            // 
            // stopButton
            // 
            this.stopButton.Dock = System.Windows.Forms.DockStyle.Right;
            this.stopButton.ImageAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.stopButton.Location = new System.Drawing.Point(586, 0);
            this.stopButton.Name = "stopButton";
            this.stopButton.Size = new System.Drawing.Size(52, 28);
            this.stopButton.TabIndex = 4;
            this.stopButton.Text = "Stop";
            this.stopButton.UseVisualStyleBackColor = true;
            this.stopButton.Click += new System.EventHandler(this.stopButton_Click);
            // 
            // startButton
            // 
            this.startButton.Dock = System.Windows.Forms.DockStyle.Right;
            this.startButton.Enabled = false;
            this.startButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.startButton.Location = new System.Drawing.Point(638, 0);
            this.startButton.Name = "startButton";
            this.startButton.Size = new System.Drawing.Size(52, 28);
            this.startButton.TabIndex = 2;
            this.startButton.Text = "Start";
            this.startButton.UseVisualStyleBackColor = true;
            this.startButton.Click += new System.EventHandler(this.startButton_Click);
            // 
            // splitContainer1
            // 
            this.splitContainer1.BackColor = System.Drawing.SystemColors.Control;
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 52);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.tabControl);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.casePanelBox);
            this.splitContainer1.Panel2MinSize = 5;
            this.splitContainer1.Size = new System.Drawing.Size(690, 373);
            this.splitContainer1.SplitterDistance = 548;
            this.splitContainer1.SplitterWidth = 2;
            this.splitContainer1.TabIndex = 10;
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabPageDetectedHosts);
            this.tabControl.Controls.Add(this.tabPageBrowsers);
            this.tabControl.Controls.Add(this.tabPageFiles);
            this.tabControl.Controls.Add(this.tabPageImagesFiltered);
            this.tabControl.Controls.Add(this.tabPageMessages);
            this.tabControl.Controls.Add(this.tabPageCredentials);
            this.tabControl.Controls.Add(this.tabPageVoIP);
            this.tabControl.Controls.Add(this.tabPageSessions);
            this.tabControl.Controls.Add(this.tabPageDns);
            this.tabControl.Controls.Add(this.tabPageParameters);
            this.tabControl.Controls.Add(this.tabPageKeywords);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Multiline = true;
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(548, 373);
            this.tabControl.TabIndex = 6;
            // 
            // tabPageDetectedHosts
            // 
            this.tabPageDetectedHosts.Controls.Add(this.networkHostTreeView);
            this.tabPageDetectedHosts.Controls.Add(this.hostsMasterSortingPanel);
            this.tabPageDetectedHosts.Controls.Add(this.hostsFilterPanel);
            this.tabPageDetectedHosts.Location = new System.Drawing.Point(4, 40);
            this.tabPageDetectedHosts.Name = "tabPageDetectedHosts";
            this.tabPageDetectedHosts.Size = new System.Drawing.Size(540, 329);
            this.tabPageDetectedHosts.TabIndex = 2;
            this.tabPageDetectedHosts.Text = "Hosts";
            this.tabPageDetectedHosts.UseVisualStyleBackColor = true;
            // 
            // networkHostTreeView
            // 
            this.networkHostTreeView.ContextMenuStrip = this.hostMenuStrip;
            this.networkHostTreeView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.networkHostTreeView.Location = new System.Drawing.Point(0, 56);
            this.networkHostTreeView.Name = "networkHostTreeView";
            this.networkHostTreeView.Size = new System.Drawing.Size(540, 273);
            this.networkHostTreeView.TabIndex = 0;
            this.networkHostTreeView.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.TreeView_AfterSelect);
            this.networkHostTreeView.NodeMouseClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.networkHostTreeView_NodeMouseClick);
            // 
            // hostsMasterSortingPanel
            // 
            this.hostsMasterSortingPanel.Controls.Add(this.hostsSortingPanel);
            this.hostsMasterSortingPanel.Controls.Add(this.detectedHostsTreeRebuildButton);
            this.hostsMasterSortingPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.hostsMasterSortingPanel.Location = new System.Drawing.Point(0, 28);
            this.hostsMasterSortingPanel.Name = "hostsMasterSortingPanel";
            this.hostsMasterSortingPanel.Size = new System.Drawing.Size(540, 28);
            this.hostsMasterSortingPanel.TabIndex = 5;
            // 
            // hostsSortingPanel
            // 
            this.hostsSortingPanel.Controls.Add(this.hostSortOrderComboBox);
            this.hostsSortingPanel.Controls.Add(this.hostSortingLabel);
            this.hostsSortingPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hostsSortingPanel.Location = new System.Drawing.Point(0, 0);
            this.hostsSortingPanel.Name = "hostsSortingPanel";
            this.hostsSortingPanel.Padding = new System.Windows.Forms.Padding(3);
            this.hostsSortingPanel.Size = new System.Drawing.Size(440, 28);
            this.hostsSortingPanel.TabIndex = 3;
            // 
            // hostSortOrderComboBox
            // 
            this.hostSortOrderComboBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hostSortOrderComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.hostSortOrderComboBox.FormattingEnabled = true;
            this.hostSortOrderComboBox.Items.AddRange(new object[] {
            "IP Address (ascending)",
            "MAC Address  (ascending)",
            "Hostname",
            "Sent Packets (descending)",
            "Received Packets (descending)",
            "Sent Bytes (descending)",
            "Received Bytes (descending)",
            "Number of Open TCP Ports (descending)",
            "Operating System",
            "Router Hops Distance (ascending)",
            "Latency (ascending)"});
            this.hostSortOrderComboBox.Location = new System.Drawing.Point(56, 3);
            this.hostSortOrderComboBox.Name = "hostSortOrderComboBox";
            this.hostSortOrderComboBox.Size = new System.Drawing.Size(381, 21);
            this.hostSortOrderComboBox.TabIndex = 5;
            this.hostSortOrderComboBox.SelectedIndexChanged += new System.EventHandler(this.hostSortOrderComboBox_SelectedIndexChanged);
            // 
            // hostSortingLabel
            // 
            this.hostSortingLabel.AutoSize = true;
            this.hostSortingLabel.Dock = System.Windows.Forms.DockStyle.Left;
            this.hostSortingLabel.Location = new System.Drawing.Point(3, 3);
            this.hostSortingLabel.Margin = new System.Windows.Forms.Padding(3);
            this.hostSortingLabel.Name = "hostSortingLabel";
            this.hostSortingLabel.Padding = new System.Windows.Forms.Padding(3);
            this.hostSortingLabel.Size = new System.Drawing.Size(53, 19);
            this.hostSortingLabel.TabIndex = 3;
            this.hostSortingLabel.Text = "Sort on: ";
            // 
            // detectedHostsTreeRebuildButton
            // 
            this.detectedHostsTreeRebuildButton.Dock = System.Windows.Forms.DockStyle.Right;
            this.detectedHostsTreeRebuildButton.Location = new System.Drawing.Point(440, 0);
            this.detectedHostsTreeRebuildButton.Name = "detectedHostsTreeRebuildButton";
            this.detectedHostsTreeRebuildButton.Size = new System.Drawing.Size(100, 28);
            this.detectedHostsTreeRebuildButton.TabIndex = 6;
            this.detectedHostsTreeRebuildButton.Text = "Update";
            this.detectedHostsTreeRebuildButton.UseVisualStyleBackColor = true;
            this.detectedHostsTreeRebuildButton.Click += new System.EventHandler(this.RebuildHostsTree);
            // 
            // hostsFilterPanel
            // 
            this.hostsFilterPanel.Controls.Add(this.hostsFilterInnerPanel);
            this.hostsFilterPanel.Controls.Add(this.hostsFilterClearButton);
            this.hostsFilterPanel.Controls.Add(this.hostsFilterButton);
            this.hostsFilterPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.hostsFilterPanel.Location = new System.Drawing.Point(0, 0);
            this.hostsFilterPanel.Name = "hostsFilterPanel";
            this.hostsFilterPanel.Size = new System.Drawing.Size(540, 28);
            this.hostsFilterPanel.TabIndex = 4;
            // 
            // hostsFilterInnerPanel
            // 
            this.hostsFilterInnerPanel.Controls.Add(this.hostsFilterTextBox);
            this.hostsFilterInnerPanel.Controls.Add(this.hostsFilterComboBox);
            this.hostsFilterInnerPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hostsFilterInnerPanel.Location = new System.Drawing.Point(0, 0);
            this.hostsFilterInnerPanel.Name = "hostsFilterInnerPanel";
            this.hostsFilterInnerPanel.Padding = new System.Windows.Forms.Padding(0, 3, 3, 3);
            this.hostsFilterInnerPanel.Size = new System.Drawing.Size(440, 28);
            this.hostsFilterInnerPanel.TabIndex = 0;
            // 
            // hostsFilterTextBox
            // 
            this.hostsFilterTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hostsFilterTextBox.Location = new System.Drawing.Point(0, 3);
            this.hostsFilterTextBox.Name = "hostsFilterTextBox";
            this.hostsFilterTextBox.Size = new System.Drawing.Size(361, 20);
            this.hostsFilterTextBox.TabIndex = 1;
            this.hostsFilterTextBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.hostsFilterTextBox_KeyDown);
            // 
            // hostsFilterComboBox
            // 
            this.hostsFilterComboBox.Dock = System.Windows.Forms.DockStyle.Right;
            this.hostsFilterComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.hostsFilterComboBox.FormattingEnabled = true;
            this.hostsFilterComboBox.Items.AddRange(new object[] {
            "String",
            "RegEx",
            "CIDR"});
            this.hostsFilterComboBox.Location = new System.Drawing.Point(361, 3);
            this.hostsFilterComboBox.Name = "hostsFilterComboBox";
            this.hostsFilterComboBox.Size = new System.Drawing.Size(76, 21);
            this.hostsFilterComboBox.TabIndex = 2;
            // 
            // hostsFilterClearButton
            // 
            this.hostsFilterClearButton.Dock = System.Windows.Forms.DockStyle.Right;
            this.hostsFilterClearButton.Location = new System.Drawing.Point(440, 0);
            this.hostsFilterClearButton.Name = "hostsFilterClearButton";
            this.hostsFilterClearButton.Size = new System.Drawing.Size(50, 28);
            this.hostsFilterClearButton.TabIndex = 3;
            this.hostsFilterClearButton.Text = "Clear";
            this.hostsFilterClearButton.UseVisualStyleBackColor = true;
            this.hostsFilterClearButton.Click += new System.EventHandler(this.hostsFilterClearButton_Click);
            // 
            // hostsFilterButton
            // 
            this.hostsFilterButton.Dock = System.Windows.Forms.DockStyle.Right;
            this.hostsFilterButton.Location = new System.Drawing.Point(490, 0);
            this.hostsFilterButton.Name = "hostsFilterButton";
            this.hostsFilterButton.Size = new System.Drawing.Size(50, 28);
            this.hostsFilterButton.TabIndex = 4;
            this.hostsFilterButton.Text = "Apply";
            this.hostsFilterButton.UseVisualStyleBackColor = true;
            this.hostsFilterButton.Click += new System.EventHandler(this.hostsFilterButton_Click);
            // 
            // tabPageBrowsers
            // 
            this.tabPageBrowsers.Controls.Add(this.browsersSplitContainer);
            this.tabPageBrowsers.Controls.Add(this.panel4);
            this.tabPageBrowsers.Location = new System.Drawing.Point(4, 40);
            this.tabPageBrowsers.Name = "tabPageBrowsers";
            this.tabPageBrowsers.Size = new System.Drawing.Size(540, 329);
            this.tabPageBrowsers.TabIndex = 13;
            this.tabPageBrowsers.Text = "Browsers";
            this.tabPageBrowsers.UseVisualStyleBackColor = true;
            // 
            // browsersSplitContainer
            // 
            this.browsersSplitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.browsersSplitContainer.Location = new System.Drawing.Point(0, 28);
            this.browsersSplitContainer.Name = "browsersSplitContainer";
            // 
            // browsersSplitContainer.Panel1
            // 
            this.browsersSplitContainer.Panel1.Controls.Add(this.httpTransactionTreeView);
            // 
            // browsersSplitContainer.Panel2
            // 
            this.browsersSplitContainer.Panel2.Controls.Add(this.httpTransactionPropertyGrid);
            this.browsersSplitContainer.Size = new System.Drawing.Size(540, 301);
            this.browsersSplitContainer.SplitterDistance = 387;
            this.browsersSplitContainer.TabIndex = 4;
            // 
            // httpTransactionTreeView
            // 
            this.httpTransactionTreeView.ContextMenuStrip = this.browsersMenuStrip;
            this.httpTransactionTreeView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.httpTransactionTreeView.HideSelection = false;
            this.httpTransactionTreeView.Location = new System.Drawing.Point(0, 0);
            this.httpTransactionTreeView.Name = "httpTransactionTreeView";
            treeNode1.Name = "Node0";
            treeNode1.Text = "Web browsing tree view is only available in NetworkMiner Professional";
            this.httpTransactionTreeView.Nodes.AddRange(new System.Windows.Forms.TreeNode[] {
            treeNode1});
            this.httpTransactionTreeView.Size = new System.Drawing.Size(387, 301);
            this.httpTransactionTreeView.TabIndex = 0;
            this.httpTransactionTreeView.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.httpTransactionTreeView_AfterSelect);
            this.httpTransactionTreeView.NodeMouseClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.httpTransactionTreeView_NodeMouseClick);
            this.httpTransactionTreeView.KeyDown += new System.Windows.Forms.KeyEventHandler(this.httpTransactionTreeView_KeyDown);
            // 
            // httpTransactionPropertyGrid
            // 
            this.httpTransactionPropertyGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.httpTransactionPropertyGrid.LineColor = System.Drawing.SystemColors.ControlDark;
            this.httpTransactionPropertyGrid.Location = new System.Drawing.Point(0, 0);
            this.httpTransactionPropertyGrid.Name = "httpTransactionPropertyGrid";
            this.httpTransactionPropertyGrid.Size = new System.Drawing.Size(149, 301);
            this.httpTransactionPropertyGrid.TabIndex = 3;
            this.httpTransactionPropertyGrid.ToolbarVisible = false;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.panel7);
            this.panel4.Controls.Add(this.findHttpTransactionButton);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel4.Location = new System.Drawing.Point(0, 0);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(540, 28);
            this.panel4.TabIndex = 1;
            // 
            // panel7
            // 
            this.panel7.Controls.Add(this.findHttpTransactionTextBox);
            this.panel7.Controls.Add(this.findHttpTransactionCaseSensitiveCheckBox);
            this.panel7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel7.Location = new System.Drawing.Point(0, 0);
            this.panel7.Name = "panel7";
            this.panel7.Padding = new System.Windows.Forms.Padding(3);
            this.panel7.Size = new System.Drawing.Size(465, 28);
            this.panel7.TabIndex = 1;
            // 
            // findHttpTransactionTextBox
            // 
            this.findHttpTransactionTextBox.AccessibleDescription = "Search form";
            this.findHttpTransactionTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.findHttpTransactionTextBox.Location = new System.Drawing.Point(3, 3);
            this.findHttpTransactionTextBox.Name = "findHttpTransactionTextBox";
            this.findHttpTransactionTextBox.Size = new System.Drawing.Size(360, 20);
            this.findHttpTransactionTextBox.TabIndex = 3;
            this.findHttpTransactionTextBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.findHttpTransactionTextBox_KeyDown);
            // 
            // findHttpTransactionCaseSensitiveCheckBox
            // 
            this.findHttpTransactionCaseSensitiveCheckBox.AutoSize = true;
            this.findHttpTransactionCaseSensitiveCheckBox.Dock = System.Windows.Forms.DockStyle.Right;
            this.findHttpTransactionCaseSensitiveCheckBox.Location = new System.Drawing.Point(363, 3);
            this.findHttpTransactionCaseSensitiveCheckBox.Name = "findHttpTransactionCaseSensitiveCheckBox";
            this.findHttpTransactionCaseSensitiveCheckBox.Padding = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.findHttpTransactionCaseSensitiveCheckBox.Size = new System.Drawing.Size(99, 22);
            this.findHttpTransactionCaseSensitiveCheckBox.TabIndex = 1;
            this.findHttpTransactionCaseSensitiveCheckBox.Text = "Case Sensitive";
            this.findHttpTransactionCaseSensitiveCheckBox.UseVisualStyleBackColor = true;
            // 
            // findHttpTransactionButton
            // 
            this.findHttpTransactionButton.Dock = System.Windows.Forms.DockStyle.Right;
            this.findHttpTransactionButton.Location = new System.Drawing.Point(465, 0);
            this.findHttpTransactionButton.Name = "findHttpTransactionButton";
            this.findHttpTransactionButton.Size = new System.Drawing.Size(75, 28);
            this.findHttpTransactionButton.TabIndex = 2;
            this.findHttpTransactionButton.Text = "Find";
            this.findHttpTransactionButton.UseVisualStyleBackColor = true;
            this.findHttpTransactionButton.Click += new System.EventHandler(this.findHttpTransactionButton_Click);
            // 
            // tabPageFiles
            // 
            this.tabPageFiles.Controls.Add(this.filesListView);
            this.tabPageFiles.Controls.Add(this.filesListViewFilterControl);
            this.tabPageFiles.Location = new System.Drawing.Point(4, 40);
            this.tabPageFiles.Name = "tabPageFiles";
            this.tabPageFiles.Size = new System.Drawing.Size(540, 329);
            this.tabPageFiles.TabIndex = 5;
            this.tabPageFiles.Text = "Files";
            this.tabPageFiles.UseVisualStyleBackColor = true;
            // 
            // filesListView
            // 
            this.filesListView.Activation = System.Windows.Forms.ItemActivation.OneClick;
            this.filesListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.reconstructedFileInitialFrameNumber,
            this.filenameHeader,
            this.extensionHeader,
            this.fileSizeHeader,
            this.sourceHostHeader,
            this.sourcePortHeader,
            this.destinationHostHeader,
            this.destinationPortHeader,
            this.protocolHeader,
            this.reconstructedFileTimestampColumnHeader,
            this.reconstructedFilePathHeader,
            this.detailsHeader});
            this.filesListView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.filesListView.FullRowSelect = true;
            this.filesListView.HideSelection = false;
            this.filesListView.Location = new System.Drawing.Point(0, 28);
            this.filesListView.MultiSelect = false;
            this.filesListView.Name = "filesListView";
            this.filesListView.ShowItemToolTips = true;
            this.filesListView.Size = new System.Drawing.Size(540, 301);
            this.filesListView.TabIndex = 1;
            this.filesListView.UseCompatibleStateImageBehavior = false;
            this.filesListView.View = System.Windows.Forms.View.Details;
            this.filesListView.ColumnClick += new System.Windows.Forms.ColumnClickEventHandler(this.ListViewColumnClick);
            this.filesListView.ItemDrag += new System.Windows.Forms.ItemDragEventHandler(this.ListView_DragDropOnItemDrag);
            this.filesListView.SelectedIndexChanged += new System.EventHandler(this.filesListView_SelectedIndexChanged);
            this.filesListView.DoubleClick += new System.EventHandler(this.ShowFileDetails);
            this.filesListView.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ListView_KeyDown_Handler);
            // 
            // reconstructedFileInitialFrameNumber
            // 
            this.reconstructedFileInitialFrameNumber.Text = "Frame nr.";
            // 
            // filenameHeader
            // 
            this.filenameHeader.Text = "Filename";
            // 
            // extensionHeader
            // 
            this.extensionHeader.Text = "Extension";
            // 
            // fileSizeHeader
            // 
            this.fileSizeHeader.Text = "Size";
            this.fileSizeHeader.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // sourceHostHeader
            // 
            this.sourceHostHeader.Text = "Source host";
            // 
            // sourcePortHeader
            // 
            this.sourcePortHeader.Text = "S. port";
            // 
            // destinationHostHeader
            // 
            this.destinationHostHeader.Text = "Destination host";
            // 
            // destinationPortHeader
            // 
            this.destinationPortHeader.Text = "D. port";
            // 
            // protocolHeader
            // 
            this.protocolHeader.Text = "Protocol";
            // 
            // reconstructedFileTimestampColumnHeader
            // 
            this.reconstructedFileTimestampColumnHeader.Text = "Timestamp";
            // 
            // reconstructedFilePathHeader
            // 
            this.reconstructedFilePathHeader.Text = "Reconstructed file path";
            // 
            // detailsHeader
            // 
            this.detailsHeader.Text = "Details";
            // 
            // filesListViewFilterControl
            // 
            this.filesListViewFilterControl.AutoSize = true;
            this.filesListViewFilterControl.Dock = System.Windows.Forms.DockStyle.Top;
            this.filesListViewFilterControl.Location = new System.Drawing.Point(0, 0);
            this.filesListViewFilterControl.MinimumSize = new System.Drawing.Size(150, 28);
            this.filesListViewFilterControl.Name = "filesListViewFilterControl";
            this.filesListViewFilterControl.Size = new System.Drawing.Size(540, 28);
            this.filesListViewFilterControl.TabIndex = 2;
            // 
            // tabPageImagesFiltered
            // 
            this.tabPageImagesFiltered.Controls.Add(this.imagesFilteredListView);
            this.tabPageImagesFiltered.Controls.Add(this.imagesFilterPanel);
            this.tabPageImagesFiltered.Location = new System.Drawing.Point(4, 40);
            this.tabPageImagesFiltered.Name = "tabPageImagesFiltered";
            this.tabPageImagesFiltered.Size = new System.Drawing.Size(540, 329);
            this.tabPageImagesFiltered.TabIndex = 15;
            this.tabPageImagesFiltered.Text = "Images";
            this.tabPageImagesFiltered.UseVisualStyleBackColor = true;
            // 
            // imagesFilteredListView
            // 
            this.imagesFilteredListView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.imagesFilteredListView.HideSelection = false;
            this.imagesFilteredListView.Location = new System.Drawing.Point(0, 28);
            this.imagesFilteredListView.Name = "imagesFilteredListView";
            this.imagesFilteredListView.Size = new System.Drawing.Size(540, 301);
            this.imagesFilteredListView.TabIndex = 7;
            this.imagesFilteredListView.UseCompatibleStateImageBehavior = false;
            this.imagesFilteredListView.ItemDrag += new System.Windows.Forms.ItemDragEventHandler(this.ListView_DragDropOnItemDrag);
            this.imagesFilteredListView.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.imagesFilteredListView_MouseDoubleClick);
            // 
            // imagesFilterPanel
            // 
            this.imagesFilterPanel.Controls.Add(this.imagesFilterInnerPanel);
            this.imagesFilterPanel.Controls.Add(this.imagesClearButton);
            this.imagesFilterPanel.Controls.Add(this.imagesApplyButton);
            this.imagesFilterPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.imagesFilterPanel.Location = new System.Drawing.Point(0, 0);
            this.imagesFilterPanel.Name = "imagesFilterPanel";
            this.imagesFilterPanel.Size = new System.Drawing.Size(540, 28);
            this.imagesFilterPanel.TabIndex = 8;
            // 
            // imagesFilterInnerPanel
            // 
            this.imagesFilterInnerPanel.Controls.Add(this.imagesFilenameKeywordTextBox);
            this.imagesFilterInnerPanel.Controls.Add(this.minPixelCountLabel);
            this.imagesFilterInnerPanel.Controls.Add(this.imageMinPixelCountNumericUpDown);
            this.imagesFilterInnerPanel.Controls.Add(this.imageIconSizeLabel);
            this.imagesFilterInnerPanel.Controls.Add(this.imageIconSizeComboBox);
            this.imagesFilterInnerPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.imagesFilterInnerPanel.Location = new System.Drawing.Point(0, 0);
            this.imagesFilterInnerPanel.Name = "imagesFilterInnerPanel";
            this.imagesFilterInnerPanel.Padding = new System.Windows.Forms.Padding(0, 3, 3, 3);
            this.imagesFilterInnerPanel.Size = new System.Drawing.Size(440, 28);
            this.imagesFilterInnerPanel.TabIndex = 2;
            // 
            // imagesFilenameKeywordTextBox
            // 
            this.imagesFilenameKeywordTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.imagesFilenameKeywordTextBox.Location = new System.Drawing.Point(0, 3);
            this.imagesFilenameKeywordTextBox.Name = "imagesFilenameKeywordTextBox";
            this.imagesFilenameKeywordTextBox.Size = new System.Drawing.Size(167, 20);
            this.imagesFilenameKeywordTextBox.TabIndex = 0;
            this.imagesFilenameKeywordTextBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.imagesFilterUpdateOnEnter);
            // 
            // minPixelCountLabel
            // 
            this.minPixelCountLabel.AutoSize = true;
            this.minPixelCountLabel.Dock = System.Windows.Forms.DockStyle.Right;
            this.minPixelCountLabel.Location = new System.Drawing.Point(167, 3);
            this.minPixelCountLabel.Name = "minPixelCountLabel";
            this.minPixelCountLabel.Padding = new System.Windows.Forms.Padding(3);
            this.minPixelCountLabel.Size = new System.Drawing.Size(62, 19);
            this.minPixelCountLabel.TabIndex = 2;
            this.minPixelCountLabel.Text = "Min pixels:";
            // 
            // imageMinPixelCountNumericUpDown
            // 
            this.imageMinPixelCountNumericUpDown.Dock = System.Windows.Forms.DockStyle.Right;
            this.imageMinPixelCountNumericUpDown.Location = new System.Drawing.Point(229, 3);
            this.imageMinPixelCountNumericUpDown.Maximum = new decimal(new int[] {
            9999999,
            0,
            0,
            0});
            this.imageMinPixelCountNumericUpDown.Name = "imageMinPixelCountNumericUpDown";
            this.imageMinPixelCountNumericUpDown.Size = new System.Drawing.Size(69, 20);
            this.imageMinPixelCountNumericUpDown.TabIndex = 1;
            this.imageMinPixelCountNumericUpDown.KeyDown += new System.Windows.Forms.KeyEventHandler(this.imagesFilterUpdateOnEnter);
            // 
            // imageIconSizeLabel
            // 
            this.imageIconSizeLabel.AutoSize = true;
            this.imageIconSizeLabel.Dock = System.Windows.Forms.DockStyle.Right;
            this.imageIconSizeLabel.Location = new System.Drawing.Point(298, 3);
            this.imageIconSizeLabel.Name = "imageIconSizeLabel";
            this.imageIconSizeLabel.Padding = new System.Windows.Forms.Padding(3);
            this.imageIconSizeLabel.Size = new System.Drawing.Size(58, 19);
            this.imageIconSizeLabel.TabIndex = 10;
            this.imageIconSizeLabel.Text = "Icon size:";
            // 
            // imageIconSizeComboBox
            // 
            this.imageIconSizeComboBox.Dock = System.Windows.Forms.DockStyle.Right;
            this.imageIconSizeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.imageIconSizeComboBox.FormattingEnabled = true;
            this.imageIconSizeComboBox.Items.AddRange(new object[] {
            "Small",
            "Medium",
            "Large",
            "Extra Large"});
            this.imageIconSizeComboBox.Location = new System.Drawing.Point(356, 3);
            this.imageIconSizeComboBox.Name = "imageIconSizeComboBox";
            this.imageIconSizeComboBox.Size = new System.Drawing.Size(81, 21);
            this.imageIconSizeComboBox.TabIndex = 2;
            this.imageIconSizeComboBox.SelectedIndexChanged += new System.EventHandler(this.imageIconSizeComboBox_SelectedIndexChanged);
            // 
            // imagesClearButton
            // 
            this.imagesClearButton.Dock = System.Windows.Forms.DockStyle.Right;
            this.imagesClearButton.Location = new System.Drawing.Point(440, 0);
            this.imagesClearButton.Name = "imagesClearButton";
            this.imagesClearButton.Size = new System.Drawing.Size(50, 28);
            this.imagesClearButton.TabIndex = 3;
            this.imagesClearButton.Text = "Clear";
            this.imagesClearButton.UseVisualStyleBackColor = true;
            this.imagesClearButton.Click += new System.EventHandler(this.imagesClearButton_Click);
            // 
            // imagesApplyButton
            // 
            this.imagesApplyButton.Dock = System.Windows.Forms.DockStyle.Right;
            this.imagesApplyButton.Location = new System.Drawing.Point(490, 0);
            this.imagesApplyButton.Name = "imagesApplyButton";
            this.imagesApplyButton.Size = new System.Drawing.Size(50, 28);
            this.imagesApplyButton.TabIndex = 4;
            this.imagesApplyButton.Text = "Apply";
            this.imagesApplyButton.UseVisualStyleBackColor = true;
            this.imagesApplyButton.Click += new System.EventHandler(this.imagesFilteredUpdateButton_Click);
            // 
            // tabPageMessages
            // 
            this.tabPageMessages.Controls.Add(this.messagesSplitContainer);
            this.tabPageMessages.Location = new System.Drawing.Point(4, 40);
            this.tabPageMessages.Name = "tabPageMessages";
            this.tabPageMessages.Size = new System.Drawing.Size(540, 329);
            this.tabPageMessages.TabIndex = 12;
            this.tabPageMessages.Text = "Messages";
            this.tabPageMessages.UseVisualStyleBackColor = true;
            // 
            // messagesSplitContainer
            // 
            this.messagesSplitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.messagesSplitContainer.Location = new System.Drawing.Point(0, 0);
            this.messagesSplitContainer.Name = "messagesSplitContainer";
            // 
            // messagesSplitContainer.Panel1
            // 
            this.messagesSplitContainer.Panel1.Controls.Add(this.messagesListView);
            this.messagesSplitContainer.Panel1.Controls.Add(this.messagesListViewFilterControl);
            // 
            // messagesSplitContainer.Panel2
            // 
            this.messagesSplitContainer.Panel2.Controls.Add(this.splitContainer3);
            this.messagesSplitContainer.Size = new System.Drawing.Size(540, 329);
            this.messagesSplitContainer.SplitterDistance = 412;
            this.messagesSplitContainer.TabIndex = 2;
            // 
            // messagesListView
            // 
            this.messagesListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.messageFrameColumnHeader,
            this.messageSourceHostColumnHeader,
            this.messageDestinationHostColumnHeader,
            this.messageFromColumnHeader,
            this.messageToColumnHeader,
            this.messageSubjectColumnHeader,
            this.messageProtocolColumnHeader,
            this.messageTimestampColumnHeader,
            this.messageSizeColumnHeader});
            this.messagesListView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.messagesListView.FullRowSelect = true;
            this.messagesListView.HideSelection = false;
            this.messagesListView.Location = new System.Drawing.Point(0, 28);
            this.messagesListView.MultiSelect = false;
            this.messagesListView.Name = "messagesListView";
            this.messagesListView.ShowItemToolTips = true;
            this.messagesListView.Size = new System.Drawing.Size(412, 301);
            this.messagesListView.TabIndex = 0;
            this.messagesListView.UseCompatibleStateImageBehavior = false;
            this.messagesListView.View = System.Windows.Forms.View.Details;
            this.messagesListView.ColumnClick += new System.Windows.Forms.ColumnClickEventHandler(this.ListViewColumnClick);
            this.messagesListView.ItemSelectionChanged += new System.Windows.Forms.ListViewItemSelectionChangedEventHandler(this.messagesListView_ItemSelectionChanged);
            this.messagesListView.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ListView_KeyDown_Handler);
            // 
            // messageFrameColumnHeader
            // 
            this.messageFrameColumnHeader.Text = "Frame nr.";
            // 
            // messageSourceHostColumnHeader
            // 
            this.messageSourceHostColumnHeader.Text = "Source host";
            // 
            // messageDestinationHostColumnHeader
            // 
            this.messageDestinationHostColumnHeader.Text = "Destination host";
            // 
            // messageFromColumnHeader
            // 
            this.messageFromColumnHeader.Text = "From";
            // 
            // messageToColumnHeader
            // 
            this.messageToColumnHeader.Text = "To";
            // 
            // messageSubjectColumnHeader
            // 
            this.messageSubjectColumnHeader.Text = "Subject";
            this.messageSubjectColumnHeader.Width = 120;
            // 
            // messageProtocolColumnHeader
            // 
            this.messageProtocolColumnHeader.Text = "Protocol";
            // 
            // messageTimestampColumnHeader
            // 
            this.messageTimestampColumnHeader.Text = "Timestamp";
            // 
            // messageSizeColumnHeader
            // 
            this.messageSizeColumnHeader.Text = "Size";
            // 
            // messagesListViewFilterControl
            // 
            this.messagesListViewFilterControl.AutoSize = true;
            this.messagesListViewFilterControl.Dock = System.Windows.Forms.DockStyle.Top;
            this.messagesListViewFilterControl.Location = new System.Drawing.Point(0, 0);
            this.messagesListViewFilterControl.MinimumSize = new System.Drawing.Size(150, 28);
            this.messagesListViewFilterControl.Name = "messagesListViewFilterControl";
            this.messagesListViewFilterControl.Size = new System.Drawing.Size(412, 28);
            this.messagesListViewFilterControl.TabIndex = 2;
            // 
            // splitContainer3
            // 
            this.splitContainer3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer3.Location = new System.Drawing.Point(0, 0);
            this.splitContainer3.Name = "splitContainer3";
            this.splitContainer3.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer3.Panel1
            // 
            this.splitContainer3.Panel1.Controls.Add(this.messageAttributeListView);
            // 
            // splitContainer3.Panel2
            // 
            this.splitContainer3.Panel2.Controls.Add(this.splitContainer4);
            this.splitContainer3.Panel2.Controls.Add(this.messageEncodingComboBox);
            this.splitContainer3.Size = new System.Drawing.Size(124, 329);
            this.splitContainer3.SplitterDistance = 49;
            this.splitContainer3.SplitterWidth = 2;
            this.splitContainer3.TabIndex = 2;
            // 
            // messageAttributeListView
            // 
            this.messageAttributeListView.BackColor = System.Drawing.SystemColors.Control;
            this.messageAttributeListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.attributeNameColumnHeader,
            this.attributeValueColumnHeader});
            this.messageAttributeListView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.messageAttributeListView.FullRowSelect = true;
            this.messageAttributeListView.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.messageAttributeListView.HideSelection = false;
            this.messageAttributeListView.Location = new System.Drawing.Point(0, 0);
            this.messageAttributeListView.Name = "messageAttributeListView";
            this.messageAttributeListView.ShowItemToolTips = true;
            this.messageAttributeListView.Size = new System.Drawing.Size(124, 49);
            this.messageAttributeListView.TabIndex = 0;
            this.messageAttributeListView.UseCompatibleStateImageBehavior = false;
            this.messageAttributeListView.View = System.Windows.Forms.View.Details;
            this.messageAttributeListView.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ListView_KeyDown_Handler);
            // 
            // attributeNameColumnHeader
            // 
            this.attributeNameColumnHeader.Text = "Attribute";
            this.attributeNameColumnHeader.Width = 100;
            // 
            // attributeValueColumnHeader
            // 
            this.attributeValueColumnHeader.Text = "Value";
            this.attributeValueColumnHeader.Width = 300;
            // 
            // splitContainer4
            // 
            this.splitContainer4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer4.Location = new System.Drawing.Point(0, 21);
            this.splitContainer4.Name = "splitContainer4";
            this.splitContainer4.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer4.Panel1
            // 
            this.splitContainer4.Panel1.Controls.Add(this.messageTextBox);
            // 
            // splitContainer4.Panel2
            // 
            this.splitContainer4.Panel2.Controls.Add(this.messageAttachmentListView);
            this.splitContainer4.Size = new System.Drawing.Size(124, 257);
            this.splitContainer4.SplitterDistance = 148;
            this.splitContainer4.SplitterWidth = 2;
            this.splitContainer4.TabIndex = 3;
            // 
            // messageTextBox
            // 
            this.messageTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.messageTextBox.Location = new System.Drawing.Point(0, 0);
            this.messageTextBox.Multiline = true;
            this.messageTextBox.Name = "messageTextBox";
            this.messageTextBox.ReadOnly = true;
            this.messageTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.messageTextBox.Size = new System.Drawing.Size(124, 148);
            this.messageTextBox.TabIndex = 0;
            // 
            // messageAttachmentListView
            // 
            this.messageAttachmentListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2});
            this.messageAttachmentListView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.messageAttachmentListView.FullRowSelect = true;
            this.messageAttachmentListView.HideSelection = false;
            this.messageAttachmentListView.Location = new System.Drawing.Point(0, 0);
            this.messageAttachmentListView.MultiSelect = false;
            this.messageAttachmentListView.Name = "messageAttachmentListView";
            this.messageAttachmentListView.ShowItemToolTips = true;
            this.messageAttachmentListView.Size = new System.Drawing.Size(124, 107);
            this.messageAttachmentListView.TabIndex = 2;
            this.messageAttachmentListView.UseCompatibleStateImageBehavior = false;
            this.messageAttachmentListView.View = System.Windows.Forms.View.Details;
            this.messageAttachmentListView.ItemDrag += new System.Windows.Forms.ItemDragEventHandler(this.ListView_DragDropOnItemDrag);
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Attachement";
            this.columnHeader1.Width = 150;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Size";
            this.columnHeader2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.columnHeader2.Width = 100;
            // 
            // messageEncodingComboBox
            // 
            this.messageEncodingComboBox.Dock = System.Windows.Forms.DockStyle.Top;
            this.messageEncodingComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.messageEncodingComboBox.FormattingEnabled = true;
            this.messageEncodingComboBox.Location = new System.Drawing.Point(0, 0);
            this.messageEncodingComboBox.Name = "messageEncodingComboBox";
            this.messageEncodingComboBox.Size = new System.Drawing.Size(124, 21);
            this.messageEncodingComboBox.TabIndex = 1;
            this.messageEncodingComboBox.SelectedIndexChanged += new System.EventHandler(this.messageEncodingComboBox_SelectedIndexChanged);
            // 
            // tabPageCredentials
            // 
            this.tabPageCredentials.Controls.Add(this.credentialsListView);
            this.tabPageCredentials.Controls.Add(this.credentialsListViewFilterControl);
            this.tabPageCredentials.Controls.Add(this.credentialsCheckBoxPanel);
            this.tabPageCredentials.Location = new System.Drawing.Point(4, 40);
            this.tabPageCredentials.Name = "tabPageCredentials";
            this.tabPageCredentials.Size = new System.Drawing.Size(540, 329);
            this.tabPageCredentials.TabIndex = 7;
            this.tabPageCredentials.Text = "Credentials";
            this.tabPageCredentials.UseVisualStyleBackColor = true;
            // 
            // credentialsListView
            // 
            this.credentialsListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.loggedInClientHeader,
            this.serverHostHeader,
            this.protocolStringHeader,
            this.usernameHeader,
            this.passwordHeader,
            this.validHeader,
            this.firstLogin});
            this.credentialsListView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.credentialsListView.FullRowSelect = true;
            this.credentialsListView.HideSelection = false;
            this.credentialsListView.Location = new System.Drawing.Point(0, 56);
            this.credentialsListView.Name = "credentialsListView";
            this.credentialsListView.ShowItemToolTips = true;
            this.credentialsListView.Size = new System.Drawing.Size(540, 273);
            this.credentialsListView.TabIndex = 0;
            this.credentialsListView.UseCompatibleStateImageBehavior = false;
            this.credentialsListView.View = System.Windows.Forms.View.Details;
            this.credentialsListView.ColumnClick += new System.Windows.Forms.ColumnClickEventHandler(this.ListViewColumnClick);
            this.credentialsListView.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ListView_KeyDown_Handler);
            // 
            // loggedInClientHeader
            // 
            this.loggedInClientHeader.Text = "Client";
            // 
            // serverHostHeader
            // 
            this.serverHostHeader.Text = "Server";
            // 
            // protocolStringHeader
            // 
            this.protocolStringHeader.Text = "Protocol";
            // 
            // usernameHeader
            // 
            this.usernameHeader.Text = "Username";
            // 
            // passwordHeader
            // 
            this.passwordHeader.Text = "Password";
            // 
            // validHeader
            // 
            this.validHeader.Text = "Valid login";
            // 
            // firstLogin
            // 
            this.firstLogin.Text = "First Login";
            // 
            // credentialsListViewFilterControl
            // 
            this.credentialsListViewFilterControl.AutoSize = true;
            this.credentialsListViewFilterControl.Dock = System.Windows.Forms.DockStyle.Top;
            this.credentialsListViewFilterControl.Location = new System.Drawing.Point(0, 28);
            this.credentialsListViewFilterControl.MinimumSize = new System.Drawing.Size(150, 28);
            this.credentialsListViewFilterControl.Name = "credentialsListViewFilterControl";
            this.credentialsListViewFilterControl.Size = new System.Drawing.Size(540, 28);
            this.credentialsListViewFilterControl.TabIndex = 5;
            // 
            // credentialsCheckBoxPanel
            // 
            this.credentialsCheckBoxPanel.Controls.Add(this.maskPasswordsCheckBox);
            this.credentialsCheckBoxPanel.Controls.Add(this.includeNtlmSspCheckBox);
            this.credentialsCheckBoxPanel.Controls.Add(this.includeCookiesCheckBox);
            this.credentialsCheckBoxPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.credentialsCheckBoxPanel.Location = new System.Drawing.Point(0, 0);
            this.credentialsCheckBoxPanel.Name = "credentialsCheckBoxPanel";
            this.credentialsCheckBoxPanel.Padding = new System.Windows.Forms.Padding(6);
            this.credentialsCheckBoxPanel.Size = new System.Drawing.Size(540, 28);
            this.credentialsCheckBoxPanel.TabIndex = 4;
            // 
            // maskPasswordsCheckBox
            // 
            this.maskPasswordsCheckBox.AutoSize = true;
            this.maskPasswordsCheckBox.Dock = System.Windows.Forms.DockStyle.Left;
            this.maskPasswordsCheckBox.Location = new System.Drawing.Point(302, 6);
            this.maskPasswordsCheckBox.Name = "maskPasswordsCheckBox";
            this.maskPasswordsCheckBox.Size = new System.Drawing.Size(106, 16);
            this.maskPasswordsCheckBox.TabIndex = 3;
            this.maskPasswordsCheckBox.Text = "Mask Passwords";
            this.maskPasswordsCheckBox.UseVisualStyleBackColor = true;
            this.maskPasswordsCheckBox.CheckedChanged += new System.EventHandler(this.credentialsSettingsCheckBox_Click);
            // 
            // includeNtlmSspCheckBox
            // 
            this.includeNtlmSspCheckBox.AutoSize = true;
            this.includeNtlmSspCheckBox.Checked = true;
            this.includeNtlmSspCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.includeNtlmSspCheckBox.Dock = System.Windows.Forms.DockStyle.Left;
            this.includeNtlmSspCheckBox.Location = new System.Drawing.Point(108, 6);
            this.includeNtlmSspCheckBox.Name = "includeNtlmSspCheckBox";
            this.includeNtlmSspCheckBox.Size = new System.Drawing.Size(194, 16);
            this.includeNtlmSspCheckBox.TabIndex = 2;
            this.includeNtlmSspCheckBox.Text = "Include NTLM challenge-responses";
            this.includeNtlmSspCheckBox.UseVisualStyleBackColor = true;
            this.includeNtlmSspCheckBox.CheckedChanged += new System.EventHandler(this.credentialsSettingsCheckBox_Click);
            // 
            // includeCookiesCheckBox
            // 
            this.includeCookiesCheckBox.AutoSize = true;
            this.includeCookiesCheckBox.Checked = true;
            this.includeCookiesCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.includeCookiesCheckBox.Dock = System.Windows.Forms.DockStyle.Left;
            this.includeCookiesCheckBox.Location = new System.Drawing.Point(6, 6);
            this.includeCookiesCheckBox.Name = "includeCookiesCheckBox";
            this.includeCookiesCheckBox.Size = new System.Drawing.Size(102, 16);
            this.includeCookiesCheckBox.TabIndex = 1;
            this.includeCookiesCheckBox.Text = "Include Cookies";
            this.includeCookiesCheckBox.UseVisualStyleBackColor = true;
            this.includeCookiesCheckBox.CheckedChanged += new System.EventHandler(this.credentialsSettingsCheckBox_Click);
            // 
            // tabPageVoIP
            // 
            this.tabPageVoIP.Controls.Add(this.voipDataGridView);
            this.tabPageVoIP.Location = new System.Drawing.Point(4, 40);
            this.tabPageVoIP.Name = "tabPageVoIP";
            this.tabPageVoIP.Size = new System.Drawing.Size(540, 329);
            this.tabPageVoIP.TabIndex = 14;
            this.tabPageVoIP.Text = "VoIP";
            this.tabPageVoIP.UseVisualStyleBackColor = true;
            // 
            // voipDataGridView
            // 
            this.voipDataGridView.AllowUserToAddRows = false;
            this.voipDataGridView.AllowUserToDeleteRows = false;
            this.voipDataGridView.AllowUserToOrderColumns = true;
            this.voipDataGridView.AllowUserToResizeRows = false;
            this.voipDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.voipDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.VoipPlayColumn,
            this.VoipStopColumn,
            this.VoipFromColumn,
            this.VoipToColumn,
            this.VoipStartColumn,
            this.VoipDurationColumn,
            this.VoipEncodingColumn,
            this.VoipCallIDColumn,
            this.VoipSourceColumn,
            this.VoipDestinationColumn,
            this.VoipSaveWavColumn});
            this.voipDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.voipDataGridView.Location = new System.Drawing.Point(0, 0);
            this.voipDataGridView.Name = "voipDataGridView";
            this.voipDataGridView.ReadOnly = true;
            this.voipDataGridView.RowHeadersVisible = false;
            this.voipDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.voipDataGridView.ShowEditingIcon = false;
            this.voipDataGridView.Size = new System.Drawing.Size(540, 329);
            this.voipDataGridView.TabIndex = 0;
            this.voipDataGridView.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.voipDataGridView_CellContentClick);
            this.voipDataGridView.KeyDown += new System.Windows.Forms.KeyEventHandler(this.voipDataGridView_KeyDown);
            // 
            // VoipPlayColumn
            // 
            this.VoipPlayColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.VoipPlayColumn.Frozen = true;
            this.VoipPlayColumn.HeaderText = "Play";
            this.VoipPlayColumn.Name = "VoipPlayColumn";
            this.VoipPlayColumn.ReadOnly = true;
            this.VoipPlayColumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.VoipPlayColumn.Width = 33;
            // 
            // VoipStopColumn
            // 
            this.VoipStopColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.VoipStopColumn.Frozen = true;
            this.VoipStopColumn.HeaderText = "Stop";
            this.VoipStopColumn.Name = "VoipStopColumn";
            this.VoipStopColumn.ReadOnly = true;
            this.VoipStopColumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.VoipStopColumn.Width = 35;
            // 
            // VoipFromColumn
            // 
            this.VoipFromColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.VoipFromColumn.HeaderText = "From";
            this.VoipFromColumn.Name = "VoipFromColumn";
            this.VoipFromColumn.ReadOnly = true;
            this.VoipFromColumn.Width = 55;
            // 
            // VoipToColumn
            // 
            this.VoipToColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.VoipToColumn.HeaderText = "To";
            this.VoipToColumn.Name = "VoipToColumn";
            this.VoipToColumn.ReadOnly = true;
            this.VoipToColumn.Width = 45;
            // 
            // VoipStartColumn
            // 
            this.VoipStartColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.VoipStartColumn.HeaderText = "Start";
            this.VoipStartColumn.Name = "VoipStartColumn";
            this.VoipStartColumn.ReadOnly = true;
            this.VoipStartColumn.Width = 54;
            // 
            // VoipDurationColumn
            // 
            this.VoipDurationColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.VoipDurationColumn.HeaderText = "Duration";
            this.VoipDurationColumn.Name = "VoipDurationColumn";
            this.VoipDurationColumn.ReadOnly = true;
            this.VoipDurationColumn.Width = 72;
            // 
            // VoipEncodingColumn
            // 
            this.VoipEncodingColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.VoipEncodingColumn.HeaderText = "Encoding";
            this.VoipEncodingColumn.Name = "VoipEncodingColumn";
            this.VoipEncodingColumn.ReadOnly = true;
            this.VoipEncodingColumn.Width = 77;
            // 
            // VoipCallIDColumn
            // 
            this.VoipCallIDColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.VoipCallIDColumn.HeaderText = "Call-ID";
            this.VoipCallIDColumn.Name = "VoipCallIDColumn";
            this.VoipCallIDColumn.ReadOnly = true;
            this.VoipCallIDColumn.Width = 63;
            // 
            // VoipSourceColumn
            // 
            this.VoipSourceColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.VoipSourceColumn.HeaderText = "Source";
            this.VoipSourceColumn.Name = "VoipSourceColumn";
            this.VoipSourceColumn.ReadOnly = true;
            this.VoipSourceColumn.Width = 66;
            // 
            // VoipDestinationColumn
            // 
            this.VoipDestinationColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.VoipDestinationColumn.HeaderText = "Destination";
            this.VoipDestinationColumn.Name = "VoipDestinationColumn";
            this.VoipDestinationColumn.ReadOnly = true;
            this.VoipDestinationColumn.Width = 85;
            // 
            // VoipSaveWavColumn
            // 
            this.VoipSaveWavColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.VoipSaveWavColumn.HeaderText = "Export";
            this.VoipSaveWavColumn.Name = "VoipSaveWavColumn";
            this.VoipSaveWavColumn.ReadOnly = true;
            this.VoipSaveWavColumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.VoipSaveWavColumn.Width = 43;
            // 
            // tabPageSessions
            // 
            this.tabPageSessions.Controls.Add(this.sessionsListView);
            this.tabPageSessions.Controls.Add(this.sessionsListViewFilterControl);
            this.tabPageSessions.Location = new System.Drawing.Point(4, 40);
            this.tabPageSessions.Name = "tabPageSessions";
            this.tabPageSessions.Size = new System.Drawing.Size(540, 329);
            this.tabPageSessions.TabIndex = 11;
            this.tabPageSessions.Text = "Sessions";
            this.tabPageSessions.UseVisualStyleBackColor = true;
            // 
            // sessionsListView
            // 
            this.sessionsListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.sessionFrameNrColumnHeader,
            this.sessionClientHostColumnHeader,
            this.sessionClientPortColumnHeader,
            this.sessionServerHostColumnHeader,
            this.sessionServerPortColumnHeader,
            this.sessionProtocolColumnHeader,
            this.sessionStartTimeColumnHeader});
            this.sessionsListView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sessionsListView.FullRowSelect = true;
            this.sessionsListView.HideSelection = false;
            this.sessionsListView.Location = new System.Drawing.Point(0, 28);
            this.sessionsListView.Name = "sessionsListView";
            this.sessionsListView.Size = new System.Drawing.Size(540, 301);
            this.sessionsListView.TabIndex = 0;
            this.sessionsListView.UseCompatibleStateImageBehavior = false;
            this.sessionsListView.View = System.Windows.Forms.View.Details;
            this.sessionsListView.ColumnClick += new System.Windows.Forms.ColumnClickEventHandler(this.ListViewColumnClick);
            this.sessionsListView.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ListView_KeyDown_Handler);
            // 
            // sessionFrameNrColumnHeader
            // 
            this.sessionFrameNrColumnHeader.Text = "Frame nr.";
            // 
            // sessionClientHostColumnHeader
            // 
            this.sessionClientHostColumnHeader.Text = "Client host";
            // 
            // sessionClientPortColumnHeader
            // 
            this.sessionClientPortColumnHeader.Text = "C. port";
            // 
            // sessionServerHostColumnHeader
            // 
            this.sessionServerHostColumnHeader.Text = "Server host";
            // 
            // sessionServerPortColumnHeader
            // 
            this.sessionServerPortColumnHeader.Text = "S. port";
            // 
            // sessionProtocolColumnHeader
            // 
            this.sessionProtocolColumnHeader.Text = "Protocol (application layer)";
            // 
            // sessionStartTimeColumnHeader
            // 
            this.sessionStartTimeColumnHeader.Text = "Start time";
            // 
            // sessionsListViewFilterControl
            // 
            this.sessionsListViewFilterControl.AutoSize = true;
            this.sessionsListViewFilterControl.Dock = System.Windows.Forms.DockStyle.Top;
            this.sessionsListViewFilterControl.Location = new System.Drawing.Point(0, 0);
            this.sessionsListViewFilterControl.MinimumSize = new System.Drawing.Size(150, 28);
            this.sessionsListViewFilterControl.Name = "sessionsListViewFilterControl";
            this.sessionsListViewFilterControl.Size = new System.Drawing.Size(540, 28);
            this.sessionsListViewFilterControl.TabIndex = 2;
            // 
            // tabPageDns
            // 
            this.tabPageDns.Controls.Add(this.dnsListView);
            this.tabPageDns.Controls.Add(this.dnsListViewFilterControl);
            this.tabPageDns.Location = new System.Drawing.Point(4, 40);
            this.tabPageDns.Name = "tabPageDns";
            this.tabPageDns.Size = new System.Drawing.Size(540, 329);
            this.tabPageDns.TabIndex = 10;
            this.tabPageDns.Text = "DNS";
            this.tabPageDns.UseVisualStyleBackColor = true;
            // 
            // dnsListView
            // 
            this.dnsListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeaderDnsFrameNumber,
            this.columnHeaderDnsTimestamp,
            this.columnHeaderDnsClient,
            this.columnHeaderDnsClientPort,
            this.columnHeaderDnsServer,
            this.columnHeaderDnsServerPort,
            this.columnHeaderDnsIpTtl,
            this.columnHeaderDnsDnsTtl,
            this.columnHeaderDnsTransactionId,
            this.columnHeaderDnsRecordType,
            this.columnHeaderDnsQuery,
            this.columnHeaderDnsAnswer,
            this.columnHeaderTop1MDomain});
            this.dnsListView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dnsListView.FullRowSelect = true;
            this.dnsListView.HideSelection = false;
            this.dnsListView.Location = new System.Drawing.Point(0, 28);
            this.dnsListView.Name = "dnsListView";
            this.dnsListView.ShowItemToolTips = true;
            this.dnsListView.Size = new System.Drawing.Size(540, 301);
            this.dnsListView.TabIndex = 0;
            this.dnsListView.UseCompatibleStateImageBehavior = false;
            this.dnsListView.View = System.Windows.Forms.View.Details;
            this.dnsListView.ColumnClick += new System.Windows.Forms.ColumnClickEventHandler(this.ListViewColumnClick);
            this.dnsListView.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ListView_KeyDown_Handler);
            // 
            // columnHeaderDnsFrameNumber
            // 
            this.columnHeaderDnsFrameNumber.Text = "Frame nr.";
            this.columnHeaderDnsFrameNumber.Width = 50;
            // 
            // columnHeaderDnsTimestamp
            // 
            this.columnHeaderDnsTimestamp.Text = "Timestamp";
            this.columnHeaderDnsTimestamp.Width = 50;
            // 
            // columnHeaderDnsClient
            // 
            this.columnHeaderDnsClient.Text = "Client";
            this.columnHeaderDnsClient.Width = 50;
            // 
            // columnHeaderDnsClientPort
            // 
            this.columnHeaderDnsClientPort.Text = "Client Port";
            this.columnHeaderDnsClientPort.Width = 50;
            // 
            // columnHeaderDnsServer
            // 
            this.columnHeaderDnsServer.Text = "Server";
            this.columnHeaderDnsServer.Width = 50;
            // 
            // columnHeaderDnsServerPort
            // 
            this.columnHeaderDnsServerPort.Text = "Server Port";
            this.columnHeaderDnsServerPort.Width = 50;
            // 
            // columnHeaderDnsIpTtl
            // 
            this.columnHeaderDnsIpTtl.Text = "IP TTL";
            this.columnHeaderDnsIpTtl.Width = 50;
            // 
            // columnHeaderDnsDnsTtl
            // 
            this.columnHeaderDnsDnsTtl.Text = "DNS TTL (time)";
            this.columnHeaderDnsDnsTtl.Width = 50;
            // 
            // columnHeaderDnsTransactionId
            // 
            this.columnHeaderDnsTransactionId.Text = "Transaction ID";
            this.columnHeaderDnsTransactionId.Width = 50;
            // 
            // columnHeaderDnsRecordType
            // 
            this.columnHeaderDnsRecordType.Text = "Type";
            this.columnHeaderDnsRecordType.Width = 50;
            // 
            // columnHeaderDnsQuery
            // 
            this.columnHeaderDnsQuery.Text = "DNS Query";
            this.columnHeaderDnsQuery.Width = 50;
            // 
            // columnHeaderDnsAnswer
            // 
            this.columnHeaderDnsAnswer.Text = "DNS Answer";
            this.columnHeaderDnsAnswer.Width = 50;
            // 
            // columnHeaderTop1MDomain
            // 
            this.columnHeaderTop1MDomain.Text = "Top 1M Domain";
            // 
            // dnsListViewFilterControl
            // 
            this.dnsListViewFilterControl.AutoSize = true;
            this.dnsListViewFilterControl.Dock = System.Windows.Forms.DockStyle.Top;
            this.dnsListViewFilterControl.Location = new System.Drawing.Point(0, 0);
            this.dnsListViewFilterControl.MinimumSize = new System.Drawing.Size(150, 28);
            this.dnsListViewFilterControl.Name = "dnsListViewFilterControl";
            this.dnsListViewFilterControl.Size = new System.Drawing.Size(540, 28);
            this.dnsListViewFilterControl.TabIndex = 2;
            // 
            // tabPageParameters
            // 
            this.tabPageParameters.Controls.Add(this.parametersListView);
            this.tabPageParameters.Controls.Add(this.parametersListViewFilterControl);
            this.tabPageParameters.Location = new System.Drawing.Point(4, 40);
            this.tabPageParameters.Name = "tabPageParameters";
            this.tabPageParameters.Size = new System.Drawing.Size(540, 329);
            this.tabPageParameters.TabIndex = 9;
            this.tabPageParameters.Text = "Parameters";
            this.tabPageParameters.UseVisualStyleBackColor = true;
            // 
            // parametersListView
            // 
            this.parametersListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.parameterName,
            this.parameterValue,
            this.parameterFrameNumber,
            this.parameterSourceHost,
            this.parameterSourcePort,
            this.parameterDestinationHost,
            this.parameterDestinationPort,
            this.parameterTimestamp,
            this.parameterDetails});
            this.parametersListView.ContextMenuStrip = this.parametersContextMenuStrip;
            this.parametersListView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.parametersListView.FullRowSelect = true;
            this.parametersListView.HideSelection = false;
            this.parametersListView.Location = new System.Drawing.Point(0, 28);
            this.parametersListView.Name = "parametersListView";
            this.parametersListView.Size = new System.Drawing.Size(540, 301);
            this.parametersListView.TabIndex = 0;
            this.parametersListView.UseCompatibleStateImageBehavior = false;
            this.parametersListView.View = System.Windows.Forms.View.Details;
            this.parametersListView.ColumnClick += new System.Windows.Forms.ColumnClickEventHandler(this.ListViewColumnClick);
            this.parametersListView.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ListView_KeyDown_Handler);
            // 
            // parameterName
            // 
            this.parameterName.Text = "Parameter name";
            // 
            // parameterValue
            // 
            this.parameterValue.Text = "Parameter value";
            // 
            // parameterFrameNumber
            // 
            this.parameterFrameNumber.Text = "Frame number";
            // 
            // parameterSourceHost
            // 
            this.parameterSourceHost.Text = "Source host";
            // 
            // parameterSourcePort
            // 
            this.parameterSourcePort.Text = "Source port";
            // 
            // parameterDestinationHost
            // 
            this.parameterDestinationHost.Text = "Destination host";
            // 
            // parameterDestinationPort
            // 
            this.parameterDestinationPort.Text = "Destination port";
            // 
            // parameterTimestamp
            // 
            this.parameterTimestamp.Text = "Timestamp";
            // 
            // parameterDetails
            // 
            this.parameterDetails.Text = "Details";
            // 
            // parametersListViewFilterControl
            // 
            this.parametersListViewFilterControl.AutoSize = true;
            this.parametersListViewFilterControl.Dock = System.Windows.Forms.DockStyle.Top;
            this.parametersListViewFilterControl.Location = new System.Drawing.Point(0, 0);
            this.parametersListViewFilterControl.MinimumSize = new System.Drawing.Size(150, 28);
            this.parametersListViewFilterControl.Name = "parametersListViewFilterControl";
            this.parametersListViewFilterControl.Size = new System.Drawing.Size(540, 28);
            this.parametersListViewFilterControl.TabIndex = 2;
            // 
            // tabPageKeywords
            // 
            this.tabPageKeywords.Controls.Add(this.splitContainer2);
            this.tabPageKeywords.Location = new System.Drawing.Point(4, 40);
            this.tabPageKeywords.Name = "tabPageKeywords";
            this.tabPageKeywords.Size = new System.Drawing.Size(540, 329);
            this.tabPageKeywords.TabIndex = 8;
            this.tabPageKeywords.Text = "Keywords";
            this.tabPageKeywords.UseVisualStyleBackColor = true;
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.Location = new System.Drawing.Point(0, 0);
            this.splitContainer2.Name = "splitContainer2";
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.keywordListBox);
            this.splitContainer2.Panel1.Controls.Add(this.panel5);
            this.splitContainer2.Panel1.Controls.Add(this.removeKeywordButton);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.detectedKeywordsListView);
            this.splitContainer2.Size = new System.Drawing.Size(540, 329);
            this.splitContainer2.SplitterDistance = 173;
            this.splitContainer2.TabIndex = 9;
            // 
            // keywordListBox
            // 
            this.keywordListBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.keywordListBox.FormattingEnabled = true;
            this.keywordListBox.Location = new System.Drawing.Point(0, 80);
            this.keywordListBox.Name = "keywordListBox";
            this.keywordListBox.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            this.keywordListBox.Size = new System.Drawing.Size(173, 221);
            this.keywordListBox.TabIndex = 4;
            this.keywordListBox.ControlAdded += new System.Windows.Forms.ControlEventHandler(this.keywordListBox_ControlAdded);
            this.keywordListBox.ControlRemoved += new System.Windows.Forms.ControlEventHandler(this.keywordListBox_ControlRemoved);
            this.keywordListBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.keywordListBox_KeyDown);
            // 
            // panel5
            // 
            this.panel5.Controls.Add(this.addKeywordsFromFileButton);
            this.panel5.Controls.Add(this.addKeywordButton);
            this.panel5.Controls.Add(this.keywordTextBox);
            this.panel5.Controls.Add(this.label1);
            this.panel5.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel5.Location = new System.Drawing.Point(0, 0);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(173, 80);
            this.panel5.TabIndex = 9;
            // 
            // addKeywordsFromFileButton
            // 
            this.addKeywordsFromFileButton.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.addKeywordsFromFileButton.Image = global::NetworkMiner.Properties.Resources.openHS;
            this.addKeywordsFromFileButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.addKeywordsFromFileButton.Location = new System.Drawing.Point(0, 54);
            this.addKeywordsFromFileButton.Name = "addKeywordsFromFileButton";
            this.addKeywordsFromFileButton.Size = new System.Drawing.Size(173, 26);
            this.addKeywordsFromFileButton.TabIndex = 3;
            this.addKeywordsFromFileButton.Text = "Add keywords from text file  ";
            this.addKeywordsFromFileButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.addKeywordsFromFileButton.UseVisualStyleBackColor = true;
            this.addKeywordsFromFileButton.Click += new System.EventHandler(this.addKeywordsFromFileButton_Click);
            // 
            // addKeywordButton
            // 
            this.addKeywordButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.addKeywordButton.Location = new System.Drawing.Point(136, 27);
            this.addKeywordButton.Name = "addKeywordButton";
            this.addKeywordButton.Size = new System.Drawing.Size(34, 28);
            this.addKeywordButton.TabIndex = 2;
            this.addKeywordButton.Text = "Add";
            this.addKeywordButton.UseVisualStyleBackColor = true;
            this.addKeywordButton.Click += new System.EventHandler(this.addKeyword);
            // 
            // keywordTextBox
            // 
            this.keywordTextBox.AccessibleDescription = "Keyword input form";
            this.keywordTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.keywordTextBox.Location = new System.Drawing.Point(4, 32);
            this.keywordTextBox.Name = "keywordTextBox";
            this.keywordTextBox.Size = new System.Drawing.Size(128, 20);
            this.keywordTextBox.TabIndex = 1;
            this.keywordTextBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.keywordTextBox_KeyDown);
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(1, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(176, 29);
            this.label1.TabIndex = 7;
            this.label1.Text = "Enter keyword as string like \"foo\" or in hex format like \"0x626172\"";
            // 
            // removeKeywordButton
            // 
            this.removeKeywordButton.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.removeKeywordButton.Location = new System.Drawing.Point(0, 301);
            this.removeKeywordButton.Name = "removeKeywordButton";
            this.removeKeywordButton.Size = new System.Drawing.Size(173, 28);
            this.removeKeywordButton.TabIndex = 5;
            this.removeKeywordButton.Text = "Remove";
            this.removeKeywordButton.UseVisualStyleBackColor = true;
            this.removeKeywordButton.Click += new System.EventHandler(this.removeKeywordButton_Click);
            // 
            // detectedKeywordsListView
            // 
            this.detectedKeywordsListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeaderFrameNr,
            this.columnHeaderTimestamp,
            this.columnHeaderKeyword,
            this.columnHeaderContext,
            this.columnHeaderSourceHost,
            this.columnHeaderSourcePort,
            this.columnDestinationHost,
            this.columnHeaderDestinationPort});
            this.detectedKeywordsListView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.detectedKeywordsListView.FullRowSelect = true;
            this.detectedKeywordsListView.HideSelection = false;
            this.detectedKeywordsListView.Location = new System.Drawing.Point(0, 0);
            this.detectedKeywordsListView.Name = "detectedKeywordsListView";
            this.detectedKeywordsListView.Size = new System.Drawing.Size(363, 329);
            this.detectedKeywordsListView.TabIndex = 6;
            this.detectedKeywordsListView.UseCompatibleStateImageBehavior = false;
            this.detectedKeywordsListView.View = System.Windows.Forms.View.Details;
            this.detectedKeywordsListView.ColumnClick += new System.Windows.Forms.ColumnClickEventHandler(this.ListViewColumnClick);
            this.detectedKeywordsListView.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ListView_KeyDown_Handler);
            // 
            // columnHeaderFrameNr
            // 
            this.columnHeaderFrameNr.Text = "Frame number";
            this.columnHeaderFrameNr.Width = 50;
            // 
            // columnHeaderTimestamp
            // 
            this.columnHeaderTimestamp.Text = "Timestamp";
            this.columnHeaderTimestamp.Width = 50;
            // 
            // columnHeaderKeyword
            // 
            this.columnHeaderKeyword.Text = "Keyword";
            this.columnHeaderKeyword.Width = 50;
            // 
            // columnHeaderContext
            // 
            this.columnHeaderContext.Text = "Context";
            this.columnHeaderContext.Width = 50;
            // 
            // columnHeaderSourceHost
            // 
            this.columnHeaderSourceHost.Text = "Source Host";
            this.columnHeaderSourceHost.Width = 50;
            // 
            // columnHeaderSourcePort
            // 
            this.columnHeaderSourcePort.Text = "Source Port";
            this.columnHeaderSourcePort.Width = 50;
            // 
            // columnDestinationHost
            // 
            this.columnDestinationHost.Text = "Destination Host";
            this.columnDestinationHost.Width = 50;
            // 
            // columnHeaderDestinationPort
            // 
            this.columnHeaderDestinationPort.Text = "Destination Port";
            this.columnHeaderDestinationPort.Width = 50;
            // 
            // casePanelBox
            // 
            this.casePanelBox.Controls.Add(this.casePanelFileListView);
            this.casePanelBox.Controls.Add(this.reloadCaseFilesButton);
            this.casePanelBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.casePanelBox.Location = new System.Drawing.Point(0, 0);
            this.casePanelBox.Name = "casePanelBox";
            this.casePanelBox.Size = new System.Drawing.Size(140, 373);
            this.casePanelBox.TabIndex = 9;
            this.casePanelBox.TabStop = false;
            this.casePanelBox.Text = "Case Panel";
            // 
            // casePanelFileListView
            // 
            this.casePanelFileListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.caseFilenameColumn,
            this.caseMd5Column});
            this.casePanelFileListView.ContextMenuStrip = this.caseFileContextMenuStrip;
            this.casePanelFileListView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.casePanelFileListView.FullRowSelect = true;
            this.casePanelFileListView.HideSelection = false;
            this.casePanelFileListView.Location = new System.Drawing.Point(3, 16);
            this.casePanelFileListView.Name = "casePanelFileListView";
            this.casePanelFileListView.ShowItemToolTips = true;
            this.casePanelFileListView.Size = new System.Drawing.Size(134, 326);
            this.casePanelFileListView.TabIndex = 0;
            this.casePanelFileListView.UseCompatibleStateImageBehavior = false;
            this.casePanelFileListView.View = System.Windows.Forms.View.Details;
            this.casePanelFileListView.ItemDrag += new System.Windows.Forms.ItemDragEventHandler(this.ListView_DragDropOnItemDrag);
            // 
            // caseFilenameColumn
            // 
            this.caseFilenameColumn.Text = "Filename";
            // 
            // caseMd5Column
            // 
            this.caseMd5Column.Text = "MD5";
            // 
            // reloadCaseFilesButton
            // 
            this.reloadCaseFilesButton.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.reloadCaseFilesButton.Location = new System.Drawing.Point(3, 342);
            this.reloadCaseFilesButton.Name = "reloadCaseFilesButton";
            this.reloadCaseFilesButton.Size = new System.Drawing.Size(134, 28);
            this.reloadCaseFilesButton.TabIndex = 1;
            this.reloadCaseFilesButton.Text = "Reload Case Files";
            this.reloadCaseFilesButton.UseVisualStyleBackColor = true;
            this.reloadCaseFilesButton.Click += new System.EventHandler(this.reloadCaseFilesButton_Click);
            // 
            // liveSniffingPanel
            // 
            this.liveSniffingPanel.Controls.Add(this.panel2);
            this.liveSniffingPanel.Controls.Add(this.stopButton);
            this.liveSniffingPanel.Controls.Add(this.startButton);
            this.liveSniffingPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.liveSniffingPanel.Location = new System.Drawing.Point(0, 24);
            this.liveSniffingPanel.Name = "liveSniffingPanel";
            this.liveSniffingPanel.Size = new System.Drawing.Size(690, 28);
            this.liveSniffingPanel.TabIndex = 11;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.networkAdaptersComboBox);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Padding = new System.Windows.Forms.Padding(3);
            this.panel2.Size = new System.Drawing.Size(586, 28);
            this.panel2.TabIndex = 8;
            // 
            // BottomToolStripPanel
            // 
            this.BottomToolStripPanel.Location = new System.Drawing.Point(0, 0);
            this.BottomToolStripPanel.Name = "BottomToolStripPanel";
            this.BottomToolStripPanel.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.BottomToolStripPanel.RowMargin = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.BottomToolStripPanel.Size = new System.Drawing.Size(0, 0);
            // 
            // TopToolStripPanel
            // 
            this.TopToolStripPanel.Location = new System.Drawing.Point(0, 0);
            this.TopToolStripPanel.Name = "TopToolStripPanel";
            this.TopToolStripPanel.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.TopToolStripPanel.RowMargin = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.TopToolStripPanel.Size = new System.Drawing.Size(0, 0);
            // 
            // RightToolStripPanel
            // 
            this.RightToolStripPanel.Location = new System.Drawing.Point(0, 0);
            this.RightToolStripPanel.Name = "RightToolStripPanel";
            this.RightToolStripPanel.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.RightToolStripPanel.RowMargin = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.RightToolStripPanel.Size = new System.Drawing.Size(0, 0);
            // 
            // LeftToolStripPanel
            // 
            this.LeftToolStripPanel.Location = new System.Drawing.Point(0, 0);
            this.LeftToolStripPanel.Name = "LeftToolStripPanel";
            this.LeftToolStripPanel.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.LeftToolStripPanel.RowMargin = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.LeftToolStripPanel.Size = new System.Drawing.Size(0, 0);
            // 
            // ContentPanel
            // 
            this.ContentPanel.Size = new System.Drawing.Size(540, 304);
            // 
            // NetworkMinerForm
            // 
            this.AllowDrop = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(690, 447);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.liveSniffingPanel);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "NetworkMinerForm";
            this.Text = "NetworkMiner 3.0";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.NetworkMinerForm_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.NetworkMinerForm_FormClosed);
            this.DragDrop += new System.Windows.Forms.DragEventHandler(this.NetworkMinerForm_DragDrop);
            this.DragEnter += new System.Windows.Forms.DragEventHandler(this.NetworkMinerForm_DragEnter);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.hostMenuStrip.ResumeLayout(false);
            this.parametersContextMenuStrip.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataSet1)).EndInit();
            this.caseFileContextMenuStrip.ResumeLayout(false);
            this.browsersMenuStrip.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.tabControl.ResumeLayout(false);
            this.tabPageDetectedHosts.ResumeLayout(false);
            this.hostsMasterSortingPanel.ResumeLayout(false);
            this.hostsSortingPanel.ResumeLayout(false);
            this.hostsSortingPanel.PerformLayout();
            this.hostsFilterPanel.ResumeLayout(false);
            this.hostsFilterInnerPanel.ResumeLayout(false);
            this.hostsFilterInnerPanel.PerformLayout();
            this.tabPageBrowsers.ResumeLayout(false);
            this.browsersSplitContainer.Panel1.ResumeLayout(false);
            this.browsersSplitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.browsersSplitContainer)).EndInit();
            this.browsersSplitContainer.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel7.ResumeLayout(false);
            this.panel7.PerformLayout();
            this.tabPageFiles.ResumeLayout(false);
            this.tabPageFiles.PerformLayout();
            this.tabPageImagesFiltered.ResumeLayout(false);
            this.imagesFilterPanel.ResumeLayout(false);
            this.imagesFilterInnerPanel.ResumeLayout(false);
            this.imagesFilterInnerPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imageMinPixelCountNumericUpDown)).EndInit();
            this.tabPageMessages.ResumeLayout(false);
            this.messagesSplitContainer.Panel1.ResumeLayout(false);
            this.messagesSplitContainer.Panel1.PerformLayout();
            this.messagesSplitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.messagesSplitContainer)).EndInit();
            this.messagesSplitContainer.ResumeLayout(false);
            this.splitContainer3.Panel1.ResumeLayout(false);
            this.splitContainer3.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).EndInit();
            this.splitContainer3.ResumeLayout(false);
            this.splitContainer4.Panel1.ResumeLayout(false);
            this.splitContainer4.Panel1.PerformLayout();
            this.splitContainer4.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer4)).EndInit();
            this.splitContainer4.ResumeLayout(false);
            this.tabPageCredentials.ResumeLayout(false);
            this.tabPageCredentials.PerformLayout();
            this.credentialsCheckBoxPanel.ResumeLayout(false);
            this.credentialsCheckBoxPanel.PerformLayout();
            this.tabPageVoIP.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.voipDataGridView)).EndInit();
            this.tabPageSessions.ResumeLayout(false);
            this.tabPageSessions.PerformLayout();
            this.tabPageDns.ResumeLayout(false);
            this.tabPageDns.PerformLayout();
            this.tabPageParameters.ResumeLayout(false);
            this.tabPageParameters.PerformLayout();
            this.tabPageKeywords.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            this.casePanelBox.ResumeLayout(false);
            this.liveSniffingPanel.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        
        #endregion

        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.Button startButton;
        private System.Windows.Forms.Button stopButton;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.ComboBox networkAdaptersComboBox;
        private System.Windows.Forms.TreeView networkHostTreeView;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutNetworkMinerToolStripMenuItem;
        private System.Windows.Forms.Button detectedHostsTreeRebuildButton;
        private System.Data.DataSet dataSet1;
        private System.Windows.Forms.ToolStripMenuItem openToolStripMenuItem;
        private System.Windows.Forms.OpenFileDialog openPcapFileDialog;
        private System.Windows.Forms.ToolStripMenuItem resetCapturedDataToolStripMenuItem;
        private System.Windows.Forms.TabPage tabPageFiles;
        private System.Windows.Forms.ListView filesListView;
        private System.Windows.Forms.ColumnHeader filenameHeader;
        private System.Windows.Forms.ColumnHeader detailsHeader;
        private System.Windows.Forms.ColumnHeader sourceHostHeader;
        private System.Windows.Forms.ColumnHeader sourcePortHeader;
        private System.Windows.Forms.ColumnHeader destinationHostHeader;
        private System.Windows.Forms.ColumnHeader destinationPortHeader;
        private System.Windows.Forms.ColumnHeader fileSizeHeader;
        private System.Windows.Forms.ColumnHeader reconstructedFilePathHeader;
        private System.Windows.Forms.ColumnHeader protocolHeader;
        private System.Windows.Forms.TabPage tabPageCredentials;
        private System.Windows.Forms.ListView credentialsListView;
        private System.Windows.Forms.ColumnHeader serverHostHeader;
        private System.Windows.Forms.ColumnHeader protocolStringHeader;
        private System.Windows.Forms.ColumnHeader usernameHeader;
        private System.Windows.Forms.ColumnHeader passwordHeader;
        private System.Windows.Forms.ColumnHeader validHeader;
        private System.Windows.Forms.TabPage tabPageKeywords;
        private System.Windows.Forms.ListView detectedKeywordsListView;
        private System.Windows.Forms.ColumnHeader columnHeaderFrameNr;
        private System.Windows.Forms.ColumnHeader columnHeaderKeyword;
        private System.Windows.Forms.ColumnHeader columnHeaderContext;
        private System.Windows.Forms.Button addKeywordButton;
        private System.Windows.Forms.Button removeKeywordButton;
        private System.Windows.Forms.ColumnHeader columnHeaderTimestamp;
        private System.Windows.Forms.ColumnHeader columnHeaderSourceHost;
        private System.Windows.Forms.ColumnHeader columnHeaderSourcePort;
        private System.Windows.Forms.ColumnHeader columnDestinationHost;
        private System.Windows.Forms.ColumnHeader columnHeaderDestinationPort;
        private System.Windows.Forms.ListBox keywordListBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox keywordTextBox;
        private System.Windows.Forms.TabPage tabPageParameters;
        private System.Windows.Forms.ListView parametersListView;
        private System.Windows.Forms.ColumnHeader parameterSourceHost;
        private System.Windows.Forms.ColumnHeader parameterDestinationHost;
        private System.Windows.Forms.ColumnHeader parameterSourcePort;
        private System.Windows.Forms.ColumnHeader parameterDestinationPort;
        private System.Windows.Forms.ColumnHeader parameterName;
        private System.Windows.Forms.ColumnHeader parameterValue;
        private System.Windows.Forms.ColumnHeader parameterTimestamp;
        private System.Windows.Forms.ColumnHeader parameterDetails;
        private System.Windows.Forms.ColumnHeader parameterFrameNumber;
        private System.Windows.Forms.ColumnHeader loggedInClientHeader;
        private System.Windows.Forms.ColumnHeader firstLogin;
        private System.Windows.Forms.ToolStripMenuItem startCapturingToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem stopCapturingToolStripMenuItem;
        private System.Windows.Forms.TabPage tabPageDns;
        private System.Windows.Forms.ListView dnsListView;
        private System.Windows.Forms.ColumnHeader columnHeaderDnsFrameNumber;
        private System.Windows.Forms.ColumnHeader columnHeaderDnsTimestamp;
        private System.Windows.Forms.ColumnHeader columnHeaderDnsClient;
        private System.Windows.Forms.ColumnHeader columnHeaderDnsServer;
        private System.Windows.Forms.ColumnHeader columnHeaderDnsQuery;
        private System.Windows.Forms.ColumnHeader columnHeaderDnsAnswer;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripProgressBar snifferBufferToolStripProgressBar;
        private System.Windows.Forms.ColumnHeader columnHeaderDnsIpTtl;
        private System.Windows.Forms.ColumnHeader columnHeaderDnsRecordType;
        private System.Windows.Forms.ComboBox hostSortOrderComboBox;
        private System.Windows.Forms.ColumnHeader columnHeaderDnsTransactionId;
        private System.Windows.Forms.Panel hostsSortingPanel;
        private System.Windows.Forms.Label hostSortingLabel;
        private System.Windows.Forms.ColumnHeader columnHeaderDnsDnsTtl;
        private System.Windows.Forms.ColumnHeader columnHeaderDnsClientPort;
        private System.Windows.Forms.ColumnHeader columnHeaderDnsServerPort;
        private System.Windows.Forms.GroupBox casePanelBox;
        private System.Windows.Forms.ListView casePanelFileListView;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Button reloadCaseFilesButton;
        private System.Windows.Forms.ContextMenuStrip caseFileContextMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem removeCaseFileMenuItem;
        private System.Windows.Forms.ColumnHeader reconstructedFileInitialFrameNumber;
        private System.Windows.Forms.ColumnHeader reconstructedFileTimestampColumnHeader;
        private System.Windows.Forms.ColumnHeader caseFilenameColumn;
        private System.Windows.Forms.ColumnHeader caseMd5Column;
        private System.Windows.Forms.ToolStripMenuItem openParentFolderToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem printReportToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip hostMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem selectHostColorMenuItem;
        private System.Windows.Forms.ColorDialog colorDialog1;
        private System.Windows.Forms.ToolStripMenuItem removeHostColorToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip parametersContextMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem copyParameterNameToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem copyParameterValueToolStripMenuItem;
        private System.Windows.Forms.TabPage tabPageSessions;
        private System.Windows.Forms.ListView sessionsListView;
        private System.Windows.Forms.ColumnHeader sessionFrameNrColumnHeader;
        private System.Windows.Forms.ColumnHeader sessionClientHostColumnHeader;
        private System.Windows.Forms.ColumnHeader sessionClientPortColumnHeader;
        private System.Windows.Forms.ColumnHeader sessionServerHostColumnHeader;
        private System.Windows.Forms.ColumnHeader sessionServerPortColumnHeader;
        private System.Windows.Forms.ColumnHeader sessionProtocolColumnHeader;
        private System.Windows.Forms.ColumnHeader sessionStartTimeColumnHeader;
        private System.Windows.Forms.TabPage tabPageMessages;
        private System.Windows.Forms.SplitContainer messagesSplitContainer;
        private System.Windows.Forms.ListView messagesListView;
        private System.Windows.Forms.SplitContainer splitContainer3;
        private System.Windows.Forms.TextBox messageTextBox;
        private System.Windows.Forms.ColumnHeader messageFrameColumnHeader;
        private System.Windows.Forms.ColumnHeader messageSourceHostColumnHeader;
        private System.Windows.Forms.ColumnHeader messageDestinationHostColumnHeader;
        private System.Windows.Forms.ColumnHeader messageFromColumnHeader;
        private System.Windows.Forms.ColumnHeader messageToColumnHeader;
        private System.Windows.Forms.ColumnHeader messageSubjectColumnHeader;
        private System.Windows.Forms.ColumnHeader messageProtocolColumnHeader;
        private System.Windows.Forms.ColumnHeader messageTimestampColumnHeader;
        private System.Windows.Forms.ListView messageAttributeListView;
        private System.Windows.Forms.ColumnHeader attributeNameColumnHeader;
        private System.Windows.Forms.ColumnHeader attributeValueColumnHeader;
        private System.Windows.Forms.ColumnHeader extensionHeader;
        private System.Windows.Forms.ToolStripMenuItem exportToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem credentialsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem dnsRecordsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem fileInfosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem hostsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem messagesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem parametersToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sessionsToolStripMenuItem;
        private System.Windows.Forms.SaveFileDialog exportDataToFileDialog;
        private System.Windows.Forms.ToolStripMenuItem settingsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem receivePcapOverIPToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem getUpgradeCodeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem signWithLicenseToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.OpenFileDialog openTextFileDialog;
        private System.Windows.Forms.ToolStripMenuItem downloadRIPEDBToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.CheckBox includeCookiesCheckBox;
        private System.Windows.Forms.CheckBox includeNtlmSspCheckBox;
        private System.Windows.Forms.CheckBox maskPasswordsCheckBox;
        private System.Windows.Forms.ToolStripMenuItem clearGUIToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ColumnHeader columnHeaderTop1MDomain;
        private System.Windows.Forms.Button addKeywordsFromFileButton;
        private System.Windows.Forms.ToolStripMenuItem showMetadataToolStripMenuItem;
        private System.Windows.Forms.ComboBox messageEncodingComboBox;
        private System.Windows.Forms.TabPage tabPageBrowsers;
        private System.Windows.Forms.TreeView httpTransactionTreeView;
        private System.Windows.Forms.ToolStripMenuItem removeSelectedFilesAndReloadCaseFilesToolStripMenuItem;
        private System.Windows.Forms.Panel credentialsCheckBoxPanel;
        public System.Windows.Forms.TabPage tabPageDetectedHosts;
        private System.Windows.Forms.ListView messageAttachmentListView;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.SplitContainer splitContainer4;
        private System.Windows.Forms.ToolStripMenuItem readFromPacketCacheToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem expandAllToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem collapseAllToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip browsersMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem expandAllToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem collapseAllToolStripMenuItem1;
        private System.Windows.Forms.PropertyGrid httpTransactionPropertyGrid;
        private System.Windows.Forms.SplitContainer browsersSplitContainer;
        private System.Windows.Forms.ToolStripMenuItem setAdvertismentColorToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.TextBox findHttpTransactionTextBox;
        private System.Windows.Forms.Button findHttpTransactionButton;
        private System.Windows.Forms.CheckBox findHttpTransactionCaseSensitiveCheckBox;
        private System.Windows.Forms.ToolStripMenuItem setInternetTrackerColorToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem findNextToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem selectParentNodeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem collapseAllButThisToolStripMenuItem;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.ToolStripMenuItem checkForUpdatesToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.TabPage tabPageVoIP;
        private System.Windows.Forms.DataGridView voipDataGridView;
        private System.Windows.Forms.DataGridViewImageColumn VoipPlayColumn;
        private System.Windows.Forms.DataGridViewImageColumn VoipStopColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn VoipFromColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn VoipToColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn VoipStartColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn VoipDurationColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn VoipEncodingColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn VoipCallIDColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn VoipSourceColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn VoipDestinationColumn;
        private System.Windows.Forms.DataGridViewButtonColumn VoipSaveWavColumn;
        private System.Windows.Forms.ToolStripMenuItem voIPToolStripMenuItem;
        private System.Windows.Forms.ColumnHeader messageSizeColumnHeader;
        private System.Windows.Forms.ToolStripMenuItem submitParameterToCyberChefToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem readFromNamedPipeToolStripMenuItem;
        private System.Windows.Forms.Panel hostsFilterPanel;
        private System.Windows.Forms.TextBox hostsFilterTextBox;
        private System.Windows.Forms.Button hostsFilterButton;
        private System.Windows.Forms.ComboBox hostsFilterComboBox;
        private System.Windows.Forms.Button hostsFilterClearButton;
        private System.Windows.Forms.ToolStripMenuItem closeToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator6;
        private System.Windows.Forms.TabPage tabPageImagesFiltered;
        private System.Windows.Forms.ToolStripMenuItem keywordsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem receiveTZSPStreamToolStripMenuItem;
        private ToolStripMenuItem copyLineTextToolStripMenuItem;
        private ToolStripMenuItem copyValueToolStripMenuItem;
        private ListViewFilterControl parametersListViewFilterControl;
        private ListViewFilterControl filesListViewFilterControl;
        private ListViewFilterControl messagesListViewFilterControl;
        private ListViewFilterControl sessionsListViewFilterControl;
        private Panel liveSniffingPanel;
        private Panel panel2;
        private Panel hostsFilterInnerPanel;
        private ListViewFilterControl dnsListViewFilterControl;
        private Panel panel7;
        private Panel hostsMasterSortingPanel;
        private ListViewFilterControl credentialsListViewFilterControl;
        private ListView imagesFilteredListView;
        private Panel imagesFilterInnerPanel;
        private TextBox imagesFilenameKeywordTextBox;
        private Label minPixelCountLabel;
        private NumericUpDown imageMinPixelCountNumericUpDown;
        private Label imageIconSizeLabel;
        private ComboBox imageIconSizeComboBox;
        private Panel imagesFilterPanel;
        private Button imagesClearButton;
        private Button imagesApplyButton;
        private ToolStripPanel BottomToolStripPanel;
        private ToolStripPanel TopToolStripPanel;
        private ToolStripPanel RightToolStripPanel;
        private ToolStripPanel LeftToolStripPanel;
        private ToolStripContentPanel ContentPanel;
        private ToolStripMenuItem downloadJA4DatabaseToolStripMenuItem;
    }
}

