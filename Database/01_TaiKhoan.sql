-- Chọn cơ sở dữ liệu của nhóm trước khi chạy. Script này chỉ tạo bảng tài khoản.
IF DB_NAME() IN (N'master', N'model', N'msdb', N'tempdb')
    THROW 50001, N'Hãy chọn cơ sở dữ liệu của ứng dụng trước khi chạy.', 1;

IF OBJECT_ID(N'dbo.TaiKhoan', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TaiKhoan
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_TaiKhoan PRIMARY KEY,
        TenDangNhap VARCHAR(50) COLLATE Latin1_General_100_CI_AS NOT NULL,
        HoTen NVARCHAR(100) NOT NULL,
        -- 1 = Admin, 2 = Tổ chức, 3 = Bán vé, 4 = Kế toán.
        VaiTro TINYINT NOT NULL CONSTRAINT CK_TaiKhoan_VaiTro CHECK (VaiTro BETWEEN 1 AND 4),
        HoatDong BIT NOT NULL CONSTRAINT DF_TaiKhoan_HoatDong DEFAULT (1),
        MatKhauHash BINARY(32) NOT NULL,
        MatKhauSalt BINARY(16) NOT NULL,
        SoVongBam INT NOT NULL CONSTRAINT CK_TaiKhoan_SoVongBam CHECK (SoVongBam BETWEEN 600000 AND 2000000),
        CONSTRAINT UQ_TaiKhoan_TenDangNhap UNIQUE (TenDangNhap)
    );
END;
