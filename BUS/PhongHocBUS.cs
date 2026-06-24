using System;
using System.Data;
using QuanLyLichHoc.DAL;

namespace QuanLyLichHoc.BUS
{
    public class PhongHocBUS
    {
        private readonly PhongHocDAL dal = new PhongHocDAL();

        public DataTable GetAll() { return dal.GetAll(); }
        public DataTable Search(string keyword) { return dal.Search(keyword ?? string.Empty); }

        public void Insert(string maPhong, string tenPhong, string sucChua)
        {
            int capacity = Validate(maPhong, tenPhong, sucChua);
            dal.Insert(maPhong.Trim(), tenPhong.Trim(), capacity);
        }

        public void Update(string maPhong, string tenPhong, string sucChua)
        {
            int capacity = Validate(maPhong, tenPhong, sucChua);
            dal.Update(maPhong.Trim(), tenPhong.Trim(), capacity);
        }

        public void Delete(string maPhong)
        {
            if (string.IsNullOrWhiteSpace(maPhong)) throw new ArgumentException("Vui long chon phong hoc.");
            dal.Delete(maPhong.Trim());
        }

        private int Validate(string maPhong, string tenPhong, string sucChua)
        {
            if (string.IsNullOrWhiteSpace(maPhong) || string.IsNullOrWhiteSpace(tenPhong))
                throw new ArgumentException("Ma phong va ten phong khong duoc de trong.");
            int capacity;
            if (!int.TryParse(sucChua, out capacity) || capacity <= 0)
                throw new ArgumentException("Suc chua phai la so nguyen duong.");
            return capacity;
        }
    }
}
