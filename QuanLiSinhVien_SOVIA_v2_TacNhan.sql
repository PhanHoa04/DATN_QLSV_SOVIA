-- ============================================================================
-- SOVIA – NÂNG CẤP CSDL v2: MỞ RỘNG TÁC NHÂN VÀ QUY TRÌNH DUYỆT BẢNG ĐIỂM
--
-- Chạy SAU QuanLiSinhVien_SOVIA.sql (CSDL mới) hoặc SAU QuanLiSinhVien_SOVIA_upgrade.sql (CSDL đang dùng, giữ dữ liệu).
-- Script chạy lại nhiều lần được: chỉ tạo/thêm khi chưa có, không xóa dữ liệu.
--
-- Nội dung:
--   0. Chuẩn hóa giá trị cũ cho khớp hằng số trong mã nguồn
--   1. Khoa (+ Trưởng khoa), gắn giảng viên và môn học vào khoa
--   2. Lớp hành chính (+ cố vấn học tập), gắn sinh viên vào lớp
--   3. Tài khoản: thêm quyền Phòng Đào tạo / Sinh viên / Lãnh đạo, trạng thái, bắt buộc đổi mật khẩu
--   4. Lớp học phần: trạng thái bảng điểm (Đang nhập → Chờ duyệt → Đã duyệt → Đã công bố), số buổi học
--   5. Phúc khảo, lịch sử sửa điểm, nhật ký hệ thống
--   6. Dữ liệu minh họa quy trình (học kỳ 1 năm học 2026-2027)
--
-- Tài khoản sau khi chạy:
--   admin    / 123456   – Quản trị hệ thống
--   pdt      / 123456   – Cán bộ Phòng Đào tạo
--   lanhdao  / 123456   – Lãnh đạo trường (chỉ xem báo cáo)
--   GV01     / 1        – Giảng viên, cố vấn học tập lớp KTPM19
--   GV08     / 123456   – Trưởng khoa Công nghệ phần mềm
--   GV03     / 123456   – Trưởng khoa Khoa học máy tính
--   GV10     / 123456   – Trưởng khoa Mạng máy tính và An toàn thông tin
--   <MãSV>   / <MãSV>   – Sinh viên (ví dụ SV240001 / SV240001), bắt buộc đổi mật khẩu ở lần đăng nhập đầu
-- ============================================================================

-- Bảng GiangVien có chỉ mục UNIQUE có lọc (UX_GiangVien_MaTK): sửa bảng này cần QUOTED_IDENTIFIER ON (sqlcmd mặc định OFF).
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

USE [QuanLiSinhVien_SOVIA];
GO
SET NOCOUNT ON;
GO

-- ============================================================================
-- 0. CHUẨN HÓA GIÁ TRỊ CŨ
-- ============================================================================
UPDATE dbo.LopHP SET HocKi = N'Kỳ 1' WHERE HocKi = N'Học kỳ 1';
UPDATE dbo.LopHP SET HocKi = N'Kỳ 2' WHERE HocKi = N'Học kỳ 2';
UPDATE dbo.Sinhvien SET TrangThaiHocTap = N'Đã tốt nghiệp' WHERE TrangThaiHocTap = N'Tốt nghiệp';
GO

-- ============================================================================
-- 1. KHOA
-- ============================================================================
IF OBJECT_ID(N'dbo.Khoa', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Khoa(
        MaKhoa       varchar(20)   NOT NULL CONSTRAINT PK_Khoa PRIMARY KEY,
        TenKhoa      nvarchar(100) NOT NULL,
        MaTruongKhoa varchar(50)   NULL CONSTRAINT FK_Khoa_TruongKhoa REFERENCES dbo.GiangVien(MaGV)
    );
END
GO

IF COL_LENGTH(N'dbo.GiangVien', N'MaKhoa') IS NULL
    ALTER TABLE dbo.GiangVien ADD MaKhoa varchar(20) NULL CONSTRAINT FK_GiangVien_Khoa REFERENCES dbo.Khoa(MaKhoa);
GO
IF COL_LENGTH(N'dbo.Monhoc', N'MaKhoa') IS NULL
    ALTER TABLE dbo.Monhoc ADD MaKhoa varchar(20) NULL CONSTRAINT FK_Monhoc_Khoa REFERENCES dbo.Khoa(MaKhoa);
GO

INSERT INTO dbo.Khoa (MaKhoa, TenKhoa)
SELECT v.MaKhoa, v.TenKhoa
FROM (VALUES
    ('CNPM', N'Khoa Công nghệ phần mềm'),
    ('KHMT', N'Khoa Khoa học máy tính'),
    ('MMT',  N'Khoa Mạng máy tính và An toàn thông tin')
) v(MaKhoa, TenKhoa)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Khoa k WHERE k.MaKhoa = v.MaKhoa);
GO

-- Giảng viên thuộc khoa (theo chuyên ngành)
UPDATE gv SET gv.MaKhoa = v.MaKhoa
FROM dbo.GiangVien gv
JOIN (VALUES
    ('GV01', 'CNPM'), ('GV06', 'CNPM'), ('GV08', 'CNPM'), ('GV11', 'CNPM'), ('GV15', 'CNPM'), ('GV17', 'CNPM'),
    ('GV02', 'KHMT'), ('GV03', 'KHMT'), ('GV05', 'KHMT'), ('GV09', 'KHMT'), ('GV12', 'KHMT'), ('GV14', 'KHMT'), ('GV19', 'KHMT'), ('GV20', 'KHMT'),
    ('GV04', 'MMT'),  ('GV07', 'MMT'),  ('GV10', 'MMT'),  ('GV13', 'MMT'),  ('GV16', 'MMT'),  ('GV18', 'MMT')
) v(MaGV, MaKhoa) ON v.MaGV = gv.MaGV
WHERE gv.MaKhoa IS NULL;
GO

-- Trưởng khoa
UPDATE k SET k.MaTruongKhoa = v.MaGV
FROM dbo.Khoa k
JOIN (VALUES ('CNPM', 'GV08'), ('KHMT', 'GV03'), ('MMT', 'GV10')) v(MaKhoa, MaGV) ON v.MaKhoa = k.MaKhoa
WHERE k.MaTruongKhoa IS NULL
  AND EXISTS (SELECT 1 FROM dbo.GiangVien gv WHERE gv.MaGV = v.MaGV);
GO

-- Môn học do khoa quản lý (khoa này duyệt bảng điểm các lớp học phần của môn)
UPDATE m SET m.MaKhoa = v.MaKhoa
FROM dbo.Monhoc m
JOIN (VALUES
    ('IT101', 'KHMT'), ('IT102', 'KHMT'), ('IT103', 'KHMT'), ('IT107', 'KHMT'), ('IT111', 'KHMT'),
    ('IT104', 'CNPM'), ('IT106', 'CNPM'), ('IT109', 'CNPM'), ('IT112', 'CNPM'),
    ('IT105', 'MMT'),  ('IT108', 'MMT'),  ('IT110', 'MMT')
) v(MaMH, MaKhoa) ON v.MaMH = m.MaMH
WHERE m.MaKhoa IS NULL;
GO

-- ============================================================================
-- 2. LỚP HÀNH CHÍNH + CỐ VẤN HỌC TẬP
-- ============================================================================
IF OBJECT_ID(N'dbo.LopHanhChinh', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.LopHanhChinh(
        MaLop     varchar(20)   NOT NULL CONSTRAINT PK_LopHanhChinh PRIMARY KEY,
        TenLop    nvarchar(100) NOT NULL,
        MaKhoa    varchar(20)   NULL CONSTRAINT FK_LopHanhChinh_Khoa REFERENCES dbo.Khoa(MaKhoa),
        KhoaHoc   nvarchar(20)  NULL,          -- cùng định dạng Sinhvien.KhoaNhapHoc, ví dụ "K19 (2024-2028)"
        NganhHoc  nvarchar(100) NULL,
        MaGVCoVan varchar(50)   NULL CONSTRAINT FK_LopHanhChinh_CoVan REFERENCES dbo.GiangVien(MaGV)
    );
END
GO

IF COL_LENGTH(N'dbo.Sinhvien', N'MaLop') IS NULL
    ALTER TABLE dbo.Sinhvien ADD MaLop varchar(20) NULL CONSTRAINT FK_Sinhvien_LopHanhChinh REFERENCES dbo.LopHanhChinh(MaLop);
GO

-- Mỗi (khóa, ngành) của dữ liệu mẫu là một lớp hành chính: KTPM19 = Kỹ thuật phần mềm K19…
;WITH Nganh AS (
    SELECT * FROM (VALUES
        (N'Kỹ thuật phần mềm',             'KTPM', 'CNPM'),
        (N'Công nghệ thông tin',           'CNTT', 'CNPM'),
        (N'Khoa học máy tính',             'KHMT', 'KHMT'),
        (N'Hệ thống thông tin',            'HTTT', 'KHMT'),
        (N'Mạng máy tính & Truyền thông',  'MMTT', 'MMT'),
        (N'An toàn thông tin',             'ATTT', 'MMT')
    ) n(NganhHoc, MaNganh, MaKhoa)
),
Lop AS (
    SELECT n.MaNganh + CONVERT(varchar(5), SUBSTRING(s.KhoaNhapHoc, 2, CHARINDEX(N' ', s.KhoaNhapHoc + N' ') - 2)) AS MaLop,
           SUBSTRING(s.KhoaNhapHoc, 2, CHARINDEX(N' ', s.KhoaNhapHoc + N' ') - 2) AS SoKhoa,
           s.KhoaNhapHoc, s.NganhHoc, n.MaKhoa
    FROM dbo.Sinhvien s
    JOIN Nganh n ON n.NganhHoc = s.NganhHoc
    WHERE s.KhoaNhapHoc LIKE N'K[0-9]%'
)
INSERT INTO dbo.LopHanhChinh (MaLop, TenLop, MaKhoa, KhoaHoc, NganhHoc)
SELECT l.MaLop, MIN(l.NganhHoc) + N' K' + MIN(l.SoKhoa), MIN(l.MaKhoa), MIN(l.KhoaNhapHoc), MIN(l.NganhHoc)
FROM Lop l
WHERE NOT EXISTS (SELECT 1 FROM dbo.LopHanhChinh x WHERE x.MaLop = l.MaLop)
GROUP BY l.MaLop;
GO

-- Cố vấn học tập (giảng viên cùng khoa). Trưởng khoa (GV03, GV08, GV10) không kiêm cố vấn.
-- GV17, GV18, GV19, GV20 cố ý không làm cố vấn, để có tài khoản giảng viên chỉ có nhóm menu "Giảng dạy".
UPDATE l SET l.MaGVCoVan = v.MaGV
FROM dbo.LopHanhChinh l
JOIN (VALUES
    ('KTPM19', 'GV01'), ('KTPM18', 'GV06'), ('KTPM17', 'GV11'), ('KTPM16', 'GV15'),
    ('CNTT19', 'GV15'), ('CNTT18', 'GV15'), ('CNTT17', 'GV06'), ('CNTT16', 'GV11'),
    ('KHMT19', 'GV05'), ('KHMT18', 'GV09'), ('KHMT17', 'GV12'), ('KHMT16', 'GV14'),
    ('HTTT19', 'GV02'), ('HTTT18', 'GV14'), ('HTTT17', 'GV05'), ('HTTT16', 'GV02'),
    ('MMTT19', 'GV04'), ('MMTT18', 'GV13'), ('MMTT17', 'GV07'), ('MMTT16', 'GV16'),
    ('ATTT19', 'GV07'), ('ATTT18', 'GV16'), ('ATTT17', 'GV04'), ('ATTT16', 'GV13')
) v(MaLop, MaGV) ON v.MaLop = l.MaLop
WHERE l.MaGVCoVan IS NULL
  AND EXISTS (SELECT 1 FROM dbo.GiangVien gv WHERE gv.MaGV = v.MaGV);

-- CSDL đã chạy bản v2 trước (khi đó Trưởng khoa và GV17 đến GV20 còn làm cố vấn): chuyển 7 lớp sang cố vấn mới.
UPDATE l SET l.MaGVCoVan = v.MaGVMoi
FROM dbo.LopHanhChinh l
JOIN (VALUES
    ('CNTT19', 'GV17', 'GV15'), ('HTTT18', 'GV19', 'GV14'), ('HTTT17', 'GV20', 'GV05'), ('MMTT17', 'GV18', 'GV07'),
    ('CNTT18', 'GV08', 'GV15'), ('HTTT16', 'GV03', 'GV02'), ('MMTT16', 'GV10', 'GV16')
) v(MaLop, MaGVCu, MaGVMoi) ON v.MaLop = l.MaLop AND l.MaGVCoVan = v.MaGVCu
WHERE EXISTS (SELECT 1 FROM dbo.GiangVien gv WHERE gv.MaGV = v.MaGVMoi);
GO

-- Gắn sinh viên vào lớp hành chính theo khóa + ngành
UPDATE s SET s.MaLop = l.MaLop
FROM dbo.Sinhvien s
JOIN dbo.LopHanhChinh l ON l.KhoaHoc = s.KhoaNhapHoc AND l.NganhHoc = s.NganhHoc
WHERE s.MaLop IS NULL;
GO

-- ============================================================================
-- 3. TÀI KHOẢN
-- ============================================================================
IF COL_LENGTH(N'dbo.TaiKhoan', N'HoTen') IS NULL
    ALTER TABLE dbo.TaiKhoan ADD HoTen nvarchar(100) NULL;
GO
IF COL_LENGTH(N'dbo.TaiKhoan', N'HoatDong') IS NULL
    ALTER TABLE dbo.TaiKhoan ADD HoatDong bit NOT NULL CONSTRAINT DF_TaiKhoan_HoatDong DEFAULT (1);
GO
IF COL_LENGTH(N'dbo.TaiKhoan', N'PhaiDoiMatKhau') IS NULL
    ALTER TABLE dbo.TaiKhoan ADD PhaiDoiMatKhau bit NOT NULL CONSTRAINT DF_TaiKhoan_PhaiDoiMatKhau DEFAULT (0);
GO
IF COL_LENGTH(N'dbo.TaiKhoan', N'LanDangNhapCuoi') IS NULL
    ALTER TABLE dbo.TaiKhoan ADD LanDangNhapCuoi datetime NULL;
GO

-- Tên đăng nhập không được trùng
IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes i
    JOIN sys.index_columns ic ON ic.object_id = i.object_id AND ic.index_id = i.index_id AND ic.key_ordinal = 1
    JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
    WHERE i.object_id = OBJECT_ID(N'dbo.TaiKhoan') AND i.is_unique = 1 AND c.name = N'TenDangNhap')
    CREATE UNIQUE INDEX UX_TaiKhoan_TenDangNhap ON dbo.TaiKhoan (TenDangNhap);
GO

-- Bốn nhóm quyền lưu trong TaiKhoan.Quyen (+ Lãnh đạo chỉ xem).
-- Trưởng khoa và Cố vấn học tập KHÔNG phải quyền riêng: là giảng viên được gán ở Khoa.MaTruongKhoa / LopHanhChinh.MaGVCoVan.
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_TaiKhoan_Quyen')
    ALTER TABLE dbo.TaiKhoan WITH CHECK ADD CONSTRAINT CK_TaiKhoan_Quyen
        CHECK (Quyen IN (N'Admin', N'PhongDaoTao', N'GiangVien', N'SinhVien', N'LanhDao'));
GO

IF COL_LENGTH(N'dbo.Sinhvien', N'MaTK') IS NULL
    ALTER TABLE dbo.Sinhvien ADD MaTK int NULL CONSTRAINT FK_Sinhvien_TaiKhoan REFERENCES dbo.TaiKhoan(Id);
GO

UPDATE dbo.TaiKhoan SET HoTen = N'Quản trị hệ thống' WHERE Quyen = N'Admin' AND HoTen IS NULL;
UPDATE tk SET tk.HoTen = gv.HoTen
FROM dbo.TaiKhoan tk JOIN dbo.GiangVien gv ON gv.MaTK = tk.Id
WHERE tk.HoTen IS NULL;
GO

-- Mật khẩu 123456 (SHA-256 cũ – ứng dụng tự nâng cấp sang PBKDF2 ở lần đăng nhập đầu tiên)
IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoan WHERE TenDangNhap = N'pdt')
    INSERT INTO dbo.TaiKhoan (TenDangNhap, MatKhau, Quyen, HoTen, HoatDong, PhaiDoiMatKhau)
    VALUES (N'pdt', N'8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'PhongDaoTao', N'Cán bộ Phòng Đào tạo', 1, 0);
IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoan WHERE TenDangNhap = N'lanhdao')
    INSERT INTO dbo.TaiKhoan (TenDangNhap, MatKhau, Quyen, HoTen, HoatDong, PhaiDoiMatKhau)
    VALUES (N'lanhdao', N'8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'LanhDao', N'Ban Giám hiệu', 1, 0);
GO

-- Tài khoản sinh viên: tên đăng nhập = mã SV, mật khẩu ban đầu = mã SV, bắt buộc đổi ở lần đăng nhập đầu.
INSERT INTO dbo.TaiKhoan (TenDangNhap, MatKhau, Quyen, HoTen, HoatDong, PhaiDoiMatKhau)
SELECT s.MaSV,
       LOWER(CONVERT(varchar(64), HASHBYTES('SHA2_256', CONVERT(varchar(50), s.MaSV)), 2)),
       N'SinhVien', s.HoTen, 1, 1
FROM dbo.Sinhvien s
WHERE s.MaTK IS NULL
  AND NOT EXISTS (SELECT 1 FROM dbo.TaiKhoan t WHERE t.TenDangNhap = s.MaSV);
GO
UPDATE s SET s.MaTK = t.Id
FROM dbo.Sinhvien s
JOIN dbo.TaiKhoan t ON t.TenDangNhap = s.MaSV AND t.Quyen = N'SinhVien'
WHERE s.MaTK IS NULL;
GO

-- ============================================================================
-- 4. LỚP HỌC PHẦN: TRẠNG THÁI BẢNG ĐIỂM
--    Đang nhập  → (GV gửi)        → Chờ duyệt
--    Chờ duyệt  → (Trưởng khoa)   → Đã duyệt   | trả lại → Đang nhập + LyDoTraLai
--    Đã duyệt   → (Phòng Đào tạo) → Đã công bố (sinh viên xem được, điểm bị khóa)
-- ============================================================================
IF COL_LENGTH(N'dbo.LopHP', N'TrangThaiBangDiem') IS NULL
    ALTER TABLE dbo.LopHP ADD TrangThaiBangDiem nvarchar(30) NOT NULL CONSTRAINT DF_LopHP_TrangThaiBangDiem DEFAULT (N'Đang nhập');
GO
IF COL_LENGTH(N'dbo.LopHP', N'SoBuoiHoc') IS NULL
    ALTER TABLE dbo.LopHP ADD SoBuoiHoc int NULL;
GO
IF COL_LENGTH(N'dbo.LopHP', N'NgayGui') IS NULL
    ALTER TABLE dbo.LopHP ADD NgayGui datetime NULL;
GO
IF COL_LENGTH(N'dbo.LopHP', N'NgayDuyet') IS NULL
    ALTER TABLE dbo.LopHP ADD NgayDuyet datetime NULL;
GO
IF COL_LENGTH(N'dbo.LopHP', N'NguoiDuyet') IS NULL
    ALTER TABLE dbo.LopHP ADD NguoiDuyet nvarchar(50) NULL;
GO
IF COL_LENGTH(N'dbo.LopHP', N'NgayCongBo') IS NULL
    ALTER TABLE dbo.LopHP ADD NgayCongBo datetime NULL;
GO
IF COL_LENGTH(N'dbo.LopHP', N'NguoiCongBo') IS NULL
    ALTER TABLE dbo.LopHP ADD NguoiCongBo nvarchar(50) NULL;
GO
IF COL_LENGTH(N'dbo.LopHP', N'LyDoTraLai') IS NULL
    ALTER TABLE dbo.LopHP ADD LyDoTraLai nvarchar(500) NULL;
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_LopHP_TrangThaiBangDiem')
    ALTER TABLE dbo.LopHP WITH CHECK ADD CONSTRAINT CK_LopHP_TrangThaiBangDiem
        CHECK (TrangThaiBangDiem IN (N'Đang nhập', N'Chờ duyệt', N'Đã duyệt', N'Đã công bố'));
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_LopHP_SoBuoiHoc')
    ALTER TABLE dbo.LopHP WITH CHECK ADD CONSTRAINT CK_LopHP_SoBuoiHoc CHECK (SoBuoiHoc IS NULL OR SoBuoiHoc > 0);
GO

-- Lớp cũ đã khóa: coi như bảng điểm đã đi hết quy trình gửi duyệt, duyệt, công bố.
-- Ngày tính từ ngày kết thúc học kỳ (giống HocKyHelper.NgayKetThuc): giảng viên gửi sau 7 ngày,
-- Trưởng khoa của khoa quản lý môn duyệt sau 10 ngày, Phòng Đào tạo công bố sau 14 ngày.
-- Vì vậy các lớp cũ đã hết hạn phúc khảo 15 ngày. Học kỳ chưa kết thúc đủ 15 ngày thì lấy ngày chạy script.
-- Điều kiện thứ hai sửa lại ngày cho CSDL đã chạy bản v2 trước (bản đó ghi ngày công bố là lúc chạy script).
UPDATE l
SET TrangThaiBangDiem = N'Đã công bố',
    NgayGui     = CASE WHEN d.KetThuc IS NULL THEN GETDATE() ELSE DATEADD(HOUR, 16, DATEADD(DAY, 7, d.KetThuc)) END,
    NgayDuyet   = CASE WHEN d.KetThuc IS NULL THEN GETDATE() ELSE DATEADD(HOUR, 10, DATEADD(DAY, 10, d.KetThuc)) END,
    NguoiDuyet  = d.MaTruongKhoa,
    NgayCongBo  = CASE WHEN d.KetThuc IS NULL THEN GETDATE() ELSE DATEADD(MINUTE, 510, DATEADD(DAY, 14, d.KetThuc)) END,
    NguoiCongBo = N'pdt'
FROM dbo.LopHP l
CROSS APPLY (
    SELECT KetThuc = CASE WHEN x.KetThuc IS NOT NULL AND DATEADD(DAY, 15, x.KetThuc) < GETDATE() THEN x.KetThuc END,
           MaTruongKhoa = (SELECT k.MaTruongKhoa FROM dbo.Monhoc m JOIN dbo.Khoa k ON k.MaKhoa = m.MaKhoa WHERE m.MaMH = l.MaMH)
    FROM (SELECT KetThuc = CAST(CASE WHEN l.NamHoc LIKE '[12][0-9][0-9][0-9]-[12][0-9][0-9][0-9]' THEN
              CASE l.HocKi
                  WHEN N'Kỳ 1'    THEN DATEFROMPARTS(CAST(LEFT(l.NamHoc, 4) AS int), 12, 31)
                  WHEN N'Kỳ Xuân' THEN EOMONTH(DATEFROMPARTS(CAST(RIGHT(l.NamHoc, 4) AS int), 2, 1))
                  WHEN N'Kỳ 2'    THEN DATEFROMPARTS(CAST(RIGHT(l.NamHoc, 4) AS int), 6, 30)
                  WHEN N'Kỳ Hè'   THEN DATEFROMPARTS(CAST(RIGHT(l.NamHoc, 4) AS int), 8, 31)
              END END AS datetime)) x
) d
WHERE l.TrangThai = N'Đã khóa'
  AND (   (l.TrangThaiBangDiem = N'Đang nhập' AND l.NgayCongBo IS NULL)
       OR (l.TrangThaiBangDiem = N'Đã công bố' AND l.NgayGui IS NULL AND l.NgayDuyet IS NULL AND l.NguoiCongBo = N'pdt'));
GO

-- Số buổi học = 5 buổi cho mỗi tín chỉ (3 tín chỉ = 15 buổi), dùng để xét cấm thi theo tỷ lệ vắng
UPDATE l SET l.SoBuoiHoc = ISNULL(m.SoTinChi, 3) * 5
FROM dbo.LopHP l LEFT JOIN dbo.Monhoc m ON m.MaMH = l.MaMH
WHERE l.SoBuoiHoc IS NULL;
GO

-- ============================================================================
-- 5. PHÚC KHẢO, LỊCH SỬ SỬA ĐIỂM, NHẬT KÝ HỆ THỐNG
-- ============================================================================
IF OBJECT_ID(N'dbo.PhucKhao', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PhucKhao(
        Id           int IDENTITY(1,1) NOT NULL CONSTRAINT PK_PhucKhao PRIMARY KEY,
        MaLHP        varchar(50)   NOT NULL,
        MaSV         varchar(50)   NOT NULL,
        LyDo         nvarchar(500) NOT NULL,
        TrangThai    nvarchar(30)  NOT NULL CONSTRAINT DF_PhucKhao_TrangThai DEFAULT (N'Chờ tiếp nhận'),
        NgayGui      datetime      NOT NULL CONSTRAINT DF_PhucKhao_NgayGui DEFAULT (GETDATE()),
        NgayChuyenGV datetime      NULL,
        NgayXuLy     datetime      NULL,
        NguoiXuLy    nvarchar(50)  NULL,
        DiemThiCu    float         NULL,
        DiemThiMoi   float         NULL,
        GhiChu       nvarchar(500) NULL,
        CONSTRAINT FK_PhucKhao_ChiTietLopHP FOREIGN KEY (MaLHP, MaSV) REFERENCES dbo.ChiTietLopHP (MaLHP, MaSV),
        CONSTRAINT CK_PhucKhao_TrangThai CHECK (TrangThai IN (N'Chờ tiếp nhận', N'Đã chuyển GV', N'Đã có kết quả', N'Từ chối')),
        CONSTRAINT CK_PhucKhao_DiemThiMoi CHECK (DiemThiMoi IS NULL OR (DiemThiMoi >= 0 AND DiemThiMoi <= 10))
    );
    CREATE INDEX IX_PhucKhao_LHP_SV ON dbo.PhucKhao (MaLHP, MaSV);
END
GO

-- Không gắn khóa ngoại để lịch sử còn lại kể cả khi lớp/sinh viên bị xóa.
IF OBJECT_ID(N'dbo.LichSuSuaDiem', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.LichSuSuaDiem(
        Id       int IDENTITY(1,1) NOT NULL CONSTRAINT PK_LichSuSuaDiem PRIMARY KEY,
        MaLHP    varchar(50)    NOT NULL,
        MaSV     varchar(50)    NOT NULL,
        ThoiGian datetime       NOT NULL CONSTRAINT DF_LichSuSuaDiem_ThoiGian DEFAULT (GETDATE()),
        NguoiSua nvarchar(50)   NOT NULL,
        NoiDung  nvarchar(1000) NOT NULL,   -- ví dụ: "Thi: 3.5 → 4.5; Tổng kết: 3.9 → 4.5"
        LyDo     nvarchar(200)  NULL        -- Nhập điểm / Nhập từ Excel / Cấm thi / Phúc khảo #id
    );
    CREATE INDEX IX_LichSuSuaDiem_LHP ON dbo.LichSuSuaDiem (MaLHP, MaSV, ThoiGian);
END
GO

IF OBJECT_ID(N'dbo.NhatKyHeThong', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.NhatKyHeThong(
        Id          int IDENTITY(1,1) NOT NULL CONSTRAINT PK_NhatKyHeThong PRIMARY KEY,
        ThoiGian    datetime       NOT NULL CONSTRAINT DF_NhatKyHeThong_ThoiGian DEFAULT (GETDATE()),
        TenDangNhap nvarchar(50)   NULL,
        HanhDong    nvarchar(100)  NOT NULL,
        DoiTuong    nvarchar(100)  NULL,
        ChiTiet     nvarchar(1000) NULL,
        DiaChiIP    varchar(45)    NULL
    );
    CREATE INDEX IX_NhatKyHeThong_ThoiGian ON dbo.NhatKyHeThong (ThoiGian DESC);
END
GO

-- ============================================================================
-- 6. DỮ LIỆU MINH HỌA QUY TRÌNH – HỌC KỲ 1 NĂM HỌC 2026-2027
--    LHP_2627_K1_001  IT106 – GV01  – Đang nhập  (còn thiếu điểm thi, có SV vắng quá 20%)
--    LHP_2627_K1_002  IT104 – GV11  – Chờ duyệt  (Trưởng khoa CNPM – GV08 – duyệt/trả lại)
--    LHP_2627_K1_003  IT105 – GV04  – Đã duyệt   (Phòng Đào tạo công bố)
--    LHP_2627_K1_004  IT103 – GV09  – Đã công bố (SV xem điểm, gửi phúc khảo; SV240001 không đạt)
-- ============================================================================
IF NOT EXISTS (SELECT 1 FROM dbo.LopHP WHERE MaLHP = 'LHP_2627_K1_001')
BEGIN
    INSERT INTO dbo.LopHP (MaLHP, MaMH, MaGV, Thu, Buoi, SiSoToiDa, NamHoc, HocKi, TrangThai, SoBuoiHoc,
                           TrangThaiBangDiem, NgayGui, NgayDuyet, NguoiDuyet, NgayCongBo, NguoiCongBo)
    SELECT v.MaLHP, v.MaMH, v.MaGV, v.Thu, v.Buoi, 50, N'2026-2027', N'Kỳ 1', v.TrangThai, 15,
           v.TrangThaiBangDiem, v.NgayGui, v.NgayDuyet, v.NguoiDuyet, v.NgayCongBo, v.NguoiCongBo
    FROM (VALUES
        ('LHP_2627_K1_001', 'IT106', 'GV01', N'Thứ 2', N'Sáng', N'Mở đăng ký', N'Đang nhập', NULL, NULL, NULL, NULL, NULL),
        ('LHP_2627_K1_002', 'IT104', 'GV11', N'Thứ 4', N'Sáng', N'Mở đăng ký', N'Chờ duyệt', CONVERT(datetime, '2026-12-05T16:45:00', 126), NULL, NULL, NULL, NULL),
        ('LHP_2627_K1_003', 'IT105', 'GV04', N'Thứ 5', N'Sáng', N'Mở đăng ký', N'Đã duyệt', CONVERT(datetime, '2026-12-01T08:15:00', 126), CONVERT(datetime, '2026-12-03T10:20:00', 126), N'GV10', NULL, NULL),
        ('LHP_2627_K1_004', 'IT103', 'GV09', N'Thứ 6', N'Chiều', N'Đã khóa', N'Đã công bố', CONVERT(datetime, '2026-12-02T09:00:00', 126), CONVERT(datetime, '2026-12-03T14:00:00', 126), N'GV03', CONVERT(datetime, '2026-12-04T08:30:00', 126), N'pdt')
    ) v(MaLHP, MaMH, MaGV, Thu, Buoi, TrangThai, TrangThaiBangDiem, NgayGui, NgayDuyet, NguoiDuyet, NgayCongBo, NguoiCongBo)
    WHERE EXISTS (SELECT 1 FROM dbo.Monhoc m WHERE m.MaMH = v.MaMH)
      AND EXISTS (SELECT 1 FROM dbo.GiangVien g WHERE g.MaGV = v.MaGV);

    INSERT INTO dbo.ChiTietLopHP (MaLHP, MaSV, DiemTX1, DiemTX2, DiemThi, DiemTongKet, SoBuoiVang)
    SELECT v.MaLHP, v.MaSV, v.DiemTX1, v.DiemTX2, v.DiemThi, v.DiemTongKet, v.SoBuoiVang
    FROM (VALUES
        ('LHP_2627_K1_001', 'SV240001', 6.0, 6.5, NULL, NULL, 1),
        ('LHP_2627_K1_001', 'SV240007', 9.3, 8.6, NULL, NULL, 2),
        ('LHP_2627_K1_001', 'SV240013', 5.7, 8.0, NULL, NULL, 0),
        ('LHP_2627_K1_001', 'SV240019', 6.3, 5.1, NULL, NULL, 1),
        ('LHP_2627_K1_001', 'SV240025', 5.5, 6.0, NULL, NULL, 4),
        ('LHP_2627_K1_001', 'SV240031', 7.7, 6.5, NULL, NULL, 2),
        ('LHP_2627_K1_001', 'SV240037', 9.5, 7.5, NULL, NULL, 2),
        ('LHP_2627_K1_001', 'SV240043', 6.0, 8.1, NULL, NULL, 1),
        ('LHP_2627_K1_001', 'SV240049', 7.0, 6.0, NULL, NULL, 0),
        ('LHP_2627_K1_001', 'SV240055', 6.7, 7.7, NULL, NULL, 1),
        ('LHP_2627_K1_001', 'SV240061', 8.6, 8.0, NULL, NULL, 1),
        ('LHP_2627_K1_001', 'SV240067', 6.2, 5.6, NULL, NULL, 3),
        ('LHP_2627_K1_001', 'SV240073', 7.9, 8.3, NULL, NULL, 0),
        ('LHP_2627_K1_001', 'SV240079', 7.8, 8.0, NULL, NULL, 2),
        ('LHP_2627_K1_001', 'SV240085', 5.2, 8.8, NULL, NULL, 0),
        ('LHP_2627_K1_001', 'SV240006', 9.2, 7.8, NULL, NULL, 0),
        ('LHP_2627_K1_001', 'SV240012', 7.6, 5.5, NULL, NULL, 0),
        ('LHP_2627_K1_001', 'SV240018', 6.6, 8.1, NULL, NULL, 2),
        ('LHP_2627_K1_001', 'SV240024', 5.1, 8.4, NULL, NULL, 2),
        ('LHP_2627_K1_001', 'SV240036', 8.8, 9.3, NULL, NULL, 1),
        ('LHP_2627_K1_001', 'SV240042', 8.0, 5.7, NULL, NULL, 0),
        ('LHP_2627_K1_001', 'SV240048', 5.0, 4.5, NULL, NULL, 6),
        ('LHP_2627_K1_001', 'SV240054', 8.9, 8.9, NULL, NULL, 1),
        ('LHP_2627_K1_001', 'SV240060', 8.2, 8.6, NULL, NULL, 2),
        ('LHP_2627_K1_001', 'SV240066', 7.9, 5.8, NULL, NULL, 0),
        ('LHP_2627_K1_001', 'SV240072', 7.2, 6.8, NULL, NULL, 3),
        ('LHP_2627_K1_001', 'SV240078', 7.8, 5.4, NULL, NULL, 3),
        ('LHP_2627_K1_001', 'SV240084', 5.3, 6.2, NULL, NULL, 1),
        ('LHP_2627_K1_001', 'SV240096', 8.9, 7.6, NULL, NULL, 2),
        ('LHP_2627_K1_001', 'SV240102', 6.5, 8.6, NULL, NULL, 0),
        ('LHP_2627_K1_002', 'SV230005', 5.7, 9.4, 6.1, 6.7, 0),
        ('LHP_2627_K1_002', 'SV230011', 8.3, 6.8, 8.7, 8.2, 0),
        ('LHP_2627_K1_002', 'SV230017', 4.0, 3.5, 2.5, 3.0, 2),
        ('LHP_2627_K1_002', 'SV230023', 7.8, 6.7, 7.0, 7.1, 1),
        ('LHP_2627_K1_002', 'SV230029', 7.7, 5.8, 6.2, 6.4, 1),
        ('LHP_2627_K1_002', 'SV230035', 7.5, 8.4, 7.9, 7.9, 0),
        ('LHP_2627_K1_002', 'SV230041', 5.7, 7.5, 8.3, 7.6, 1),
        ('LHP_2627_K1_002', 'SV230047', 5.6, 5.8, 5.6, 5.6, 1),
        ('LHP_2627_K1_002', 'SV230053', 6.3, 9.2, 8.1, 8.0, 2),
        ('LHP_2627_K1_002', 'SV230059', 5.0, 4.0, 3.0, 3.6, 1),
        ('LHP_2627_K1_002', 'SV230065', 6.6, 7.9, 8.4, 7.9, 0),
        ('LHP_2627_K1_002', 'SV230071', 9.0, 8.6, 8.7, 8.7, 2),
        ('LHP_2627_K1_002', 'SV230077', 5.5, 5.0, 0.0, 2.1, 5),
        ('LHP_2627_K1_002', 'SV230083', 6.7, 7.7, 4.8, 5.8, 3),
        ('LHP_2627_K1_002', 'SV230089', 5.2, 6.5, 4.7, 5.2, 0),
        ('LHP_2627_K1_002', 'SV230004', 6.1, 6.3, 8.6, 7.6, 0),
        ('LHP_2627_K1_002', 'SV230010', 7.1, 8.4, 8.2, 8.0, 1),
        ('LHP_2627_K1_002', 'SV230016', 8.2, 5.7, 6.6, 6.7, 0),
        ('LHP_2627_K1_002', 'SV230022', 3.5, 4.0, 1.5, 2.4, 3),
        ('LHP_2627_K1_002', 'SV230028', 9.4, 6.1, 7.8, 7.8, 3),
        ('LHP_2627_K1_002', 'SV230034', 7.7, 7.7, 4.7, 5.9, 1),
        ('LHP_2627_K1_002', 'SV230046', 7.3, 6.1, 6.2, 6.4, 0),
        ('LHP_2627_K1_002', 'SV230052', 5.4, 9.2, 9.2, 8.4, 0),
        ('LHP_2627_K1_002', 'SV230058', 6.0, 5.5, 0.0, 2.3, 4),
        ('LHP_2627_K1_002', 'SV230064', 8.4, 6.6, 5.9, 6.5, 0),
        ('LHP_2627_K1_002', 'SV230070', 6.4, 8.2, 6.2, 6.6, 0),
        ('LHP_2627_K1_002', 'SV230076', 6.7, 8.5, 4.8, 5.9, 0),
        ('LHP_2627_K1_002', 'SV230082', 5.3, 9.2, 7.9, 7.6, 0),
        ('LHP_2627_K1_002', 'SV230088', 7.9, 8.3, 8.9, 8.6, 0),
        ('LHP_2627_K1_002', 'SV230094', 8.4, 7.6, 6.7, 7.2, 0),
        ('LHP_2627_K1_003', 'SV230003', 8.1, 9.1, 7.7, 8.1, 2),
        ('LHP_2627_K1_003', 'SV230009', 7.1, 6.4, 7.1, 7.0, 0),
        ('LHP_2627_K1_003', 'SV230015', 5.5, 6.6, 9.4, 8.1, 0),
        ('LHP_2627_K1_003', 'SV230021', 6.6, 5.8, 8.9, 7.8, 0),
        ('LHP_2627_K1_003', 'SV230027', 6.3, 5.2, 7.9, 7.0, 1),
        ('LHP_2627_K1_003', 'SV230033', 4.5, 4.0, 2.0, 2.9, 2),
        ('LHP_2627_K1_003', 'SV230039', 7.6, 7.2, 6.6, 6.9, 0),
        ('LHP_2627_K1_003', 'SV230045', 7.5, 5.3, 8.9, 7.9, 1),
        ('LHP_2627_K1_003', 'SV230051', 5.9, 5.5, 5.8, 5.8, 1),
        ('LHP_2627_K1_003', 'SV230057', 5.1, 7.1, 7.3, 6.8, 1),
        ('LHP_2627_K1_003', 'SV230063', 8.5, 8.0, 7.4, 7.7, 3),
        ('LHP_2627_K1_003', 'SV230069', 8.1, 9.3, 6.8, 7.6, 0),
        ('LHP_2627_K1_003', 'SV230075', 6.2, 5.2, 7.0, 6.5, 0),
        ('LHP_2627_K1_003', 'SV230081', 8.2, 6.6, 6.7, 7.0, 1),
        ('LHP_2627_K1_003', 'SV230087', 5.4, 5.5, 4.7, 5.0, 0),
        ('LHP_2627_K1_003', 'SV230002', 7.9, 8.0, 6.5, 7.1, 1),
        ('LHP_2627_K1_003', 'SV230008', 8.3, 9.6, 5.4, 6.8, 1),
        ('LHP_2627_K1_003', 'SV230014', 7.7, 7.6, 7.4, 7.5, 0),
        ('LHP_2627_K1_003', 'SV230026', 5.6, 8.4, 7.7, 7.4, 0),
        ('LHP_2627_K1_003', 'SV230032', 5.6, 6.0, 4.5, 5.0, 1),
        ('LHP_2627_K1_003', 'SV230038', 5.2, 8.9, 9.2, 8.3, 2),
        ('LHP_2627_K1_003', 'SV230044', 7.2, 9.4, 5.6, 6.7, 1),
        ('LHP_2627_K1_003', 'SV230056', 3.0, 3.5, 3.5, 3.4, 1),
        ('LHP_2627_K1_003', 'SV230062', 7.8, 7.9, 8.2, 8.1, 1),
        ('LHP_2627_K1_003', 'SV230068', 8.2, 8.0, 8.4, 8.3, 3),
        ('LHP_2627_K1_003', 'SV230074', 7.3, 9.0, 7.3, 7.6, 1),
        ('LHP_2627_K1_003', 'SV230086', 6.5, 6.0, 0.0, 2.5, 5),
        ('LHP_2627_K1_003', 'SV230092', 7.0, 6.4, 5.9, 6.2, 2),
        ('LHP_2627_K1_003', 'SV230098', 7.7, 8.2, 9.8, 9.1, 0),
        ('LHP_2627_K1_003', 'SV230104', 5.9, 8.3, 6.5, 6.7, 1),
        ('LHP_2627_K1_004', 'SV240001', 4.5, 5.0, 2.5, 3.4, 2),
        ('LHP_2627_K1_004', 'SV240007', 5.5, 5.0, 3.5, 4.2, 0),
        ('LHP_2627_K1_004', 'SV240013', 5.9, 5.7, 4.7, 5.1, 0),
        ('LHP_2627_K1_004', 'SV240019', 8.7, 5.6, 5.1, 5.9, 1),
        ('LHP_2627_K1_004', 'SV240025', 7.7, 6.9, 7.3, 7.3, 1),
        ('LHP_2627_K1_004', 'SV240031', 9.0, 5.0, 6.5, 6.7, 1),
        ('LHP_2627_K1_004', 'SV240037', 8.6, 5.7, 7.8, 7.5, 3),
        ('LHP_2627_K1_004', 'SV240043', 6.3, 6.4, 6.4, 6.4, 1),
        ('LHP_2627_K1_004', 'SV240049', 8.4, 7.6, 9.0, 8.6, 1),
        ('LHP_2627_K1_004', 'SV240055', 6.5, 6.9, 5.5, 6.0, 2),
        ('LHP_2627_K1_004', 'SV240061', 5.8, 9.0, 9.3, 8.5, 0),
        ('LHP_2627_K1_004', 'SV240067', 6.6, 5.9, 4.9, 5.4, 0),
        ('LHP_2627_K1_004', 'SV240073', 6.5, 6.0, 5.4, 5.7, 1),
        ('LHP_2627_K1_004', 'SV240079', 5.3, 8.3, 9.6, 8.5, 1),
        ('LHP_2627_K1_004', 'SV240085', 6.0, 8.1, 7.1, 7.1, 0),
        ('LHP_2627_K1_004', 'SV240002', 5.0, 4.5, 3.0, 3.7, 1),
        ('LHP_2627_K1_004', 'SV240008', 6.7, 8.9, 8.1, 8.0, 1),
        ('LHP_2627_K1_004', 'SV240014', 7.5, 5.3, 5.4, 5.8, 1),
        ('LHP_2627_K1_004', 'SV240020', 9.4, 6.3, 6.1, 6.8, 0),
        ('LHP_2627_K1_004', 'SV240026', 5.7, 6.8, 7.1, 6.8, 0),
        ('LHP_2627_K1_004', 'SV240032', 8.3, 7.4, 6.2, 6.9, 3),
        ('LHP_2627_K1_004', 'SV240038', 9.3, 7.5, 9.0, 8.8, 0),
        ('LHP_2627_K1_004', 'SV240044', 5.3, 5.4, 9.0, 7.5, 3),
        ('LHP_2627_K1_004', 'SV240056', 5.4, 5.9, 4.6, 5.0, 0),
        ('LHP_2627_K1_004', 'SV240062', 9.4, 8.8, 7.0, 7.8, 2),
        ('LHP_2627_K1_004', 'SV240068', 5.0, 6.0, 0.0, 2.2, 4),
        ('LHP_2627_K1_004', 'SV240074', 6.5, 7.5, 7.2, 7.1, 0),
        ('LHP_2627_K1_004', 'SV240080', 9.2, 5.1, 9.4, 8.5, 3),
        ('LHP_2627_K1_004', 'SV240086', 6.0, 8.4, 9.3, 8.5, 1),
        ('LHP_2627_K1_004', 'SV240092', 9.2, 5.9, 7.0, 7.2, 3)
    ) v(MaLHP, MaSV, DiemTX1, DiemTX2, DiemThi, DiemTongKet, SoBuoiVang)
    WHERE EXISTS (SELECT 1 FROM dbo.LopHP l WHERE l.MaLHP = v.MaLHP)
      AND EXISTS (SELECT 1 FROM dbo.Sinhvien s WHERE s.MaSV = v.MaSV);

    -- Lịch sử sửa điểm của 3 lớp đã gửi duyệt, ghi giống các dòng web tự ghi:
    --   giảng viên nhập điểm thi từ Excel trước khi gửi; GV11 sửa lại điểm thi của SV230083 trên web;
    --   lúc gửi duyệt, sinh viên vắng quá 20% số buổi được hệ thống ghi điểm thi 0.
    --   Lớp LHP_2627_K1_001 chưa có dòng nào: lịch sử của lớp này sinh ra khi demo nhập điểm.
    INSERT INTO dbo.LichSuSuaDiem (MaLHP, MaSV, ThoiGian, NguoiSua, NoiDung, LyDo)
    SELECT ct.MaLHP, ct.MaSV,
           CASE WHEN c.CamThi = 1 THEN l.NgayGui ELSE v.NgayNhap END,
           l.MaGV,
           N'Thi: trống → ' + FORMAT(ISNULL(CAST(s.ThiCu AS float), ct.DiemThi), N'0.##', 'en-US')
               + N'; Tổng kết: trống → ' + FORMAT(ISNULL(CAST(s.TongKetCu AS float), ct.DiemTongKet), N'0.##', 'en-US'),
           CASE WHEN c.CamThi = 1 THEN N'Cấm thi (vắng quá 20% số buổi) – điểm thi 0' ELSE N'Nhập điểm từ Excel' END
    FROM dbo.ChiTietLopHP ct
    JOIN dbo.LopHP l ON l.MaLHP = ct.MaLHP
    JOIN (VALUES
        ('LHP_2627_K1_002', CONVERT(datetime, '2026-12-05T16:30:00', 126)),
        ('LHP_2627_K1_003', CONVERT(datetime, '2026-11-30T20:05:00', 126)),
        ('LHP_2627_K1_004', CONVERT(datetime, '2026-12-01T21:10:00', 126))
    ) v(MaLHP, NgayNhap) ON v.MaLHP = ct.MaLHP
    LEFT JOIN (VALUES ('LHP_2627_K1_002', 'SV230083', 4.5, 5.6)) s(MaLHP, MaSV, ThiCu, TongKetCu)
        ON s.MaLHP = ct.MaLHP AND s.MaSV = ct.MaSV
    CROSS APPLY (SELECT CamThi = CASE WHEN ct.SoBuoiVang * 100.0 / NULLIF(l.SoBuoiHoc, 0) > 20 THEN 1 ELSE 0 END) c
    WHERE ct.DiemThi IS NOT NULL AND ct.DiemTongKet IS NOT NULL;

    INSERT INTO dbo.LichSuSuaDiem (MaLHP, MaSV, ThoiGian, NguoiSua, NoiDung, LyDo)
    SELECT ct.MaLHP, ct.MaSV, CONVERT(datetime, '2026-12-05T16:40:00', 126), N'GV11',
           N'Thi: 4.5 → 4.8; Tổng kết: 5.6 → 5.8', N'Nhập điểm trên web'
    FROM dbo.ChiTietLopHP ct
    WHERE ct.MaLHP = 'LHP_2627_K1_002' AND ct.MaSV = 'SV230083';

    -- Phúc khảo mẫu: một đơn chờ Phòng Đào tạo tiếp nhận, một đơn đã chuyển cho giảng viên chấm lại
    INSERT INTO dbo.PhucKhao (MaLHP, MaSV, LyDo, TrangThai, NgayGui, NgayChuyenGV, NguoiXuLy, DiemThiCu)
    SELECT v.MaLHP, v.MaSV, v.LyDo, v.TrangThai, v.NgayGui, v.NgayChuyenGV, v.NguoiXuLy, ct.DiemThi
    FROM (VALUES
        ('LHP_2627_K1_004', 'SV240007', N'Em làm đủ 4 câu nhưng điểm thi chỉ 3.5, mong thầy cô chấm lại câu 3 và câu 4.', N'Chờ tiếp nhận',
            CONVERT(datetime, '2026-12-06T19:10:00', 126), CAST(NULL AS datetime), CAST(NULL AS nvarchar(50))),
        ('LHP_2627_K1_004', 'SV240002', N'Em nghĩ phần truy vấn SQL bị cộng thiếu điểm.', N'Đã chuyển GV',
            CONVERT(datetime, '2026-12-06T20:00:00', 126), CONVERT(datetime, '2026-12-07T08:00:00', 126), N'pdt')
    ) v(MaLHP, MaSV, LyDo, TrangThai, NgayGui, NgayChuyenGV, NguoiXuLy)
    JOIN dbo.ChiTietLopHP ct ON ct.MaLHP = v.MaLHP AND ct.MaSV = v.MaSV;

    INSERT INTO dbo.NhatKyHeThong (ThoiGian, TenDangNhap, HanhDong, DoiTuong, ChiTiet, DiaChiIP)
    VALUES
        (CONVERT(datetime, '2026-12-01T08:15:00', 126), N'GV04', N'Gửi duyệt bảng điểm', N'LHP_2627_K1_003', N'Gửi bảng điểm Mạng máy tính cho Trưởng khoa duyệt.', '127.0.0.1'),
        (CONVERT(datetime, '2026-12-02T09:00:00', 126), N'GV09', N'Gửi duyệt bảng điểm', N'LHP_2627_K1_004', N'Gửi bảng điểm Cơ sở dữ liệu cho Trưởng khoa duyệt.', '127.0.0.1'),
        (CONVERT(datetime, '2026-12-03T10:20:00', 126), N'GV10', N'Duyệt bảng điểm', N'LHP_2627_K1_003', N'Trưởng khoa Mạng máy tính và An toàn thông tin duyệt bảng điểm.', '127.0.0.1'),
        (CONVERT(datetime, '2026-12-03T14:00:00', 126), N'GV03', N'Duyệt bảng điểm', N'LHP_2627_K1_004', N'Trưởng khoa Khoa học máy tính duyệt bảng điểm.', '127.0.0.1'),
        (CONVERT(datetime, '2026-12-04T08:30:00', 126), N'pdt', N'Công bố bảng điểm', N'LHP_2627_K1_004', N'Công bố điểm cho sinh viên và khóa bảng điểm.', '127.0.0.1'),
        (CONVERT(datetime, '2026-12-05T16:45:00', 126), N'GV11', N'Gửi duyệt bảng điểm', N'LHP_2627_K1_002', N'Gửi bảng điểm Lập trình Web ASP.NET MVC cho Trưởng khoa duyệt.', '127.0.0.1'),
        (CONVERT(datetime, '2026-12-06T19:10:00', 126), N'SV240007', N'Gửi phúc khảo', N'LHP_2627_K1_004', N'Đề nghị phúc khảo bài thi Cơ sở dữ liệu.', '127.0.0.1'),
        (CONVERT(datetime, '2026-12-06T20:00:00', 126), N'SV240002', N'Gửi phúc khảo', N'LHP_2627_K1_004', N'Đề nghị phúc khảo bài thi Cơ sở dữ liệu.', '127.0.0.1'),
        (CONVERT(datetime, '2026-12-07T08:00:00', 126), N'pdt', N'Chuyển phúc khảo cho giảng viên', N'LHP_2627_K1_004', N'Chuyển đơn phúc khảo của SV240002 cho GV09 chấm lại.', '127.0.0.1');
END
GO

PRINT N'Nâng cấp CSDL SOVIA v2 (tác nhân + quy trình duyệt bảng điểm) hoàn tất.';
GO
