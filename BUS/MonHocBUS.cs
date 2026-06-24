using System;
using System.Data;
using QuanLyLichHoc.DAL;

namespace QuanLyLichHoc.BUS
{
    public class MonHocBUS
    {
        private readonly MonHocDAL dal = new MonHocDAL();

        public DataTable GetAll() { return dal.GetAll(); }
        public DataTable Search(string keyword) { return dal.Search(keyword ?? string.Empty); }

        public void Insert(string maMH, string tenMH, string soTinChi, string maGV)
        {
            int tinChi = Validate(maMH, tenMH, soTinChi, maGV);
            dal.Insert(maMH.Trim(), tenMH.Trim(), tinChi, maGV);
        }

        public void Update(string maMH, string tenMH, string soTinChi, string maGV)
        {
            int tinChi = Validate(maMH, tenMH, soTinChi, maGV);
            dal.Update(maMH.Trim(), tenMH.Trim(), tinChi, maGV);
        }

        public void Delete(string maMH)
        {
            if (string.IsNullOrWhiteSpace(maMH)) throw new ArgumentException("Vui long chon mon hoc.");
            dal.Delete(maMH.Trim());
        }

        private int Validate(string maMH, string tenMH, string soTinChi, string maGV)
        {
            if (string.IsNullOrWhiteSpace(maMH) || string.IsNullOrWhiteSpace(tenMH) || string.IsNullOrWhiteSpace(maGV))
                throw new ArgumentException("Ma mon, ten mon va giang vien khong duoc de trong.");
            int tinChi;
            if (!int.TryParse(soTinChi, out tinChi) || tinChi <= 0)
                throw new ArgumentException("So tin chi phai la so nguyen duong.");
            return tinChi;
        }
    }
}
