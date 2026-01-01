using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NetworkMiner {
    public partial class ListViewFilterControl : UserControl, IKeywordFilterControl<ListViewItem> {

        public static void RegisterFilterControlCallback(System.Windows.Forms.ListView listView, ListViewFilterControl filterControl) {
            filterControl.ClearItemsCallback = new ListViewFilterControl.ClearItems(listView.Items.Clear);
            filterControl.AddItemCallback = new ListViewFilterControl.AddItem((item) => { listView.Items.Add(item); });

            filterControl.AddItemRangeCallback = new ListViewFilterControl.AddItemRange((items) => {
                listView.BeginUpdate();
                listView.Items.AddRange(items);
                listView.EndUpdate();
            });

            filterControl.BeginUpdateListView = delegate {
                listView.SuspendLayout();
                listView.BeginUpdate();
            };
            filterControl.EndUpdateListView = delegate {
                listView.EndUpdate();
                listView.ResumeLayout();
            };

            if (listView.Columns.Count > 1) {

                foreach (System.Windows.Forms.ColumnHeader c in listView.Columns) {
                    filterControl.columnComboBox.Items.Add(c.Text);
                }
                filterControl.columnComboBox.SelectedIndex = 0;
            }
        }


        public delegate void ClearItems();

        public delegate void AddItem(ListViewItem item);
        public delegate void AddItemRange(ListViewItem[] items);


        public List<ListViewItem> UnfilteredList;

        public ClearItems ClearItemsCallback;

        public AddItem AddItemCallback;
        public AddItemRange AddItemRangeCallback;
        public EventHandler BeginUpdateListView, EndUpdateListView;

        private KeywordFilter currentKeywordFilter = null;

        private FilterCounterTooltip filterCounterTooltip;
        private KeywordFilterHelper keywordFilterHelper;

        public ListViewFilterControl() {
            InitializeComponent();

            this.filterCounterTooltip = new FilterCounterTooltip(new Control[] { this.keywordComboBox, this.applyButton });

            this.keywordFilterHelper = new KeywordFilterHelper(this.keywordComboBox);

            this.UnfilteredList = new List<ListViewItem>();
            this.filterModeComboBox.Items.Clear();
            foreach (string mode in Enum.GetNames(typeof(KeywordFilter.FilterMode))) {
                int index = this.filterModeComboBox.Items.Add(mode);
            }
            this.filterModeComboBox.SelectedIndex = 0;//ExactPhrase
        }

        public ToolStripMenuItem[] GetColumnFilters(System.Windows.Forms.ListView lv) {
            List<ToolStripMenuItem> result = new List<ToolStripMenuItem>();
            
            foreach (System.Windows.Forms.ColumnHeader c in lv.Columns) {
                var item = new ToolStripMenuItem(c.Text);
                item.Click += delegate {
                    var selected = lv.SelectedItems;
                    if (selected != null && selected.Count > 0) {
                        ListViewItem selectedItem = selected[0];
                        this.filterModeComboBox.SelectedIndex = 0;//ExactPhrase
                        this.columnComboBox.SelectedItem = c.Text;
                        if(this.columnComboBox.SelectedIndex > 1 && selectedItem.SubItems.Count > this.columnComboBox.SelectedIndex - 1) {
                            this.keywordComboBox.Text = selectedItem.SubItems[this.columnComboBox.SelectedIndex - 1].Text;
                        }
                        else
                            this.keywordComboBox.Text = selectedItem.Text;
                        this.caseSensitiveCheckBox.Checked = true;
                        this.applyKeywordButton_Click(item, EventArgs.Empty);
                    }
                };
                //in case I need to access sender and eventArgs
                /*
                item.Click += (sender, eventArgs) => {

                };
                */
                result.Add(item);
            }

            return result.ToArray();
        }

        public void Add(ListViewItem item) {
            this.UnfilteredList.Add(item);

            if (this.currentKeywordFilter == null || this.currentKeywordFilter.Matches(item)) {
                //this.ListView.Items.Add(item);
                this.AddItemCallback?.Invoke(item);
            }
        }

        public int AddRange(IEnumerable<ListViewItem> items) {
            this.filterCounterTooltip.Clear();//to avoid showing an incorrect value
            this.UnfilteredList.AddRange(items);
            List<ListViewItem> filteredItems = new List<ListViewItem>();
            foreach (ListViewItem item in items) {
                if (this.currentKeywordFilter == null || this.currentKeywordFilter.Matches(item)) {
                    filteredItems.Add(item);
                }
            }

            this.AddItemRangeCallback?.Invoke(filteredItems.ToArray());
            return filteredItems.Count;
        }

        public void ReplaceItems(IEnumerable<ListViewItem> items) {
            this.UnfilteredList.Clear();
            this.ClearItemsCallback?.Invoke();
            int filteredItems = this.AddRange(items);
            this.filterCounterTooltip.SetFilterCounter(filteredItems);
        }

        private void applyKeywordButton_Click(object sender, EventArgs e) {
            KeywordFilter.FilterMode filterMode = (KeywordFilter.FilterMode)Enum.Parse(typeof(KeywordFilter.FilterMode), this.filterModeComboBox.SelectedItem.ToString());

            string filterText = this.keywordFilterHelper.GetFilterText();

            KeywordFilter filter = new KeywordFilter(filterText, filterMode, this.caseSensitiveCheckBox.Checked, this.columnComboBox.SelectedIndex);

            this.currentKeywordFilter = filter;
            if (filter.InputString == null || filter.InputString.Length == 0)
                this.keywordComboBox.BackColor = System.Drawing.SystemColors.Window;
            else {
                this.keywordComboBox.BackColor = Color.LightGreen;
                bool newKeyword = true;
                foreach (Object item in this.keywordComboBox.Items)
                    if (filterText.Equals(item)) {
                        newKeyword = false;
                        break;
                    }
                if (newKeyword)
                    this.keywordComboBox.Items.Add(filterText);
            }


            this.BeginUpdateListView?.Invoke(this, EventArgs.Empty);


            if (this.currentKeywordFilter == null || this.currentKeywordFilter.InputString == null || this.currentKeywordFilter.InputString.Length == 0) {
                this.ClearItemsCallback?.Invoke();

                this.filterCounterTooltip.SetAndShowFilterCounter(this.UnfilteredList.Count);
                this.AddItemRangeCallback?.Invoke(this.UnfilteredList.ToArray());

                if (ClientRectangle.Contains(this.PointToClient(Control.MousePosition))) {
                    bool aBool = true;//breakpoint 
                    bool two = aBool;
                }

            }
            else {
                try {
                    List<ListViewItem> itemList = new List<ListViewItem>();
                    foreach (ListViewItem item in this.UnfilteredList) {
                        if (this.currentKeywordFilter == null || this.currentKeywordFilter.Matches(item)) {
                            itemList.Add(item);
                        }
                    }
                    this.ClearItemsCallback?.Invoke();

                    //this.filterCounterTooltip.SetAndShowFilterCounter(itemList.Count, this.PointToClient(Control.MousePosition), this);
                    this.filterCounterTooltip.SetAndShowFilterCounter(itemList.Count);
                    this.AddItemRangeCallback?.Invoke(itemList.ToArray());
                }
                catch (Exception keywordException) {
                    this.currentKeywordFilter = null;
                    this.keywordComboBox.BackColor = System.Drawing.SystemColors.Window;
                    MessageBox.Show(this, keywordException.Message, "Invalid Keyword Filter");
                }
            }
            this.EndUpdateListView?.Invoke(this, EventArgs.Empty);
        }


        private void clearKeywordButton_Click(object sender, EventArgs e) {
            this.keywordFilterHelper.Reset(this);
            this.caseSensitiveCheckBox.Checked = false;
            this.filterCounterTooltip.Clear();
            this.applyKeywordButton_Click(sender, e);
        }



        /// <summary>
        /// Sets the textbox color to green if the current input is equal to the active filter
        /// </summary>
        private void validateInputSettings(object sender, EventArgs e) {
            if (this.keywordFilterHelper?.CurrentTextIsHelperText() == true) {
                //do nothing
            }
            else {
                if (this.keywordFilterHelper != null && this.keywordComboBox.ForeColor != this.keywordFilterHelper.UserTextColor)
                    this.keywordComboBox.ForeColor = this.keywordFilterHelper.UserTextColor;

                if (string.IsNullOrEmpty(this.keywordComboBox.Text) || this.currentKeywordFilter == null || !this.keywordComboBox.Text.Equals(this.currentKeywordFilter.InputString) || this.caseSensitiveCheckBox.Checked != this.currentKeywordFilter.CaseSensitive || !this.filterModeComboBox.SelectedText.Equals(this.currentKeywordFilter.InputFilterMode.ToString())) {
                    if (this.keywordComboBox.BackColor != System.Drawing.SystemColors.Window)
                        this.keywordComboBox.BackColor = System.Drawing.SystemColors.Window;
                }
                else if (this.keywordComboBox.Text.Equals(this.currentKeywordFilter.InputString) && this.caseSensitiveCheckBox.Checked == this.currentKeywordFilter.CaseSensitive && this.filterModeComboBox.SelectedText.Equals(this.currentKeywordFilter.InputFilterMode.ToString()))
                    if (this.keywordComboBox.BackColor != Color.LightGreen)
                        this.keywordComboBox.BackColor = Color.LightGreen;
            }
        }

        private void keywordComboBox_KeyDown(object sender, KeyEventArgs e) {

            if (e.KeyCode == Keys.Enter) {
                this.applyKeywordButton_Click(sender, e);
                e.Handled = true;
                e.SuppressKeyPress = true;//to disable the "Ding" sound
            }
            else if (e.KeyCode == Keys.Escape) {
                if (this.currentKeywordFilter != null && this.currentKeywordFilter.InputString != null) { //if (this.keywordComboBox.Tag is string) {
                    this.keywordComboBox.Text = this.currentKeywordFilter.InputString; //this.keywordComboBox.Text = this.keywordComboBox.Tag as string;
                }
                else {
                    this.keywordComboBox.Text = "";
                }
            }
        }

        public void Clear() {
            this.UnfilteredList.Clear();
            this.clearKeywordButton_Click(null, null);
            this.filterCounterTooltip.Clear();
        }

        internal class KeywordFilter {
            public enum FilterMode { ExactPhrase, AllWords, AnyWord, RegEx }

            public string InputString;
            public FilterMode InputFilterMode;
            public bool CaseSensitive;
            public int ColumnIndex;

            internal KeywordFilter(string filterString, FilterMode filterMode, bool caseSensitive, int columnIndex) {
                this.InputString = filterString;
                this.InputFilterMode = filterMode;
                this.CaseSensitive = caseSensitive;
                this.ColumnIndex = columnIndex;
            }

            internal bool Matches(ListViewItem item) {
                return matches(item, this.InputString, this.InputFilterMode, this.CaseSensitive, this.ColumnIndex);

            }

            private static bool matches(ListViewItem item, string filterString, FilterMode inputFilterMode, bool caseSensitive, int columnIndex) {
                if (filterString == null || filterString == String.Empty)
                    return true;
                if (inputFilterMode == FilterMode.ExactPhrase) {

                    if (caseSensitive) {
                        ListViewItem listViewItem = item as ListViewItem;
                        return matchesExactPhrase(listViewItem, text => text?.Contains(filterString) == true, columnIndex);
                    }
                    else {
                        ListViewItem listViewItem = item as ListViewItem;
                        return matchesExactPhrase(listViewItem, text => System.Globalization.CultureInfo.InvariantCulture.CompareInfo.IndexOf(text, filterString, System.Globalization.CompareOptions.IgnoreCase) >= 0, columnIndex);
                    }
                }
                else if (inputFilterMode == FilterMode.AllWords) {
                    string[] inputWords = filterString.Split(null);
                    foreach (string word in inputWords)
                        if (!matches(item, word, FilterMode.ExactPhrase, caseSensitive, columnIndex))
                            return false;
                    return true;
                }
                else if (inputFilterMode == FilterMode.AnyWord) {

                    string[] inputWords = filterString.Split(null);
                    foreach (string word in inputWords) {
                        if (matches(item, word, FilterMode.ExactPhrase, caseSensitive, columnIndex))
                            return true;
                    }
                    return false;
                }
                else if (inputFilterMode == FilterMode.RegEx) {

                    Regex regex = new Regex(filterString);
                    ListViewItem listViewItem = item as ListViewItem;
                    return matchesExactPhrase(listViewItem, text => regex.IsMatch(text), columnIndex);
                }
                else
                    throw new Exception("Invalid FilterMode");
            }

            private static bool matchesExactPhrase(ListViewItem listViewItem, Func<string, bool> filterContains, int columnIndex) {
                if (columnIndex > 0) {
                    if (filterContains(listViewItem.SubItems[columnIndex - 1].Text))
                        return true;
                }
                else {
                    foreach (ListViewItem.ListViewSubItem subItem in listViewItem.SubItems)
                        if (filterContains(subItem.Text))
                            return true;
                    if (listViewItem.Tag is IEnumerable<string>) {
                        foreach (string attribute in (listViewItem.Tag as IEnumerable<string>))
                            if (filterContains(attribute))
                                return true;
                    }
                    else if (listViewItem.Tag is string s) {
                        if (filterContains(s))
                            return true;
                    }
                    else if (listViewItem.Tag is KeyValuePair<string, string> kvp) {
                        if (filterContains(kvp.Key))
                            return true;
                        if (filterContains(kvp.Value))
                            return true;
                    }

                    else if (listViewItem.Tag is Tuple<System.Collections.Specialized.NameValueCollection, byte[], Encoding> tuple) {
                        foreach (string key in tuple.Item1.Keys) {
                            if (filterContains(key))//email header name
                                return true;
                            if (filterContains(tuple.Item1[key]))//email header value
                                return true;
                        }
                        try {
                            if (filterContains(tuple.Item3.GetString(tuple.Item2)))//email body
                                return true;
                        }
                        catch {
                            //Pokemon exception handling, "Gotta catch 'em all"
                            SharedUtils.Logger.Log("Unable to decode email body for keyword filter search.", SharedUtils.Logger.EventLogEntryType.Error);
                        }
                    }
                    else if(listViewItem.Tag is PacketHandlerFramework.NetworkCredential) {
                        //do nothing
                    }
#if DEBUG
                    else if (listViewItem.Tag != null) {
                        //unknown tag?
                        Type t = listViewItem.Tag.GetType();
                        System.Diagnostics.Debugger.Break();
                    }
#endif

                }
                return false;
            }
        }
    }
}
