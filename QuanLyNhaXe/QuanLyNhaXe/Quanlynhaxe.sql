USE master;
GO
IF DB_ID('QuanLyNhaXe') IS NOT NULL
BEGIN
    ALTER DATABASE QuanLyNhaXe SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QuanLyNhaXe;
END
GO

CREATE DATABASE QuanLyNhaXe;
GO
USE QuanLyNhaXe;
GO

CREATE TABLE TaiKhoan (
    MaNV VARCHAR(20) PRIMARY KEY,
    TenDangNhap VARCHAR(50) UNIQUE NOT NULL,
    MatKhau VARCHAR(50) NOT NULL,
    HoTen NVARCHAR(100) NOT NULL,
    VaiTro VARCHAR(20) NOT NULL
);

CREATE TABLE Tang (
    MaTang VARCHAR(10) PRIMARY KEY,
    TenTang NVARCHAR(50) NOT NULL,
    SucChua INT NOT NULL
);

CREATE TABLE BangGia (
    LoaiXe NVARCHAR(50) PRIMARY KEY,
    DonGia INT NOT NULL
);

CREATE TABLE VeXe (
    MaVe VARCHAR(20) PRIMARY KEY,
    LoaiVe NVARCHAR(50) NOT NULL,
    TrangThai NVARCHAR(30) NOT NULL
);

CREATE TABLE LuotGuiXe (
    MaLuot INT IDENTITY(1,1) PRIMARY KEY,
    BienSo VARCHAR(20) NOT NULL,
    TenChuXe NVARCHAR(100) NOT NULL,
    LoaiXe NVARCHAR(50) NOT NULL,
    MaVe VARCHAR(20) NOT NULL,
    MaTang VARCHAR(10) NOT NULL,
    ThoiGianVao DATETIME NOT NULL,
    ThoiGianRa DATETIME NULL,
    TongTien INT DEFAULT 0,
    HinhThucTT NVARCHAR(50) NULL,
    TrangThai NVARCHAR(30) NOT NULL
);

CREATE TABLE SuCo (
    MaSuCo INT IDENTITY(1,1) PRIMARY KEY,
    BienSo VARCHAR(20),
    MaVe VARCHAR(20),
    MoTa NVARCHAR(200) NOT NULL,
    PhiPhat INT DEFAULT 0,
    ThoiGian DATETIME NOT NULL
);

CREATE TABLE CaLamViec (
    MaCa INT IDENTITY(1,1) PRIMARY KEY,
    MaNV VARCHAR(20) NOT NULL,
    TenNV NVARCHAR(100) NOT NULL,
    NgayLam DATE NOT NULL,
    CaTruc NVARCHAR(30) NOT NULL
);
GO

INSERT INTO TaiKhoan VALUES 
('NV01', 'nv1', '123', N'Nguyễn Văn An', 'NhanVien'),
('QL01', 'ql1', '123', N'Trần Thị Bình', 'QuanLy');

INSERT INTO Tang VALUES 
('T1', N'Tầng 1 - Xe máy', 50),
('T2', N'Tầng 2 - Xe máy', 50),
('T3', N'Tầng 3 - Ô tô', 30);

INSERT INTO BangGia VALUES 
(N'Xe máy', 5000),
(N'Ô tô', 30000);

INSERT INTO VeXe VALUES 
('VE01', N'Vé lượt', N'Đang dùng'),
('VE02', N'Vé lượt', N'Trống'),
('VE03', N'Vé lượt', N'Trống'),
('VE04', N'Vé lượt', N'Trống'),
('VE05', N'Vé tháng', N'Trống');

INSERT INTO LuotGuiXe (BienSo, TenChuXe, LoaiXe, MaVe, MaTang, ThoiGianVao, TrangThai) VALUES
('29A-12345', N'Lê Minh Hoàng', N'Xe máy', 'VE01', 'T1', DATEADD(HOUR, -2, GETDATE()), N'Đang gửi');

INSERT INTO CaLamViec (MaNV, TenNV, NgayLam, CaTruc) VALUES
('NV01', N'Nguyễn Văn An', GETDATE(), N'Ca Sáng');
GO