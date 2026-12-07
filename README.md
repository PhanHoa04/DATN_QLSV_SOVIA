# DATN_QLSV_SOVIA

Hệ thống quản lý đào tạo & điểm sinh viên **SOVIA** — ASP.NET MVC 5 (.NET Framework 4.7.2), Entity Framework 6 (Database-First, EDMX), SQL Server.

## Cấu trúc thư mục

| Đường dẫn | Nội dung |
|---|---|
| `DATN_StudentMangement-master/` | Mã nguồn web (mở `DATN_StudentMangement.sln` bằng Visual Studio) |
| `QuanLiSinhVien_SOVIA.sql` | Tạo **mới** CSDL `QuanLiSinhVien_SOVIA` + dữ liệu mẫu (xóa DB cũ cùng tên nếu có) |
| `QuanLiSinhVien_SOVIA_upgrade.sql` | Nâng cấp DB **đã có** (tạo từ bản script cũ) mà không mất dữ liệu |

## 1. Tạo cơ sở dữ liệu

Yêu cầu: SQL Server / SQL Server Express (instance mặc định trong cấu hình là `.\SQLEXPRESS`).

**Cách A — tạo mới (khuyên dùng khi chạy demo):**

1. Mở SSMS, kết nối tới `.\SQLEXPRESS`.
2. Mở `QuanLiSinhVien_SOVIA.sql` → Execute (F5).
   Script sẽ **xóa** DB `QuanLiSinhVien_SOVIA` nếu đã tồn tại rồi tạo lại với đầy đủ ràng buộc và dữ liệu mẫu.

**Cách B — nâng cấp DB đang dùng (giữ dữ liệu):**

1. Sao lưu DB trước (chuột phải DB → Tasks → Back Up…).
2. Mở `QuanLiSinhVien_SOVIA_upgrade.sql` → Execute.
   Script chạy trong 1 transaction, chạy lại nhiều lần không sao. Nếu dữ liệu đang vi phạm ràng buộc
   (trùng tên đăng nhập, điểm ngoài 0–10, tổng tỷ lệ ≠ 100…) script dừng, in lý do và **không thay đổi gì**.

Script nâng cấp thực hiện:

- Bỏ `ON DELETE CASCADE` ở khóa ngoại `ChiTietLopHP → LopHP` (xóa lớp không còn âm thầm xóa điểm).
- `TaiKhoan.MatKhau` → `nvarchar(256)` (chứa chuỗi băm PBKDF2).
- `UNIQUE` cho `TaiKhoan.TenDangNhap` và `GiangVien.MaTK` (cho phép NULL).
- `Monhoc.SoTinChi` → `NOT NULL` (giá trị NULL cũ đặt thành 3).
- `CHECK`: điểm 0–10 (cho phép NULL), số buổi vắng ≥ 0, sĩ số tối đa > 0, số tín chỉ > 0, TX1 + TX2 + Thi = 100.
- Chuẩn hóa dữ liệu: `Học kỳ 1/2` → `Kỳ 1/2`; `Tốt nghiệp` → `Đã tốt nghiệp`.
- Lớp **chưa khóa**: dòng điểm `0/0/0/0` (mặc định cũ khi thêm SV) → `NULL` (chưa có điểm).

Nếu SQL Server của bạn không phải `.\SQLEXPRESS`, sửa `data source=` trong chuỗi kết nối
`QuanLiSinhVien_SOVIAEntities` ở `DATN_StudentMangement-master/Web.config`.

## 2. Chạy ứng dụng

1. Mở `DATN_StudentMangement-master/DATN_StudentMangement.sln` bằng Visual Studio 2019/2022
   (có workload *ASP.NET and web development*).
2. Chuột phải Solution → **Restore NuGet Packages** (EntityFramework 6.2, Microsoft.AspNet.Mvc 5.2.9, EPPlus 8.5.3…).
3. Build → Run (IIS Express).

Thư viện giao diện (Bootstrap, jQuery, DataTables, Chart.js, Font Awesome) đã nằm sẵn trong
`Content/` và `Scripts/` — **không cần Internet** khi chạy demo.

## 3. Tài khoản mẫu

| Vai trò | Tên đăng nhập | Mật khẩu |
|---|---|---|
| Quản trị (Admin) | `admin` | `123456` |
| Giảng viên | `GV01` | `1` |
| Giảng viên | `GV02` … `GV20` | `123456` |

Mật khẩu trong dữ liệu mẫu được lưu bằng SHA-256 (định dạng cũ). Hệ thống vẫn chấp nhận và **tự nâng cấp lên
PBKDF2** ở lần đăng nhập thành công đầu tiên. Tài khoản/mật khẩu tạo mới từ giao diện luôn dùng PBKDF2.
Đăng nhập sai 5 lần liên tiếp → tạm khóa 5 phút.

## 4. Thay đổi chính theo review (Phần A)

- **Bảo mật:** kiểm tra định dạng/nội dung ảnh tải lên, chặn thực thi trong `Content/Uploads`; chống XSS (dữ liệu
  truyền qua `data-*`), AntiForgeryToken cho mọi form POST; thao tác xóa/khóa chuyển sang POST; bộ lọc phân quyền
  dùng chung `[YeuCauQuyen]` (cả các endpoint JSON); giảng viên chỉ xuất/nhập Excel lớp mình dạy và chỉ được cập nhật
  điểm; băm mật khẩu PBKDF2; đổi Session ID sau đăng nhập; cấu hình Release `debug=false`, `customErrors`.
- **Nghiệp vụ:** một công thức tính điểm tổng kết dùng chung (làm tròn 1 chữ số); SV mới vào lớp có điểm trống thay vì 0;
  kiểm tra sĩ số, trùng lịch GV/SV, khóa lớp (Admin khóa thủ công, có nút khóa các lớp quá hạn nhập điểm);
  mã SV/GV/MH/LHP sinh ở server; nhập Excel "tất cả hoặc không" kèm báo lỗi từng dòng.
- **Kiến trúc:** `BaseController` giải phóng DbContext; hằng số tập trung ở `Helpers/HangSo.cs`; ViewModel có
  DataAnnotations (`Models/FormModels.cs`); thư viện front-end dùng bản cục bộ, jQuery chỉ nạp 1 lần; xóa view không dùng.
