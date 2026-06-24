USE QLLichHoc;
GO

IF NOT EXISTS (SELECT 1 FROM GiangVien WHERE MaGV = 'GV04')
    INSERT INTO GiangVien(MaGV, TenGV, SDT, Email) VALUES ('GV04', N'Pham Minh Duc', '0901000004', 'ducpham@example.com');
IF NOT EXISTS (SELECT 1 FROM GiangVien WHERE MaGV = 'GV05')
    INSERT INTO GiangVien(MaGV, TenGV, SDT, Email) VALUES ('GV05', N'Hoang Thu Ha', '0901000005', 'hahoang@example.com');
IF NOT EXISTS (SELECT 1 FROM GiangVien WHERE MaGV = 'GV06')
    INSERT INTO GiangVien(MaGV, TenGV, SDT, Email) VALUES ('GV06', N'Do Thanh Son', '0901000006', 'sondo@example.com');

IF NOT EXISTS (SELECT 1 FROM LopHoc WHERE MaLop = 'LH04')
    INSERT INTO LopHoc(MaLop, TenLop, KhoaHoc) VALUES ('LH04', N'Cong nghe phan mem 1', 'K18');
IF NOT EXISTS (SELECT 1 FROM LopHoc WHERE MaLop = 'LH05')
    INSERT INTO LopHoc(MaLop, TenLop, KhoaHoc) VALUES ('LH05', N'An toan thong tin 1', 'K19');

IF NOT EXISTS (SELECT 1 FROM PhongHoc WHERE MaPhong = 'P303')
    INSERT INTO PhongHoc(MaPhong, TenPhong, SucChua) VALUES ('P303', N'Phong 303', 50);
IF NOT EXISTS (SELECT 1 FROM PhongHoc WHERE MaPhong = 'LAB2')
    INSERT INTO PhongHoc(MaPhong, TenPhong, SucChua) VALUES ('LAB2', N'Phong Lab 2', 40);

IF NOT EXISTS (SELECT 1 FROM MonHoc WHERE MaMH = 'MH04')
    INSERT INTO MonHoc(MaMH, TenMH, SoTinChi, MaGV) VALUES ('MH04', N'Mang may tinh', 3, 'GV04');
IF NOT EXISTS (SELECT 1 FROM MonHoc WHERE MaMH = 'MH05')
    INSERT INTO MonHoc(MaMH, TenMH, SoTinChi, MaGV) VALUES ('MH05', N'He dieu hanh', 3, 'GV05');
IF NOT EXISTS (SELECT 1 FROM MonHoc WHERE MaMH = 'MH06')
    INSERT INTO MonHoc(MaMH, TenMH, SoTinChi, MaGV) VALUES ('MH06', N'Lap trinh Web', 3, 'GV06');
IF NOT EXISTS (SELECT 1 FROM MonHoc WHERE MaMH = 'MH07')
    INSERT INTO MonHoc(MaMH, TenMH, SoTinChi, MaGV) VALUES ('MH07', N'Cau truc du lieu', 3, 'GV01');
IF NOT EXISTS (SELECT 1 FROM MonHoc WHERE MaMH = 'MH08')
    INSERT INTO MonHoc(MaMH, TenMH, SoTinChi, MaGV) VALUES ('MH08', N'Tri tue nhan tao', 3, 'GV02');

DECLARE @Lich TABLE
(
    MaMH varchar(20),
    MaLop varchar(20),
    MaPhong varchar(20),
    ThuHoc nvarchar(20),
    TietBatDau int,
    TietKetThuc int,
    NgayHoc date
);

INSERT INTO @Lich(MaMH, MaLop, MaPhong, ThuHoc, TietBatDau, TietKetThuc, NgayHoc) VALUES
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

INSERT INTO ThoiKhoaBieu(MaMH, MaLop, MaPhong, ThuHoc, TietBatDau, TietKetThuc, NgayHoc)
SELECT l.MaMH, l.MaLop, l.MaPhong, l.ThuHoc, l.TietBatDau, l.TietKetThuc, l.NgayHoc
FROM @Lich l
WHERE NOT EXISTS
(
    SELECT 1
    FROM ThoiKhoaBieu tkb
    WHERE tkb.MaMH = l.MaMH
      AND tkb.MaLop = l.MaLop
      AND tkb.MaPhong = l.MaPhong
      AND tkb.TietBatDau = l.TietBatDau
      AND tkb.TietKetThuc = l.TietKetThuc
      AND tkb.NgayHoc = l.NgayHoc
);
GO
