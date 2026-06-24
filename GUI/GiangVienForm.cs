using System.Windows.Forms;
using QuanLyLichHoc.BUS;

namespace QuanLyLichHoc.GUI
{
    public class GiangVienForm : BaseCrudForm
    {
        private readonly GiangVienBUS bus = new GiangVienBUS();

        public GiangVienForm() : base("Quan ly giang vien")
        {
            AddTextInput("MaGV", "Ma giang vien");
            AddTextInput("TenGV", "Ho ten");
            AddTextInput("SDT", "So dien thoai");
            AddTextInput("Email", "Email");
        }

        protected override void LoadData() { grid.DataSource = bus.GetAll(); }
        protected override void SearchData(string keyword) { grid.DataSource = bus.Search(keyword); }
        protected override void AddRecord() { bus.Insert(Value("MaGV"), Value("TenGV"), Value("SDT"), Value("Email")); }
        protected override void UpdateRecord() { bus.Update(Value("MaGV"), Value("TenGV"), Value("SDT"), Value("Email")); }
        protected override void DeleteRecord() { bus.Delete(Value("MaGV")); }

        protected override void FillInputsFromGrid(DataGridViewRow row)
        {
            SetValue("MaGV", row.Cells["MaGV"].Value);
            SetValue("TenGV", row.Cells["TenGV"].Value);
            SetValue("SDT", row.Cells["SDT"].Value);
            SetValue("Email", row.Cells["Email"].Value);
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
            // GiangVienForm
            // 
            this.ClientSize = new System.Drawing.Size(1495, 856);
            this.Name = "GiangVienForm";
            this.ResumeLayout(false);

        }
    }
}
