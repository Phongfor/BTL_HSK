IF DB_ID(N'QLLichHoc') IS NULL
BEGIN
    CREATE DATABASE QLLichHoc;
END
GO

USE QLLichHoc;
GO

IF OBJECT_ID(N'dbo.ThoiKhoaBieu', N'U') IS NOT NULL DROP TABLE dbo.ThoiKhoaBieu;
IF OBJECT_ID(N'dbo.MonHoc', N'U') IS NOT NULL DROP TABLE dbo.MonHoc;
IF OBJECT_ID(N'dbo.PhongHoc', N'U') IS NOT NULL DROP TABLE dbo.PhongHoc;
IF OBJECT_ID(N'dbo.LopHoc', N'U') IS NOT NULL DROP TABLE dbo.LopHoc;
IF OBJECT_ID(N'dbo.GiangVien', N'U') IS NOT NULL DROP TABLE dbo.GiangVien;
IF OBJECT_ID(N'dbo.TaiKhoan', N'U') IS NOT NULL DROP TABLE dbo.TaiKhoan;
GO

CREATE TABLE TaiKhoan
(
    TenDangNhap varchar(50) NOT NULL,
    MatKhau varchar(100) NOT NULL,
    VaiTro varchar(20) NOT NULL,
    CONSTRAINT PK_TaiKhoan PRIMARY KEY (TenDangNhap),
    CONSTRAINT CK_TaiKhoan_VaiTro CHECK (VaiTro IN ('Admin', 'User'))
);

CREATE TABLE GiangVien
(
    MaGV varchar(20) NOT NULL,
    TenGV nvarchar(100) NOT NULL,
    SDT varchar(20) NULL,
    Email varchar(100) NULL,
    CONSTRAINT PK_GiangVien PRIMARY KEY (MaGV)
);

CREATE TABLE MonHoc
(
    MaMH varchar(20) NOT NULL,
    TenMH nvarchar(100) NOT NULL,
    SoTinChi int NOT NULL,
    MaGV varchar(20) NOT NULL,
    CONSTRAINT PK_MonHoc PRIMARY KEY (MaMH),
    CONSTRAINT FK_MonHoc_GiangVien FOREIGN KEY (MaGV) REFERENCES GiangVien(MaGV),
    CONSTRAINT CK_MonHoc_SoTinChi CHECK (SoTinChi > 0)
);

CREATE TABLE LopHoc
(
    MaLop varchar(20) NOT NULL,
    TenLop nvarchar(100) NOT NULL,
    KhoaHoc varchar(20) NOT NULL,
    CONSTRAINT PK_LopHoc PRIMARY KEY (MaLop)
);

CREATE TABLE PhongHoc
(
    MaPhong varchar(20) NOT NULL,
    TenPhong nvarchar(100) NOT NULL,
    SucChua int NOT NULL,
    CONSTRAINT PK_PhongHoc PRIMARY KEY (MaPhong),
    CONSTRAINT CK_PhongHoc_SucChua CHECK (SucChua > 0)
);

CREATE TABLE ThoiKhoaBieu
(
    MaTKB int IDENTITY(1,1) NOT NULL,
    MaMH varchar(20) NOT NULL,
    MaLop varchar(20) NOT NULL,
    MaPhong varchar(20) NOT NULL,
    ThuHoc nvarchar(20) NOT NULL,
    TietBatDau int NOT NULL,
    TietKetThuc int NOT NULL,
    NgayHoc date NOT NULL,
    CONSTRAINT PK_ThoiKhoaBieu PRIMARY KEY (MaTKB),
    CONSTRAINT FK_TKB_MonHoc FOREIGN KEY (MaMH) REFERENCES MonHoc(MaMH),
    CONSTRAINT FK_TKB_LopHoc FOREIGN KEY (MaLop) REFERENCES LopHoc(MaLop),
    CONSTRAINT FK_TKB_PhongHoc FOREIGN KEY (MaPhong) REFERENCES PhongHoc(MaPhong),
    CONSTRAINT CK_TKB_Tiet CHECK (TietBatDau > 0 AND TietKetThuc >= TietBatDau)
);
GO

INSERT INTO TaiKhoan(TenDangNhap, MatKhau, VaiTro) VALUES
('admin', '123', 'Admin'),
('user', '123', 'User');

INSERT INTO GiangVien(MaGV, TenGV, SDT, Email) VALUES
('GV01', N'Nguyen Van An', '0901000001', 'annguyen@example.com'),
('GV02', N'Tran Thi Binh', '0901000002', 'binhtran@example.com'),
('GV03', N'Le Quoc Cuong', '0901000003', 'cuongle@example.com'),
('GV04', N'Pham Minh Duc', '0901000004', 'ducpham@example.com'),
('GV05', N'Hoang Thu Ha', '0901000005', 'hahoang@example.com'),
('GV06', N'Do Thanh Son', '0901000006', 'sondo@example.com');

INSERT INTO LopHoc(MaLop, TenLop, KhoaHoc) VALUES
('LH01', N'Cong nghe thong tin 1', 'K17'),
('LH02', N'He thong thong tin 1', 'K17'),
('LH03', N'Khoa hoc du lieu 1', 'K18'),
('LH04', N'Cong nghe phan mem 1', 'K18'),
('LH05', N'An toan thong tin 1', 'K19');

INSERT INTO PhongHoc(MaPhong, TenPhong, SucChua) VALUES
('P101', N'Phong 101', 60),
('P202', N'Phong 202', 45),
('LAB1', N'Phong Lab 1', 35),
('P303', N'Phong 303', 50),
('LAB2', N'Phong Lab 2', 40);

INSERT INTO MonHoc(MaMH, TenMH, SoTinChi, MaGV) VALUES
('MH01', N'Lap trinh C#', 3, 'GV01'),
('MH02', N'Co so du lieu', 3, 'GV02'),
('MH03', N'Phan tich thiet ke he thong', 2, 'GV03'),
('MH04', N'Mang may tinh', 3, 'GV04'),
('MH05', N'He dieu hanh', 3, 'GV05'),
('MH06', N'Lap trinh Web', 3, 'GV06'),
('MH07', N'Cau truc du lieu', 3, 'GV01'),
('MH08', N'Tri tue nhan tao', 3, 'GV02');

INSERT INTO ThoiKhoaBieu(MaMH, MaLop, MaPhong, ThuHoc, TietBatDau, TietKetThuc, NgayHoc) VALUES
('MH01', 'LH01', 'P101', N'Thu 2', 1, 3, '2026-06-01'),
('MH02', 'LH02', 'P202', N'Thu 3', 4, 6, '2026-06-02'),
('MH03', 'LH03', 'LAB1', N'Thu 4', 1, 2, '2026-06-03'),
('MH04', 'LH01', 'P303', N'Thu 3', 1, 3, '2026-06-02'),
('MH05', 'LH04', 'LAB2', N'Thu 3', 4, 6, '2026-06-02'),
('MH06', 'LH05', 'P101', N'Thu 4', 4, 6, '2026-06-03'),
('MH07', 'LH02', 'P202', N'Thu 5', 1, 3, '2026-06-04'),
('MH08', 'LH03', 'P303', N'Thu 5', 4, 6, '2026-06-04'),
('MH01', 'LH04', 'LAB1', N'Thu 6', 1, 3, '2026-06-05'),
('MH02', 'LH05', 'LAB2', N'Thu 6', 4, 6, '2026-06-05'),
('MH03', 'LH01', 'P101', N'Thu 2', 1, 2, '2026-06-08'),
('MH04', 'LH02', 'P202', N'Thu 2', 3, 5, '2026-06-08'),
('MH05', 'LH03', 'LAB1', N'Thu 3', 1, 3, '2026-06-09'),
('MH06', 'LH04', 'P303', N'Thu 3', 4, 6, '2026-06-09'),
('MH07', 'LH05', 'LAB2', N'Thu 4', 1, 3, '2026-06-10'),
('MH08', 'LH01', 'P202', N'Thu 4', 4, 6, '2026-06-10'),
('MH01', 'LH02', 'P101', N'Thu 5', 1, 3, '2026-06-11'),
('MH02', 'LH03', 'P303', N'Thu 5', 4, 6, '2026-06-11'),
('MH04', 'LH04', 'LAB1', N'Thu 6', 1, 3, '2026-06-12'),
('MH06', 'LH05', 'LAB2', N'Thu 6', 4, 6, '2026-06-12');
GO
