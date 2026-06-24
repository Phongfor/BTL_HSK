using System.Configuration;
using System.Data.SqlClient;

namespace QuanLyLichHoc.DAL
{
    public static class DbConnection
    {
        public static string ConnectionString
        {
            get { return ConfigurationManager.ConnectionStrings["QLLichHoc"].ConnectionString; }
        }

        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
