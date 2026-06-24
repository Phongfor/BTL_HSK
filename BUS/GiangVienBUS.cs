using System;
using System.Data;
using QuanLyLichHoc.DAL;

namespace QuanLyLichHoc.BUS
{
    public class GiangVienBUS
    {
        private readonly GiangVienDAL dal = new GiangVienDAL();

        public DataTable GetAll() { return dal.GetAll(); }
        public DataTable Search(string keyword) { return dal.Search(keyword ?? string.Empty); }

        public void Insert(string maGV, string tenGV, string sdt, string email)
        {
            Validate(maGV, tenGV, sdt, email);
            dal.Insert(maGV.Trim(), tenGV.Trim(), sdt.Trim(), email.Trim());
        }

        public void Update(string maGV, string tenGV, string sdt, string email)
        {
            Validate(maGV, tenGV, sdt, email);
            dal.Update(maGV.Trim(), tenGV.Trim(), sdt.Trim(), email.Trim());
        }

        public void Delete(string maGV)
        {
            if (string.IsNullOrWhiteSpace(maGV)) throw new ArgumentException("Vui long chon giang vien.");
            dal.Delete(maGV.Trim());
        }

        private void Validate(string maGV, string tenGV, string sdt, string email)
        {
            if (string.IsNullOrWhiteSpace(maGV) || string.IsNullOrWhiteSpace(tenGV))
                throw new ArgumentException("Ma giang vien va ho ten khong duoc de trong.");
            if (!string.IsNullOrWhiteSpace(email) && !email.Contains("@"))
                throw new ArgumentException("Email khong hop le.");
        }
    }
}
