# REVIEW CHI TIẾT – ĐỒ ÁN SOVIA (MÃ NGUỒN + BÁO CÁO)

> Phạm vi: toàn bộ mã nguồn trong `DATN_QLSV_SOVIA/DATN_StudentMangement-master` (7 controller, 6 model, 13 view, `Web.config`), script `QuanLiSinhVien_SOVIA.sql`, và báo cáo `ĐỒ ÁN Báo Cáo.docx` / `DO_AN_Bao_Cao.md` cùng 37 hình trong `images/`.
> Cách review: đọc code và đối chiếu từng khẳng định trong báo cáo với code thực tế. **Chưa build/chạy ứng dụng** (máy này không có Visual Studio/MSBuild) → các lỗi dưới đây là phát hiện từ đọc code, nên chạy thử lại để xác nhận trước khi sửa.
>
> Đường dẫn file code bên dưới tính từ `DATN_QLSV_SOVIA/DATN_StudentMangement-master/`.

Mức độ: 🔴 Nghiêm trọng (nên sửa trước khi bảo vệ) · 🟠 Quan trọng · 🟡 Nên cải thiện

---

## PHẦN A – MÃ NGUỒN

### Tổng quan nhanh
- ASP.NET MVC 5 (.NET Framework 4.7.2), EF6 Database-First (EDMX), SQL Server, Bootstrap 5 + jQuery + DataTables + Chart.js (đều qua CDN), EPPlus 8 cho Excel.
- ~1.240 dòng C# trong controller, ~1.900 dòng Razor. Không có test tự động.
- Điểm mạnh thật sự: luồng nghiệp vụ khá đủ (CRUD 4 danh mục, xếp SV vào lớp, nhập điểm theo trọng số môn, quy đổi điểm chữ, kiểm tra trùng lịch GV và SV, tự khóa lớp kỳ cũ, Import/Export Excel, dashboard Chart.js), giao diện đồng bộ, phân quyền GV theo lớp ở màn hình xem/sửa điểm.

### A1. Bảo mật

| # | Mức | Vấn đề | Vị trí | Hậu quả | Cách sửa |
|---|---|---|---|---|---|
| 1 | 🔴 | **Upload ảnh không kiểm tra loại file** – lấy nguyên đuôi file người dùng gửi lên và lưu vào thư mục web | `Controllers/SinhVienController.cs:80-88`, `Controllers/GiangVienController.cs:61-69` | Có thể upload file `.aspx`/`.ashx` rồi gọi URL `/Content/Uploads/Avatars/...` để **thực thi mã trên server** | Chỉ cho phép `.jpg/.jpeg/.png/.webp`, kiểm tra `ContentType` + đọc header ảnh, giới hạn dung lượng; thêm `web.config` trong `Content/Uploads` tắt handler thực thi |
| 2 | 🔴 | **Stored XSS** qua `onclick="moFormSua('@item.HoTen', ...)"`. Razor mã hóa `'` thành `&#39;` nhưng trình duyệt giải mã lại trong thuộc tính `onclick` → thoát chuỗi JS | `Views/SinhVien/Index.cshtml:165`, `Views/GiangVien/Index.cshtml:92`, `Views/MonHoc/Index.cshtml:61`, `Views/LopHP/Index.cshtml:104` | Một họ tên kiểu `x');alert(document.cookie);//` (nhập tay hoặc **qua file Excel import**) sẽ chạy script khi Admin mở trang | Đưa dữ liệu vào `data-*` attribute (`data-hoten="@item.HoTen"`) và đọc bằng `$(this).data('hoten')`; hoặc dùng `@Html.Raw(HttpUtility.JavaScriptStringEncode(...))` |
| 3 | 🔴 | **Thiếu chống CSRF**: chỉ `DangNhap` và `DoiMatKhau` có `[ValidateAntiForgeryToken]`. Tất cả `LuuThongTin`, `ImportExcel`, `CapNhatDiem`, `ThemNhieuSinhVien`, `XoaSinhVienKhoiLop` đều không có | Toàn bộ controller | Trang web lạ có thể khiến Admin/GV đang đăng nhập tự gửi form sửa điểm, thêm/sửa dữ liệu | Thêm `@Html.AntiForgeryToken()` vào mọi form + `[ValidateAntiForgeryToken]` vào mọi action POST |
| 4 | 🔴 | **Xóa bằng GET** (`<a href=".../Xoa/{id}">`) | `SinhVienController.Xoa`, `GiangVienController.Xoa`, `MonHocController.Xoa`, `LopHPController.Xoa`; link ở `Views/*/Index.cshtml` | Chỉ cần Admin mở 1 trang có `<img src="/SinhVien/Xoa/SV210001">` là mất dữ liệu | Đổi sang `[HttpPost]` + form ẩn + AntiForgeryToken |
| 5 | 🔴 | **Lộ bảng điểm cho GV khác**: `XuatExcelSinhVien` chỉ kiểm tra đã đăng nhập, không kiểm tra GV có phụ trách lớp không | `Controllers/LopHPController.cs:326-368` | GV gõ `/LopHP/XuatExcelSinhVien/LHP_xxx` tải được điểm lớp bất kỳ – mâu thuẫn trực tiếp với yêu cầu 2.3.3 trong báo cáo | Thêm kiểm tra `lhp.MaGV == Session["MaGV"]` như ở `DanhSachSinhVien` |
| 6 | 🟠 | **Mật khẩu**: SHA-256 không salt; dữ liệu mẫu admin = `123456`, GV01 = `1`, 19/20 tài khoản trùng hash `123456`; GV mới mặc định `123456`; không bắt đổi mật khẩu lần đầu, không khóa sau nhiều lần sai | `Controllers/HeThongController.cs:15-27`, `GiangVienController.cs:102`, `QuanLiSinhVien_SOVIA.sql:112-134` | Hash tra ngược được bằng bảng tra sẵn trong vài giây | Dùng PBKDF2 (`Rfc2898DeriveBytes`, ≥100.000 vòng, salt riêng) hoặc BCrypt; cờ "phải đổi mật khẩu"; giới hạn số lần sai |
| 7 | 🟠 | Các endpoint JSON **không cần đăng nhập**: `GetNextMaSV`, `GetNextMaLHP`, `GetThongKeKhoa` | `SinhVienController.cs:44`, `LopHPController.cs:274`, `TongQuanController.cs:50` | Lộ thống kê; `GetNextMaLHP` không truyền tham số → lỗi 500 (`namHoc.Split` trên null) | Áp dụng bộ lọc phân quyền chung (xem #8) |
| 8 | 🟠 | Phân quyền viết tay lặp lại ở từng action (`if (Session["Quyen"]...)`). `BaseController` chỉ được `MonHocController` kế thừa | `Controllers/BaseController.cs`, `MonHocController.cs:12` | Dễ quên kiểm tra (chính là nguyên nhân #5, #7) | Viết `[YeuCauQuyen("Admin")]` (kế thừa `ActionFilterAttribute`) và gắn ở cấp controller |
| 9 | 🟠 | GV **import Excel có thể thêm SV mới vào lớp**, trong khi UI và báo cáo nói GV không được thêm/xóa SV | `LopHPController.cs:371-463` (nhánh `else if (svTonTai)`) | Sai đặc tả UC06 (1a) | Với GV: chỉ cập nhật điểm SV đã có trong lớp |
| 10 | 🟡 | Không đổi Session ID sau đăng nhập; `compilation debug="true"`; chưa cấu hình `customErrors` | `HeThongController.cs:47-49`, `Web.config:19` | Session fixation; lộ stack trace | Tạo session mới khi đăng nhập; `debug="false"`, `customErrors mode="RemoteOnly"` |

### A2. Lỗi nghiệp vụ / sai dữ liệu

| # | Mức | Vấn đề | Vị trí | Chi tiết |
|---|---|---|---|---|
| 11 | 🔴 | **Xóa lớp học phần xóa luôn toàn bộ điểm** | `QuanLiSinhVien_SOVIA.sql:101` (`ON DELETE CASCADE`), `LopHPController.cs:116-135` | Lớp chưa khóa nhưng đã có SV và điểm vẫn xóa được; câu báo lỗi "Không thể xóa vì đã có dữ liệu" không bao giờ hiện. **Test case TC_45 trong báo cáo ghi "Đạt" nhưng theo script SQL thì kết quả thực tế ngược lại** → cần chạy lại để kiểm tra. Sửa: kiểm tra `lhp.ChiTietLopHPs.Any()` trước khi xóa, hoặc bỏ CASCADE |
| 12 | 🔴 | **Hai công thức tính điểm khác nhau** | `LopHPController.cs:262-266` vs `:409-412` | Nhập tay: mặc định 15/15/70, làm tròn 2 chữ số. Import Excel: mặc định 20/20/60, làm tròn 1 chữ số → cùng một SV có thể ra 2 điểm tổng kết khác nhau. Gom vào 1 hàm `TinhDiemTongKet()` dùng chung |
| 13 | 🔴 | **Import điểm ghi đè bằng 0 và không chặn 0–10** | `LopHPController.cs:401-407` | Ô trống/parse lỗi → 0 và **ghi đè điểm cũ** (file chỉ có cột TX1 sẽ xóa TX2, Thi). Điểm 15 hay -3 vẫn được lưu (nhập tay thì có `Math.Min/Max`, import thì không). Số buổi vắng âm cũng được lưu |
| 14 | 🟠 | Không kiểm tra **tổng tỷ lệ TX1+TX2+Thi = 100** | `MonHocController.cs:36-58`, `:61-106` | Có thể tạo môn 50/50/50 → điểm tổng kết > 10 |
| 15 | 🟠 | SV mới vào lớp được gán **điểm 0 thay vì "chưa có điểm"** | `LopHPController.cs:203-207`; trung bình tính `?? 0` ở `:160` | SV chưa thi hiện điểm chữ F; Điểm TB và Tỷ lệ đạt của lớp bị kéo xuống. Nên để `null` và bỏ qua khi thống kê |
| 16 | 🟠 | **Sĩ số tối đa không bao giờ được kiểm tra** | `ThemNhieuSinhVien`, `ImportExcelSinhVien` | Lớp sĩ số 50 vẫn thêm được 200 SV |
| 17 | 🟠 | **Sinh mã không an toàn** | `SinhVienController.cs:49-72`, `GiangVienController.cs:36-53`, `LopHPController.cs:279-294` | (a) Sắp xếp theo chuỗi: sau `SV16999` là `SV161000` nhưng `"SV161000" < "SV16999"` → lần sau sinh trùng → lỗi khóa chính. (b) Khóa `K1` có tiền tố `SV1` trùng với `SV16xxx`. (c) **Dữ liệu mẫu dùng `SV210001` cho K16, còn code sinh `SV16001`** → hai định dạng mã cùng tồn tại. (d) Khi thêm GV/LHP, mã do client gửi lên; nếu 2 admin cùng mở form, người thứ hai **ghi đè** lớp/GV của người thứ nhất (vì `Find()` thấy mã đã tồn tại nên chuyển sang nhánh cập nhật) |
| 18 | 🟠 | **Tự khóa lớp có thể chặn nhập điểm thi** | `LopHPController.cs:296-314` | Lớp Kỳ 1 bị khóa ngay ngày 1/1, trong khi điểm thi thường nhập sau đó; không có chức năng mở khóa. Ngoài ra việc ghi DB nằm trong action GET `Index` mỗi lần mở trang. Đề xuất: khóa sau một mốc hạn nộp điểm + nút "Mở khóa" cho Admin |
| 19 | 🟠 | Import Excel thiếu xử lý lỗi | `SinhVienController.cs:116-173`, `MonHocController.cs:61-106`, `LopHPController.cs:371-463` | Sheet trống → `worksheet.Dimension` null → lỗi 500. Mã SV lặp 2 dòng trong file → lỗi khóa chính, **mất cả file**. SV/MH import thì `SaveChanges` từng dòng, không transaction → lỗi giữa chừng để lại dữ liệu dở dang. Không báo dòng nào lỗi, lỗi gì. `DateTime.TryParse` phụ thuộc culture của server |
| 20 | 🟠 | Thêm GV: 2 lần `SaveChanges` không transaction; `TenDangNhap` không có `UNIQUE` | `GiangVienController.cs:97-111`, SQL dòng 24-29 | Lỗi ở bước 2 để lại tài khoản mồ côi; có thể tồn tại 2 tài khoản cùng tên đăng nhập |
| 21 | 🟡 | Tài khoản GV không có hồ sơ GV → `Session["MaGV"]` null → lỗi 500 | `HeThongController.cs:58-64`, `LopHPController.cs:40` | Tài khoản có quyền khác Admin/GiangVien đăng nhập đúng mật khẩu nhưng không được báo gì |
| 22 | 🟡 | Sửa lớp đã khóa: im lặng không lưu, không thông báo | `LopHPController.cs:96` | |
| 23 | 🟡 | `Monhoc.SoTinChi` là `int` trong model nhưng `NULL` được trong DB | `Models/Monhoc.cs`, SQL dòng 36 | Bản ghi null sẽ làm EF lỗi khi đọc |
| 24 | 🟡 | Ảnh cũ không bị xóa khi thay ảnh; ảnh upload lưu vào `Avatars/`, còn ảnh mẫu nằm ở `Avatars/Students`, `Avatars/Lecturers` | Upload ở #1 | Rác file, cấu trúc thư mục không thống nhất |

### A3. Kiến trúc & chất lượng code

- 🟠 **Toàn bộ CSS/JS lấy từ CDN** (`_Layout.cshtml:8-9, 210-211`, Chart.js ở `TongQuan/Index.cshtml:85`, DataTables ở từng view). **Phòng bảo vệ không có mạng thì giao diện vỡ hoàn toàn**. Trong khi đó gói NuGet Bootstrap/jQuery đã có sẵn trong `Content/` và `Scripts/` nhưng không dùng; `BundleConfig` khai báo nhưng không được gọi.
- 🟡 jQuery được nạp **2 lần** (trong layout và trong `@section scripts` của từng trang).
- 🟡 `DbContext` tạo ở mọi controller nhưng không bao giờ `Dispose()` → nên override `Dispose(bool)` hoặc dùng DI.
- 🟡 Chuỗi "ma thuật" rải khắp nơi: `"Admin"`, `"GiangVien"`, `"Đã khóa"`, `"Kỳ Xuân"`, `"Đang học"`… → gom vào class hằng số/enum.
- 🟡 Không có ViewModel và DataAnnotations (`[Required]`, `[Range(0,10)]`, `[EmailAddress]`): toàn bộ kiểm tra hợp lệ chỉ ở HTML (`required`, `max=10`), gửi request thẳng là qua. `ModelState.IsValid` trong `DangNhap` luôn đúng vì tham số là string.
- 🟡 Code lặp: quy đổi điểm chữ (controller + view), xuất Excel (4 nơi), cấu hình ngôn ngữ DataTables (4 view), danh sách học kỳ/trạng thái.
- 🟡 Giá trị cứng: năm học 2024–2030 trong `Views/LopHP/Index.cshtml`; buổi chỉ có Sáng/Chiều (báo cáo ghi có cả Tối).
- 🟡 Code chết: `Views/Home/*` (không có HomeController), `Views/Admin/DangNhap.cshtml` (route `Admin/*` trỏ về `HeThong`), `Models/SoviaModel.cs` rỗng, `sysdiagram.cs`.
- 🟡 Bắt `catch (Exception)` rồi đưa thông báo cố định → che lỗi thật; không có log.
- 🟡 Hiệu năng: danh sách tải toàn bộ bảng rồi phân trang ở client; lazy loading trong view (`lhp.Monhoc.TenMH`, `item.Sinhvien.HoTen`) → N+1 truy vấn. Với dữ liệu đồ án thì chấp nhận được, nhưng đừng khẳng định "hàng ngàn SV" như trong báo cáo.
- 🟡 `README.md` chỉ có tiêu đề → thêm hướng dẫn cài đặt (tạo DB từ file SQL, chuỗi kết nối `.\SQLEXPRESS`, tài khoản mẫu).
- 🟡 File `BAO_CAO_REVIEW_DU_AN_SOVIA.md` trong repo có nhiều nhận định **không đúng với code** (nói CSRF đã áp dụng ở các form nhạy cảm; nói nhập K17 sinh mã `SV21xxxx`; chấm 9.5 điểm). Không nên dựa vào file này khi trả lời hội đồng.

---

## PHẦN B – BÁO CÁO (`ĐỒ ÁN Báo Cáo.docx` / `DO_AN_Bao_Cao.md`)

### Nhận xét chung
- Định dạng docx đúng chuẩn: A4, lề trái 3,5 cm / phải 2 cm / trên 2,5 cm / dưới 2 cm, Times New Roman 13, có mục lục tự động, có số trang.
- Bố cục 4 chương + mở đầu/kết luận hợp lý; đặc tả UC dạng bảng rõ ràng; có 59 test case.
- **Vấn đề lớn nhất:** báo cáo **mô tả thiếu và sai so với chính sản phẩm** – vừa bỏ sót những điểm mạnh nhất (dashboard, trùng lịch, công thức điểm, khóa lớp), vừa khẳng định những điều code không làm được (xóa lớp bị chặn, BaseController bảo vệ toàn hệ thống, "an toàn tuyệt đối"). Hội đồng chỉ cần mở code là thấy.

### B1. 🔴 Khẳng định trong báo cáo SAI so với code/DB

| Vị trí trong báo cáo | Báo cáo viết | Thực tế |
|---|---|---|
| UC01 – Hậu điều kiện | Chuyển hướng đến trang **Tổng quan** | Cả Admin và GV đều được chuyển đến **Lớp học phần** (`HeThongController.cs:54, 64`) |
| 2.1.1, UC06 (1a) | GV không thể thêm SV vào lớp | GV import Excel **thêm được SV mới vào lớp** |
| 2.3.3 | GV chỉ xem được điểm lớp mình phụ trách | `XuatExcelSinhVien` cho GV tải điểm lớp bất kỳ |
| 2.3.3, TC_45 | Ràng buộc khóa ngoại chặn xóa dữ liệu đang được tham chiếu; xóa lớp có SV bị chặn ("Đạt") | FK `ChiTietLopHP → LopHP` có `ON DELETE CASCADE` → **xóa được và mất điểm** |
| 4.1.5.2 c) | BaseController kiểm tra Session "đảm bảo tính an toàn cho toàn bộ ứng dụng" | Chỉ `MonHocController` kế thừa BaseController |
| TC_30 | Import môn học "thêm mới **hoặc cập nhật**" | Code luôn thêm mới với mã mới → import lại file sẽ nhân đôi môn học |
| 1.2.4, 2.3.3 | SHA-256 bảo đảm mật khẩu "an toàn tuyệt đối ngay cả khi CSDL bị xâm nhập" | SHA-256 không salt + mật khẩu mẫu `123456` → tra ngược trong vài giây |
| 1.2.3 | AJAX dùng cho "tải nhanh ảnh đại diện (Image Preview)" | Preview ảnh dùng `FileReader` ở client, không phải AJAX |
| 1.2.4 | EPPlus là "mã nguồn mở" | EPPlus từ bản 5 dùng giấy phép Polyform Noncommercial (miễn phí cho mục đích phi thương mại), không phải mã nguồn mở theo nghĩa thông thường |
| 4.1.4, 4.2.1 | Dùng Postman "kiểm thử các API" | Dự án không có API; chỉ có 4 action trả JSON phục vụ giao diện |
| 4.1.5.1 (docx) | Link mã nguồn `github.com/PhanHoa04/DATN_StudentMangement` | Repo hiện tại là `github.com/PhanHoa04/DATN_QLSV_SOVIA` → sửa link, kiểm tra repo để public. (Bản `.md` bị mất luôn link này) |
| 4.2.3 | Tỷ lệ đạt 95%, không đạt 5%; "lỗi đã được xử lí sau khi phát hiện" | 2/59 không đạt = **3,4%** (đạt 96,6%). Nếu đã sửa thì bảng phải cập nhật TC_22, TC_54 thành "Đạt" (hoặc ghi rõ "Đạt sau khi sửa"); hiện đang mâu thuẫn |

### B2. 🔴 Bảng thiết kế dữ liệu (3.3) không khớp script SQL

| Bảng.Cột | Báo cáo | SQL thực tế |
|---|---|---|
| TaiKhoan.TenDangNhap / MatKhau / Quyen | VARCHAR | NVARCHAR(50/100/20) |
| GiangVien.HoTen, Sinhvien.HoTen, Monhoc.TenMH, Monhoc.SoTinChi | Bắt buộc = Y | Cho phép NULL |
| Email, SoDT (GV, SV) | VARCHAR(100), VARCHAR(20) | NVARCHAR(100), NVARCHAR(15) |
| AnhDaiDien | VARCHAR(255) | NVARCHAR(MAX) |
| Sinhvien.KhoaNhapHoc | NVARCHAR(50) | NVARCHAR(20) |
| Monhoc.TyLeTX1/TX2/Thi | FLOAT | INT |
| LopHP.NamHoc | VARCHAR(20) | NVARCHAR(20) |
| LopHP.Buoi | Sáng/Chiều/Tối | Giao diện chỉ có Sáng/Chiều |

→ Chọn 1 trong 2: sửa báo cáo theo SQL, **hoặc (tốt hơn)** sửa SQL theo báo cáo (thêm NOT NULL, UNIQUE cho TenDangNhap, CHECK điểm 0–10, CHECK tổng tỷ lệ = 100) rồi cập nhật EDMX.

Mô tả quan hệ: "Mỗi tài khoản có thể liên kết với **không hoặc nhiều** giảng viên" – về nghiệp vụ phải là 1–1 (hoặc 0..1). Nên thêm `UNIQUE(MaTK)` và sửa câu chữ.

### B3. 🟠 Thiếu nội dung (hội đồng HaUI thường hỏi)

1. **Chương 2 thiếu biểu đồ Use Case** (tổng quát + phân rã). Danh mục hình bắt đầu từ Hình 3.1, Chương 2 không có hình nào.
2. **Thiếu UC cho chức năng đã làm:** Tổng quan/Dashboard (Chart.js, lọc theo ngành bằng AJAX), Đổi mật khẩu, Đăng xuất, Import/Export Excel (chỉ có trong test, không có trong đặc tả), Tìm kiếm/Lọc.
3. **Thiếu mục quy tắc nghiệp vụ** – đây là phần "ăn điểm" mà báo cáo đang bỏ qua:
   - Công thức điểm tổng kết theo trọng số môn, quy đổi điểm chữ A…F, ngưỡng đạt 4.0.
   - Kiểm tra trùng lịch GV (cùng năm/kỳ/thứ/buổi) và trùng lịch SV khi xếp lớp.
   - Quy tắc tự khóa lớp theo học kỳ (tháng 9–12: Kỳ 1, 1–2: Kỳ Xuân, 3–6: Kỳ 2, 7–8: Kỳ Hè).
   - Quy tắc sinh mã SV/GV/MH/LHP.
   Nên thêm vào đặc tả UC05/UC06 dưới dạng luồng thay thế (VD: "6a. Nếu GV trùng lịch → báo lỗi").
4. **Chương 1 thiếu khảo sát hiện trạng / so sánh hệ thống tương tự** (dù mục "Bố cục" có hứa "hiện trạng, giải pháp đề xuất").
5. **Chương 4 không có ảnh chụp màn hình hệ thống thật.** Mục 3.4 là wireframe vẽ tay (mã `SV00001`, `SV16041`, icon sửa trên từng dòng) – khác giao diện thật (ô nhập điểm ngay trên bảng, nút lưu từng dòng). Cần thêm mục "4.x Kết quả cài đặt" với ảnh thật của mọi màn hình, **gồm cả Dashboard và màn hình của GV**.
6. **Kết luận thiếu phần "Hạn chế"** – hội đồng gần như chắc chắn hỏi. Có thể lấy luôn các mục ở Phần A làm hạn chế + hướng khắc phục.
7. **Tài liệu tham khảo:** chỉ 5 tài liệu, cũ, **không có trích dẫn [n] trong nội dung**, và không có tài liệu nào về công nghệ thực sự dùng. Bổ sung: Microsoft Learn (ASP.NET MVC 5, EF6, SQL Server), tài liệu Bootstrap 5, EPPlus, Chart.js, OWASP Top 10; trích dẫn [n] ở Chương 1.

### B4. 🟠 Hình vẽ (thư mục `images/`)

- **Tên lớp trong biểu đồ không khớp code:** `DangNhapController`, `DangNhapUI` (Hình 3.1, 3.2) trong khi code là `HeThongController` / view `HeThong/DangNhap`. Tương tự kiểm tra các biểu đồ khác (`SVLopHPUI`…).
- Biểu đồ lớp thực thể dùng getter/setter kiểu Java (`getId()`, `setMatKhau()`); C# dùng property → nên vẽ dạng property hoặc ghi chú. Bội số `1 1` giữa UI và Controller không có ý nghĩa.
- Biểu đồ trình tự thiếu khối `alt` cho luồng lỗi (sai mật khẩu, trùng lịch, lớp đã khóa, không có quyền).
- **Chú thích hình đặt sai chỗ:** "Hình 3.3", "3.5", "3.7", "3.9", "3.11" đứng **trước** 4–6 hình, nhiều hình dùng chung 1 số. Nên đánh số riêng (3.3a, 3.3b…, hoặc 3.3→3.6) và đặt chú thích **dưới** từng hình; dùng Insert Caption để danh mục hình tự cập nhật (hiện docx không dùng caption tự động).
- **ERD (Hình 3.13)** là ảnh chụp Database Diagram của SSMS: không có tên quan hệ và bội số. Nên vẽ lại ERD có bội số (1–n, n–n qua ChiTietLopHP), ghi rõ PK/FK.
- Phong cách hình không đồng nhất (Hình 3.1–3.2 nhỏ, mờ; các hình sau vẽ bằng PlantUML rõ nét) → xuất lại cùng một công cụ, độ phân giải cao.

### B5. 🟡 Chính tả, văn phong
- "Emtity Framework" → Entity Framework (bảng 3.1).
- "chủ đạo yếu tại tầng Backend" → "chủ đạo tại tầng Backend" (1.2.1).
- "Kết quả kiểm thử của của 59 test case"; dòng "Công cụ tải file: Microsoft Excel. - Tỷ lệ đạt: 95%" bị dính dòng.
- Không thống nhất "quản lí / quản lý", "học kì / học kỳ" trong cùng tiêu đề → chọn một cách viết (nên dùng "quản lý", "học kỳ").
- Bỏ các từ quá đà: "an toàn tuyệt đối", "giải quyết triệt để", "vô cùng nhanh chóng", "hàng ngàn sinh viên".
- Bảng kiểm thử: cột "Kết quả thực tế" chỉ ghi "Đạt/Không" → nên có cột "Kết quả thực tế" (mô tả) + cột "Trạng thái".
- Bảng kiểm thử nên thêm các test phân quyền/bảo mật (GV gõ URL xuất Excel lớp khác, chưa đăng nhập gọi URL, điểm > 10 qua import, trùng lịch GV, trùng lịch SV, tổng tỷ lệ ≠ 100).

---

## PHẦN C – LỘ TRÌNH CẢI TIẾN ĐỀ XUẤT

### Giai đoạn 1 – Bắt buộc trước bảo vệ (khoảng 1–2 ngày)
1. Chặn upload file không phải ảnh (#1).
2. Sửa XSS ở các nút "Sửa" bằng `data-*` (#2).
3. AntiForgeryToken cho mọi POST; đổi Xóa sang POST (#3, #4).
4. Kiểm tra quyền GV ở `XuatExcelSinhVien`; filter phân quyền chung cho các controller (#5, #7, #8).
5. Sửa nghiệp vụ điểm: 1 hàm tính điểm chung, chặn 0–10 khi import, ô trống không ghi đè, kiểm tra tổng tỷ lệ = 100, điểm ban đầu = null (#12–#15).
6. Chặn xóa lớp đã có SV (#11) và **chạy lại TC_45**.
7. Chuyển Bootstrap/jQuery/DataTables/Chart.js/Font Awesome về file local để chạy được khi không có mạng.
8. Sửa báo cáo theo B1, B2 (các chỗ mô tả sai) + link GitHub.

### Giai đoạn 2 – Nâng chất lượng kỹ thuật
- Băm mật khẩu PBKDF2/BCrypt + cờ bắt đổi mật khẩu lần đầu (#6).
- Transaction và báo lỗi theo từng dòng khi import; file Excel mẫu để tải về.
- Sinh mã an toàn (sắp xếp theo số, sinh mã ở server, khóa giao dịch) và thống nhất định dạng mã SV (#17).
- Kiểm tra sĩ số (#16); mốc hạn nhập điểm + nút mở khóa lớp (#18).
- ViewModel + DataAnnotations; hằng số thay cho chuỗi cứng; `Dispose` DbContext; xóa code chết.
- Ràng buộc DB: UNIQUE(TenDangNhap), UNIQUE(MaTK), CHECK điểm 0–10.

### Giai đoạn 3 – Tính năng giúp đồ án nổi bật (chọn 2–3)
- **Vai trò Sinh viên**: đăng nhập xem điểm, lịch học, bảng điểm cá nhân (hiện SV chỉ là dữ liệu, chưa phải người dùng).
- **Tính GPA thang 4 theo tín chỉ**, tín chỉ tích lũy, cảnh báo học vụ (hiện `SoTinChi` chưa được dùng trong tính toán).
- **Cấm thi theo số buổi vắng** (VD: vắng > 20% số buổi) – hiện `SoBuoiVang` chỉ được lưu, chưa dùng.
- **Lịch sử sửa điểm (audit log)**: ai sửa, sửa lúc nào, giá trị cũ/mới – rất hợp nghiệp vụ, dễ demo.
- Lưu điểm cả lớp một lần (hiện phải bấm lưu từng dòng).
- Import có bước xem trước + danh sách dòng lỗi.
- Thống kê theo lớp/kỳ: phổ điểm, tỷ lệ đạt theo môn, theo GV.
- Thời khóa biểu theo tiết + phòng học thay cho "buổi".

---

## PHẦN D – CHUẨN BỊ TRẢ LỜI HỘI ĐỒNG (các câu dễ bị hỏi từ những điểm trên)
- "SHA-256 có an toàn không? Salt là gì?" → nói rõ hạn chế, phương án PBKDF2/BCrypt.
- "Nếu GV gõ URL của lớp khác thì sao?" → đã chặn ở màn xem/sửa điểm (403), cần nói/đã sửa phần xuất Excel.
- "Xóa lớp đang có điểm thì thế nào?" → phải trả lời khớp với hành vi thật sau khi sửa.
- "Hai admin cùng thêm lớp một lúc?" → vấn đề sinh mã (#17).
- "Lớp bị khóa thì GV nhập điểm thi muộn bằng cách nào?" → mốc hạn nhập điểm / mở khóa.
- "Vì sao tỷ lệ mặc định 15/15/70 ở chỗ này nhưng 20/20/60 ở chỗ kia?" → sửa #12 trước khi bảo vệ.
