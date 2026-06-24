using System;
using System.Data;
using QuanLyLichHoc.DAL;

namespace QuanLyLichHoc.BUS
{
    public class TaiKhoanBUS
    {
        private readonly TaiKhoanDAL dal = new TaiKhoanDAL();

        public DataRow Login(string tenDangNhap, string matKhau)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap) || string.IsNullOrWhiteSpace(matKhau))
            {
                throw new ArgumentException("Vui long nhap ten dang nhap va mat khau.");
            }

            return dal.Login(tenDangNhap.Trim(), matKhau.Trim());
        }

        public void Register(string tenDangNhap, string matKhau, string nhapLaiMatKhau)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap) || string.IsNullOrWhiteSpace(matKhau) || string.IsNullOrWhiteSpace(nhapLaiMatKhau))
            {
                throw new ArgumentException("Vui long nhap day du thong tin dang ky.");
            }

            tenDangNhap = tenDangNhap.Trim();
            matKhau = matKhau.Trim();
            nhapLaiMatKhau = nhapLaiMatKhau.Trim();

            if (tenDangNhap.Length < 3)
            {
                throw new ArgumentException("Ten dang nhap phai co it nhat 3 ky tu.");
            }

            if (matKhau.Length < 3)
            {
                throw new ArgumentException("Mat khau phai co it nhat 3 ky tu.");
            }

            if (matKhau != nhapLaiMatKhau)
            {
                throw new ArgumentException("Nhap lai mat khau khong khop.");
            }

            if (dal.Exists(tenDangNhap))
            {
                throw new ArgumentException("Ten dang nhap da ton tai.");
            }

            dal.Register(tenDangNhap, matKhau, "User");
        }
    }
}
