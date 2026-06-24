using System.Data;
using System.Data.SqlClient;

namespace QuanLyLichHoc.DAL
{
    public class GiangVienDAL
    {
        private readonly DataProvider provider = new DataProvider();

        public DataTable GetAll()
        {
            return provider.ExecuteQuery("SELECT MaGV, TenGV, SDT, Email FROM GiangVien ORDER BY MaGV");
        }

        public DataTable Search(string keyword)
        {
            return provider.ExecuteQuery(@"SELECT MaGV, TenGV, SDT, Email FROM GiangVien
                                           WHERE MaGV LIKE @Keyword OR TenGV LIKE @Keyword OR SDT LIKE @Keyword OR Email LIKE @Keyword
                                           ORDER BY MaGV",
                new SqlParameter("@Keyword", "%" + keyword + "%"));
        }

        public int Insert(string maGV, string tenGV, string sdt, string email)
        {
            return provider.ExecuteNonQuery("INSERT INTO GiangVien(MaGV, TenGV, SDT, Email) VALUES(@MaGV, @TenGV, @SDT, @Email)",
                new SqlParameter("@MaGV", maGV),
                new SqlParameter("@TenGV", tenGV),
                new SqlParameter("@SDT", sdt),
                new SqlParameter("@Email", email));
        }

        public int Update(string maGV, string tenGV, string sdt, string email)
        {
            return provider.ExecuteNonQuery("UPDATE GiangVien SET TenGV=@TenGV, SDT=@SDT, Email=@Email WHERE MaGV=@MaGV",
                new SqlParameter("@MaGV", maGV),
                new SqlParameter("@TenGV", tenGV),
                new SqlParameter("@SDT", sdt),
                new SqlParameter("@Email", email));
        }

        public int Delete(string maGV)
        {
            return provider.ExecuteNonQuery("DELETE FROM GiangVien WHERE MaGV=@MaGV", new SqlParameter("@MaGV", maGV));
        }
    }
}
