using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLyLichHoc.BUS;

namespace QuanLyLichHoc.GUI
{
    public class ThoiKhoaBieuForm : Form
    {
        private readonly ThoiKhoaBieuBUS bus = new ThoiKhoaBieuBUS();
        private readonly MonHocBUS monHocBUS = new MonHocBUS();
        private readonly LopHocBUS lopHocBUS = new LopHocBUS();
        private readonly PhongHocBUS phongHocBUS = new PhongHocBUS();

        private TextBox txtMaTKB = UiHelper.CreateTextBox();
        private TextBox txtTietBatDau = UiHelper.CreateTextBox();
        private TextBox txtTietKetThuc = UiHelper.CreateTextBox();
        private TextBox txtSearch = UiHelper.CreateTextBox();
        private ComboBox cboMonHoc = new ComboBox();
        private ComboBox cboLopHoc = new ComboBox();
        private ComboBox cboPhongHoc = new ComboBox();
        private ComboBox cboThuHoc = new ComboBox();
        private DateTimePicker dtpNgayHoc = new DateTimePicker();
        private DataGridView grid = new DataGridView();
        private Button btnAdd = UiHelper.CreateButton("Them");
        private Button btnUpdate = UiHelper.CreateButton("Sua");
        private Button btnDelete = UiHelper.CreateButton("Xoa");
        private Button btnClear = UiHelper.CreateButton("Lam moi");
        private readonly bool canEdit;

        public ThoiKhoaBieuForm(bool canEdit = true)
        {
            this.canEdit = canEdit;
            Text = "Quan ly thoi khoa bieu";
            Dock = DockStyle.Fill;
            TopLevel = false;
            FormBorderStyle = FormBorderStyle.None;
            BackColor = UiHelper.Light;
            Font = new Font("Segoe UI", 10F);
            BuildLayout();

            Load += ThoiKhoaBieuForm_Load;
            txtSearch.TextChanged += TxtSearch_TextChanged;
            grid.CellClick += Grid_CellClick;
            cboMonHoc.SelectedIndexChanged += CboMonHoc_SelectedIndexChanged;
            cboLopHoc.SelectedIndexChanged += CboLopHoc_SelectedIndexChanged;
        }

        private void BuildLayout()
        {
            Label header = new Label
            {
                Text = "Quan ly thoi khoa bieu",
                Dock = DockStyle.Top,
                Height = 48,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = UiHelper.PrimaryDark,
                Padding = new Padding(12, 8, 0, 0)
            };

            FlowLayoutPanel input = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 155, Padding = new Padding(10), BackColor = Color.White };
            AddInput(input, "Ma TKB", txtMaTKB, true);
            AddCombo(input, "Mon hoc", cboMonHoc);
            AddCombo(input, "Lop hoc", cboLopHoc);
            AddCombo(input, "Phong hoc", cboPhongHoc);
            AddCombo(input, "Thu hoc", cboThuHoc);
            AddInput(input, "Tiet bat dau", txtTietBatDau, false);
            AddInput(input, "Tiet ket thuc", txtTietKetThuc, false);
            AddDate(input, "Ngay hoc", dtpNgayHoc);

            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click += BtnClear_Click;

            FlowLayoutPanel buttons = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 54, Padding = new Padding(18, 8, 0, 0), BackColor = Color.White };
            buttons.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnClear });
            btnAdd.Enabled = canEdit;
            btnUpdate.Enabled = canEdit;
            btnDelete.Enabled = canEdit;

            Panel searchPanel = new Panel { Dock = DockStyle.Top, Height = 50, Padding = new Padding(18, 10, 18, 6), BackColor = UiHelper.Light };
            Label searchLabel = UiHelper.CreateLabel("Tim theo lop/mon");
            searchLabel.Top = 15;
            txtSearch.Left = 140;
            txtSearch.Top = 10;
            txtSearch.Width = 340;
            searchPanel.Controls.Add(searchLabel);
            searchPanel.Controls.Add(txtSearch);

            UiHelper.StyleGrid(grid);
            grid.Dock = DockStyle.Fill;
            Controls.Add(grid);
            Controls.Add(searchPanel);
            Controls.Add(buttons);
            Controls.Add(input);
            Controls.Add(header);
        }

        private void ThoiKhoaBieuForm_Load(object sender, EventArgs e)
        {
            LoadCombos();
            LoadData();
        }

        private void LoadCombos()
        {
            cboMonHoc.DataSource = monHocBUS.GetAll();
            cboMonHoc.DisplayMember = "TenMH";
            cboMonHoc.ValueMember = "MaMH";

            cboLopHoc.DataSource = lopHocBUS.GetAll();
            cboLopHoc.DisplayMember = "TenLop";
            cboLopHoc.ValueMember = "MaLop";

            cboPhongHoc.DataSource = phongHocBUS.GetAll();
            cboPhongHoc.DisplayMember = "TenPhong";
            cboPhongHoc.ValueMember = "MaPhong";

            cboThuHoc.Items.Clear();
            cboThuHoc.Items.AddRange(new object[] { "Thu 2", "Thu 3", "Thu 4", "Thu 5", "Thu 6", "Thu 7", "Chu nhat" });
            if (cboThuHoc.Items.Count > 0) cboThuHoc.SelectedIndex = 0;
        }

        private void LoadData()
        {
            try { grid.DataSource = bus.GetAll(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (!canEdit) return;
            RunAction(delegate
            {
                bus.Insert(Selected(cboMonHoc), SelectedMaGV(), Selected(cboLopHoc), Selected(cboPhongHoc), TextOf(cboThuHoc), txtTietBatDau.Text, txtTietKetThuc.Text, dtpNgayHoc.Value);
            });
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (!canEdit) return;
            RunAction(delegate
            {
                bus.Update(txtMaTKB.Text, Selected(cboMonHoc), SelectedMaGV(), Selected(cboLopHoc), Selected(cboPhongHoc), TextOf(cboThuHoc), txtTietBatDau.Text, txtTietKetThuc.Text, dtpNgayHoc.Value);
            });
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (!canEdit) return;
            RunAction(delegate { bus.Delete(txtMaTKB.Text); });
        }

        private void BtnClear_Click(object sender, EventArgs e) { ClearInputs(); }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            try { grid.DataSource = bus.Search(txtSearch.Text); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = grid.Rows[e.RowIndex];
            txtMaTKB.Text = row.Cells["MaTKB"].Value.ToString();
            cboMonHoc.SelectedValue = row.Cells["MaMH"].Value.ToString();
            cboLopHoc.SelectedValue = row.Cells["MaLop"].Value.ToString();
            cboPhongHoc.SelectedValue = row.Cells["MaPhong"].Value.ToString();
            cboThuHoc.Text = row.Cells["ThuHoc"].Value.ToString();
            txtTietBatDau.Text = row.Cells["TietBatDau"].Value.ToString();
            txtTietKetThuc.Text = row.Cells["TietKetThuc"].Value.ToString();
            dtpNgayHoc.Value = Convert.ToDateTime(row.Cells["NgayHoc"].Value);
        }

        private void RunAction(Action action)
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

        private void ClearInputs()
        {
            txtMaTKB.Clear();
            txtTietBatDau.Clear();
            txtTietKetThuc.Clear();
            if (cboMonHoc.Items.Count > 0) cboMonHoc.SelectedIndex = 0;
            if (cboLopHoc.Items.Count > 0) cboLopHoc.SelectedIndex = 0;
            if (cboPhongHoc.Items.Count > 0) cboPhongHoc.SelectedIndex = 0;
            if (cboThuHoc.Items.Count > 0) cboThuHoc.SelectedIndex = 0;
            dtpNgayHoc.Value = DateTime.Today;
        }

        private string SelectedMaGV()
        {
            if (cboMonHoc.SelectedItem is System.Data.DataRowView row)
            {
                return row["MaGV"].ToString();
            }

            return string.Empty;
        }

        private string Selected(ComboBox combo)
        {
            return combo.SelectedValue == null ? string.Empty : combo.SelectedValue.ToString();
        }

        private string TextOf(ComboBox combo)
        {
            return combo.Text.Trim();
        }

        private void CboMonHoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Lay MaGV cua mon hoc dang chon de kiem tra trung lich giang vien.
        }

        private void CboLopHoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Event theo yeu cau, du lieu duoc dung khi them/sua thoi khoa bieu.
        }

        private void AddInput(FlowLayoutPanel panel, string label, TextBox textBox, bool readOnly)
        {
            Panel wrapper = new Panel { Width = 180, Height = 62, Margin = new Padding(8) };
            wrapper.Controls.Add(UiHelper.CreateLabel(label));
            textBox.Top = 26;
            textBox.Width = 170;
            textBox.ReadOnly = readOnly;
            wrapper.Controls.Add(textBox);
            panel.Controls.Add(wrapper);
        }

        private void AddCombo(FlowLayoutPanel panel, string label, ComboBox combo)
        {
            Panel wrapper = new Panel { Width = 190, Height = 62, Margin = new Padding(8) };
            wrapper.Controls.Add(UiHelper.CreateLabel(label));
            combo.DropDownStyle = ComboBoxStyle.DropDownList;
            combo.Font = Font;
            combo.Top = 26;
            combo.Width = 180;
            wrapper.Controls.Add(combo);
            panel.Controls.Add(wrapper);
        }

        private void AddDate(FlowLayoutPanel panel, string label, DateTimePicker picker)
        {
            Panel wrapper = new Panel { Width = 190, Height = 62, Margin = new Padding(8) };
            wrapper.Controls.Add(UiHelper.CreateLabel(label));
            picker.Format = DateTimePickerFormat.Short;
            picker.Top = 26;
            picker.Width = 180;
            wrapper.Controls.Add(picker);
            panel.Controls.Add(wrapper);
        }
    }
}
