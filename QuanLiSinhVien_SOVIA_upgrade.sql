-- ============================================================================
-- SOVIA - SCRIPT NÂNG CẤP CSDL ĐÃ CÓ (chạy trên DB tạo từ bản QuanLiSinhVien_SOVIA.sql CŨ)
-- ----------------------------------------------------------------------------
-- Dùng khi KHÔNG muốn tạo lại DB từ đầu (giữ dữ liệu đang có).
-- DB tạo mới từ QuanLiSinhVien_SOVIA.sql bản hiện tại đã có sẵn các thay đổi này,
-- chạy lại script này trên đó cũng không sao (script chạy lặp lại được, idempotent).
--
-- Nội dung:
--   1. FK ChiTietLopHP -> LopHP: bỏ ON DELETE CASCADE (xóa lớp không còn âm thầm xóa điểm).
--   2. TaiKhoan.MatKhau: nvarchar(100) -> nvarchar(256) (đủ chứa chuỗi băm PBKDF2, khớp EDMX).
--   3. UNIQUE TaiKhoan.TenDangNhap; UNIQUE GiangVien.MaTK (cho phép NULL).
--   4. Monhoc.SoTinChi: NULL -> 3, rồi đặt NOT NULL (khớp EDMX).
--   5. CHECK: điểm 0..10 (cho phép NULL), số buổi vắng >= 0, sĩ số > 0,
--      số tín chỉ > 0, tổng tỷ lệ TX1 + TX2 + Thi = 100.
--   6. Chuẩn hóa dữ liệu mẫu cho khớp code: 'Học kỳ 1/2' -> 'Kỳ 1/2', 'Tốt nghiệp' -> 'Đã tốt nghiệp'.
--   7. Lớp CHƯA khóa: dòng điểm 0/0/0/0 (giá trị mặc định cũ khi thêm SV) -> NULL (chưa có điểm).
--
-- Cả script chạy trong 1 transaction: lỗi ở bất kỳ bước nào thì không thay đổi gì.
-- Nếu dữ liệu đang vi phạm ràng buộc (trùng tên đăng nhập, điểm ngoài 0..10…), script dừng
-- và in ra lý do để sửa dữ liệu trước rồi chạy lại.
-- ============================================================================

-- Chỉ mục UNIQUE có lọc cần QUOTED_IDENTIFIER ON (sqlcmd mặc định OFF).
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

USE [QuanLiSinhVien_SOVIA];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE @sql nvarchar(max), @msg nvarchar(2048), @ten sysname, @soLoi int;

    -- ------------------------------------------------------------------------
    -- 0. Kiểm tra dữ liệu trước khi thêm ràng buộc
    -- ------------------------------------------------------------------------
    IF EXISTS (SELECT TenDangNhap FROM dbo.TaiKhoan GROUP BY TenDangNhap HAVING COUNT(*) > 1)
        THROW 50001, N'Bảng TaiKhoan có TenDangNhap bị trùng. Hãy xử lý các tài khoản trùng rồi chạy lại.', 1;

    IF EXISTS (SELECT MaTK FROM dbo.GiangVien WHERE MaTK IS NOT NULL GROUP BY MaTK HAVING COUNT(*) > 1)
        THROW 50002, N'Có nhiều giảng viên dùng chung một MaTK. Hãy tách tài khoản rồi chạy lại.', 1;

    SELECT @soLoi = COUNT(*) FROM dbo.ChiTietLopHP
    WHERE DiemTX1 NOT BETWEEN 0 AND 10 OR DiemTX2 NOT BETWEEN 0 AND 10
       OR DiemThi NOT BETWEEN 0 AND 10 OR DiemTongKet NOT BETWEEN 0 AND 10
       OR SoBuoiVang < 0;
    IF @soLoi > 0
    BEGIN
        SET @msg = N'Có ' + CAST(@soLoi AS nvarchar(20)) + N' dòng ChiTietLopHP có điểm ngoài 0..10 hoặc số buổi vắng âm. Hãy sửa rồi chạy lại.';
        THROW 50003, @msg, 1;
    END

    IF EXISTS (SELECT 1 FROM dbo.Monhoc
               WHERE TyLeTX1 < 0 OR TyLeTX2 < 0 OR TyLeThi < 0 OR TyLeTX1 + TyLeTX2 + TyLeThi <> 100
                  OR SoTinChi <= 0)
        THROW 50004, N'Có môn học có tổng tỷ lệ TX1 + TX2 + Thi khác 100, tỷ lệ âm hoặc số tín chỉ <= 0. Hãy sửa rồi chạy lại.', 1;

    IF EXISTS (SELECT 1 FROM dbo.LopHP WHERE SiSoToiDa <= 0)
        THROW 50005, N'Có lớp học phần có SiSoToiDa <= 0. Hãy sửa rồi chạy lại.', 1;

    -- ------------------------------------------------------------------------
    -- 1. FK ChiTietLopHP -> LopHP: bỏ ON DELETE CASCADE
    -- ------------------------------------------------------------------------
    IF EXISTS (SELECT 1 FROM sys.foreign_keys
               WHERE parent_object_id = OBJECT_ID(N'dbo.ChiTietLopHP')
                 AND referenced_object_id = OBJECT_ID(N'dbo.LopHP')
                 AND (delete_referential_action <> 0 OR name <> N'FK_ChiTietLopHP_LopHP'))
       OR NOT EXISTS (SELECT 1 FROM sys.foreign_keys
                      WHERE parent_object_id = OBJECT_ID(N'dbo.ChiTietLopHP')
                        AND referenced_object_id = OBJECT_ID(N'dbo.LopHP'))
    BEGIN
        DECLARE cur CURSOR LOCAL FAST_FORWARD FOR
            SELECT name FROM sys.foreign_keys
            WHERE parent_object_id = OBJECT_ID(N'dbo.ChiTietLopHP')
              AND referenced_object_id = OBJECT_ID(N'dbo.LopHP');
        OPEN cur;
        FETCH NEXT FROM cur INTO @ten;
        WHILE @@FETCH_STATUS = 0
        BEGIN
            SET @sql = N'ALTER TABLE dbo.ChiTietLopHP DROP CONSTRAINT ' + QUOTENAME(@ten) + N';';
            EXEC sys.sp_executesql @sql;
            FETCH NEXT FROM cur INTO @ten;
        END
        CLOSE cur;
        DEALLOCATE cur;

        ALTER TABLE dbo.ChiTietLopHP WITH CHECK
            ADD CONSTRAINT [FK_ChiTietLopHP_LopHP] FOREIGN KEY ([MaLHP]) REFERENCES dbo.LopHP ([MaLHP]);
        PRINT N'[1] Đã tạo lại FK_ChiTietLopHP_LopHP (không CASCADE).';
    END
    ELSE PRINT N'[1] FK_ChiTietLopHP_LopHP đã đúng, bỏ qua.';

    -- ------------------------------------------------------------------------
    -- 2. MatKhau -> nvarchar(256)
    -- ------------------------------------------------------------------------
    IF EXISTS (SELECT 1 FROM sys.columns
               WHERE object_id = OBJECT_ID(N'dbo.TaiKhoan') AND name = N'MatKhau' AND max_length < 512)
    BEGIN
        ALTER TABLE dbo.TaiKhoan ALTER COLUMN [MatKhau] nvarchar(256) NOT NULL;
        PRINT N'[2] Đã mở rộng TaiKhoan.MatKhau lên nvarchar(256).';
    END
    ELSE PRINT N'[2] TaiKhoan.MatKhau đã đủ dài, bỏ qua.';

    -- ------------------------------------------------------------------------
    -- 3. UNIQUE TenDangNhap, UNIQUE MaTK (lọc NOT NULL)
    -- ------------------------------------------------------------------------
    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.TaiKhoan') AND name = N'UX_TaiKhoan_TenDangNhap')
    BEGIN
        CREATE UNIQUE NONCLUSTERED INDEX [UX_TaiKhoan_TenDangNhap] ON dbo.TaiKhoan ([TenDangNhap]);
        PRINT N'[3] Đã tạo UX_TaiKhoan_TenDangNhap.';
    END

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.GiangVien') AND name = N'UX_GiangVien_MaTK')
    BEGIN
        CREATE UNIQUE NONCLUSTERED INDEX [UX_GiangVien_MaTK] ON dbo.GiangVien ([MaTK]) WHERE [MaTK] IS NOT NULL;
        PRINT N'[3] Đã tạo UX_GiangVien_MaTK.';
    END

    -- ------------------------------------------------------------------------
    -- 4. SoTinChi NOT NULL
    -- ------------------------------------------------------------------------
    IF EXISTS (SELECT 1 FROM sys.columns
               WHERE object_id = OBJECT_ID(N'dbo.Monhoc') AND name = N'SoTinChi' AND is_nullable = 1)
    BEGIN
        UPDATE dbo.Monhoc SET SoTinChi = 3 WHERE SoTinChi IS NULL;
        ALTER TABLE dbo.Monhoc ALTER COLUMN [SoTinChi] int NOT NULL;
        PRINT N'[4] Đã đặt Monhoc.SoTinChi NOT NULL (giá trị NULL cũ -> 3).';
    END

    -- ------------------------------------------------------------------------
    -- 5. CHECK constraints
    -- ------------------------------------------------------------------------
    IF OBJECT_ID(N'dbo.CK_ChiTietLopHP_Diem', N'C') IS NULL
        ALTER TABLE dbo.ChiTietLopHP WITH CHECK ADD CONSTRAINT [CK_ChiTietLopHP_Diem] CHECK (
            (DiemTX1 IS NULL OR DiemTX1 BETWEEN 0 AND 10) AND
            (DiemTX2 IS NULL OR DiemTX2 BETWEEN 0 AND 10) AND
            (DiemThi IS NULL OR DiemThi BETWEEN 0 AND 10) AND
            (DiemTongKet IS NULL OR DiemTongKet BETWEEN 0 AND 10));

    IF OBJECT_ID(N'dbo.CK_ChiTietLopHP_SoBuoiVang', N'C') IS NULL
        ALTER TABLE dbo.ChiTietLopHP WITH CHECK ADD CONSTRAINT [CK_ChiTietLopHP_SoBuoiVang] CHECK (SoBuoiVang IS NULL OR SoBuoiVang >= 0);

    IF OBJECT_ID(N'dbo.CK_Monhoc_SoTinChi', N'C') IS NULL
        ALTER TABLE dbo.Monhoc WITH CHECK ADD CONSTRAINT [CK_Monhoc_SoTinChi] CHECK (SoTinChi > 0);

    IF OBJECT_ID(N'dbo.CK_Monhoc_TyLe', N'C') IS NULL
        ALTER TABLE dbo.Monhoc WITH CHECK ADD CONSTRAINT [CK_Monhoc_TyLe] CHECK (
            TyLeTX1 >= 0 AND TyLeTX2 >= 0 AND TyLeThi >= 0 AND TyLeTX1 + TyLeTX2 + TyLeThi = 100);

    IF OBJECT_ID(N'dbo.CK_LopHP_SiSoToiDa', N'C') IS NULL
        ALTER TABLE dbo.LopHP WITH CHECK ADD CONSTRAINT [CK_LopHP_SiSoToiDa] CHECK (SiSoToiDa IS NULL OR SiSoToiDa > 0);

    PRINT N'[5] Đã kiểm tra/thêm các ràng buộc CHECK.';

    -- ------------------------------------------------------------------------
    -- 6. Chuẩn hóa dữ liệu cho khớp hằng số trong code (Helpers/HangSo.cs)
    -- ------------------------------------------------------------------------
    UPDATE dbo.LopHP SET HocKi = N'Kỳ 1' WHERE HocKi = N'Học kỳ 1';
    UPDATE dbo.LopHP SET HocKi = N'Kỳ 2' WHERE HocKi = N'Học kỳ 2';
    UPDATE dbo.Sinhvien SET TrangThaiHocTap = N'Đã tốt nghiệp' WHERE TrangThaiHocTap = N'Tốt nghiệp';
    PRINT N'[6] Đã chuẩn hóa học kỳ và trạng thái sinh viên.';

    -- ------------------------------------------------------------------------
    -- 7. Lớp chưa khóa: 0/0/0/0 (mặc định cũ khi thêm SV vào lớp) -> chưa có điểm (NULL)
    -- ------------------------------------------------------------------------
    UPDATE ct SET DiemTX1 = NULL, DiemTX2 = NULL, DiemThi = NULL, DiemTongKet = NULL
    FROM dbo.ChiTietLopHP ct
    JOIN dbo.LopHP l ON l.MaLHP = ct.MaLHP
    WHERE ISNULL(l.TrangThai, N'') <> N'Đã khóa'
      AND ct.DiemTX1 = 0 AND ct.DiemTX2 = 0 AND ct.DiemThi = 0 AND ct.DiemTongKet = 0;
    PRINT N'[7] Đã chuyển ' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' dòng điểm 0/0/0/0 của lớp chưa khóa thành NULL.';

    COMMIT TRANSACTION;
    PRINT N'NÂNG CẤP CSDL SOVIA THÀNH CÔNG.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    PRINT N'NÂNG CẤP THẤT BẠI, CSDL KHÔNG THAY ĐỔI: ' + ERROR_MESSAGE();
    THROW;
END CATCH
GO
