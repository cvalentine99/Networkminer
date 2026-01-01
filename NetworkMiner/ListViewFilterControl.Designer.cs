namespace NetworkMiner {
    partial class ListViewFilterControl {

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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            this.applyButton = new System.Windows.Forms.Button();
            this.clearButton = new System.Windows.Forms.Button();
            this.columnComboBox = new System.Windows.Forms.ComboBox();
            this.filterModeComboBox = new System.Windows.Forms.ComboBox();
            this.filterPanel = new System.Windows.Forms.Panel();
            this.keywordComboBox = new System.Windows.Forms.ComboBox();
            this.caseSensitiveCheckBox = new System.Windows.Forms.CheckBox();
            this.filterPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // applyButton
            // 
            this.applyButton.AutoSize = true;
            this.applyButton.Dock = System.Windows.Forms.DockStyle.Right;
            this.applyButton.Location = new System.Drawing.Point(578, 0);
            this.applyButton.Name = "applyButton";
            this.applyButton.Size = new System.Drawing.Size(50, 28);
            this.applyButton.TabIndex = 6;
            this.applyButton.Text = "Apply";
            this.applyButton.UseVisualStyleBackColor = true;
            this.applyButton.Click += new System.EventHandler(this.applyKeywordButton_Click);
            // 
            // clearButton
            // 
            this.clearButton.AutoSize = true;
            this.clearButton.Dock = System.Windows.Forms.DockStyle.Right;
            this.clearButton.Location = new System.Drawing.Point(528, 0);
            this.clearButton.Name = "clearButton";
            this.clearButton.Size = new System.Drawing.Size(50, 28);
            this.clearButton.TabIndex = 5;
            this.clearButton.Text = "Clear";
            this.clearButton.UseVisualStyleBackColor = true;
            this.clearButton.Click += new System.EventHandler(this.clearKeywordButton_Click);
            // 
            // columnComboBox
            // 
            this.columnComboBox.Dock = System.Windows.Forms.DockStyle.Right;
            this.columnComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.columnComboBox.FormattingEnabled = true;
            this.columnComboBox.Items.AddRange(new object[] {
            "Any column"});
            this.columnComboBox.Location = new System.Drawing.Point(425, 3);
            this.columnComboBox.Name = "columnComboBox";
            this.columnComboBox.Size = new System.Drawing.Size(100, 21);
            this.columnComboBox.TabIndex = 4;
            // 
            // filterModeComboBox
            // 
            this.filterModeComboBox.Dock = System.Windows.Forms.DockStyle.Right;
            this.filterModeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.filterModeComboBox.FormattingEnabled = true;
            this.filterModeComboBox.Location = new System.Drawing.Point(338, 3);
            this.filterModeComboBox.Name = "filterModeComboBox";
            this.filterModeComboBox.Size = new System.Drawing.Size(87, 21);
            this.filterModeComboBox.TabIndex = 3;
            this.filterModeComboBox.SelectedIndexChanged += new System.EventHandler(this.validateInputSettings);
            // 
            // filterPanel
            // 
            this.filterPanel.Controls.Add(this.keywordComboBox);
            this.filterPanel.Controls.Add(this.caseSensitiveCheckBox);
            this.filterPanel.Controls.Add(this.filterModeComboBox);
            this.filterPanel.Controls.Add(this.columnComboBox);
            this.filterPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.filterPanel.Location = new System.Drawing.Point(0, 0);
            this.filterPanel.Name = "filterPanel";
            this.filterPanel.Padding = new System.Windows.Forms.Padding(0, 3, 3, 3);
            this.filterPanel.Size = new System.Drawing.Size(528, 28);
            this.filterPanel.TabIndex = 4;
            // 
            // keywordComboBox
            // 
            this.keywordComboBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.keywordComboBox.FormattingEnabled = true;
            this.keywordComboBox.Location = new System.Drawing.Point(0, 3);
            this.keywordComboBox.MinimumSize = new System.Drawing.Size(120, 0);
            this.keywordComboBox.Name = "keywordComboBox";
            this.keywordComboBox.Size = new System.Drawing.Size(238, 21);
            this.keywordComboBox.TabIndex = 1;
            this.keywordComboBox.TextChanged += new System.EventHandler(this.validateInputSettings);
            this.keywordComboBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.keywordComboBox_KeyDown);
            // 
            // caseSensitiveCheckBox
            // 
            this.caseSensitiveCheckBox.AutoSize = true;
            this.caseSensitiveCheckBox.Dock = System.Windows.Forms.DockStyle.Right;
            this.caseSensitiveCheckBox.Location = new System.Drawing.Point(238, 3);
            this.caseSensitiveCheckBox.Name = "caseSensitiveCheckBox";
            this.caseSensitiveCheckBox.Padding = new System.Windows.Forms.Padding(3);
            this.caseSensitiveCheckBox.Size = new System.Drawing.Size(100, 22);
            this.caseSensitiveCheckBox.TabIndex = 2;
            this.caseSensitiveCheckBox.Text = "Case sensitive";
            this.caseSensitiveCheckBox.UseVisualStyleBackColor = true;
            this.caseSensitiveCheckBox.CheckedChanged += new System.EventHandler(this.validateInputSettings);
            // 
            // ListViewFilterControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.Controls.Add(this.filterPanel);
            this.Controls.Add(this.clearButton);
            this.Controls.Add(this.applyButton);
            this.MinimumSize = new System.Drawing.Size(150, 28);
            this.Name = "ListViewFilterControl";
            this.Size = new System.Drawing.Size(628, 28);
            this.filterPanel.ResumeLayout(false);
            this.filterPanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button applyButton;
        private System.Windows.Forms.Button clearButton;
        private System.Windows.Forms.ComboBox columnComboBox;
        private System.Windows.Forms.ComboBox filterModeComboBox;
        private System.Windows.Forms.Panel filterPanel;
        private System.Windows.Forms.CheckBox caseSensitiveCheckBox;
        private System.Windows.Forms.ComboBox keywordComboBox;
    }
}
