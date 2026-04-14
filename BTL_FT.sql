use master
go
create database T1ShopDB;
go
use T1ShopDB;
go

-- BẢNG NGƯỜI DÙNG
CREATE TABLE [User] (
    UserID INT IDENTITY PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    MatKhau NVARCHAR(255) NOT NULL,
    SoDienThoai NVARCHAR(20),
    DiaChi NVARCHAR(255),
    VaiTro NVARCHAR(20) DEFAULT 'KhachHang' -- 'KhachHang' hoặc 'Admin'
);

-- BẢNG LOẠI SẢN PHẨM
CREATE TABLE Loai (
    MaLoai INT IDENTITY PRIMARY KEY,
    TenLoai NVARCHAR(100) NOT NULL
);

-- BẢNG SẢN PHẨM
CREATE TABLE SanPham (
    MaSP INT IDENTITY PRIMARY KEY,
    TenSP NVARCHAR(200) NOT NULL,
    MoTa NVARCHAR(MAX),
    GiaMoi DECIMAL(18, 2) NOT NULL,
    GiaCu DECIMAL(18, 2),
    TinhTrang NVARCHAR(100),
    NgayMua DATETIME,
    TrangThai NVARCHAR(50) DEFAULT 'Còn hàng',
    HinhAnh NVARCHAR(255),
    NgayDang DATETIME DEFAULT GETDATE(),
    NguoiDang INT NOT NULL,
    MaLoai INT NOT NULL,
    PhiDichVu DECIMAL(18,2) DEFAULT 0,

    FOREIGN KEY (NguoiDang) REFERENCES [User](UserID),
    FOREIGN KEY (MaLoai) REFERENCES Loai(MaLoai)
);

-- BẢNG GIỎ HÀNG
CREATE TABLE GioHang (
    MaGioHang INT IDENTITY PRIMARY KEY,
    UserID INT NOT NULL,
    NgayTao DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (UserID) REFERENCES [User](UserID)
);

-- CHI TIẾT GIỎ HÀNG
CREATE TABLE GioHangChiTiet (
    MaCT INT IDENTITY PRIMARY KEY,
    MaGioHang INT NOT NULL,
    MaSP INT NOT NULL,
    SoLuong INT NOT NULL CHECK (SoLuong >= 1),

    FOREIGN KEY (MaGioHang) REFERENCES GioHang(MaGioHang),
    FOREIGN KEY (MaSP) REFERENCES SanPham(MaSP)
);

-- BẢNG ĐƠN HÀNG
CREATE TABLE DonHang (
    MaDH INT IDENTITY PRIMARY KEY,
    UserID INT NOT NULL,
    NgayDat DATETIME DEFAULT GETDATE(),
    TrangThai NVARCHAR(50) DEFAULT 'Chờ xử lý',

    FOREIGN KEY (UserID) REFERENCES [User](UserID)
);

-- CHI TIẾT ĐƠN HÀNG
CREATE TABLE ChiTietDonHang (
    MaCT INT IDENTITY PRIMARY KEY,
    MaDH INT NOT NULL,
    MaSP INT NOT NULL,
    SoLuong INT NOT NULL CHECK (SoLuong >= 1),
    Gia DECIMAL(18, 2) NOT NULL,

    FOREIGN KEY (MaDH) REFERENCES DonHang(MaDH),
    FOREIGN KEY (MaSP) REFERENCES SanPham(MaSP)
);

-- BẢNG THANH TOÁN
CREATE TABLE ThanhToan (
    MaTT INT IDENTITY PRIMARY KEY,
    MaDH INT NOT NULL,
    HoTen NVARCHAR(100),
    SoDienThoai NVARCHAR(20),
    DiaChi NVARCHAR(255),
    PhuongThuc NVARCHAR(50), -- 'ChuyenKhoan' hoặc 'NhanHangTraTien'
    ThoiGian DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (MaDH) REFERENCES DonHang(MaDH)
);

-- DOANH THU TỪ PHÍ DỊCH VỤ
CREATE TABLE DoanhThuDichVu (
    MaDT INT IDENTITY PRIMARY KEY,
    MaSP INT NOT NULL,
    SoTien DECIMAL(18,2),
    NgayThu DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (MaSP) REFERENCES SanPham(MaSP)
);

INSERT INTO Loai (TenLoai)
VALUES 
(N'Đồ gia dụng'),
(N'Điện tử'),
(N'Phương tiện giao thông'),
(N'Nội thất'),
(N'Trang sức');

select * from [User]