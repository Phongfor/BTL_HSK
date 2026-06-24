using System.Windows.Forms;
using QuanLyLichHoc.BUS;

namespace QuanLyLichHoc.GUI
{
    public class LopHocForm : BaseCrudForm
    {
        private readonly LopHocBUS bus = new LopHocBUS();

        public LopHocForm() : base("Quan ly lop hoc")
        {
            AddTextInput("MaLop", "Ma lop");
            AddTextInput("TenLop", "Ten lop");
            AddTextInput("KhoaHoc", "Khoa hoc");
        }

        protected override void LoadData() { grid.DataSource = bus.GetAll(); }
        protected override void SearchData(string keyword) { grid.DataSource = bus.Search(keyword); }
        protected override void AddRecord() { bus.Insert(Value("MaLop"), Value("TenLop"), Value("KhoaHoc")); }
        protected override void UpdateRecord() { bus.Update(Value("MaLop"), Value("TenLop"), Value("KhoaHoc")); }
        protected override void DeleteRecord() { bus.Delete(Value("MaLop")); }

        protected override void FillInputsFromGrid(DataGridViewRow row)
        {
            SetValue("MaLop", row.Cells["MaLop"].Value);
            SetValue("TenLop", row.Cells["TenLop"].Value);
            SetValue("KhoaHoc", row.Cells["KhoaHoc"].Value);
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
            // LopHocForm
            // 
            this.ClientSize = new System.Drawing.Size(1015, 585);
            this.Name = "LopHocForm";
            this.ResumeLayout(false);

        }
    }
}
