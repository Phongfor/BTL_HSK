using System.Data;
using System.Data.SqlClient;

namespace QuanLyLichHoc.DAL
{
    public class MonHocDAL
    {
        private readonly DataProvider provider = new DataProvider();

        public DataTable GetAll()
        {
            return provider.ExecuteQuery(@"SELECT mh.MaMH, mh.TenMH, mh.SoTinChi, mh.MaGV, gv.TenGV
                                           FROM MonHoc mh LEFT JOIN GiangVien gv ON mh.MaGV = gv.MaGV
                                           ORDER BY mh.MaMH");
        }

        public DataTable Search(string keyword)
        {
            return provider.ExecuteQuery(@"SELECT mh.MaMH, mh.TenMH, mh.SoTinChi, mh.MaGV, gv.TenGV
                                           FROM MonHoc mh LEFT JOIN GiangVien gv ON mh.MaGV = gv.MaGV
                                           WHERE mh.MaMH LIKE @Keyword OR mh.TenMH LIKE @Keyword OR gv.TenGV LIKE @Keyword
                                           ORDER BY mh.MaMH",
                new SqlParameter("@Keyword", "%" + keyword + "%"));
        }

        public int Insert(string maMH, string tenMH, int soTinChi, string maGV)
        {
            return provider.ExecuteNonQuery("INSERT INTO MonHoc(MaMH, TenMH, SoTinChi, MaGV) VALUES(@MaMH, @TenMH, @SoTinChi, @MaGV)",
                new SqlParameter("@MaMH", maMH),
                new SqlParameter("@TenMH", tenMH),
                new SqlParameter("@SoTinChi", soTinChi),
                new SqlParameter("@MaGV", maGV));
        }

        public int Update(string maMH, string tenMH, int soTinChi, string maGV)
        {
            return provider.ExecuteNonQuery("UPDATE MonHoc SET TenMH=@TenMH, SoTinChi=@SoTinChi, MaGV=@MaGV WHERE MaMH=@MaMH",
                new SqlParameter("@MaMH", maMH),
                new SqlParameter("@TenMH", tenMH),
                new SqlParameter("@SoTinChi", soTinChi),
                new SqlParameter("@MaGV", maGV));
        }

        public int Delete(string maMH)
        {
            return provider.ExecuteNonQuery("DELETE FROM MonHoc WHERE MaMH=@MaMH", new SqlParameter("@MaMH", maMH));
        }
    }
}
