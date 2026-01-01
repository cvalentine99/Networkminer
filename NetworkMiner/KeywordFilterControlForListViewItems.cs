using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;

namespace NetworkMiner {

    [Obsolete("Use ListViewFilterControl instead")]
    class KeywordFilterControlForListViewItems : KeywordFilterControl<ListViewItem> {
        private void InitializeComponent() {
            this.SuspendLayout();
            // 
            // KeywordFilterControlForListViewItems
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.Name = "KeywordFilterControlForListViewItems";
            this.Size = new System.Drawing.Size(777, 26);
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        //I need to create this wrapper class because of some bug in Visual Studio that prevents the Designer view from showing generic GUI objects
        //http://stackoverflow.com/questions/9314/could-not-find-type-error-loading-a-form-in-the-windows-forms-designer
    }
}
