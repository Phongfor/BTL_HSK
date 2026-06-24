using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyLichHoc.GUI
{
    public class BaseCrudForm : Form
    {
        protected readonly Dictionary<string, TextBox> Inputs = new Dictionary<string, TextBox>();
        protected DataGridView grid = new DataGridView();
        protected TextBox txtSearch = UiHelper.CreateTextBox();
        protected FlowLayoutPanel inputPanel = new FlowLayoutPanel();
        protected Button btnAdd = UiHelper.CreateButton("Them");
        protected Button btnUpdate = UiHelper.CreateButton("Sua");
        protected Button btnDelete = UiHelper.CreateButton("Xoa");
        protected Button btnClear = UiHelper.CreateButton("Lam moi");

        public BaseCrudForm() : this("Quan ly du lieu")
        {
        }

        protected BaseCrudForm(string title)
        {
            Text = title;
            Dock = DockStyle.Fill;
            TopLevel = false;
            FormBorderStyle = FormBorderStyle.None;
            BackColor = UiHelper.Light;
            Font = new Font("Segoe UI", 10F);
            BuildLayout(title);

            Load += BaseCrudForm_Load;
            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click += BtnClear_Click;
            grid.CellClick += Grid_CellClick;
            txtSearch.TextChanged += TxtSearch_TextChanged;
        }

        protected void AddTextInput(string key, string label, bool readOnly = false)
        {
            Panel wrapper = new Panel { Width = 230, Height = 62, Margin = new Padding(8) };
            Label lbl = UiHelper.CreateLabel(label);
            TextBox txt = UiHelper.CreateTextBox();
            txt.Top = 26;
            txt.Width = 220;
            txt.ReadOnly = readOnly;
            wrapper.Controls.Add(lbl);
            wrapper.Controls.Add(txt);
            inputPanel.Controls.Add(wrapper);
            Inputs[key] = txt;
        }

        protected string Value(string key)
        {
            return Inputs.ContainsKey(key) ? Inputs[key].Text.Trim() : string.Empty;
        }

        protected void SetValue(string key, object value)
        {
            if (Inputs.ContainsKey(key))
            {
                Inputs[key].Text = value == null ? string.Empty : value.ToString();
            }
        }

        protected virtual void ClearInputs()
        {
            foreach (TextBox textBox in Inputs.Values)
            {
                textBox.Clear();
            }
        }

        protected void RunAction(Action action)
        {
            try
            {
                action();
                LoadData();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BuildLayout(string title)
        {
            Label header = new Label
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 48,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = UiHelper.PrimaryDark,
                Padding = new Padding(12, 8, 0, 0)
            };

            inputPanel.Dock = DockStyle.Top;
            inputPanel.Height = 155;
            inputPanel.Padding = new Padding(10);
            inputPanel.BackColor = Color.White;

            FlowLayoutPanel buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 54,
                Padding = new Padding(18, 8, 0, 0),
                BackColor = Color.White
            };
            buttons.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnClear });

            Panel searchPanel = new Panel { Dock = DockStyle.Top, Height = 50, Padding = new Padding(18, 10, 18, 6), BackColor = UiHelper.Light };
            Label searchLabel = UiHelper.CreateLabel("Tim kiem");
            searchLabel.Top = 15;
            txtSearch.Left = 95;
            txtSearch.Top = 10;
            txtSearch.Width = 340;
            searchPanel.Controls.Add(searchLabel);
            searchPanel.Controls.Add(txtSearch);

            UiHelper.StyleGrid(grid);
            grid.Dock = DockStyle.Fill;

            Controls.Add(grid);
            Controls.Add(searchPanel);
            Controls.Add(buttons);
            Controls.Add(inputPanel);
            Controls.Add(header);
        }

        private void BaseCrudForm_Load(object sender, EventArgs e) { LoadData(); }
        private void BtnAdd_Click(object sender, EventArgs e) { RunAction(AddRecord); }
        private void BtnUpdate_Click(object sender, EventArgs e) { RunAction(UpdateRecord); }
        private void BtnDelete_Click(object sender, EventArgs e) { RunAction(DeleteRecord); }
        private void BtnClear_Click(object sender, EventArgs e) { ClearInputs(); }
        private void TxtSearch_TextChanged(object sender, EventArgs e) { SearchData(txtSearch.Text); }
        private void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) FillInputsFromGrid(grid.Rows[e.RowIndex]);
        }

        protected virtual void LoadData() { }
        protected virtual void SearchData(string keyword) { }
        protected virtual void FillInputsFromGrid(DataGridViewRow row) { }
        protected virtual void AddRecord() { }
        protected virtual void UpdateRecord() { }
        protected virtual void DeleteRecord() { }
    }
}
