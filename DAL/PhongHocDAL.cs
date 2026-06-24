using System.Data;
using System.Data.SqlClient;

namespace QuanLyLichHoc.DAL
{
    public class PhongHocDAL
    {
        private readonly DataProvider provider = new DataProvider();

        public DataTable GetAll()
        {
            return provider.ExecuteQuery("SELECT MaPhong, TenPhong, SucChua FROM PhongHoc ORDER BY MaPhong");
        }

        public DataTable Search(string keyword)
        {
            return provider.ExecuteQuery(@"SELECT MaPhong, TenPhong, SucChua FROM PhongHoc
                                           WHERE MaPhong LIKE @Keyword OR TenPhong LIKE @Keyword OR CONVERT(varchar(20), SucChua) LIKE @Keyword
                                           ORDER BY MaPhong",
                new SqlParameter("@Keyword", "%" + keyword + "%"));
        }

        public int Insert(string maPhong, string tenPhong, int sucChua)
        {
            return provider.ExecuteNonQuery("INSERT INTO PhongHoc(MaPhong, TenPhong, SucChua) VALUES(@MaPhong, @TenPhong, @SucChua)",
                new SqlParameter("@MaPhong", maPhong),
                new SqlParameter("@TenPhong", tenPhong),
                new SqlParameter("@SucChua", sucChua));
        }

        public int Update(string maPhong, string tenPhong, int sucChua)
        {
            return provider.ExecuteNonQuery("UPDATE PhongHoc SET TenPhong=@TenPhong, SucChua=@SucChua WHERE MaPhong=@MaPhong",
                new SqlParameter("@MaPhong", maPhong),
                new SqlParameter("@TenPhong", tenPhong),
                new SqlParameter("@SucChua", sucChua));
        }

        public int Delete(string maPhong)
        {
            return provider.ExecuteNonQuery("DELETE FROM PhongHoc WHERE MaPhong=@MaPhong", new SqlParameter("@MaPhong", maPhong));
        }
    }
}
