using System.Data;
using System.Windows.Forms;
using QuanLyLichHoc.BUS;

namespace QuanLyLichHoc.GUI
{
    public class MonHocForm : BaseCrudForm
    {
        private readonly MonHocBUS bus = new MonHocBUS();
        private readonly GiangVienBUS giangVienBUS = new GiangVienBUS();
        private ComboBox cboGiangVien = new ComboBox();

        public MonHocForm() : base("Quan ly mon hoc")
        {
            AddTextInput("MaMH", "Ma mon hoc");
            AddTextInput("TenMH", "Ten mon hoc");
            AddTextInput("SoTinChi", "So tin chi");
            AddTeacherCombo();
        }

        protected override void LoadData()
        {
            cboGiangVien.DataSource = giangVienBUS.GetAll();
            cboGiangVien.DisplayMember = "TenGV";
            cboGiangVien.ValueMember = "MaGV";
            grid.DataSource = bus.GetAll();
        }

        protected override void SearchData(string keyword) { grid.DataSource = bus.Search(keyword); }
        protected override void AddRecord() { bus.Insert(Value("MaMH"), Value("TenMH"), Value("SoTinChi"), SelectedTeacher()); }
        protected override void UpdateRecord() { bus.Update(Value("MaMH"), Value("TenMH"), Value("SoTinChi"), SelectedTeacher()); }
        protected override void DeleteRecord() { bus.Delete(Value("MaMH")); }

        protected override void FillInputsFromGrid(DataGridViewRow row)
        {
            SetValue("MaMH", row.Cells["MaMH"].Value);
            SetValue("TenMH", row.Cells["TenMH"].Value);
            SetValue("SoTinChi", row.Cells["SoTinChi"].Value);
            cboGiangVien.SelectedValue = row.Cells["MaGV"].Value;
        }

        protected override void ClearInputs()
        {
            base.ClearInputs();
            if (cboGiangVien.Items.Count > 0) cboGiangVien.SelectedIndex = 0;
        }

        private void AddTeacherCombo()
        {
            Panel wrapper = new Panel { Width = 230, Height = 62, Margin = new Padding(8) };
            Label label = UiHelper.CreateLabel("Giang vien phu trach");
            cboGiangVien.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGiangVien.Font = Font;
            cboGiangVien.Top = 26;
            cboGiangVien.Width = 220;
            cboGiangVien.SelectedIndexChanged += CboGiangVien_SelectedIndexChanged;
            wrapper.Controls.Add(label);
            wrapper.Controls.Add(cboGiangVien);
            inputPanel.Controls.Add(wrapper);
        }

        private string SelectedTeacher()
        {
            return cboGiangVien.SelectedValue == null ? string.Empty : cboGiangVien.SelectedValue.ToString();
        }

        private void CboGiangVien_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            // Event bat buoc theo yeu cau WinForms; combo duoc dung khi them/sua mon hoc.
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // btnAdd
            // 
            this.btnAdd.FlatAppearance.BorderSize = 0;
            // 
            // btnUpdate
            // 
            this.btnUpdate.FlatAppearance.BorderSize = 0;
            // 
            // btnDelete
            // 
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.Location = new System.Drawing.Point(253, 11);
            // 
            // btnClear
            // 
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.Location = new System.Drawing.Point(369, 11);
            // 
            // MonHocForm
            // 
            this.ClientSize = new System.Drawing.Size(1495, 856);
            this.Name = "MonHocForm";
            this.ResumeLayout(false);

        }
    }
}
