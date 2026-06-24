using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;
using QuanLyLichHoc.BUS;

namespace QuanLyLichHoc.GUI
{
    public class BaoCaoForm : Form
    {
        private readonly BaoCaoBUS baoCaoBUS = new BaoCaoBUS();
        private readonly LopHocBUS lopHocBUS = new LopHocBUS();

        private ComboBox cboLoaiBaoCao = new ComboBox();
        private ComboBox cboLopHoc = new ComboBox();
        private DateTimePicker dtpTuNgay = new DateTimePicker();
        private DateTimePicker dtpDenNgay = new DateTimePicker();
        private DataGridView grid = new DataGridView();
        private DataTable currentData;
        private string currentTitle = "Bao cao";
        private int printRowIndex;

        public BaoCaoForm()
        {
            Text = "Bao cao";
            Dock = DockStyle.Fill;
            TopLevel = false;
            FormBorderStyle = FormBorderStyle.None;
            BackColor = UiHelper.Light;
            Font = new Font("Segoe UI", 10F);
            BuildLayout();

            Load += BaoCaoForm_Load;
            cboLoaiBaoCao.SelectedIndexChanged += CboLoaiBaoCao_SelectedIndexChanged;
        }

        private void BuildLayout()
        {
            Label header = new Label
            {
                Text = "Bao cao",
                Dock = DockStyle.Top,
                Height = 48,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = UiHelper.PrimaryDark,
                Padding = new Padding(12, 8, 0, 0)
            };

            FlowLayoutPanel filters = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 92,
                Padding = new Padding(12),
                BackColor = Color.White
            };

            AddComboFilter(filters, "Loai bao cao", cboLoaiBaoCao, 260);
            AddComboFilter(filters, "Lop hoc", cboLopHoc, 220);
            AddDateFilter(filters, "Tu ngay", dtpTuNgay);
            AddDateFilter(filters, "Den ngay", dtpDenNgay);

            Button btnXem = UiHelper.CreateButton("Xem");
            btnXem.Width = 95;
            btnXem.Margin = new Padding(8, 26, 8, 0);
            btnXem.Click += BtnXem_Click;

            Button btnIn = UiHelper.CreateButton("In");
            btnIn.Width = 95;
            btnIn.Margin = new Padding(8, 26, 8, 0);
            btnIn.Click += BtnIn_Click;

            Button btnCrystal = UiHelper.CreateButton("Xem Crystal");
            btnCrystal.Width = 130;
            btnCrystal.Margin = new Padding(8, 26, 8, 0);
            btnCrystal.BackColor = Color.FromArgb(22, 163, 74);
            btnCrystal.Click += BtnCrystal_Click;

            filters.Controls.AddRange(new Control[] { btnXem, btnIn, btnCrystal });

            UiHelper.StyleGrid(grid);
            grid.Dock = DockStyle.Fill;
            grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            Controls.Add(grid);
            Controls.Add(filters);
            Controls.Add(header);
        }

        private void BaoCaoForm_Load(object sender, EventArgs e)
        {
            cboLoaiBaoCao.Items.AddRange(new object[]
            {
                "In lich hoc theo lop",
                "Thong ke so tiet day cua giang vien",
                "Danh sach giang vien"
            });
            cboLoaiBaoCao.SelectedIndex = 0;

            LoadLopHoc();
            dtpTuNgay.Value = DateTime.Today.AddDays(-7);
            dtpDenNgay.Value = DateTime.Today.AddDays(14);
            LoadReport();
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

        private void LoadReport()
        {
            try
            {
                string maLop = cboLopHoc.SelectedValue == null ? string.Empty : cboLopHoc.SelectedValue.ToString();

                if (cboLoaiBaoCao.SelectedIndex == 0)
                {
                    currentTitle = "Bao cao lich hoc theo lop";
                    currentData = baoCaoBUS.GetLichHocTheoLop(maLop, dtpTuNgay.Value, dtpDenNgay.Value);
                }
                else if (cboLoaiBaoCao.SelectedIndex == 1)
                {
                    currentTitle = "Thong ke so tiet day cua giang vien";
                    currentData = baoCaoBUS.GetThongKeSoTietGiangVien(dtpTuNgay.Value, dtpDenNgay.Value);
                }
                else
                {
                    currentTitle = "Danh sach giang vien";
                    currentData = baoCaoBUS.GetDanhSachGiangVien();
                }

                grid.DataSource = currentData;
                cboLopHoc.Enabled = cboLoaiBaoCao.SelectedIndex == 0;
                dtpTuNgay.Enabled = cboLoaiBaoCao.SelectedIndex != 2;
                dtpDenNgay.Enabled = cboLoaiBaoCao.SelectedIndex != 2;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnXem_Click(object sender, EventArgs e)
        {
            LoadReport();
        }

        private void BtnIn_Click(object sender, EventArgs e)
        {
            if (currentData == null || currentData.Rows.Count == 0)
            {
                MessageBox.Show("Khong co du lieu de in.", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            printRowIndex = 0;
            PrintDocument document = new PrintDocument();
            document.DefaultPageSettings.Landscape = true;
            document.PrintPage += PrintDocument_PrintPage;

            PrintPreviewDialog preview = new PrintPreviewDialog();
            preview.Document = document;
            preview.WindowState = FormWindowState.Maximized;
            preview.ShowDialog();
        }

        private void BtnCrystal_Click(object sender, EventArgs e)
        {
            try
            {
                if (currentData == null)
                {
                    LoadReport();
                }

                string reportPath = GetCrystalReportPath();
                CrystalReportService.ShowReport(reportPath, currentData, currentTitle);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Crystal Report", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private string GetCrystalReportPath()
        {
            string fileName;
            if (cboLoaiBaoCao.SelectedIndex == 0)
                fileName = "LichHocTheoLop.rpt";
            else if (cboLoaiBaoCao.SelectedIndex == 1)
                fileName = "ThongKeSoTietGiangVien.rpt";
            else
                fileName = "DanhSachGiangVien.rpt";

            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports", fileName);
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            int left = e.MarginBounds.Left;
            int top = e.MarginBounds.Top;
            int y = top;
            int rowHeight = 28;
            int columnWidth = Math.Max(90, e.MarginBounds.Width / Math.Max(1, currentData.Columns.Count));

            Font titleFont = new Font("Segoe UI", 16F, FontStyle.Bold);
            Font headerFont = new Font("Segoe UI", 9F, FontStyle.Bold);
            Font bodyFont = new Font("Segoe UI", 9F);

            e.Graphics.DrawString(currentTitle, titleFont, Brushes.Black, left, y);
            y += 34;
            e.Graphics.DrawString("Ngay in: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"), bodyFont, Brushes.Black, left, y);
            y += 32;

            for (int c = 0; c < currentData.Columns.Count; c++)
            {
                Rectangle rect = new Rectangle(left + c * columnWidth, y, columnWidth, rowHeight);
                e.Graphics.FillRectangle(Brushes.LightSteelBlue, rect);
                e.Graphics.DrawRectangle(Pens.Gray, rect);
                e.Graphics.DrawString(currentData.Columns[c].ColumnName, headerFont, Brushes.Black, rect);
            }
            y += rowHeight;

            while (printRowIndex < currentData.Rows.Count)
            {
                if (y + rowHeight > e.MarginBounds.Bottom)
                {
                    e.HasMorePages = true;
                    return;
                }

                DataRow row = currentData.Rows[printRowIndex];
                for (int c = 0; c < currentData.Columns.Count; c++)
                {
                    Rectangle rect = new Rectangle(left + c * columnWidth, y, columnWidth, rowHeight);
                    e.Graphics.DrawRectangle(Pens.Gray, rect);
                    string text = FormatPrintValue(row[c]);
                    e.Graphics.DrawString(text, bodyFont, Brushes.Black, rect);
                }

                y += rowHeight;
                printRowIndex++;
            }

            e.HasMorePages = false;
        }

        private string FormatPrintValue(object value)
        {
            if (value is DateTime)
            {
                return ((DateTime)value).ToString("dd/MM/yyyy");
            }

            return value == null ? string.Empty : value.ToString();
        }

        private void CboLoaiBaoCao_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (IsHandleCreated)
            {
                LoadReport();
            }
        }

        private void AddComboFilter(FlowLayoutPanel panel, string label, ComboBox combo, int width)
        {
            Panel wrapper = new Panel { Width = width, Height = 66, Margin = new Padding(8) };
            wrapper.Controls.Add(UiHelper.CreateLabel(label));
            combo.DropDownStyle = ComboBoxStyle.DropDownList;
            combo.Top = 28;
            combo.Width = width - 10;
            wrapper.Controls.Add(combo);
            panel.Controls.Add(wrapper);
        }

        private void AddDateFilter(FlowLayoutPanel panel, string label, DateTimePicker picker)
        {
            Panel wrapper = new Panel { Width = 140, Height = 66, Margin = new Padding(8) };
            wrapper.Controls.Add(UiHelper.CreateLabel(label));
            picker.Format = DateTimePickerFormat.Short;
            picker.Top = 28;
            picker.Width = 130;
            wrapper.Controls.Add(picker);
            panel.Controls.Add(wrapper);
        }
    }
}
