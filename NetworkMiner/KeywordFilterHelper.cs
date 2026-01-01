using System;
using System.Drawing;
using System.Windows.Forms;

namespace NetworkMiner {
    internal class KeywordFilterHelper {
        const string DEFAULT_HELPER_TEXT = "Enter a keyword filter";
        internal Color HelperTextColor { get; set; } = Color.Gray;
        internal Color UserTextColor { get; set; } = Color.Black;

        private readonly string helperText;
        private readonly Control keywordBox;//TextBox or ComboBox

        internal KeywordFilterHelper(Control keywordBox, string helperText = DEFAULT_HELPER_TEXT) {
            this.keywordBox = keywordBox;
            this.helperText = helperText;
            this.keywordBox.Text = this.helperText;
            this.keywordBox.ForeColor = this.HelperTextColor;

            this.keywordBox.Enter += new System.EventHandler(this.KeywordBox_Enter);

        }

        internal string GetFilterText() {
            if (this.keywordBox.Text == this.helperText)
                return string.Empty;
            else
                return this.keywordBox.Text;
        }

        internal void Reset(ContainerControl containerControl) {
            this.Reset(this.keywordBox == containerControl.ActiveControl);
        }

        internal void Reset(bool keywordBoxIsActive) {
            if (keywordBoxIsActive) {
                this.keywordBox.Text = string.Empty;
                this.keywordBox.ForeColor = this.UserTextColor;
            }
            else {
                this.keywordBox.Text = this.helperText;
                this.keywordBox.ForeColor = this.HelperTextColor;
            }
        }

        internal bool CurrentTextIsHelperText() {
            return this.keywordBox.Text == this.helperText;
        }

        private void KeywordBox_Enter(object sender, EventArgs e) {
            if(this.CurrentTextIsHelperText()) {
                this.keywordBox.Text = String.Empty;
                this.keywordBox.ForeColor = this.UserTextColor;
            }
        }


    }
}
