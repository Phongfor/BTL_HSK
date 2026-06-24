using System.Windows.Forms;
using QuanLyLichHoc.BUS;

namespace QuanLyLichHoc.GUI
{
    public class PhongHocForm : BaseCrudForm
    {
        private readonly PhongHocBUS bus = new PhongHocBUS();

        public PhongHocForm() : base("Quan ly phong hoc")
        {
            AddTextInput("MaPhong", "Ma phong");
            AddTextInput("TenPhong", "Ten phong");
            AddTextInput("SucChua", "Suc chua");
        }

        protected override void LoadData() { grid.DataSource = bus.GetAll(); }
        protected override void SearchData(string keyword) { grid.DataSource = bus.Search(keyword); }
        protected override void AddRecord() { bus.Insert(Value("MaPhong"), Value("TenPhong"), Value("SucChua")); }
        protected override void UpdateRecord() { bus.Update(Value("MaPhong"), Value("TenPhong"), Value("SucChua")); }
        protected override void DeleteRecord() { bus.Delete(Value("MaPhong")); }

        protected override void FillInputsFromGrid(DataGridViewRow row)
        {
            SetValue("MaPhong", row.Cells["MaPhong"].Value);
            SetValue("TenPhong", row.Cells["TenPhong"].Value);
            SetValue("SucChua", row.Cells["SucChua"].Value);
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
            // PhongHocForm
            // 
            this.ClientSize = new System.Drawing.Size(1015, 551);
            this.Name = "PhongHocForm";
            this.ResumeLayout(false);

        }
    }
}
