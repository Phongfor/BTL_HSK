using System;
using System.Data;
using QuanLyLichHoc.DAL;

namespace QuanLyLichHoc.BUS
{
    public class LopHocBUS
    {
        private readonly LopHocDAL dal = new LopHocDAL();

        public DataTable GetAll() { return dal.GetAll(); }
        public DataTable Search(string keyword) { return dal.Search(keyword ?? string.Empty); }

        public void Insert(string maLop, string tenLop, string khoaHoc)
        {
            Validate(maLop, tenLop, khoaHoc);
            dal.Insert(maLop.Trim(), tenLop.Trim(), khoaHoc.Trim());
        }

        public void Update(string maLop, string tenLop, string khoaHoc)
        {
            Validate(maLop, tenLop, khoaHoc);
            dal.Update(maLop.Trim(), tenLop.Trim(), khoaHoc.Trim());
        }

        public void Delete(string maLop)
        {
            if (string.IsNullOrWhiteSpace(maLop)) throw new ArgumentException("Vui long chon lop hoc.");
            dal.Delete(maLop.Trim());
        }

        private void Validate(string maLop, string tenLop, string khoaHoc)
        {
            if (string.IsNullOrWhiteSpace(maLop) || string.IsNullOrWhiteSpace(tenLop) || string.IsNullOrWhiteSpace(khoaHoc))
                throw new ArgumentException("Ma lop, ten lop va khoa hoc khong duoc de trong.");
        }
    }
}
