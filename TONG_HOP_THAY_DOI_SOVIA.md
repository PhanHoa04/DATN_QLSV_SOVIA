# Tổng hợp thay đổi hệ thống SOVIA

> Cập nhật ngày 07/12/2026, áp dụng cho nhánh `main` trên GitHub (`PhanHoa04/DATN_QLSV_SOVIA`, commit `02e2734`). Các sửa thêm sau commit này, chưa commit, ghi ở mục 7.
> Cách cài đặt: [README.md](README.md). Cách demo: [HUONG_DAN_DEMO_SOVIA.md](HUONG_DAN_DEMO_SOVIA.md).

## 1. Tóm tắt

Mã nguồn thay đổi qua hai đợt, mỗi đợt là một commit:

| Commit | Nhánh | Nội dung | Quy mô |
|---|---|---|---|
| `c883837` | (bản gốc) | Initial commit | — |
| `383abd4` | `fix/phan-a-review` | **Phần A**: sửa lỗi bảo mật, nghiệp vụ và kiến trúc theo bản review | 55 tệp: 27 thêm, 24 sửa, 4 xóa (+3.503 / −1.711 dòng) |
| `02e2734` | `feature/tac-nhan` (= `main`) | **Mở rộng tác nhân**: thêm vai trò, duyệt bảng điểm 2 cấp, phúc khảo, báo cáo không đạt / cấm thi, cổng sinh viên | 75 tệp: 46 thêm, 29 sửa (+8.602 / −262 dòng) |

Cả ba nhánh `main`, `fix/phan-a-review`, `feature/tac-nhan` đã có trên GitHub. `main` trùng với `feature/tac-nhan`.

Ba điều cần nhớ khi chạy bản mới:

1. Cơ sở dữ liệu phải chạy thêm `QuanLiSinhVien_SOVIA_v2_TacNhan.sql`, sau script tạo mới hoặc sau script nâng cấp. Thiếu script này ứng dụng báo lỗi, vì mô hình dữ liệu (EDMX) đã có bảng và cột mới.
2. Phòng Đào tạo thay Admin quản lý dữ liệu đào tạo. Admin chỉ còn quản lý tài khoản, khoa và nhật ký.
3. Nút khóa / mở khóa lớp đã bỏ. Thay vào đó là quy trình bảng điểm 4 trạng thái (mục 3.2).

---

## 2. Phần A – sửa theo review (commit `383abd4`)

Số thứ tự (#) lấy theo bản review `REVIEW_CHI_TIET_SOVIA.md`, mục A1–A3.

### 2.1 Bảo mật (A1)

| # | Vấn đề trước đây | Cách đã sửa |
|---|---|---|
| 1 | Upload ảnh không kiểm tra loại file | `AnhDaiDienHelper` chỉ nhận ảnh JPG/PNG/WEBP thật: kiểm tra đuôi file, Content-Type và chữ ký đầu file, giới hạn dung lượng, tên file do server sinh. `Content/Uploads/web.config` chặn chạy script trong thư mục upload |
| 2 | Stored XSS qua `onclick="moFormSua('@item.HoTen', …)"` | Dữ liệu đặt trong thuộc tính `data-*`; JavaScript đọc bằng hàm `layData()` trong `Scripts/sovia-common.js` |
| 3 | Thiếu chống CSRF | Mọi action POST có `[ValidateAntiForgeryToken]`, mọi form có `AntiForgeryToken` |
| 4 | Xóa dữ liệu bằng link GET | Xóa qua form POST, có hộp xác nhận |
| 5 | Giảng viên tải được bảng điểm lớp khác | Xuất / nhập Excel kiểm tra quyền với lớp (giảng viên phụ trách; Trưởng khoa xem được lớp thuộc khoa). Không có quyền thì trả lỗi 403 |
| 6 | Mật khẩu SHA-256 không salt, không giới hạn số lần đăng nhập sai | Băm PBKDF2, 100.000 vòng, salt riêng từng tài khoản (chuỗi lưu dạng `PBKDF2$vòng$salt$hash`). Hash SHA-256 cũ tự nâng cấp ở lần đăng nhập đúng đầu tiên. Sai 5 lần liên tiếp thì khóa 5 phút |
| 7 | Endpoint JSON không cần đăng nhập (`GetNextMaSV`, `GetNextMaLHP`, `GetThongKeKhoa`) | Endpoint JSON cũng qua bộ lọc phân quyền |
| 8 | Phân quyền viết tay lặp ở từng action | Bộ lọc dùng chung `[YeuCauQuyen]` (`Filters/YeuCauQuyenAttribute.cs`). Mọi controller kế thừa `BaseController` |
| 9 | Giảng viên import Excel thêm được sinh viên mới vào lớp | Import chỉ cập nhật điểm của sinh viên đã có trong lớp; mã sinh viên ngoài lớp bị báo lỗi theo dòng |
| 10 | Không đổi Session ID; `debug="true"`; chưa có `customErrors` | Tạo Session ID mới khi đăng nhập. `Web.config`: `customErrors` RemoteOnly, cookie HttpOnly, header bảo mật, giới hạn request 10 MB. Bản Release: `debug=false`, `customErrors` On |

### 2.2 Nghiệp vụ và dữ liệu (A2)

| # | Vấn đề trước đây | Cách đã sửa |
|---|---|---|
| 11 | Xóa lớp học phần xóa luôn toàn bộ điểm | Bỏ `ON DELETE CASCADE`. Không cho xóa lớp đã có sinh viên / điểm, hoặc đã gửi duyệt / công bố (ca kiểm thử TC_45) |
| 12 | Hai công thức điểm tổng kết khác nhau | Một công thức dùng chung trong `DiemHelper`: theo tỷ lệ TX1 / TX2 / Thi của môn, làm tròn 1 chữ số |
| 13 | Import điểm ghi đè bằng 0, không chặn ngoài 0–10 | Ô trống giữ điểm cũ. Điểm ngoài 0–10 hoặc không phải số thì báo lỗi |
| 14 | Không kiểm tra tổng tỷ lệ điểm | TX1 + TX2 + Thi phải bằng 100, kiểm tra ở form và bằng ràng buộc `CHECK` trong CSDL |
| 15 | Sinh viên mới vào lớp bị gán điểm 0 | Điểm để trống (NULL), nghĩa là "chưa có điểm". `upgrade.sql` đổi các dòng 0/0/0/0 cũ ở lớp chưa khóa thành NULL |
| 16 | Không kiểm tra sĩ số tối đa | Kiểm tra khi thêm sinh viên vào lớp; không cho giảm sĩ số xuống dưới số sinh viên đang có |
| 17 | Sinh mã theo thứ tự chuỗi, dễ trùng | `SinhMaHelper` sinh mã sinh viên / giảng viên / môn / lớp học phần ở server |
| 18 | Tự khóa lớp đầu kỳ mới, chặn nhập điểm thi | Bỏ tự khóa. Phần A chuyển sang khóa thủ công; bản mở rộng tác nhân thay hẳn bằng quy trình bảng điểm (mục 3.2) |
| 19 | Import Excel thiếu xử lý lỗi | `ExcelHelper` kiểm tra tệp, sheet trống, mã lặp trong tệp và báo lỗi theo từng dòng. Có dòng lỗi thì không lưu dòng nào (một transaction) |
| 20 | Thêm giảng viên gọi 2 lần `SaveChanges`; `TenDangNhap` không UNIQUE | Lưu trong một transaction. Thêm `UNIQUE` cho `TaiKhoan.TenDangNhap` và `GiangVien.MaTK` |
| 21 | Tài khoản giảng viên không có hồ sơ thì lỗi 500 | Báo "Tài khoản giảng viên này chưa được gắn với hồ sơ giảng viên…" (sinh viên cũng vậy) |
| 22 | Sửa lớp đã khóa thì im lặng không lưu | Báo lỗi nêu rõ trạng thái bảng điểm |
| 23 | `Monhoc.SoTinChi` có thể NULL | Cột thành `NOT NULL`; giá trị NULL cũ đặt thành 3 |
| 24 | Ảnh cũ không bị xóa khi thay ảnh | Xóa ảnh upload cũ khi thay (ảnh mẫu dùng chung không bị xóa); ảnh mới lưu theo thư mục sinh viên / giảng viên |

### 2.3 Kiến trúc và chất lượng mã (A3)

- Font Awesome, DataTables, Chart.js dùng bản cục bộ trong `Content/` và `Scripts/`, như Bootstrap và jQuery. Chạy demo không cần Internet.
- jQuery chỉ nạp một lần, trong layout.
- `BaseController` giải phóng `DbContext` khi controller kết thúc.
- Hằng số (quyền, trạng thái, học kỳ, giới hạn) gom về `Helpers/HangSo.cs`.
- ViewModel có DataAnnotations trong `Models/FormModels.cs`; server kiểm tra `ModelState`, không chỉ dựa vào HTML.
- Gom mã lặp: `ExcelHelper` (xuất / nhập Excel), `DiemHelper` (điểm tổng kết, điểm chữ), `HocKyHelper` (năm học / học kỳ; danh sách năm học tính theo ngày hiện tại, không cố định 2024–2030), `_ThongBao.cshtml` (thông báo chung).
- Xóa view không dùng: `Views/Home/*`, `Views/Admin/DangNhap.cshtml`.
- README có hướng dẫn tạo CSDL, chạy ứng dụng và tài khoản mẫu.

### 2.4 Cơ sở dữ liệu

- `QuanLiSinhVien_SOVIA.sql` (tạo mới) có sẵn các ràng buộc mới.
- `QuanLiSinhVien_SOVIA_upgrade.sql` (mới) nâng cấp CSDL đang dùng mà không mất dữ liệu. Script chạy trong một transaction và chạy lại được nhiều lần. Nếu dữ liệu đang vi phạm ràng buộc thì script dừng, in lý do và không đổi gì. Script làm các việc sau:
  - bỏ `ON DELETE CASCADE` ở khóa ngoại `ChiTietLopHP → LopHP`;
  - đổi `TaiKhoan.MatKhau` thành `nvarchar(256)`;
  - thêm `UNIQUE` cho `TenDangNhap` và `GiangVien.MaTK` (cho phép NULL);
  - đặt `Monhoc.SoTinChi` thành `NOT NULL`;
  - thêm `CHECK`: điểm 0–10, số buổi vắng ≥ 0, sĩ số > 0, số tín chỉ > 0, TX1 + TX2 + Thi = 100;
  - chuẩn hóa `Học kỳ 1/2` → `Kỳ 1/2` và `Tốt nghiệp` → `Đã tốt nghiệp`;
  - ở lớp chưa khóa, đổi điểm 0/0/0/0 thành NULL.

---

## 3. Mở rộng tác nhân (commit `02e2734`)

Giáo viên hướng dẫn nhận xét hệ thống cũ chỉ có Admin và Giảng viên là quá ít tác nhân. Hướng dẫn cũng đề nghị thêm chức năng lọc sinh viên không đạt. Bản này thêm các vai trò và quy trình dưới đây.

### 3.1 Vai trò

Có 5 quyền đăng nhập (cột `TaiKhoan.Quyen`). Trưởng khoa và Cố vấn học tập không phải quyền riêng: hệ thống nhận ra từ dữ liệu, rồi thêm menu cho tài khoản giảng viên đó.

| Vai trò | Cách nhận biết | Trang mở sau đăng nhập | Việc chính |
|---|---|---|---|
| Quản trị (Admin) | `Quyen = Admin` | Tài khoản & phân quyền | Tạo tài khoản cán bộ (Admin / Phòng Đào tạo / Lãnh đạo), khóa / mở, đặt lại mật khẩu, tạo tài khoản sinh viên hàng loạt; khoa và bổ nhiệm Trưởng khoa; nhật ký hệ thống; lịch sử sửa điểm |
| Phòng Đào tạo | `Quyen = PhongDaoTao` | Tổng quan | Sinh viên, lớp hành chính, giảng viên, môn học, lớp học phần; công bố / trả lại / mở lại bảng điểm; tiếp nhận phúc khảo; báo cáo |
| Giảng viên | `Quyen = GiangVien` | Lớp học phần | Nhập điểm và số buổi vắng lớp mình dạy, gửi bảng điểm để duyệt; chấm phúc khảo; báo cáo lớp mình |
| Trưởng khoa | Giảng viên có mã trùng `Khoa.MaTruongKhoa` | (như Giảng viên) + menu "Trưởng khoa" | Tổng quan khoa; phân công giảng viên cho lớp học phần của khoa; duyệt / trả lại bảng điểm các môn của khoa |
| Cố vấn học tập | Giảng viên có mã trùng `LopHanhChinh.MaGVCoVan` | (như Giảng viên) + menu "Cố vấn học tập" | Theo dõi kết quả, học phần nợ, cảnh báo học vụ của sinh viên lớp mình; xuất Excel |
| Sinh viên | `Quyen = SinhVien` | Trang của tôi | Xem kết quả, GPA, cảnh báo học vụ, lịch học; gửi phúc khảo |
| Lãnh đạo | `Quyen = LanhDao` | Tổng quan | Chỉ xem: tổng quan, bảng điểm, báo cáo, lớp hành chính |

Menu bên trái do `Helpers/MenuHelper.cs` dựng theo vai trò. Trang đầu tiên sau đăng nhập do `PhanQuyenHelper.TrangChu` chọn. Góc trên bên phải có tên người dùng, nhãn vai trò, Đổi mật khẩu và Đăng xuất.

Bảng phân quyền theo controller:

| Controller | Ai được dùng |
|---|---|
| `TaiKhoan`, `Khoa` | Admin |
| `NhatKy` | Nhật ký hệ thống: Admin. Lịch sử sửa điểm: Admin, Phòng Đào tạo |
| `SinhVien`, `GiangVien`, `MonHoc` | Phòng Đào tạo |
| `LopHanhChinh` | Phòng Đào tạo (thêm / sửa / xóa / xếp lớp tự động), Lãnh đạo (xem) |
| `LopHP` | Phòng Đào tạo (tạo / sửa / xóa lớp, thêm / bớt sinh viên); Giảng viên (nhập điểm, xuất / nhập Excel lớp mình dạy) |
| `TruongKhoa` | Giảng viên là Trưởng khoa |
| `BangDiem` | Giảng viên (gửi duyệt; Trưởng khoa duyệt / trả lại), Phòng Đào tạo (công bố, trả lại, mở lại), Lãnh đạo (xem) |
| `PhucKhao` | Phòng Đào tạo (chuyển giảng viên / từ chối), Giảng viên (chấm lại) |
| `CoVan` | Giảng viên là cố vấn |
| `BaoCao` | Phòng Đào tạo, Lãnh đạo, Giảng viên (giảng viên chỉ thấy lớp mình dạy; Trưởng khoa thấy thêm lớp của khoa) |
| `TongQuan` | Phòng Đào tạo, Lãnh đạo |
| `CongSinhVien` | Sinh viên |

Gọi sai vai trò, kể cả gõ thẳng URL, thì nhận lỗi 403 "Bạn không có quyền thực hiện chức năng này.".

### 3.2 Quy trình bảng điểm (thay cho khóa / mở khóa lớp)

```
              GV gửi duyệt            Trưởng khoa duyệt          PĐT công bố
 Đang nhập ───────────────▶ Chờ duyệt ─────────────────▶ Đã duyệt ───────────▶ Đã công bố
     ▲                        │                            │                      │
     ├── Trưởng khoa trả lại ─┘                            │                      │
     ├── PĐT trả lại ──────────────────────────────────────┘                      │
     └── PĐT mở lại ──────────────────────────────────────────────────────────────┘
```

- Giảng viên chỉ nhập / sửa điểm lớp mình dạy, và chỉ khi bảng điểm ở trạng thái "Đang nhập". Mỗi lần điểm thay đổi được ghi vào `LichSuSuaDiem`, ví dụ "TX1: 6 → 7; Tổng kết: 6,5 → 6,7".
- **Gửi duyệt** chỉ được khi lớp có sinh viên và mọi sinh viên đã đủ TX1, TX2, Thi (trừ sinh viên bị cấm thi). Thiếu điểm thì báo "Còn N sinh viên chưa đủ điểm: …". Sinh viên vắng quá 20% số buổi được tự ghi điểm thi 0, có lưu lịch sử.
- **Duyệt / trả lại**: Trưởng khoa của khoa quản lý môn học (`Monhoc.MaKhoa`) làm khi bảng điểm đang chờ duyệt. Phòng Đào tạo cũng trả lại được bảng điểm đã duyệt. Trả lại phải ghi lý do (5–450 ký tự); giảng viên thấy lý do này.
- **Công bố**: Phòng Đào tạo công bố từng lớp hoặc chọn nhiều lớp cùng lúc. Hệ thống ghi `NgayCongBo` và `NguoiCongBo`. Từ lúc này sinh viên mới thấy điểm, và hạn phúc khảo 15 ngày bắt đầu tính.
- **Mở lại**: Phòng Đào tạo mở lại bảng điểm đã công bố, phải ghi lý do. Bảng điểm về "Đang nhập", sinh viên tạm không thấy điểm; giảng viên sửa xong phải gửi duyệt lại.
- Khi bảng điểm đã rời "Đang nhập": không sửa được thông tin lớp, không thêm / bớt sinh viên, không đổi giảng viên.

### 3.3 Phúc khảo

```
 SV gửi đơn ─▶ Chờ tiếp nhận ──PĐT chuyển GV──▶ Đã chuyển GV ──GV nhập điểm thi mới──▶ Đã có kết quả
                     │
                     └──PĐT từ chối (kèm lý do)──▶ Từ chối
```

- Sinh viên chỉ gửi được cho học phần đã công bố điểm, trong vòng 15 ngày kể từ ngày công bố. Sinh viên bị cấm thi không gửi được.
- Lý do phúc khảo dài 10–500 ký tự. Mỗi học phần chỉ có một đơn còn hiệu lực; đơn bị từ chối thì được gửi lại.
- Phòng Đào tạo chuyển đơn cho giảng viên dạy lớp, hoặc từ chối kèm lý do (5–450 ký tự).
- Giảng viên nhập điểm thi sau phúc khảo (0–10). Điểm tổng kết được tính lại và ghi lịch sử sửa điểm. Sinh viên xem kết quả trên trang Phúc khảo.

### 3.4 Quy chế đánh giá (`QuyCheHelper`, theo Thông tư 08/2021/TT-BGDĐT)

- **Cấm thi**: vắng quá 20% số buổi học. Số buổi học khai báo theo lớp; để trống thì lấy số tín chỉ × 5. Ví dụ lớp 15 buổi: vắng 3 buổi (đúng 20%) vẫn được thi, vắng từ 4 buổi bị cấm thi.
- **Đạt học phần**: điểm tổng kết ≥ 4,0. Điểm chữ: A ≥ 8,5; B+ ≥ 8,0; B ≥ 7,0; C+ ≥ 6,5; C ≥ 5,5; D+ ≥ 5,0; D ≥ 4,0; dưới 4,0 là F.
- **Thang 4**: A = 4; B+ = 3,5; B = 3; C+ = 2,5; C = 2; D+ = 1,5; D = 1; F = 0. Xếp loại theo GPA tích lũy thang 4: Xuất sắc ≥ 3,6; Giỏi ≥ 3,2; Khá ≥ 2,5; Trung bình ≥ 2,0; Yếu ≥ 1,0; còn lại Kém.
- **GPA** tính trên các học phần đã công bố. Học phần học lại lấy lần điểm cao nhất.
- **Cảnh báo học vụ** (Điều 11), xét theo từng học kỳ. Sinh viên bị cảnh báo nếu rơi vào một trong các trường hợp sau:
  - số tín chỉ không đạt trong học kỳ vượt quá 50% số tín chỉ đăng ký, hoặc tổng tín chỉ nợ đọng vượt quá 24;
  - điểm trung bình học kỳ dưới 0,8 (học kỳ đầu) hoặc dưới 1,0 (các học kỳ sau);
  - điểm trung bình tích lũy dưới 1,2 / 1,4 / 1,6 / 1,8 ứng với năm thứ 1 / 2 / 3 / từ năm 4.
- Không cần sửa mã để chỉnh ngưỡng: thêm khóa vào `appSettings` trong `Web.config`. Các khóa là `QuyChe:TyLeVangToiDa` (mặc định 20), `QuyChe:SoNgayPhucKhao` (15), `QuyChe:SoBuoiMoiTinChi` (5) và `QuyChe:DiemThiToiThieu` (0, tức không áp dụng).

### 3.5 Chức năng mới theo vai trò

**Admin**
- Trang Tài khoản & phân quyền:
  - thống kê số tài khoản theo vai trò; lọc theo vai trò, trạng thái và từ khóa;
  - "Tạo tài khoản cán bộ" cho Admin / Phòng Đào tạo / Lãnh đạo (tài khoản giảng viên và sinh viên tạo cùng hồ sơ);
  - khóa / mở tài khoản. Không tự khóa được chính mình, và luôn phải còn ít nhất một Admin hoạt động;
  - "Đặt lại mật khẩu": tạo mật khẩu tạm 10 ký tự, có nút "Sao chép", bắt đổi ở lần đăng nhập sau;
  - "Tạo tài khoản cho N sinh viên": nút chỉ hiện khi có sinh viên chưa có tài khoản.
- Khoa & Trưởng khoa:
  - thêm / sửa / xóa khoa;
  - Trưởng khoa phải là giảng viên của khoa đó và không làm Trưởng khoa khoa khác;
  - không xóa được khoa còn giảng viên, môn học hoặc lớp hành chính.
- Nhật ký hệ thống: đăng nhập, khóa tài khoản, thao tác bảng điểm, phúc khảo… có thời gian, người làm và địa chỉ IP. Lịch sử sửa điểm có bộ lọc.

**Phòng Đào tạo**
- Tổng quan:
  - số sinh viên / giảng viên / lớp học phần và biểu đồ;
  - tiến độ bảng điểm toàn trường theo 4 trạng thái;
  - thẻ "việc cần xử lý": phúc khảo chờ tiếp nhận, lớp quá hạn nhập điểm (quá 30 ngày sau khi kết thúc học kỳ), lớp chưa phân công giảng viên.
- Sinh viên: thêm sinh viên (thủ công hoặc từ Excel) thì hệ thống tự tạo tài khoản. Tên đăng nhập và mật khẩu ban đầu đều là mã sinh viên; sinh viên phải đổi mật khẩu khi đăng nhập lần đầu. Form có thêm ô Lớp hành chính.
- Lớp hành chính:
  - thêm / sửa / xóa lớp, đổi cố vấn;
  - "Xếp lớp tự động": xếp sinh viên chưa có lớp vào lớp cùng khóa và ngành;
  - xem kết quả học tập cả lớp và hồ sơ từng sinh viên; xuất Excel.
- Lớp học phần:
  - tạo lớp được phép để trống giảng viên, ghi "Chưa phân công (Trưởng khoa phân công sau)";
  - khai báo số buổi học;
  - nút "Xem các bảng điểm đang nhập".
- Duyệt & công bố điểm, Phúc khảo, Báo cáo (mục 3.6), Lịch sử sửa điểm.

**Giảng viên**
- Danh sách sinh viên của lớp:
  - nhập điểm và số buổi vắng từng dòng;
  - "Nhập điểm từ Excel" (xuất ra, điền, nhập lại; tất cả hoặc không);
  - "Kiểm tra & gửi duyệt";
  - thống kê đạt / không đạt / cấm thi / chưa có điểm;
  - "DS không đạt (Excel)".
- Bảng điểm: xem trạng thái và lý do bị trả lại. Phúc khảo: "Nhập kết quả".

**Trưởng khoa** (menu "Trưởng khoa")
- Tổng quan khoa: số giảng viên, số lớp học phần, lớp chưa phân công, bảng điểm chờ duyệt (nút "Xem & duyệt").
- Phân công giảng dạy:
  - chọn giảng viên thuộc khoa cho từng lớp theo học kỳ;
  - hệ thống chặn trùng lịch dạy;
  - chỉ đổi được khi bảng điểm còn "Đang nhập".

**Cố vấn học tập** (menu "Cố vấn học tập" → Lớp cố vấn)
- Mỗi lớp mình làm cố vấn: sĩ số, GPA tích lũy của lớp, số sinh viên nợ học phần, số sinh viên bị cảnh báo; danh sách có cột cảnh báo học vụ.
- Hồ sơ học tập từng sinh viên (bảng điểm theo học kỳ, học phần cần học lại, có nút In); xuất Excel kết quả của lớp.

**Sinh viên** (cổng sinh viên)
- Trang của tôi: tín chỉ tích lũy, GPA thang 4 và thang 10, xếp loại, môn nợ, khung cảnh báo học vụ (nếu có), số đơn phúc khảo.
- Kết quả học tập: bảng điểm theo học kỳ, "Học phần chưa đạt (cần học lại)", có nút In. Chỉ hiện học phần đã công bố.
- Lịch học học kỳ hiện tại; Phúc khảo (gửi đơn, xem trạng thái và kết quả).

**Lãnh đạo**
- Tổng quan (không có thẻ việc cần xử lý), Bảng điểm, SV không đạt / cấm thi, Phổ điểm & tỷ lệ đạt, Lớp hành chính. Tất cả chỉ xem.

### 3.6 Báo cáo

- **SV không đạt / cấm thi**:
  - lọc theo năm học, học kỳ, khoa, môn học, lớp học phần, lớp hành chính;
  - nút "Cấm thi kỳ này" xem riêng danh sách cấm thi;
  - xuất Excel.
- **Phổ điểm & tỷ lệ đạt**: số lượt theo điểm chữ A … F, số đạt / không đạt / cấm thi, tỷ lệ đạt; xuất Excel.
- Giảng viên chỉ thấy lớp mình dạy; Trưởng khoa thấy thêm các lớp thuộc khoa.

### 3.7 Đăng nhập và tài khoản

- Sau đăng nhập, mỗi vai trò mở đúng trang chủ của mình.
- Tài khoản bị khóa (`HoatDong = 0`) không đăng nhập được.
- Tài khoản có `PhaiDoiMatKhau = 1` bị đưa thẳng tới trang "Thay đổi mật khẩu" và chưa thấy menu cho đến khi đổi xong. Áp dụng cho sinh viên mới và tài khoản vừa đặt lại mật khẩu.

### 3.8 Cơ sở dữ liệu – script `QuanLiSinhVien_SOVIA_v2_TacNhan.sql`

Script chạy sau `QuanLiSinhVien_SOVIA.sql` (CSDL mới) hoặc sau `QuanLiSinhVien_SOVIA_upgrade.sql` (CSDL đang dùng). Chạy lại nhiều lần được, không xóa dữ liệu.

| Loại | Nội dung |
|---|---|
| Bảng mới | `Khoa(MaKhoa, TenKhoa, MaTruongKhoa)`; `LopHanhChinh(MaLop, TenLop, MaKhoa, KhoaHoc, NganhHoc, MaGVCoVan)`; `PhucKhao(Id, MaLHP, MaSV, LyDo, TrangThai, NgayGui, NgayChuyenGV, NgayXuLy, NguoiXuLy, DiemThiCu, DiemThiMoi, GhiChu)`; `LichSuSuaDiem(Id, MaLHP, MaSV, ThoiGian, NguoiSua, NoiDung, LyDo)`; `NhatKyHeThong(Id, ThoiGian, TenDangNhap, HanhDong, DoiTuong, ChiTiet, DiaChiIP)` |
| Cột mới | `GiangVien.MaKhoa`; `Monhoc.MaKhoa`; `Sinhvien.MaLop`, `Sinhvien.MaTK`; `TaiKhoan.HoTen`, `HoatDong`, `PhaiDoiMatKhau`, `LanDangNhapCuoi`; `LopHP.TrangThaiBangDiem`, `SoBuoiHoc`, `NgayGui`, `NgayDuyet`, `NguoiDuyet`, `NgayCongBo`, `NguoiCongBo`, `LyDoTraLai` |
| Ràng buộc | `CHECK` cho `TaiKhoan.Quyen` (5 quyền), `LopHP.TrangThaiBangDiem` (4 trạng thái), `LopHP.SoBuoiHoc > 0` |
| Dữ liệu | 3 khoa có Trưởng khoa; 24 lớp hành chính có cố vấn, mọi sinh viên đã vào lớp; tài khoản `pdt`, `lanhdao` và 1.000 tài khoản sinh viên (bắt đổi mật khẩu); lớp cũ đã khóa chuyển thành "Đã công bố"; số buổi học = số tín chỉ × 5; 4 lớp học phần minh họa học kỳ 1 năm 2026-2027, mỗi lớp một trạng thái; 2 đơn phúc khảo mẫu |

Chi tiết dữ liệu minh họa nằm trong [HUONG_DAN_DEMO_SOVIA.md](HUONG_DAN_DEMO_SOVIA.md), mục 2.

### 3.9 Hành vi khác so với bản cũ (cần nói rõ khi báo cáo)

| Trước | Bây giờ |
|---|---|
| Admin quản lý sinh viên, giảng viên, môn, lớp | Phòng Đào tạo quản lý; Admin chỉ quản lý tài khoản, khoa, nhật ký |
| Admin khóa / mở khóa lớp; lớp tự khóa khi sang kỳ mới | Quy trình bảng điểm 4 trạng thái, Phòng Đào tạo công bố / mở lại |
| Giảng viên import Excel thêm được sinh viên mới | Import chỉ cập nhật điểm; danh sách lớp do Phòng Đào tạo quản lý |
| Sinh viên không có tài khoản | Sinh viên có tài khoản (tên đăng nhập = mã SV), phải đổi mật khẩu lần đầu |
| Giảng viên do Admin gán khi tạo lớp | Phòng Đào tạo có thể để trống; Trưởng khoa phân công |

---

## 4. Danh sách tệp thay đổi

Đường dẫn tính từ `DATN_StudentMangement-master/`, trừ các tệp SQL và README ở thư mục gốc.

**Commit `383abd4` – Phần A**

- Thêm (27):
  - `Filters/YeuCauQuyenAttribute.cs`;
  - `Helpers/` AnhDaiDienHelper, DiemHelper, ExcelHelper, GioiHanDangNhap, HangSo, HocKyHelper, MatKhauHelper, SinhMaHelper;
  - `Models/FormModels.cs`; `Views/Shared/_ThongBao.cshtml`; `Scripts/sovia-common.js`;
  - thư viện cục bộ: Font Awesome (css + 8 tệp font), DataTables (css + 2 js), Chart.js;
  - `Content/Uploads/web.config`; `QuanLiSinhVien_SOVIA_upgrade.sql`.
- Sửa (24):
  - `Controllers/` Base, GiangVien, HeThong, LopHP, MonHoc, SinhVien, TongQuan;
  - `DATN_StudentMangement.csproj`; `Global.asax.cs`;
  - `Views/` GiangVien/Index, HeThong/DangNhap, HeThong/DoiMatKhau, LopHP/DanhSachSinhVien, LopHP/Index, MonHoc/Index, Shared/Error, Shared/_Layout, SinhVien/Index, TongQuan/Index, Views/Web.config;
  - `Web.config`; `Web.Release.config`; `QuanLiSinhVien_SOVIA.sql`; `README.md`.
- Xóa (4): `Views/Admin/DangNhap.cshtml`, `Views/Home/About.cshtml`, `Views/Home/Contact.cshtml`, `Views/Home/Index.cshtml`.

**Commit `02e2734` – Mở rộng tác nhân**

- Thêm (46):
  - `Controllers/` (10): BangDiem, BaoCao, CoVan, CongSinhVien, Khoa, LopHanhChinh, NhatKy, PhucKhao, TaiKhoan, TruongKhoa;
  - `Helpers/` (9): BangDiemHelper, HoSoHelper, KetQuaHocTapHelper, MenuHelper, NhatKyHelper, PhanQuyenHelper, PhucKhaoHelper, QuyCheHelper, TaiKhoanSinhVienHelper;
  - `Models/` (6): Khoa, LichSuSuaDiem, LopHanhChinh, NhatKyHeThong, PhucKhao, TacNhanViewModels;
  - `Views/` (20): BangDiem/{Index, ChiTiet}, BaoCao/{KhongDat, PhoDiem, _BoLoc}, CoVan/Index, CongSinhVien/{Index, LichHoc, PhucKhao}, Khoa/Index, LopHanhChinh/Index, NhatKy/{Index, SuaDiem}, PhucKhao/Index, Shared/{ChiTietLop, HoSoHocTap, _TomTatHocTap}, TaiKhoan/Index, TruongKhoa/{Index, PhanCong};
  - `QuanLiSinhVien_SOVIA_v2_TacNhan.sql`.
- Sửa (29):
  - `Controllers/` Base, GiangVien, HeThong, LopHP, MonHoc, SinhVien, TongQuan;
  - `DATN_StudentMangement.csproj`; `Filters/YeuCauQuyenAttribute.cs`; `Helpers/` HangSo, MatKhauHelper;
  - `Models/` ChiTietLopHP, FormModels, GiangVien, LopHP, Monhoc, Sinhvien, Taikhoan, SoviaModel.Context.cs, SoviaModel.edmx;
  - `Views/` GiangVien/Index, HeThong/DoiMatKhau, LopHP/DanhSachSinhVien, LopHP/Index, MonHoc/Index, Shared/_Layout, SinhVien/Index, TongQuan/Index;
  - `README.md`.

---

## 5. Kiểm thử đã chạy

| Kiểm thử | Kết quả |
|---|---|
| Build cả hai commit bằng MSBuild (VS 2022), biên dịch toàn bộ view bằng `aspnet_compiler` | Không lỗi |
| Tạo CSDL theo 3 cách trên SQL Server LocalDB: (1) script tạo mới + v2; (2) CSDL cũ + `upgrade.sql` + v2; (3) chạy lại v2 lần nữa | Cả 3 cách cho cùng một CSDL |
| Smoke test: mở mọi trang và endpoint với từng vai trò, kiểm tra cả các truy cập phải bị chặn | 124/124 đạt |
| Kịch bản quy trình qua HTTP: nhập điểm → gửi duyệt → Trưởng khoa duyệt / trả lại → Phòng Đào tạo công bố / mở lại → phúc khảo → khóa / mở tài khoản → thêm sinh viên → phân công giảng dạy. Có kiểm tra các thao tác sai vai trò, sai trạng thái | Đúng như thiết kế |
| TC_45: không xóa được lớp học phần đã có sinh viên / điểm | Đạt |
| Chạy thử kịch bản trong `HUONG_DAN_DEMO_SOVIA.md` trên CSDL tạo mới bằng 2 script như hướng dẫn (dữ liệu mẫu bản sinh lại lúc 22:38, script v2 bản sửa lúc 22:49, mã nguồn đã có các sửa ở mục 7; lần chạy cuối 23:01 ngày 07/12/2026) | Cả 14 bước đúng thông báo, các thao tác sai quyền / sai trạng thái đều bị chặn. Xem cuối file hướng dẫn demo |
| Sau các sửa ở mục 7: chạy lại smoke test trên dữ liệu mẫu mới (thêm 1 ca: Trưởng khoa không mở được danh sách sinh viên lớp của giảng viên khác) | 125/125 đạt |
| Sau các sửa ở mục 7: kiểm tra riêng trang 401 / 403 / 404, cả trang thường lẫn AJAX (9 trường hợp): đúng mã lỗi, đúng tiêu đề và lý do tiếng Việt, không còn trang của IIS, không lộ đường dẫn thư mục | 9/9 đạt |
| Sau mục 7.2: 7 kiểu đường dẫn sai (`/KhongCo/Trang`, `/khongco`, `/BangDiem/KhongCoAction`, mở GET `/BangDiem/MoLai`, `/a/b/c/d`, `/abc.html`, `/Content/khongco.css`) với PĐT và giảng viên, cả AJAX; chưa đăng nhập; tệp tĩnh đúng vẫn tải; trang lỗi chi tiết của ASP.NET vẫn giữ; smoke test chạy lại | Đạt hết; smoke test 125/125 |
| Sau khi bỏ kiêm cố vấn cho Trưởng khoa: smoke test thêm 5 ca (GV08 bị chặn ở lớp CNTT18, GV15 mở được lớp này và xuất Excel) | 130/130 đạt |

---

## 6. Việc còn lại và giới hạn đã biết

**Mã nguồn**
- Chưa đổi được vai trò của tài khoản đã có; vai trò chỉ chọn khi tạo tài khoản.
- Chưa có điểm danh từng buổi; giảng viên nhập tổng số buổi vắng.
- Lớp `LHP_2627_K1_004` trong dữ liệu mẫu có ngày công bố cố định 04/12/2026, nên sinh viên chỉ gửi phúc khảo lớp này được đến hết 19/12/2026. Kịch bản demo dùng lớp được công bố ngay trong buổi demo nên không bị ảnh hưởng.

**Tài liệu**
- Biểu đồ tuần tự (`BieuDoTrinhTu/BieuDoTrinhTu_SOVIA.drawio`) có 41 trang theo bản tác nhân. Không còn bước kiểm tra quyền nào vẽ thành lời gọi về chính controller. Trang 35–41 bổ sung: đổi mật khẩu bắt buộc, lịch học của sinh viên, phổ điểm của Lãnh đạo, các chức năng của Admin, lớp hành chính.
- Mục 3.2 của báo cáo vẫn chỉ có 34 biểu đồ trình tự, chưa có hình cho trang 35 đến 41 của file drawio.
- Báo cáo (`BaoCao/DO_AN_Bao_Cao.md`) đã cập nhật theo mô hình 6 tác nhân ở mọi chương: Mở đầu, Chương 1 đến 4 và Kết luận. Chương 4 giữ 60 test case quan trọng nhất, tất cả đều đạt khi chạy lại trên bản hiện tại.
- Bản Word `BaoCao/ĐỒ ÁN Báo Cáo - cập nhật.docx` (134 trang) được sinh lại từ md bằng `BaoCao/BieuDoTrinhTu/cap_nhat_word.py`. File Word gốc giữ nguyên.
- Ngày 08/12/2026 đã review lại toàn bộ bản Word, kết quả ở `BaoCao/REVIEW_BAO_CAO_WORD.md`. Mục 1 (các chỗ viết sai so với mã nguồn) đã sửa, trừ hình minh họa ở mục 3.4. Mục 2 đến 5 (Chương 4, chỗ không nhất quán, chính tả, bố cục trang) chưa sửa.

**Dữ liệu mẫu (chưa commit)**
- `QuanLiSinhVien_SOVIA.sql` và `DU_LIEU_MAU_SOVIA.md` đã được sinh lại ở một phiên làm việc khác, sau 2 commit trên. Bản mới có 218 lớp học phần (năm học 2023-2024 → 2026-2027) và đổi số tín chỉ / tỷ lệ điểm của một số môn. Bốn mã `LHP_2627_K1_001..004` được để trống cho script v2. Cấu trúc bảng không đổi, và kịch bản demo đã chạy lại trên bản này. Chi tiết ở `DU_LIEU_MAU_SOVIA.md`.

---

## 7. Sửa thêm sau 2 commit (chưa commit)

Ba lỗi trước đây ghi ở mục 6 đã sửa ngày 07/12/2026. Các tệp dưới đây mới sửa trong thư mục làm việc, chưa commit.

### 7.1 Trang báo lỗi 403 / 404

Trước đây, gõ URL không đúng quyền thì IIS Express hiện trang "HTTP Error 403.0": chữ tiếng Việt thành dấu "?" và lộ đường dẫn thư mục trên máy. Nay hệ thống trả về trang báo lỗi riêng. Mã trạng thái HTTP giữ nguyên (403 vẫn là 403), nên phân quyền không đổi.

| Tệp | Thay đổi |
|---|---|
| `Helpers/TrangLoiResult.cs` (mới) | Trả về mã lỗi kèm trang báo lỗi của hệ thống; request AJAX nhận JSON `{ thongBao }`. Bật `TrySkipIisCustomErrors` để IIS không thay bằng trang lỗi của nó |
| `Views/Shared/TrangLoi.cshtml` (mới) | Dùng layout chung: biểu tượng, tiêu đề theo mã lỗi (401 "Phiên đăng nhập đã hết hạn", 403 "Không có quyền truy cập", 404 "Không tìm thấy dữ liệu"), dòng "Mã lỗi", lý do và nút "Về trang chính" của vai trò đang đăng nhập |
| `Controllers/BaseController.cs` | Thêm `KhongCoQuyen(lyDo)`. `HttpNotFound()` trả về trang 404 của hệ thống |
| `Filters/YeuCauQuyenAttribute.cs` | Lỗi 401 (AJAX khi chưa đăng nhập) và 403 (sai vai trò; AJAX khi phải đổi mật khẩu) dùng `TrangLoiResult` |
| `Controllers/` BangDiem, CoVan, LopHP, PhucKhao, TruongKhoa | 14 chỗ `new HttpStatusCodeResult(403, …)` đổi thành `KhongCoQuyen(…)`, giữ nguyên lý do |
| `DATN_StudentMangement.csproj` | Khai báo 2 tệp mới |

### 7.2 Trang "Không tìm thấy trang" cho đường dẫn sai

Trước đây gõ sai tên trang thì hiện trang 404 tiếng Anh của ASP.NET; đường dẫn quá nhiều đoạn hoặc tệp không có thì hiện trang "HTTP Error 404.0" của IIS, lộ đường dẫn thư mục. Nay mọi trường hợp đều hiện trang "Không tìm thấy trang" (mã lỗi 404) trong khung giao diện chung; request AJAX nhận JSON; chưa đăng nhập thì về trang đăng nhập.

| Tệp | Thay đổi |
|---|---|
| `Controllers/LoiController.cs` (mới) | Action `KhongTimThay` hiện trang 404. Không gắn `[YeuCauQuyen]` vì vai trò nào cũng có thể gõ sai đường dẫn |
| `Helpers/SoviaControllerFactory.cs` (mới) | Tên controller không tồn tại (ví dụ `/KhongCo/Trang`) thì giao cho `LoiController`. Đăng ký trong `Global.asax.cs` |
| `Controllers/BaseController.cs` | Thêm `KhongTimThayTrang()`; `HandleUnknownAction` (sai tên action, hoặc mở bằng GET action chỉ nhận POST) trả trang 404 |
| `App_Start/RouteConfig.cs` | Route cuối `{*duongDan}` cho đường dẫn không khớp route nào |
| `Web.config` | `httpErrors` (`errorMode="Custom"`, `existingResponse="Auto"`): lỗi 404 do IIS trả (tệp không có) chuyển tới `/Loi/KhongTimThay`. Trang lỗi ứng dụng tự trả và trang lỗi chi tiết của ASP.NET khi lập trình vẫn giữ nguyên. Đường dẫn này tính từ gốc site, nếu đặt ứng dụng trong thư mục con của IIS thì phải sửa |
| `Helpers/TrangLoiResult.cs`, `Views/Shared/TrangLoi.cshtml` | Thêm tiêu đề tùy chọn (`TieuDe`) để trang ghi "Không tìm thấy trang" thay vì "Không tìm thấy dữ liệu" |
| `DATN_StudentMangement.csproj` | Khai báo 2 tệp mới |

### 7.3 Script v2: ngày công bố lớp cũ, cố vấn học tập

Sửa ở phiên làm việc khác (cùng đợt sinh lại dữ liệu mẫu), đã kiểm tra lại trên CSDL tạo mới.

- `QuanLiSinhVien_SOVIA_v2_TacNhan.sql`: lớp cũ đã khóa nhận đủ ngày gửi duyệt, ngày duyệt (người duyệt là Trưởng khoa của khoa quản lý môn) và ngày công bố, tính từ ngày kết thúc học kỳ: sau 7, 10 và 14 ngày. Học kỳ kết thúc chưa đủ 15 ngày mới lấy ngày chạy script. CSDL đã chạy bản v2 cũ thì chạy lại script này là ngày được sửa.
- Kết quả: học phần các năm trước đã hết hạn phúc khảo, không còn hiện trong ô phúc khảo của sinh viên. Lúc chạy thử, ô này chỉ có học phần vừa công bố trong buổi demo.
- Script cũng thêm lịch sử sửa điểm mẫu cho `LHP_2627_K1_002..004` (các dòng nhập điểm từ Excel, cấm thi, và một lần GV11 sửa điểm SV230083 trên web), nên trang Lịch sử sửa điểm có sẵn dữ liệu trước khi demo.

- Cố vấn học tập: lớp CNTT19, HTTT18, HTTT17, MMTT17 chuyển sang GV15, GV14, GV05, GV07 (cùng khoa), để `GV17` đến `GV20` là giảng viên thuần, menu chỉ có nhóm "Giảng dạy". Chạy lại script trên CSDL đã có bản v2 cũ cũng chuyển đúng 4 lớp này. Kịch bản demo chạy lại cho kết quả không đổi; smoke test 125/125.
- Trưởng khoa không kiêm cố vấn: lớp CNTT18 (GV08), HTTT16 (GV03), MMTT16 (GV10) chuyển sang GV15, GV02, GV16. Menu của ba Trưởng khoa chỉ còn nhóm "Giảng dạy" và "Trưởng khoa". Còn 13 giảng viên làm cố vấn, GV15 cố vấn 3 lớp (KTPM16, CNTT19, CNTT18). Smoke test thêm ca GV08 bị chặn ở lớp CNTT18 và ca GV15 mở được lớp này: 130/130. Kịch bản demo chạy lại chỉ khác menu của GV08 ở bước 3.

### 7.4 Kiểm thử

Xem 5 dòng cuối của bảng ở mục 5.
