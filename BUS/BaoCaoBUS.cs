using System;
using System.Data;
using QuanLyLichHoc.DAL;

namespace QuanLyLichHoc.BUS
{
    public class BaoCaoBUS
    {
        private readonly BaoCaoDAL dal = new BaoCaoDAL();

        public DataTable GetLichHocTheoLop(string maLop, DateTime tuNgay, DateTime denNgay)
        {
            ValidateRange(tuNgay, denNgay);
            return dal.GetLichHocTheoLop(maLop ?? string.Empty, tuNgay, denNgay);
        }

        public DataTable GetThongKeSoTietGiangVien(DateTime tuNgay, DateTime denNgay)
        {
            ValidateRange(tuNgay, denNgay);
            return dal.GetThongKeSoTietGiangVien(tuNgay, denNgay);
        }

        public DataTable GetDanhSachGiangVien()
        {
            return dal.GetDanhSachGiangVien();
        }

        private void ValidateRange(DateTime tuNgay, DateTime denNgay)
        {
            if (tuNgay.Date > denNgay.Date)
            {
                throw new ArgumentException("Tu ngay khong duoc lon hon den ngay.");
            }
        }
    }
}
