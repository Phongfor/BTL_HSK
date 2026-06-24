using System;
using System.Data;
using QuanLyLichHoc.DAL;

namespace QuanLyLichHoc.BUS
{
    public class ThoiKhoaBieuBUS
    {
        private readonly ThoiKhoaBieuDAL dal = new ThoiKhoaBieuDAL();

        public DataTable GetAll() { return dal.GetAll(); }
        public DataTable Search(string keyword) { return dal.Search(keyword ?? string.Empty); }
        public DataTable GetByWeek(DateTime tuNgay, DateTime denNgay, string maLop)
        {
            if (tuNgay.Date > denNgay.Date)
            {
                throw new ArgumentException("Ngay bat dau tuan khong hop le.");
            }

            return dal.GetByWeek(tuNgay.Date, denNgay.Date, maLop ?? string.Empty);
        }

        public void Insert(string maMH, string maGV, string maLop, string maPhong, string thuHoc, string tietBatDau, string tietKetThuc, DateTime ngayHoc)
        {
            int start;
            int end;
            Validate(maMH, maGV, maLop, maPhong, thuHoc, tietBatDau, tietKetThuc, out start, out end);
            if (dal.IsDuplicate(0, maGV, maLop, maPhong, ngayHoc, start, end))
                throw new ArgumentException("Lich bi trung giang vien, lop hoc hoac phong hoc trong cung thoi gian.");
            dal.Insert(maMH, maLop, maPhong, thuHoc, start, end, ngayHoc);
        }

        public void Update(string maTKB, string maMH, string maGV, string maLop, string maPhong, string thuHoc, string tietBatDau, string tietKetThuc, DateTime ngayHoc)
        {
            int id;
            if (!int.TryParse(maTKB, out id)) throw new ArgumentException("Vui long chon thoi khoa bieu.");
            int start;
            int end;
            Validate(maMH, maGV, maLop, maPhong, thuHoc, tietBatDau, tietKetThuc, out start, out end);
            if (dal.IsDuplicate(id, maGV, maLop, maPhong, ngayHoc, start, end))
                throw new ArgumentException("Lich bi trung giang vien, lop hoc hoac phong hoc trong cung thoi gian.");
            dal.Update(id, maMH, maLop, maPhong, thuHoc, start, end, ngayHoc);
        }

        public void Delete(string maTKB)
        {
            int id;
            if (!int.TryParse(maTKB, out id)) throw new ArgumentException("Vui long chon thoi khoa bieu.");
            dal.Delete(id);
        }

        private void Validate(string maMH, string maGV, string maLop, string maPhong, string thuHoc, string tietBatDau, string tietKetThuc, out int start, out int end)
        {
            if (string.IsNullOrWhiteSpace(maMH) || string.IsNullOrWhiteSpace(maGV) || string.IsNullOrWhiteSpace(maLop)
                || string.IsNullOrWhiteSpace(maPhong) || string.IsNullOrWhiteSpace(thuHoc))
                throw new ArgumentException("Vui long nhap day du thong tin thoi khoa bieu.");
            if (!int.TryParse(tietBatDau, out start) || !int.TryParse(tietKetThuc, out end) || start <= 0 || end <= 0 || start > end)
                throw new ArgumentException("Tiet bat dau/ket thuc khong hop le.");
        }
    }
}
