using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls.WebParts;
using System.Windows.Forms;

namespace NetworkMiner {
    internal class FilterCounterTooltip {

        private System.Windows.Forms.ToolTip filterCounterTooltip;
        private List<Control> controls;
        private Control parentControl;
        private int? counter;

        private bool TryGetTooltipString(out string tooltipString) {
            if(counter.HasValue) {
                tooltipString = "Matched items: " + this.counter.ToString();
                return true;
            }
            else {
                tooltipString = null;
                return false;
            }
        }

        public FilterCounterTooltip(IEnumerable<Control> controls) {
            this.controls = new List<Control>(controls);
            this.parentControl = controls.First().Parent;
            this.filterCounterTooltip = new System.Windows.Forms.ToolTip() {
                //AutoPopDelay = 3000,//default is 5000
            };
        }

        internal void AddControl(Control control) {
            this.controls.Add(control);
        }


        internal void SetAndShowFilterCounter(int displayedCount) {

            this.SetFilterCounter(displayedCount);

            Point mousePoint = Control.MousePosition;

            if (!this.MouseIsOverAnyToolTipControl(mousePoint)) {
                //show at mouse pointer if mouse is over control, otherwise show at control
                if(parentControl.ClientRectangle.Contains(this.parentControl.PointToClient(mousePoint)))
                    this.ShowNow(mousePoint);
                else
                    this.ShowNow();
            }
        }

        internal void SetFilterCounter(int displayedCount) {
            //this.filterCounterTooltip.RemoveAll();//doesn't help
            this.filterCounterTooltip.Hide(this.parentControl);
            this.counter = displayedCount;
            if (this.TryGetTooltipString(out string toolTipString)) {
                foreach (Control control in controls) {
                    this.filterCounterTooltip.SetToolTip(control, toolTipString);
                }
            }
        }

        internal bool MouseIsOverAnyToolTipControl(Point mousePoint) {
            foreach (Control control in controls) {
                if (control.ClientRectangle.Contains(control.PointToClient(mousePoint)))
                    return true;
            }
            return false;
        }

        internal void ShowNow() {
            if(this.TryGetTooltipString(out string tooltopString))
                this.filterCounterTooltip.Show(tooltopString, this.parentControl, this.filterCounterTooltip.AutoPopDelay/2);
        }
        internal void ShowNow(Point point) {
            if (this.TryGetTooltipString(out string tooltipString)) {
                Point relativePoint = this.parentControl.PointToClient(point);
                this.filterCounterTooltip.Show(tooltipString, this.parentControl, relativePoint, this.filterCounterTooltip.AutoPopDelay / 2);
            }
        }

        internal void Clear() {
            if (this.counter.HasValue) {
                this.counter = null;
                this.filterCounterTooltip.RemoveAll();
            }
        }

    }
}
