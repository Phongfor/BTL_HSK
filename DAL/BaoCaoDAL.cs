using System;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyLichHoc.DAL
{
    public class BaoCaoDAL
    {
        private readonly DataProvider provider = new DataProvider();

        public DataTable GetLichHocTheoLop(string maLop, DateTime tuNgay, DateTime denNgay)
        {
            string sql = @"SELECT tkb.NgayHoc, tkb.ThuHoc, tkb.TietBatDau, tkb.TietKetThuc,
                                  lh.MaLop, lh.TenLop, mh.MaMH, mh.TenMH, gv.MaGV, gv.TenGV,
                                  ph.MaPhong, ph.TenPhong
                           FROM ThoiKhoaBieu tkb
                           INNER JOIN LopHoc lh ON tkb.MaLop = lh.MaLop
                           INNER JOIN MonHoc mh ON tkb.MaMH = mh.MaMH
                           INNER JOIN GiangVien gv ON mh.MaGV = gv.MaGV
                           INNER JOIN PhongHoc ph ON tkb.MaPhong = ph.MaPhong
                           WHERE (@MaLop = '' OR tkb.MaLop = @MaLop)
                             AND tkb.NgayHoc >= @TuNgay
                             AND tkb.NgayHoc <= @DenNgay
                           ORDER BY tkb.NgayHoc, tkb.TietBatDau";
            return provider.ExecuteQuery(sql,
                new SqlParameter("@MaLop", maLop ?? string.Empty),
                new SqlParameter("@TuNgay", tuNgay.Date),
                new SqlParameter("@DenNgay", denNgay.Date));
        }

        public DataTable GetThongKeSoTietGiangVien(DateTime tuNgay, DateTime denNgay)
        {
            string sql = @"SELECT gv.MaGV, gv.TenGV, gv.SDT, gv.Email,
                                  COUNT(tkb.MaTKB) AS SoBuoiDay,
                                  ISNULL(SUM(tkb.TietKetThuc - tkb.TietBatDau + 1), 0) AS TongSoTiet
                           FROM GiangVien gv
                           LEFT JOIN MonHoc mh ON gv.MaGV = mh.MaGV
                           LEFT JOIN ThoiKhoaBieu tkb ON mh.MaMH = tkb.MaMH
                                AND tkb.NgayHoc >= @TuNgay
                                AND tkb.NgayHoc <= @DenNgay
                           GROUP BY gv.MaGV, gv.TenGV, gv.SDT, gv.Email
                           ORDER BY TongSoTiet DESC, gv.MaGV";
            return provider.ExecuteQuery(sql,
                new SqlParameter("@TuNgay", tuNgay.Date),
                new SqlParameter("@DenNgay", denNgay.Date));
        }

        public DataTable GetDanhSachGiangVien()
        {
            string sql = @"SELECT gv.MaGV, gv.TenGV, gv.SDT, gv.Email,
                                  COUNT(mh.MaMH) AS SoMonPhuTrach
                           FROM GiangVien gv
                           LEFT JOIN MonHoc mh ON gv.MaGV = mh.MaGV
                           GROUP BY gv.MaGV, gv.TenGV, gv.SDT, gv.Email
                           ORDER BY gv.MaGV";
            return provider.ExecuteQuery(sql);
        }
    }
}
