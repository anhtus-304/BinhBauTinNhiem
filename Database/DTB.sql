USE master;
GO

CREATE DATABASE BinhBauTinNhiem
    COLLATE Vietnamese_CI_AS;
GO

USE BinhBauTinNhiem;
GO

-- ============================================================
-- PHẦN 1: TẠO BẢNG
-- ============================================================

CREATE TABLE DON_VI (
    DonViID      INT            IDENTITY(1,1) PRIMARY KEY,
    MaDonVi      NVARCHAR(50)   NOT NULL UNIQUE,
    TenDonVi     NVARCHAR(200)  NOT NULL,
    MoTa         NVARCHAR(500),
    IsActive     BIT            NOT NULL DEFAULT 1,
    NgayTao      DATETIME       NOT NULL DEFAULT GETDATE()
);
GO

CREATE TABLE CHUC_VU (
    ChucVuID    INT           IDENTITY(1,1) PRIMARY KEY,
    TenChucVu   NVARCHAR(200) NOT NULL,
    MoTa        NVARCHAR(500)
);
GO

CREATE TABLE NHAN_VIEN (
    NhanVienID        INT           IDENTITY(1,1) PRIMARY KEY,
    MaNhanVien        NVARCHAR(50)  NOT NULL UNIQUE,
    HoTen             NVARCHAR(200) NOT NULL,
    Phai              NVARCHAR(10)  NOT NULL CHECK (Phai IN (N'Nam', N'Nữ')),
    QueQuan           NVARCHAR(300),
    NgaySinh          DATE          NOT NULL,
    QuocTich          NVARCHAR(100) NOT NULL DEFAULT N'Việt Nam',
    DiaChiThuongTru   NVARCHAR(500),
    DiaChiTamTru      NVARCHAR(500),
    DonViID           INT           NOT NULL REFERENCES DON_VI(DonViID),
    ChucVuID          INT           REFERENCES CHUC_VU(ChucVuID),
    NgayVaoToChuc     DATE,
    TrangThaiCongTac  NVARCHAR(50)  NOT NULL DEFAULT N'Dang_Cong_Tac'
        CHECK (TrangThaiCongTac IN (
            N'Dang_Cong_Tac',
            N'Vang_Mat',
            N'Nghi_Viec'
        )),
    LyDoVangMat       NVARCHAR(500),
    NoiCongTacCuThe   NVARCHAR(300),
    IsActive          BIT           NOT NULL DEFAULT 1,
    NgayCapNhat       DATETIME      DEFAULT GETDATE()
);
GO

CREATE TABLE ROLES (
    RoleID      INT            PRIMARY KEY,
    TenRole     NVARCHAR(100)  NOT NULL UNIQUE,
    MoTa        NVARCHAR(500)
);
GO

INSERT INTO ROLES (RoleID, TenRole, MoTa) VALUES
(1, N'Ban_To_Chuc',       N'Ban Tổ Chức Bình Bầu'),
(2, N'To_Lap_Danh_Sach',  N'Tổ Lập Danh Sách Người Đi Bầu'),
(3, N'Nguoi_Di_Bau',      N'Người Đi Bầu'),
(4, N'To_Theo_Doi',       N'Tổ Theo Dõi Kết Quả'),
(5, N'To_Giam_Sat',       N'Tổ Giám Sát');
GO

CREATE TABLE USERS (
    UserID              INT            IDENTITY(1,1) PRIMARY KEY,
    Username            NVARCHAR(100)  NOT NULL UNIQUE,
    PasswordHash        NVARCHAR(256)  NOT NULL,
    Salt                NVARCHAR(100),
    RoleID              INT            NOT NULL REFERENCES ROLES(RoleID),
    NhanVienID          INT            REFERENCES NHAN_VIEN(NhanVienID),
    DonViPhuTrachID     INT            REFERENCES DON_VI(DonViID),
    IsLocked            BIT            NOT NULL DEFAULT 0,
    LoginFailCount      INT            NOT NULL DEFAULT 0,
    LastLoginFailTime   DATETIME,
    LockedUntil         DATETIME,
    NgayTao             DATETIME       NOT NULL DEFAULT GETDATE(),
    TaoBoiUserID        INT            REFERENCES USERS(UserID),
    IsActive            BIT            NOT NULL DEFAULT 1,
    CONSTRAINT CHK_ToLapDS_DonVi CHECK (
        RoleID <> 2 OR DonViPhuTrachID IS NOT NULL
    )
);
GO

CREATE TABLE DOT_BINH_BAU (
    DotID        INT            IDENTITY(1,1) PRIMARY KEY,
    MaDot        NVARCHAR(50)   NOT NULL UNIQUE,
    TenDot       NVARCHAR(200)  NOT NULL,
    NgayBatDau   DATETIME       NOT NULL,
    NgayKetThuc  DATETIME       NOT NULL,
    IsActive     BIT            NOT NULL DEFAULT 0,
    GhiChu       NVARCHAR(1000),
    NgayTao      DATETIME       NOT NULL DEFAULT GETDATE(),
    TaoBoiUserID INT            REFERENCES USERS(UserID),
    CONSTRAINT CHK_Dot_NgayHopLe CHECK (NgayKetThuc > NgayBatDau)
);
GO

CREATE TRIGGER TRG_ChiMot_DotActive
ON DOT_BINH_BAU
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM inserted WHERE IsActive = 1)
       AND (SELECT COUNT(*) FROM DOT_BINH_BAU WHERE IsActive = 1) > 1
    BEGIN
        RAISERROR(N'Chỉ được có một đợt bình bầu đang diễn ra.', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;
GO

CREATE TABLE UNG_VIEN (
    UngVienID      INT            IDENTITY(1,1) PRIMARY KEY,
    DotID          INT            NOT NULL REFERENCES DOT_BINH_BAU(DotID),
    NhanVienID     INT            NOT NULL REFERENCES NHAN_VIEN(NhanVienID),
    MoTa           NVARCHAR(1000),
    ThuTu          INT            NOT NULL DEFAULT 1,
    NgayThem       DATETIME       NOT NULL DEFAULT GETDATE(),
    ThemBoiUserID  INT            REFERENCES USERS(UserID),
    CONSTRAINT UQ_UngVien_DotNhanVien UNIQUE (DotID, NhanVienID)
);
GO

CREATE TRIGGER TRG_ToiDa5UngVien
ON UNG_VIEN
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT i.DotID FROM inserted i
        WHERE (SELECT COUNT(*) FROM UNG_VIEN WHERE DotID = i.DotID) > 5
    )
    BEGIN
        RAISERROR(N'Mỗi đợt bình bầu tối đa 5 ứng viên.', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;
GO

CREATE TABLE DANH_SACH_CU_TRI (
    CuTriID       INT      IDENTITY(1,1) PRIMARY KEY,
    DotID         INT      NOT NULL REFERENCES DOT_BINH_BAU(DotID),
    NhanVienID    INT      NOT NULL REFERENCES NHAN_VIEN(NhanVienID),
    DonViID       INT      NOT NULL REFERENCES DON_VI(DonViID),
    LapBoiUserID  INT      REFERENCES USERS(UserID),
    NgayLap       DATETIME NOT NULL DEFAULT GETDATE(),
    IsConfirmed   BIT      NOT NULL DEFAULT 0,
    CONSTRAINT UQ_CuTri_DotNhanVien UNIQUE (DotID, NhanVienID)
);
GO

CREATE TABLE PHIEU_BAU (
    PhieuBauID   INT      IDENTITY(1,1) PRIMARY KEY,
    DotID        INT      NOT NULL REFERENCES DOT_BINH_BAU(DotID),
    VoterUserID  INT      NOT NULL REFERENCES USERS(UserID),
    UngVienID    INT      NOT NULL REFERENCES UNG_VIEN(UngVienID),
    ThoiGian     DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT UQ_PhieuBau_Voter_UngVien UNIQUE (DotID, VoterUserID, UngVienID)
);
GO

CREATE TABLE LOG_HE_THONG (
    LogID        INT            IDENTITY(1,1) PRIMARY KEY,
    UserID       INT            REFERENCES USERS(UserID),
    Username     NVARCHAR(100)  NOT NULL,
    RoleID       INT,
    HanhDong     NVARCHAR(100)  NOT NULL,
    DoiTuong     NVARCHAR(100),
    DoiTuongID   NVARCHAR(100),
    ChiTiet      NVARCHAR(2000),
    ThoiGian     DATETIME       NOT NULL DEFAULT GETDATE(),
    DiaChiIP     NVARCHAR(50),
    KetQua       NVARCHAR(20)   NOT NULL DEFAULT N'THANH_CONG'
        CHECK (KetQua IN (N'THANH_CONG', N'THAT_BAI'))
);
GO

CREATE TABLE CAU_HINH_HE_THONG (
    CauHinhID    INT            IDENTITY(1,1) PRIMARY KEY,
    TenCauHinh   NVARCHAR(100)  NOT NULL UNIQUE,
    GiaTri       NVARCHAR(500)  NOT NULL,
    MoTa         NVARCHAR(500),
    NgayCapNhat  DATETIME       DEFAULT GETDATE()
);
GO

INSERT INTO CAU_HINH_HE_THONG (TenCauHinh, GiaTri, MoTa) VALUES
(N'MAX_LOGIN_FAIL',       N'5',    N'Số lần đăng nhập sai tối đa'),
(N'LOCKOUT_MINUTES',      N'30',   N'Số phút tài khoản bị khoá'),
(N'SO_UNGVIEN_TOIDATHIEU',N'5',    N'Số ứng viên tối đa mỗi đợt'),
(N'SO_PHAI_BAU',          N'3',    N'Số ứng viên phải chọn khi bỏ phiếu');
GO

-- ============================================================
-- PHẦN 2: VIEWS
-- ============================================================

-- View dành cho Tổ lập danh sách (ẩn thông tin nhạy cảm)
CREATE VIEW V_NHAN_VIEN_PUBLIC
WITH SCHEMABINDING
AS
SELECT
    NV.NhanVienID,
    NV.MaNhanVien,
    NV.HoTen,
    NV.Phai,
    NV.NgaySinh,
    NV.QuocTich,
    NV.DonViID,
    DV.TenDonVi,
    CV.TenChucVu,
    CASE NV.TrangThaiCongTac
        WHEN N'Dang_Cong_Tac' THEN N'Đang công tác'
        ELSE N'Vắng mặt'
    END AS TrangThaiHienThi,
    NV.IsActive
FROM dbo.NHAN_VIEN  NV
JOIN dbo.DON_VI     DV ON NV.DonViID  = DV.DonViID
LEFT JOIN dbo.CHUC_VU CV ON NV.ChucVuID = CV.ChucVuID
WHERE NV.IsActive = 1;
GO

-- View thống kê số phiếu ẩn danh (không biết ai bầu cho ai)
CREATE VIEW V_THONG_KE_PHIEU
AS
SELECT
    PB.DotID,
    DBB.TenDot,
    UV.UngVienID,
    NV.HoTen       AS TenUngVien,
    NV.MaNhanVien,
    COUNT(PB.VoterUserID) AS TongSoPhieu
FROM PHIEU_BAU    PB
JOIN UNG_VIEN    UV  ON PB.UngVienID = UV.UngVienID
JOIN NHAN_VIEN   NV  ON UV.NhanVienID = NV.NhanVienID
JOIN DOT_BINH_BAU DBB ON PB.DotID = DBB.DotID
GROUP BY
    PB.DotID, DBB.TenDot,
    UV.UngVienID, NV.HoTen, NV.MaNhanVien;
GO

-- View tiến độ bỏ phiếu (ai đã/chưa bầu, không biết bầu ai)
CREATE VIEW V_TIEN_DO_BO_PHIEU
AS
SELECT
    CT.DotID,
    DBB.TenDot,
    CT.DonViID,
    DV.TenDonVi,
    CT.NhanVienID,
    NV.HoTen        AS TenCuTri,
    NV.MaNhanVien,
    CASE
        WHEN EXISTS (
            SELECT 1 FROM PHIEU_BAU PB
            JOIN USERS U ON PB.VoterUserID = U.UserID
            WHERE PB.DotID    = CT.DotID
              AND U.NhanVienID = CT.NhanVienID
        ) THEN N'Đã bầu'
        ELSE N'Chưa bầu'
    END             AS TrangThaiBauCu
FROM DANH_SACH_CU_TRI CT
JOIN DOT_BINH_BAU DBB ON CT.DotID     = DBB.DotID
JOIN DON_VI       DV  ON CT.DonViID   = DV.DonViID
JOIN NHAN_VIEN    NV  ON CT.NhanVienID = NV.NhanVienID;
GO

-- View danh sách ứng viên của đợt đang active
CREATE VIEW V_UNG_VIEN_DOT_HIEN_TAI
AS
SELECT
    UV.UngVienID,
    UV.DotID,
    DBB.TenDot,
    UV.NhanVienID,
    NV.HoTen   AS TenUngVien,
    NV.Phai,
    DV.TenDonVi,
    CV.TenChucVu,
    UV.MoTa,
    UV.ThuTu
FROM UNG_VIEN    UV
JOIN DOT_BINH_BAU DBB ON UV.DotID      = DBB.DotID
JOIN NHAN_VIEN   NV  ON UV.NhanVienID  = NV.NhanVienID
JOIN DON_VI      DV  ON NV.DonViID     = DV.DonViID
LEFT JOIN CHUC_VU CV ON NV.ChucVuID    = CV.ChucVuID
WHERE DBB.IsActive = 1;
GO

-- ============================================================
-- PHẦN 3: ROW-LEVEL SECURITY (Hoàn chỉnh)
-- ============================================================

CREATE FUNCTION dbo.fnRLS_DonViFilter (@DonViID INT)
RETURNS TABLE
WITH SCHEMABINDING
AS
RETURN
    SELECT 1 AS RLS_Result
    WHERE
        -- Không thuộc role Tổ lập danh sách: thấy hết
        IS_ROLEMEMBER(N'role_to_lap_danh_sach') = 0
        OR
        -- Thuộc role Tổ lập danh sách: chỉ thấy nhân viên của đơn vị mình phụ trách
        EXISTS (
            SELECT 1 FROM dbo.USERS
            WHERE Username = USER_NAME()
              AND DonViPhuTrachID = @DonViID
              AND IsActive = 1
        );
GO

CREATE SECURITY POLICY RLS_NhanVienDonVi
ADD FILTER PREDICATE dbo.fnRLS_DonViFilter(DonViID)
ON dbo.NHAN_VIEN
WITH (STATE = ON);
GO

-- ============================================================
-- PHẦN 4: STORED PROCEDURES
-- ============================================================

-- 4.1. sp_DangNhap
CREATE PROCEDURE sp_DangNhap
    @Username    NVARCHAR(100),
    @PasswordHash NVARCHAR(256),
    @DiaChiIP    NVARCHAR(50) = NULL,
    @UserID      INT OUTPUT,
    @RoleID      INT OUTPUT,
    @KetQua      NVARCHAR(100) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @MaxFail    INT  = (SELECT CAST(GiaTri AS INT) FROM CAU_HINH_HE_THONG WHERE TenCauHinh = N'MAX_LOGIN_FAIL');
    DECLARE @LockMinute INT  = (SELECT CAST(GiaTri AS INT) FROM CAU_HINH_HE_THONG WHERE TenCauHinh = N'LOCKOUT_MINUTES');

    DECLARE @U_ID         INT;
    DECLARE @U_RoleID     INT;
    DECLARE @U_IsLocked   BIT;
    DECLARE @U_LockedUntil DATETIME;
    DECLARE @U_FailCount  INT;
    DECLARE @U_IsActive   BIT;

    SELECT
        @U_ID          = UserID,
        @U_RoleID      = RoleID,
        @U_IsLocked    = IsLocked,
        @U_LockedUntil = LockedUntil,
        @U_FailCount   = LoginFailCount,
        @U_IsActive    = IsActive
    FROM USERS
    WHERE Username = @Username;

    IF @U_ID IS NULL
    BEGIN
        SET @KetQua = N'SAI_TAI_KHOAN_MAT_KHAU';
        SET @UserID = 0; SET @RoleID = 0;
        INSERT INTO LOG_HE_THONG (UserID, Username, HanhDong, ChiTiet, DiaChiIP, KetQua)
        VALUES (NULL, @Username, N'LOGIN', N'Tên tài khoản không tồn tại.', @DiaChiIP, N'THAT_BAI');
        RETURN;
    END

    IF @U_IsActive = 0
    BEGIN
        SET @KetQua = N'TAI_KHOAN_KHONG_HOAT_DONG';
        SET @UserID = 0; SET @RoleID = 0;
        INSERT INTO LOG_HE_THONG (UserID, Username, HanhDong, ChiTiet, DiaChiIP, KetQua)
        VALUES (@U_ID, @Username, N'LOGIN', N'Tài khoản đã bị vô hiệu hoá.', @DiaChiIP, N'THAT_BAI');
        RETURN;
    END

    IF @U_IsLocked = 1 AND @U_LockedUntil IS NOT NULL AND GETDATE() < @U_LockedUntil
    BEGIN
        SET @KetQua = N'TAI_KHOAN_BI_KHOA';
        SET @UserID = 0; SET @RoleID = 0;
        INSERT INTO LOG_HE_THONG (UserID, Username, HanhDong, ChiTiet, DiaChiIP, KetQua)
        VALUES (@U_ID, @Username, N'LOGIN', N'Tài khoản đang bị khoá.', @DiaChiIP, N'THAT_BAI');
        RETURN;
    END

    IF @U_IsLocked = 1 AND (@U_LockedUntil IS NULL OR GETDATE() >= @U_LockedUntil)
    BEGIN
        UPDATE USERS SET IsLocked = 0, LoginFailCount = 0, LockedUntil = NULL WHERE UserID = @U_ID;
        SET @U_IsLocked = 0; SET @U_FailCount = 0;
    END

    IF NOT EXISTS (SELECT 1 FROM USERS WHERE UserID = @U_ID AND PasswordHash = @PasswordHash)
    BEGIN
        DECLARE @NewFailCount INT = @U_FailCount + 1;
        IF @NewFailCount >= @MaxFail
        BEGIN
            UPDATE USERS SET LoginFailCount = @NewFailCount, IsLocked = 1,
                   LockedUntil = DATEADD(MINUTE, @LockMinute, GETDATE()), LastLoginFailTime = GETDATE()
            WHERE UserID = @U_ID;
            SET @KetQua = N'TAI_KHOAN_BI_KHOA';
        END
        ELSE
        BEGIN
            UPDATE USERS SET LoginFailCount = @NewFailCount, LastLoginFailTime = GETDATE()
            WHERE UserID = @U_ID;
            SET @KetQua = N'SAI_TAI_KHOAN_MAT_KHAU';
        END
        SET @UserID = 0; SET @RoleID = 0;
        INSERT INTO LOG_HE_THONG (UserID, Username, HanhDong, ChiTiet, DiaChiIP, KetQua)
        VALUES (@U_ID, @Username, N'LOGIN', N'Sai mật khẩu. Lần thứ ' + CAST(@NewFailCount AS NVARCHAR), @DiaChiIP, N'THAT_BAI');
        RETURN;
    END

    UPDATE USERS SET LoginFailCount = 0, LastLoginFailTime = NULL, LockedUntil = NULL, IsLocked = 0 WHERE UserID = @U_ID;
    SET @UserID  = @U_ID;
    SET @RoleID  = @U_RoleID;
    SET @KetQua  = N'THANH_CONG';
    INSERT INTO LOG_HE_THONG (UserID, Username, RoleID, HanhDong, ChiTiet, DiaChiIP, KetQua)
    VALUES (@U_ID, @Username, @U_RoleID, N'LOGIN', N'Đăng nhập thành công.', @DiaChiIP, N'THANH_CONG');
END;
GO

-- 4.2. sp_ThemUngVien
CREATE PROCEDURE sp_ThemUngVien
    @DotID        INT,
    @NhanVienID   INT,
    @MoTa         NVARCHAR(1000) = NULL,
    @ThemBoiUserID INT,
    @KetQua       NVARCHAR(200) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM DOT_BINH_BAU WHERE DotID = @DotID AND IsActive = 1)
    BEGIN SET @KetQua = N'DOT_KHONG_ACTIVE'; RETURN; END
    IF (SELECT COUNT(*) FROM UNG_VIEN WHERE DotID = @DotID) >= 5
    BEGIN SET @KetQua = N'DA_DU_5_UNG_VIEN'; RETURN; END
    IF EXISTS (SELECT 1 FROM UNG_VIEN WHERE DotID = @DotID AND NhanVienID = @NhanVienID)
    BEGIN SET @KetQua = N'NHAN_VIEN_DA_LA_UNG_VIEN'; RETURN; END
    DECLARE @ThuTu INT = (SELECT ISNULL(MAX(ThuTu), 0) + 1 FROM UNG_VIEN WHERE DotID = @DotID);
    INSERT INTO UNG_VIEN (DotID, NhanVienID, MoTa, ThuTu, ThemBoiUserID) VALUES (@DotID, @NhanVienID, @MoTa, @ThuTu, @ThemBoiUserID);
    DECLARE @HoTen NVARCHAR(200) = (SELECT HoTen FROM NHAN_VIEN WHERE NhanVienID = @NhanVienID);
    INSERT INTO LOG_HE_THONG (UserID, Username, RoleID, HanhDong, DoiTuong, DoiTuongID, ChiTiet, KetQua)
    SELECT @ThemBoiUserID, U.Username, U.RoleID, N'ADD_CANDIDATE', N'UNG_VIEN', CAST(SCOPE_IDENTITY() AS NVARCHAR),
           N'Thêm ứng viên: ' + @HoTen + N' vào đợt DotID=' + CAST(@DotID AS NVARCHAR), N'THANH_CONG'
    FROM USERS U WHERE U.UserID = @ThemBoiUserID;
    SET @KetQua = N'THANH_CONG';
END;
GO

-- 4.3. sp_XoaUngVien
CREATE PROCEDURE sp_XoaUngVien
    @UngVienID     INT,
    @XoaBoiUserID  INT,
    @KetQua        NVARCHAR(200) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @DotID INT, @NhanVienID INT, @HoTen NVARCHAR(200);
    SELECT @DotID = DotID, @NhanVienID = NhanVienID FROM UNG_VIEN WHERE UngVienID = @UngVienID;
    IF @DotID IS NULL BEGIN SET @KetQua = N'UNG_VIEN_KHONG_TON_TAI'; RETURN; END
    IF EXISTS (SELECT 1 FROM PHIEU_BAU WHERE UngVienID = @UngVienID)
    BEGIN SET @KetQua = N'DA_CO_PHIEU_BAU_KHONG_THE_XOA'; RETURN; END
    SELECT @HoTen = HoTen FROM NHAN_VIEN WHERE NhanVienID = @NhanVienID;
    DELETE FROM UNG_VIEN WHERE UngVienID = @UngVienID;
    INSERT INTO LOG_HE_THONG (UserID, Username, RoleID, HanhDong, DoiTuong, DoiTuongID, ChiTiet, KetQua)
    SELECT @XoaBoiUserID, U.Username, U.RoleID, N'DELETE_CANDIDATE', N'UNG_VIEN', CAST(@UngVienID AS NVARCHAR),
           N'Xóa ứng viên: ' + @HoTen, N'THANH_CONG'
    FROM USERS U WHERE U.UserID = @XoaBoiUserID;
    SET @KetQua = N'THANH_CONG';
END;
GO

-- 4.4. sp_SuaMoTaUngVien
CREATE PROCEDURE sp_SuaMoTaUngVien
    @UngVienID     INT,
    @MoTaMoi       NVARCHAR(1000),
    @SuaBoiUserID  INT,
    @KetQua        NVARCHAR(200) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM UNG_VIEN WHERE UngVienID = @UngVienID)
    BEGIN SET @KetQua = N'UNG_VIEN_KHONG_TON_TAI'; RETURN; END
    UPDATE UNG_VIEN SET MoTa = @MoTaMoi WHERE UngVienID = @UngVienID;
    INSERT INTO LOG_HE_THONG (UserID, Username, RoleID, HanhDong, DoiTuong, DoiTuongID, ChiTiet, KetQua)
    SELECT @SuaBoiUserID, U.Username, U.RoleID, N'UPDATE_CANDIDATE', N'UNG_VIEN', CAST(@UngVienID AS NVARCHAR),
           N'Cập nhật mô tả ứng viên', N'THANH_CONG'
    FROM USERS U WHERE U.UserID = @SuaBoiUserID;
    SET @KetQua = N'THANH_CONG';
END;
GO

-- 4.5. sp_BoPhieu (bỏ phiếu, ghi đè)
CREATE PROCEDURE sp_BoPhieu
    @VoterUserID     INT,
    @DotID           INT,
    @UngVienID_1     INT,
    @UngVienID_2     INT,
    @UngVienID_3     INT,
    @KetQua          NVARCHAR(200) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM DOT_BINH_BAU WHERE DotID = @DotID AND IsActive = 1 AND GETDATE() BETWEEN NgayBatDau AND NgayKetThuc)
        BEGIN SET @KetQua = N'DOT_KHONG_HOP_LE_HOAC_HET_HAN'; RETURN; END
        IF NOT EXISTS (SELECT 1 FROM DANH_SACH_CU_TRI CT JOIN USERS U ON CT.NhanVienID = U.NhanVienID WHERE U.UserID = @VoterUserID AND CT.DotID = @DotID AND CT.IsConfirmed = 1)
        BEGIN SET @KetQua = N'KHONG_TRONG_DANH_SACH_CU_TRI'; RETURN; END
        IF @UngVienID_1 = @UngVienID_2 OR @UngVienID_1 = @UngVienID_3 OR @UngVienID_2 = @UngVienID_3
        BEGIN SET @KetQua = N'TRUNG_UNG_VIEN'; RETURN; END
        IF NOT EXISTS (SELECT 1 FROM UNG_VIEN WHERE UngVienID = @UngVienID_1 AND DotID = @DotID)
            OR NOT EXISTS (SELECT 1 FROM UNG_VIEN WHERE UngVienID = @UngVienID_2 AND DotID = @DotID)
            OR NOT EXISTS (SELECT 1 FROM UNG_VIEN WHERE UngVienID = @UngVienID_3 AND DotID = @DotID)
        BEGIN SET @KetQua = N'UNG_VIEN_KHONG_HOP_LE'; RETURN; END

        BEGIN TRANSACTION;
            DELETE FROM PHIEU_BAU WHERE VoterUserID = @VoterUserID AND DotID = @DotID;
            INSERT INTO PHIEU_BAU (DotID, VoterUserID, UngVienID)
            VALUES (@DotID, @VoterUserID, @UngVienID_1),
                   (@DotID, @VoterUserID, @UngVienID_2),
                   (@DotID, @VoterUserID, @UngVienID_3);
        COMMIT TRANSACTION;

        INSERT INTO LOG_HE_THONG (UserID, Username, RoleID, HanhDong, DoiTuong, DoiTuongID, ChiTiet, KetQua)
        SELECT @VoterUserID, U.Username, U.RoleID, N'VOTE', N'PHIEU_BAU', CAST(@DotID AS NVARCHAR),
               N'Bỏ phiếu thành công lúc ' + CONVERT(NVARCHAR, GETDATE(), 121), N'THANH_CONG'
        FROM USERS U WHERE U.UserID = @VoterUserID;
        SET @KetQua = N'THANH_CONG';
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        SET @KetQua = N'LOI_HE_THONG: ' + ERROR_MESSAGE();
        INSERT INTO LOG_HE_THONG (UserID, Username, HanhDong, ChiTiet, KetQua)
        SELECT @VoterUserID, U.Username, N'VOTE', N'Lỗi khi bỏ phiếu: ' + ERROR_MESSAGE(), N'THAT_BAI'
        FROM USERS U WHERE U.UserID = @VoterUserID;
    END CATCH
END;
GO

-- 4.6. sp_TaoTaiKhoan
CREATE PROCEDURE sp_TaoTaiKhoan
    @Username          NVARCHAR(100),
    @PasswordHash      NVARCHAR(256),
    @Salt              NVARCHAR(100),
    @RoleID            INT,
    @NhanVienID        INT = NULL,
    @DonViPhuTrachID   INT = NULL,
    @TaoBoiUserID      INT,
    @KetQua            NVARCHAR(200) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM USERS WHERE Username = @Username)
    BEGIN SET @KetQua = N'USERNAME_DA_TON_TAI'; RETURN; END
    IF NOT EXISTS (SELECT 1 FROM ROLES WHERE RoleID = @RoleID)
    BEGIN SET @KetQua = N'ROLE_KHONG_HOP_LE'; RETURN; END
    IF @RoleID = 2 AND @DonViPhuTrachID IS NULL
    BEGIN SET @KetQua = N'TO_LAP_DS_CAN_DON_VI'; RETURN; END
    INSERT INTO USERS (Username, PasswordHash, Salt, RoleID, NhanVienID, DonViPhuTrachID, TaoBoiUserID)
    VALUES (@Username, @PasswordHash, @Salt, @RoleID, @NhanVienID, @DonViPhuTrachID, @TaoBoiUserID);
    INSERT INTO LOG_HE_THONG (UserID, Username, RoleID, HanhDong, DoiTuong, DoiTuongID, ChiTiet, KetQua)
    SELECT @TaoBoiUserID, U.Username, U.RoleID, N'CREATE_USER', N'USERS', CAST(SCOPE_IDENTITY() AS NVARCHAR),
           N'Tạo tài khoản: ' + @Username + N' / RoleID=' + CAST(@RoleID AS NVARCHAR), N'THANH_CONG'
    FROM USERS U WHERE U.UserID = @TaoBoiUserID;
    SET @KetQua = N'THANH_CONG';
END;
GO

-- 4.7. sp_KhoaTaiKhoan
CREATE PROCEDURE sp_KhoaTaiKhoan
    @TargetUserID    INT,
    @KhoaBoiUserID   INT,
    @KetQua          NVARCHAR(200) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE USERS SET IsLocked = 1, LockedUntil = NULL WHERE UserID = @TargetUserID;
    INSERT INTO LOG_HE_THONG (UserID, Username, RoleID, HanhDong, DoiTuong, DoiTuongID, ChiTiet, KetQua)
    SELECT @KhoaBoiUserID, U.Username, U.RoleID, N'LOCK_USER', N'USERS', CAST(@TargetUserID AS NVARCHAR),
           N'Khoá tài khoản UserID=' + CAST(@TargetUserID AS NVARCHAR), N'THANH_CONG'
    FROM USERS U WHERE U.UserID = @KhoaBoiUserID;
    SET @KetQua = N'THANH_CONG';
END;
GO

-- 4.8. sp_MoKhoaTaiKhoan
CREATE PROCEDURE sp_MoKhoaTaiKhoan
    @TargetUserID    INT,
    @MoKhoaBoiUserID INT,
    @KetQua          NVARCHAR(200) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE USERS SET IsLocked = 0, LoginFailCount = 0, LockedUntil = NULL WHERE UserID = @TargetUserID;
    INSERT INTO LOG_HE_THONG (UserID, Username, RoleID, HanhDong, DoiTuong, DoiTuongID, ChiTiet, KetQua)
    SELECT @MoKhoaBoiUserID, U.Username, U.RoleID, N'UNLOCK_USER', N'USERS', CAST(@TargetUserID AS NVARCHAR),
           N'Mở khoá tài khoản UserID=' + CAST(@TargetUserID AS NVARCHAR), N'THANH_CONG'
    FROM USERS U WHERE U.UserID = @MoKhoaBoiUserID;
    SET @KetQua = N'THANH_CONG';
END;
GO

-- 4.9. sp_LayPhieuBauCuCuTri
CREATE PROCEDURE sp_LayPhieuBauCuCuTri
    @VoterUserID INT,
    @DotID       INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT PB.UngVienID, UV.ThuTu, NV.HoTen AS TenUngVien
    FROM PHIEU_BAU PB
    JOIN UNG_VIEN  UV ON PB.UngVienID  = UV.UngVienID
    JOIN NHAN_VIEN NV ON UV.NhanVienID = NV.NhanVienID
    WHERE PB.VoterUserID = @VoterUserID AND PB.DotID = @DotID
    ORDER BY UV.ThuTu;
END;
GO

-- 4.10. sp_XacNhanDanhSachCuTri
CREATE PROCEDURE sp_XacNhanDanhSachCuTri
    @DotID           INT,
    @DonViID         INT,
    @XacNhanBoiUserID INT,
    @KetQua          NVARCHAR(200) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM USERS WHERE UserID = @XacNhanBoiUserID AND RoleID = 2 AND DonViPhuTrachID = @DonViID)
    BEGIN SET @KetQua = N'KHONG_CO_QUYEN_XAC_NHAN'; RETURN; END
    UPDATE DANH_SACH_CU_TRI SET IsConfirmed = 1 WHERE DotID = @DotID AND DonViID = @DonViID;
    INSERT INTO LOG_HE_THONG (UserID, Username, RoleID, HanhDong, DoiTuong, ChiTiet, KetQua)
    SELECT @XacNhanBoiUserID, U.Username, U.RoleID, N'CONFIRM_VOTER_LIST', N'DANH_SACH_CU_TRI',
           N'Xác nhận danh sách cử tri đơn vị DonViID=' + CAST(@DonViID AS NVARCHAR), N'THANH_CONG'
    FROM USERS U WHERE U.UserID = @XacNhanBoiUserID;
    SET @KetQua = N'THANH_CONG';
END;
GO

-- 4.11. sp_LayDanhSachUsers
CREATE PROCEDURE sp_LayDanhSachUsers
    @RoleID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        U.UserID,
        U.Username,
        R.TenRole,
        U.RoleID,
        NV.HoTen,
        DV.TenDonVi AS DonViPhuTrach,
        U.IsLocked,
        U.IsActive,
        U.NgayTao
    FROM USERS U
    JOIN ROLES R ON U.RoleID = R.RoleID
    LEFT JOIN NHAN_VIEN NV ON U.NhanVienID = NV.NhanVienID
    LEFT JOIN DON_VI DV ON U.DonViPhuTrachID = DV.DonViID
    WHERE (@RoleID IS NULL OR U.RoleID = @RoleID)
    ORDER BY U.RoleID, U.Username;
END;
GO

-- 4.12. sp_SuaUser
CREATE PROCEDURE sp_SuaUser
    @UserID           INT,
    @RoleIDMoi        INT = NULL,
    @DonViPhuTrachIDMoi INT = NULL,
    @IsActiveMoi      BIT = NULL,
    @SuaBoiUserID     INT,
    @KetQua           NVARCHAR(200) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM USERS WHERE UserID = @UserID)
    BEGIN SET @KetQua = N'USER_KHONG_TON_TAI'; RETURN; END
    IF @RoleIDMoi IS NOT NULL AND NOT EXISTS (SELECT 1 FROM ROLES WHERE RoleID = @RoleIDMoi)
    BEGIN SET @KetQua = N'ROLE_KHONG_HOP_LE'; RETURN; END

    DECLARE @CurrentRole INT = (SELECT RoleID FROM USERS WHERE UserID = @UserID);
    IF @RoleIDMoi = 2 AND @DonViPhuTrachIDMoi IS NULL AND
       NOT EXISTS (SELECT 1 FROM USERS WHERE UserID = @UserID AND DonViPhuTrachID IS NOT NULL)
    BEGIN SET @KetQua = N'TO_LAP_DS_CAN_DON_VI'; RETURN; END

    UPDATE USERS
    SET RoleID = ISNULL(@RoleIDMoi, RoleID),
        DonViPhuTrachID = ISNULL(@DonViPhuTrachIDMoi, DonViPhuTrachID),
        IsActive = ISNULL(@IsActiveMoi, IsActive)
    WHERE UserID = @UserID;

    INSERT INTO LOG_HE_THONG (UserID, Username, RoleID, HanhDong, DoiTuong, DoiTuongID, ChiTiet, KetQua)
    SELECT @SuaBoiUserID, U.Username, U.RoleID, N'UPDATE_USER', N'USERS', CAST(@UserID AS NVARCHAR),
           N'Sửa thông tin user', N'THANH_CONG'
    FROM USERS U WHERE U.UserID = @SuaBoiUserID;
    SET @KetQua = N'THANH_CONG';
END;
GO

-- 4.13. sp_XoaUser
CREATE PROCEDURE sp_XoaUser
    @UserID        INT,
    @XoaBoiUserID  INT,
    @KetQua        NVARCHAR(200) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM USERS WHERE UserID = @UserID)
    BEGIN SET @KetQua = N'USER_KHONG_TON_TAI'; RETURN; END
    UPDATE USERS SET IsActive = 0 WHERE UserID = @UserID;
    INSERT INTO LOG_HE_THONG (UserID, Username, RoleID, HanhDong, DoiTuong, DoiTuongID, ChiTiet, KetQua)
    SELECT @XoaBoiUserID, U.Username, U.RoleID, N'DELETE_USER', N'USERS', CAST(@UserID AS NVARCHAR),
           N'Vô hiệu hóa tài khoản', N'THANH_CONG'
    FROM USERS U WHERE U.UserID = @XoaBoiUserID;
    SET @KetQua = N'THANH_CONG';
END;
GO

-- 4.14. sp_DoiMatKhau
CREATE PROCEDURE sp_DoiMatKhau
    @AdminUserID   INT,
    @TargetUserID  INT,
    @NewPasswordHash NVARCHAR(256),
    @NewSalt       NVARCHAR(100),
    @KetQua        NVARCHAR(200) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM USERS WHERE UserID = @TargetUserID)
    BEGIN SET @KetQua = N'USER_KHONG_TON_TAI'; RETURN; END
    UPDATE USERS SET PasswordHash = @NewPasswordHash, Salt = @NewSalt WHERE UserID = @TargetUserID;
    INSERT INTO LOG_HE_THONG (UserID, Username, RoleID, HanhDong, DoiTuong, DoiTuongID, ChiTiet, KetQua)
    SELECT @AdminUserID, U.Username, U.RoleID, N'RESET_PASSWORD', N'USERS', CAST(@TargetUserID AS NVARCHAR),
           N'Đổi mật khẩu cho user', N'THANH_CONG'
    FROM USERS U WHERE U.UserID = @AdminUserID;
    SET @KetQua = N'THANH_CONG';
END;
GO

-- ============================================================
-- PHẦN 5: INDEXES
-- ============================================================
CREATE NONCLUSTERED INDEX IDX_NhanVien_DonVi ON NHAN_VIEN(DonViID);
CREATE NONCLUSTERED INDEX IDX_NhanVien_TrangThai ON NHAN_VIEN(TrangThaiCongTac);
CREATE NONCLUSTERED INDEX IDX_Users_RoleID ON USERS(RoleID);
CREATE NONCLUSTERED INDEX IDX_Users_NhanVienID ON USERS(NhanVienID);
CREATE NONCLUSTERED INDEX IDX_Users_DonViPhuTrach ON USERS(DonViPhuTrachID);
CREATE NONCLUSTERED INDEX IDX_PhieuBau_DotID ON PHIEU_BAU(DotID);
CREATE NONCLUSTERED INDEX IDX_PhieuBau_VoterDot ON PHIEU_BAU(VoterUserID, DotID);
CREATE NONCLUSTERED INDEX IDX_UngVien_DotID ON UNG_VIEN(DotID);
CREATE NONCLUSTERED INDEX IDX_DanhSachCuTri_DotDonVi ON DANH_SACH_CU_TRI(DotID, DonViID);
CREATE NONCLUSTERED INDEX IDX_LogHeThong_ThoiGian ON LOG_HE_THONG(ThoiGian DESC);
CREATE NONCLUSTERED INDEX IDX_LogHeThong_UserID ON LOG_HE_THONG(UserID);
GO

-- ============================================================
-- PHẦN 6: DATABASE ROLES & PHÂN QUYỀN
-- ============================================================
CREATE ROLE role_ban_to_chuc;
CREATE ROLE role_to_lap_danh_sach;
CREATE ROLE role_nguoi_di_bau;
CREATE ROLE role_to_theo_doi;
CREATE ROLE role_to_giam_sat;
GO

-- role_ban_to_chuc
GRANT EXECUTE ON sp_ThemUngVien      TO role_ban_to_chuc;
GRANT EXECUTE ON sp_XoaUngVien       TO role_ban_to_chuc;
GRANT EXECUTE ON sp_SuaMoTaUngVien   TO role_ban_to_chuc;
GRANT EXECUTE ON sp_TaoTaiKhoan      TO role_ban_to_chuc;
GRANT EXECUTE ON sp_KhoaTaiKhoan     TO role_ban_to_chuc;
GRANT EXECUTE ON sp_MoKhoaTaiKhoan   TO role_ban_to_chuc;
GRANT EXECUTE ON sp_LayDanhSachUsers TO role_ban_to_chuc;
GRANT EXECUTE ON sp_SuaUser          TO role_ban_to_chuc;
GRANT EXECUTE ON sp_XoaUser          TO role_ban_to_chuc;
GRANT EXECUTE ON sp_DoiMatKhau       TO role_ban_to_chuc;
GRANT SELECT ON NHAN_VIEN            TO role_ban_to_chuc;
GRANT SELECT ON UNG_VIEN             TO role_ban_to_chuc;
GRANT SELECT ON DON_VI               TO role_ban_to_chuc;
GRANT SELECT ON CHUC_VU              TO role_ban_to_chuc;
GRANT SELECT ON USERS                TO role_ban_to_chuc;
GRANT SELECT ON ROLES                TO role_ban_to_chuc;
GRANT SELECT ON DOT_BINH_BAU         TO role_ban_to_chuc;
GRANT INSERT, UPDATE ON DOT_BINH_BAU TO role_ban_to_chuc;
GO

-- role_to_lap_danh_sach
GRANT SELECT ON V_NHAN_VIEN_PUBLIC   TO role_to_lap_danh_sach;
GRANT SELECT ON DON_VI               TO role_to_lap_danh_sach;
GRANT SELECT ON DANH_SACH_CU_TRI     TO role_to_lap_danh_sach;
GRANT INSERT ON DANH_SACH_CU_TRI     TO role_to_lap_danh_sach;
GRANT EXECUTE ON sp_XacNhanDanhSachCuTri TO role_to_lap_danh_sach;
GO

-- role_nguoi_di_bau
GRANT EXECUTE ON sp_BoPhieu              TO role_nguoi_di_bau;
GRANT EXECUTE ON sp_LayPhieuBauCuCuTri   TO role_nguoi_di_bau;
GRANT SELECT ON V_UNG_VIEN_DOT_HIEN_TAI  TO role_nguoi_di_bau;
GRANT SELECT ON DOT_BINH_BAU             TO role_nguoi_di_bau;
GO

-- role_to_theo_doi
GRANT SELECT ON V_TIEN_DO_BO_PHIEU   TO role_to_theo_doi;
GRANT SELECT ON V_THONG_KE_PHIEU     TO role_to_theo_doi;
GRANT SELECT ON V_UNG_VIEN_DOT_HIEN_TAI TO role_to_theo_doi;
GRANT SELECT ON DON_VI               TO role_to_theo_doi;
GRANT SELECT ON NHAN_VIEN            TO role_to_theo_doi;
DENY  SELECT ON PHIEU_BAU            TO role_to_theo_doi;
GO

-- role_to_giam_sat
EXEC sp_addrolemember N'db_datareader', N'role_to_giam_sat';
DENY INSERT, UPDATE, DELETE ON NHAN_VIEN     TO role_to_giam_sat;
DENY INSERT, UPDATE, DELETE ON UNG_VIEN      TO role_to_giam_sat;
DENY INSERT, UPDATE, DELETE ON PHIEU_BAU     TO role_to_giam_sat;
DENY INSERT, UPDATE, DELETE ON USERS         TO role_to_giam_sat;
DENY INSERT, UPDATE, DELETE ON DANH_SACH_CU_TRI TO role_to_giam_sat;
GO

-- ============================================================
-- PHẦN 7: DỮ LIỆU MẪU
-- ============================================================

INSERT INTO DON_VI (MaDonVi, TenDonVi, MoTa) VALUES
(N'PGD', N'Phòng Giám Đốc', N'Ban lãnh đạo tổ chức'),
(N'PHC', N'Phòng Hành Chính', N'Quản lý hành chính, nhân sự'),
(N'PKT', N'Phòng Kế Toán', N'Tài chính, kế toán'),
(N'PKT2', N'Phòng Kỹ Thuật', N'Nghiên cứu và phát triển kỹ thuật'),
(N'PKD', N'Phòng Kinh Doanh', N'Kinh doanh và phát triển thị trường');
GO

INSERT INTO CHUC_VU (TenChucVu) VALUES
(N'Giám Đốc'), (N'Phó Giám Đốc'), (N'Trưởng Phòng'), (N'Phó Phòng'), (N'Chuyên Viên'), (N'Nhân Viên');
GO

INSERT INTO NHAN_VIEN (MaNhanVien, HoTen, Phai, QueQuan, NgaySinh, DonViID, ChucVuID, TrangThaiCongTac, NgayVaoToChuc) VALUES
(N'NV001', N'Nguyễn Văn An', N'Nam', N'Hà Nội', '1980-03-15', 1, 1, N'Dang_Cong_Tac', '2010-01-10'),
(N'NV002', N'Trần Thị Bình', N'Nữ', N'TP Hồ Chí Minh', '1985-07-20', 1, 2, N'Dang_Cong_Tac', '2012-06-01'),
(N'NV003', N'Lê Hoàng Cường', N'Nam', N'Đà Nẵng', '1990-11-05', 2, 3, N'Dang_Cong_Tac', '2015-03-15'),
(N'NV004', N'Phạm Thị Dung', N'Nữ', N'Bến Tre', '1992-04-18', 2, 5, N'Dang_Cong_Tac', '2016-09-01'),
(N'NV005', N'Hoàng Minh Đức', N'Nam', N'Cần Thơ', '1988-09-30', 3, 3, N'Dang_Cong_Tac', '2013-07-20'),
(N'NV006', N'Vũ Thị Hoa', N'Nữ', N'Hải Phòng', '1995-01-12', 3, 6, N'Vang_Mat', '2018-02-28'),
(N'NV007', N'Đặng Quốc Khánh', N'Nam', N'Huế', '1983-06-25', 4, 4, N'Dang_Cong_Tac', '2011-04-01'),
(N'NV008', N'Ngô Thị Lan', N'Nữ', N'Quảng Nam', '1991-08-14', 4, 5, N'Dang_Cong_Tac', '2017-11-15'),
(N'NV009', N'Trịnh Văn Minh', N'Nam', N'Nghệ An', '1987-02-08', 5, 3, N'Dang_Cong_Tac', '2014-05-10'),
(N'NV010', N'Lý Thị Nhung', N'Nữ', N'Hà Tĩnh', '1993-12-01', 5, 5, N'Dang_Cong_Tac', '2019-01-07'),
(N'NV011', N'Bùi Thanh Phong', N'Nam', N'Tiền Giang', '1986-05-22', 2, 6, N'Vang_Mat', '2012-10-20'),
(N'NV012', N'Đinh Thị Quỳnh', N'Nữ', N'Long An', '1994-09-17', 3, 6, N'Dang_Cong_Tac', '2020-03-01'),
(N'NV013', N'Cao Văn Sơn', N'Nam', N'Bình Dương', '1989-07-03', 4, 5, N'Dang_Cong_Tac', '2016-08-15'),
(N'NV014', N'Phan Thị Thu', N'Nữ', N'Đồng Nai', '1996-03-28', 1, 6, N'Dang_Cong_Tac', '2021-06-01'),
(N'NV015', N'Lê Quang Vinh', N'Nam', N'Khánh Hòa', '1984-10-11', 5, 4, N'Dang_Cong_Tac', '2010-09-01');
GO

UPDATE NHAN_VIEN SET LyDoVangMat = N'Đang công tác xa tại chi nhánh Hà Nội', NoiCongTacCuThe = N'Chi nhánh Hà Nội - 25 Lý Thường Kiệt' WHERE MaNhanVien = N'NV006';
UPDATE NHAN_VIEN SET LyDoVangMat = N'Tạm nghỉ điều trị bệnh', NoiCongTacCuThe = NULL WHERE MaNhanVien = N'NV011';
GO

-- USERS mẫu (password hash là SHA-256 của mật khẩu gốc, không cộng salt)
INSERT INTO USERS (Username, PasswordHash, Salt, RoleID, NhanVienID, DonViPhuTrachID, IsActive)
VALUES
(N'bantochuc01', N'8C6976E5B5410415BDE908BD4DEE15DFB167A9C873FC4BB8A81F6F2AB448A918', N'SALT_BTC01', 1, 1, NULL, 1),
(N'tolapds_phc',  N'3A7BD3E2360A3D29EEA436FCFB7E44C735D117C42D1C1835420B6B9942DD4F1B', N'SALT_LDS01', 2, 3, 2, 1),
(N'tolapds_pkt',  N'3A7BD3E2360A3D29EEA436FCFB7E44C735D117C42D1C1835420B6B9942DD4F1B', N'SALT_LDS02', 2, 5, 3, 1),
(N'tolapds_pkt2', N'3A7BD3E2360A3D29EEA436FCFB7E44C735D117C42D1C1835420B6B9942DD4F1B', N'SALT_LDS03', 2, 7, 4, 1),
(N'tolapds_pkd',  N'3A7BD3E2360A3D29EEA436FCFB7E44C735D117C42D1C1835420B6B9942DD4F1B', N'SALT_LDS04', 2, 9, 5, 1),
(N'voter_nv003', N'5E884898DA28047151D0E56F8DC6292773603D0D6AABBDD62A11EF721D1542D8', N'SALT_V003', 3, 3, NULL, 1),
(N'voter_nv004', N'5E884898DA28047151D0E56F8DC6292773603D0D6AABBDD62A11EF721D1542D8', N'SALT_V004', 3, 4, NULL, 1),
(N'voter_nv005', N'5E884898DA28047151D0E56F8DC6292773603D0D6AABBDD62A11EF721D1542D8', N'SALT_V005', 3, 5, NULL, 1),
(N'voter_nv007', N'5E884898DA28047151D0E56F8DC6292773603D0D6AABBDD62A11EF721D1542D8', N'SALT_V007', 3, 7, NULL, 1),
(N'voter_nv008', N'5E884898DA28047151D0E56F8DC6292773603D0D6AABBDD62A11EF721D1542D8', N'SALT_V008', 3, 8, NULL, 1),
(N'theoioi01',   N'6B86B273FF34FCE19D6B804EFF5A3F5747ADA4EAA22F1D49C01E52DDB7875B4B', N'SALT_TTD01', 4, 14, NULL, 1),
(N'giamsat01',   N'D4735E3A265E16EEE03F59718B9B5D03019C07D8B6C51F90DA3A666EEC13AB35', N'SALT_TGS01', 5, 15, NULL, 1);
GO

INSERT INTO DOT_BINH_BAU (MaDot, TenDot, NgayBatDau, NgayKetThuc, IsActive, TaoBoiUserID, GhiChu)
VALUES (
    N'DOT_2025_01',
    N'Đợt Bình Bầu Tín Nhiệm Quý I/2025',
    '2025-01-15 08:00:00',
    '2025-01-20 17:00:00',
    1,
    1,
    N'Đợt bình bầu tín nhiệm quý đầu năm 2025'
);
GO

INSERT INTO UNG_VIEN (DotID, NhanVienID, MoTa, ThuTu, ThemBoiUserID) VALUES
(1, 1, N'Giám đốc, 15 năm kinh nghiệm quản lý.', 1, 1),
(1, 2, N'Phó Giám đốc, chuyên gia tài chính.', 2, 1),
(1, 7, N'Trưởng phòng Kỹ Thuật.', 3, 1),
(1, 9, N'Trưởng phòng Kinh Doanh.', 4, 1),
(1, 5, N'Trưởng phòng Kế Toán.', 5, 1);
GO

INSERT INTO DANH_SACH_CU_TRI (DotID, NhanVienID, DonViID, LapBoiUserID, IsConfirmed)
SELECT 1, NV.NhanVienID, NV.DonViID, U.UserID, 1
FROM NHAN_VIEN NV
JOIN USERS U ON U.DonViPhuTrachID = NV.DonViID AND U.RoleID = 2
WHERE NV.TrangThaiCongTac = N'Dang_Cong_Tac' AND NV.IsActive = 1 AND NV.DonViID IN (2,3,4,5);
GO

-- Phiếu bầu mẫu
DECLARE @u4 INT = (SELECT UserID FROM USERS WHERE Username = N'voter_nv004');
DECLARE @u7 INT = (SELECT UserID FROM USERS WHERE Username = N'voter_nv007');
DECLARE @u8 INT = (SELECT UserID FROM USERS WHERE Username = N'voter_nv008');

INSERT INTO PHIEU_BAU (DotID, VoterUserID, UngVienID) VALUES
(1, @u4, 1), (1, @u4, 3), (1, @u4, 4);
INSERT INTO PHIEU_BAU (DotID, VoterUserID, UngVienID) VALUES
(1, @u7, 2), (1, @u7, 3), (1, @u7, 5);
INSERT INTO PHIEU_BAU (DotID, VoterUserID, UngVienID) VALUES
(1, @u8, 1), (1, @u8, 2), (1, @u8, 5);
GO

-- Kiểm tra nhanh
SELECT N'Tổng số tài khoản' AS ThongTin, COUNT(*) AS GiaTri FROM USERS
UNION ALL
SELECT N'Ứng viên đợt hiện tại', COUNT(*) FROM V_UNG_VIEN_DOT_HIEN_TAI
UNION ALL
SELECT N'Cử tri đã bầu', COUNT(DISTINCT VoterUserID) FROM PHIEU_BAU;
GO