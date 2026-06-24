using System.Data;
using System.Data.SqlClient;

namespace QuanLyLichHoc.DAL
{
    public class LopHocDAL
    {
        private readonly DataProvider provider = new DataProvider();

        public DataTable GetAll()
        {
            return provider.ExecuteQuery("SELECT MaLop, TenLop, KhoaHoc FROM LopHoc ORDER BY MaLop");
        }

        public DataTable Search(string keyword)
        {
            return provider.ExecuteQuery(@"SELECT MaLop, TenLop, KhoaHoc FROM LopHoc
                                           WHERE MaLop LIKE @Keyword OR TenLop LIKE @Keyword OR KhoaHoc LIKE @Keyword
                                           ORDER BY MaLop",
                new SqlParameter("@Keyword", "%" + keyword + "%"));
        }

        public int Insert(string maLop, string tenLop, string khoaHoc)
        {
            return provider.ExecuteNonQuery("INSERT INTO LopHoc(MaLop, TenLop, KhoaHoc) VALUES(@MaLop, @TenLop, @KhoaHoc)",
                new SqlParameter("@MaLop", maLop),
                new SqlParameter("@TenLop", tenLop),
                new SqlParameter("@KhoaHoc", khoaHoc));
        }

        public int Update(string maLop, string tenLop, string khoaHoc)
        {
            return provider.ExecuteNonQuery("UPDATE LopHoc SET TenLop=@TenLop, KhoaHoc=@KhoaHoc WHERE MaLop=@MaLop",
                new SqlParameter("@MaLop", maLop),
                new SqlParameter("@TenLop", tenLop),
                new SqlParameter("@KhoaHoc", khoaHoc));
        }

        public int Delete(string maLop)
        {
            return provider.ExecuteNonQuery("DELETE FROM LopHoc WHERE MaLop=@MaLop", new SqlParameter("@MaLop", maLop));
        }
    }
}
