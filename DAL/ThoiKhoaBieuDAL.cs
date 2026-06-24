using System;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyLichHoc.DAL
{
    public class ThoiKhoaBieuDAL
    {
        private readonly DataProvider provider = new DataProvider();

        public DataTable GetAll()
        {
            return provider.ExecuteQuery(BaseSelect() + " ORDER BY tkb.NgayHoc, tkb.TietBatDau");
        }

        public DataTable Search(string keyword)
        {
            return provider.ExecuteQuery(BaseSelect() + @" WHERE lh.MaLop LIKE @Keyword OR lh.TenLop LIKE @Keyword
                                                          OR mh.MaMH LIKE @Keyword OR mh.TenMH LIKE @Keyword
                                                          ORDER BY tkb.NgayHoc, tkb.TietBatDau",
                new SqlParameter("@Keyword", "%" + keyword + "%"));
        }

        public DataTable GetByWeek(DateTime tuNgay, DateTime denNgay, string maLop)
        {
            string sql = BaseSelect() + @" WHERE tkb.NgayHoc >= @TuNgay AND tkb.NgayHoc <= @DenNgay
                                           AND (@MaLop = '' OR tkb.MaLop = @MaLop)
                                           ORDER BY tkb.NgayHoc, tkb.TietBatDau";
            return provider.ExecuteQuery(sql,
                new SqlParameter("@TuNgay", tuNgay.Date),
                new SqlParameter("@DenNgay", denNgay.Date),
                new SqlParameter("@MaLop", maLop ?? string.Empty));
        }

        public bool IsDuplicate(int maTKB, string maGV, string maLop, string maPhong, DateTime ngayHoc, int tietBatDau, int tietKetThuc)
        {
            string sql = @"SELECT COUNT(*)
                           FROM ThoiKhoaBieu tkb
                           INNER JOIN MonHoc mh ON tkb.MaMH = mh.MaMH
                           WHERE tkb.MaTKB <> @MaTKB
                             AND tkb.NgayHoc = @NgayHoc
                             AND (@TietBatDau <= tkb.TietKetThuc AND @TietKetThuc >= tkb.TietBatDau)
                             AND (mh.MaGV = @MaGV OR tkb.MaLop = @MaLop OR tkb.MaPhong = @MaPhong)";
            int count = Convert.ToInt32(provider.ExecuteScalar(sql,
                new SqlParameter("@MaTKB", maTKB),
                new SqlParameter("@MaGV", maGV),
                new SqlParameter("@MaLop", maLop),
                new SqlParameter("@MaPhong", maPhong),
                new SqlParameter("@NgayHoc", ngayHoc.Date),
                new SqlParameter("@TietBatDau", tietBatDau),
                new SqlParameter("@TietKetThuc", tietKetThuc)));
            return count > 0;
        }

        public int Insert(string maMH, string maLop, string maPhong, string thuHoc, int tietBatDau, int tietKetThuc, DateTime ngayHoc)
        {
            return provider.ExecuteNonQuery(@"INSERT INTO ThoiKhoaBieu(MaMH, MaLop, MaPhong, ThuHoc, TietBatDau, TietKetThuc, NgayHoc)
                                              VALUES(@MaMH, @MaLop, @MaPhong, @ThuHoc, @TietBatDau, @TietKetThuc, @NgayHoc)",
                new SqlParameter("@MaMH", maMH),
                new SqlParameter("@MaLop", maLop),
                new SqlParameter("@MaPhong", maPhong),
                new SqlParameter("@ThuHoc", thuHoc),
                new SqlParameter("@TietBatDau", tietBatDau),
                new SqlParameter("@TietKetThuc", tietKetThuc),
                new SqlParameter("@NgayHoc", ngayHoc.Date));
        }

        public int Update(int maTKB, string maMH, string maLop, string maPhong, string thuHoc, int tietBatDau, int tietKetThuc, DateTime ngayHoc)
        {
            return provider.ExecuteNonQuery(@"UPDATE ThoiKhoaBieu
                                              SET MaMH=@MaMH, MaLop=@MaLop, MaPhong=@MaPhong, ThuHoc=@ThuHoc,
                                                  TietBatDau=@TietBatDau, TietKetThuc=@TietKetThuc, NgayHoc=@NgayHoc
                                              WHERE MaTKB=@MaTKB",
                new SqlParameter("@MaTKB", maTKB),
                new SqlParameter("@MaMH", maMH),
                new SqlParameter("@MaLop", maLop),
                new SqlParameter("@MaPhong", maPhong),
                new SqlParameter("@ThuHoc", thuHoc),
                new SqlParameter("@TietBatDau", tietBatDau),
                new SqlParameter("@TietKetThuc", tietKetThuc),
                new SqlParameter("@NgayHoc", ngayHoc.Date));
        }

        public int Delete(int maTKB)
        {
            return provider.ExecuteNonQuery("DELETE FROM ThoiKhoaBieu WHERE MaTKB=@MaTKB", new SqlParameter("@MaTKB", maTKB));
        }

        private string BaseSelect()
        {
            return @"SELECT tkb.MaTKB, tkb.MaMH, mh.TenMH, mh.MaGV, gv.TenGV, tkb.MaLop, lh.TenLop,
                            tkb.MaPhong, ph.TenPhong, tkb.ThuHoc, tkb.TietBatDau, tkb.TietKetThuc, tkb.NgayHoc
                     FROM ThoiKhoaBieu tkb
                     INNER JOIN MonHoc mh ON tkb.MaMH = mh.MaMH
                     INNER JOIN GiangVien gv ON mh.MaGV = gv.MaGV
                     INNER JOIN LopHoc lh ON tkb.MaLop = lh.MaLop
                     INNER JOIN PhongHoc ph ON tkb.MaPhong = ph.MaPhong";
        }
    }
}
