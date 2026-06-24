using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QuanLyLichHoc.BUS;

namespace QuanLyLichHoc.GUI
{
    public class ThoiKhoaBieuLuoiForm : Form
    {
        private readonly ThoiKhoaBieuBUS thoiKhoaBieuBUS = new ThoiKhoaBieuBUS();
        private readonly LopHocBUS lopHocBUS = new LopHocBUS();

        private DateTimePicker dtpTuan = new DateTimePicker();
        private ComboBox cboLopHoc = new ComboBox();
        private Label lblRange = new Label();
        private DataGridView grid = new DataGridView();

        public ThoiKhoaBieuLuoiForm()
        {
            Text = "Xem thoi khoa bieu dang luoi";
            Dock = DockStyle.Fill;
            TopLevel = false;
            FormBorderStyle = FormBorderStyle.None;
            BackColor = UiHelper.Light;
            Font = new Font("Segoe UI", 10F);
            BuildLayout();

            Load += ThoiKhoaBieuLuoiForm_Load;
            dtpTuan.ValueChanged += DtpTuan_ValueChanged;
            cboLopHoc.SelectedIndexChanged += CboLopHoc_SelectedIndexChanged;
        }

        private void BuildLayout()
        {
            Label header = new Label
            {
                Text = "Xem thoi khoa bieu dang luoi",
                Dock = DockStyle.Top,
                Height = 48,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = UiHelper.PrimaryDark,
                Padding = new Padding(12, 8, 0, 0)
            };

            Panel filterPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 86,
                BackColor = Color.White,
                Padding = new Padding(18, 12, 18, 8)
            };

            Label lblTuan = UiHelper.CreateLabel("Chon ngay trong tuan");
            lblTuan.Location = new Point(18, 12);
            dtpTuan.Format = DateTimePickerFormat.Short;
            dtpTuan.Location = new Point(18, 40);
            dtpTuan.Width = 170;

            Label lblLop = UiHelper.CreateLabel("Lop hoc");
            lblLop.Location = new Point(220, 12);
            cboLopHoc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLopHoc.Location = new Point(220, 40);
            cboLopHoc.Width = 250;

            Button btnCurrentWeek = UiHelper.CreateButton("Tuan nay");
            btnCurrentWeek.Location = new Point(500, 33);
            btnCurrentWeek.Width = 120;
            btnCurrentWeek.Click += BtnCurrentWeek_Click;

            lblRange.Location = new Point(650, 42);
            lblRange.Width = 380;
            lblRange.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblRange.ForeColor = UiHelper.PrimaryDark;

            filterPanel.Controls.AddRange(new Control[] { lblTuan, dtpTuan, lblLop, cboLopHoc, btnCurrentWeek, lblRange });

            UiHelper.StyleGrid(grid);
            grid.Dock = DockStyle.Fill;
            grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopLeft;
            grid.RowTemplate.Height = 82;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            grid.ColumnHeadersHeight = 38;

            Controls.Add(grid);
            Controls.Add(filterPanel);
            Controls.Add(header);
        }

        private void ThoiKhoaBieuLuoiForm_Load(object sender, EventArgs e)
        {
            LoadLopHoc();
            LoadGrid();
        }

        private void LoadLopHoc()
        {
            DataTable source = lopHocBUS.GetAll();
            DataTable table = source.Clone();
            table.Rows.Add(string.Empty, "Tat ca lop", string.Empty);
            foreach (DataRow row in source.Rows)
            {
                table.ImportRow(row);
            }

            cboLopHoc.DataSource = table;
            cboLopHoc.DisplayMember = "TenLop";
            cboLopHoc.ValueMember = "MaLop";
        }

        private void LoadGrid()
        {
            try
            {
                DateTime monday = GetMonday(dtpTuan.Value);
                DateTime sunday = monday.AddDays(6);
                lblRange.Text = "Tuan: " + monday.ToString("dd/MM/yyyy") + " - " + sunday.ToString("dd/MM/yyyy");

                string maLop = cboLopHoc.SelectedValue == null ? string.Empty : cboLopHoc.SelectedValue.ToString();
                DataTable data = thoiKhoaBieuBUS.GetByWeek(monday, sunday, maLop);
                grid.DataSource = BuildScheduleGrid(data);
                FormatGridColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private DataTable BuildScheduleGrid(DataTable source)
        {
            DataTable table = new DataTable();
            table.Columns.Add("Tiet");
            table.Columns.Add("Thu 2");
            table.Columns.Add("Thu 3");
            table.Columns.Add("Thu 4");
            table.Columns.Add("Thu 5");
            table.Columns.Add("Thu 6");
            table.Columns.Add("Thu 7");
            table.Columns.Add("Chu nhat");

            int maxTiet = 12;
            foreach (DataRow row in source.Rows)
            {
                int tietKetThuc = Convert.ToInt32(row["TietKetThuc"]);
                if (tietKetThuc > maxTiet) maxTiet = tietKetThuc;
            }

            for (int tiet = 1; tiet <= maxTiet; tiet++)
            {
                DataRow newRow = table.NewRow();
                newRow["Tiet"] = "Tiet " + tiet;
                table.Rows.Add(newRow);
            }

            foreach (DataRow row in source.Rows)
            {
                string columnName = NormalizeDay(row["ThuHoc"].ToString());
                if (!table.Columns.Contains(columnName)) continue;

                int start = Convert.ToInt32(row["TietBatDau"]);
                int end = Convert.ToInt32(row["TietKetThuc"]);
                string cellText = row["TenMH"] + Environment.NewLine
                    + "Lop: " + row["TenLop"] + Environment.NewLine
                    + "GV: " + row["TenGV"] + Environment.NewLine
                    + "Phong: " + row["TenPhong"];

                for (int tiet = start; tiet <= end && tiet <= table.Rows.Count; tiet++)
                {
                    string current = table.Rows[tiet - 1][columnName].ToString();
                    table.Rows[tiet - 1][columnName] = string.IsNullOrWhiteSpace(current)
                        ? cellText
                        : current + Environment.NewLine + "-----" + Environment.NewLine + cellText;
                }
            }

            return table;
        }

        private void FormatGridColumns()
        {
            if (grid.Columns.Count == 0) return;
            grid.Columns["Tiet"].Width = 80;
            grid.Columns["Tiet"].DefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            for (int i = 1; i < grid.Columns.Count; i++)
            {
                grid.Columns[i].MinimumWidth = 150;
            }
        }

        private DateTime GetMonday(DateTime date)
        {
            int diff = ((int)date.DayOfWeek + 6) % 7;
            return date.Date.AddDays(-diff);
        }

        private string NormalizeDay(string thuHoc)
        {
            thuHoc = (thuHoc ?? string.Empty).Trim();
            if (thuHoc.Equals("Chu nhat", StringComparison.OrdinalIgnoreCase) || thuHoc.Equals("Chu Nhat", StringComparison.OrdinalIgnoreCase))
                return "Chu nhat";
            return thuHoc;
        }

        private void DtpTuan_ValueChanged(object sender, EventArgs e)
        {
            LoadGrid();
        }

        private void CboLopHoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadGrid();
        }

        private void BtnCurrentWeek_Click(object sender, EventArgs e)
        {
            dtpTuan.Value = DateTime.Today;
        }
    }
}
