using System.Data;
using System.Data.SqlClient;

namespace QuanLyLichHoc.DAL
{
    public class TaiKhoanDAL
    {
        private readonly DataProvider provider = new DataProvider();

        public DataRow Login(string tenDangNhap, string matKhau)
        {
            string sql = @"SELECT TenDangNhap, VaiTro
                           FROM TaiKhoan
                           WHERE TenDangNhap = @TenDangNhap AND MatKhau = @MatKhau";
            DataTable table = provider.ExecuteQuery(sql,
                new SqlParameter("@TenDangNhap", tenDangNhap),
                new SqlParameter("@MatKhau", matKhau));
            return table.Rows.Count == 0 ? null : table.Rows[0];
        }

        public bool Exists(string tenDangNhap)
        {
            string sql = "SELECT COUNT(*) FROM TaiKhoan WHERE TenDangNhap = @TenDangNhap";
            int count = System.Convert.ToInt32(provider.ExecuteScalar(sql,
                new SqlParameter("@TenDangNhap", tenDangNhap)));
            return count > 0;
        }

        public int Register(string tenDangNhap, string matKhau, string vaiTro)
        {
            string sql = @"INSERT INTO TaiKhoan(TenDangNhap, MatKhau, VaiTro)
                           VALUES(@TenDangNhap, @MatKhau, @VaiTro)";
            return provider.ExecuteNonQuery(sql,
                new SqlParameter("@TenDangNhap", tenDangNhap),
                new SqlParameter("@MatKhau", matKhau),
                new SqlParameter("@VaiTro", vaiTro));
        }
    }
}
