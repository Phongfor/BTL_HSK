USE QLLichHoc;
GO

CREATE OR ALTER VIEW vw_BaoCaoLichHoc
AS
SELECT tkb.MaTKB, tkb.NgayHoc, tkb.ThuHoc, tkb.TietBatDau, tkb.TietKetThuc,
       lh.MaLop, lh.TenLop, mh.MaMH, mh.TenMH, gv.MaGV, gv.TenGV,
       ph.MaPhong, ph.TenPhong
FROM ThoiKhoaBieu tkb
INNER JOIN LopHoc lh ON tkb.MaLop = lh.MaLop
INNER JOIN MonHoc mh ON tkb.MaMH = mh.MaMH
INNER JOIN GiangVien gv ON mh.MaGV = gv.MaGV
INNER JOIN PhongHoc ph ON tkb.MaPhong = ph.MaPhong;
GO

CREATE OR ALTER VIEW vw_ThongKeSoTietGiangVien
AS
SELECT gv.MaGV, gv.TenGV, gv.SDT, gv.Email,
       COUNT(tkb.MaTKB) AS SoBuoiDay,
       ISNULL(SUM(tkb.TietKetThuc - tkb.TietBatDau + 1), 0) AS TongSoTiet
FROM GiangVien gv
LEFT JOIN MonHoc mh ON gv.MaGV = mh.MaGV
LEFT JOIN ThoiKhoaBieu tkb ON mh.MaMH = tkb.MaMH
GROUP BY gv.MaGV, gv.TenGV, gv.SDT, gv.Email;
GO

CREATE OR ALTER VIEW vw_DanhSachGiangVien
AS
SELECT gv.MaGV, gv.TenGV, gv.SDT, gv.Email,
       COUNT(mh.MaMH) AS SoMonPhuTrach
FROM GiangVien gv
LEFT JOIN MonHoc mh ON gv.MaGV = mh.MaGV
GROUP BY gv.MaGV, gv.TenGV, gv.SDT, gv.Email;
GO
