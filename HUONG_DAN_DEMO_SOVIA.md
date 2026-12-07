# Hướng dẫn demo hệ thống SOVIA

> Áp dụng cho nhánh `main` (commit `02e2734`) cùng dữ liệu mẫu `QuanLiSinhVien_SOVIA.sql` bản sinh lại tối 07/12/2026 (218 lớp học phần, chưa commit). Toàn bộ kịch bản đã được chạy thử trên CSDL tạo mới; mọi thông báo trích trong file là thông báo thật của hệ thống.
> Các con số ghi "lúc chạy thử" lấy từ dữ liệu mẫu sinh ngẫu nhiên, sẽ đổi nếu sinh lại dữ liệu (xem Phụ lục).
> Danh sách thay đổi: [TONG_HOP_THAY_DOI_SOVIA.md](TONG_HOP_THAY_DOI_SOVIA.md). Cài đặt chi tiết: [README.md](README.md).

**Mục lục**

1. [Chuẩn bị trước buổi demo](#1-chuẩn-bị-trước-buổi-demo)
2. [Tài khoản và dữ liệu mẫu](#2-tài-khoản-và-dữ-liệu-mẫu)
3. [Kịch bản demo đầy đủ (khoảng 30 phút)](#3-kịch-bản-demo-đầy-đủ-khoảng-30-phút)
4. [Kịch bản rút gọn (khoảng 10 phút)](#4-kịch-bản-rút-gọn-khoảng-10-phút)
5. [Câu hỏi hội đồng hay hỏi](#5-câu-hỏi-hội-đồng-hay-hỏi)
6. [Xử lý sự cố](#6-xử-lý-sự-cố)
7. [Checklist trước giờ demo](#7-checklist-trước-giờ-demo)

---

## 1. Chuẩn bị trước buổi demo

### 1.1 Phần mềm cần có

- Windows, Visual Studio 2019 hoặc 2022 có workload **ASP.NET and web development**.
- SQL Server Express (instance `.\SQLEXPRESS`) và SQL Server Management Studio (SSMS).
- Không cần Internet: Bootstrap, jQuery, DataTables, Chart.js, Font Awesome đều có sẵn trong dự án.

### 1.2 Tạo cơ sở dữ liệu – làm lại vào sáng ngày demo

Mỗi lần demo đều làm thay đổi dữ liệu (công bố điểm, phúc khảo…). Vì vậy hãy tạo lại CSDL ngay trước buổi demo, kể cả khi đã demo thử hôm trước.

1. Mở SSMS, kết nối `.\SQLEXPRESS`.
2. Mở `QuanLiSinhVien_SOVIA.sql` → **Execute** (F5). Script xóa CSDL `QuanLiSinhVien_SOVIA` cũ (nếu có, kể cả khi ứng dụng đang kết nối) rồi tạo lại với dữ liệu mẫu.
3. Mở `QuanLiSinhVien_SOVIA_v2_TacNhan.sql` → **Execute**. Bắt buộc: thiếu bước này ứng dụng báo lỗi.
4. Kiểm tra nhanh, kết quả phải là `1000`:

   ```sql
   SELECT COUNT(*) FROM QuanLiSinhVien_SOVIA.dbo.TaiKhoan WHERE Quyen = N'SinhVien';
   ```

SQL Server của bạn không phải `.\SQLEXPRESS`? Sửa `data source=` trong chuỗi kết nối `QuanLiSinhVien_SOVIAEntities` ở `DATN_StudentMangement-master/Web.config`.

### 1.3 Chạy ứng dụng

1. Mở `DATN_StudentMangement-master/DATN_StudentMangement.sln`.
2. Chuột phải Solution → **Restore NuGet Packages** (chỉ cần lần đầu).
3. **Build → Rebuild Solution**, rồi **Ctrl + F5** (chạy không debug, nhanh hơn F5).
4. Trình duyệt mở trang đăng nhập. Nếu mở trang khác, gõ địa chỉ `http://localhost:<cổng>/Admin`.

### 1.4 Bố trí trình duyệt

Mỗi trình duyệt chỉ giữ một phiên đăng nhập. Để không phải đăng xuất / đăng nhập liên tục, nên mở sẵn 3 cửa sổ riêng phiên:

| Cửa sổ | Dùng cho |
|---|---|
| A – Chrome thường | `admin`, sau đó `pdt` (Phòng Đào tạo) |
| B – Edge thường | Giảng viên: `GV08`, `GV01`, `GV04` (đăng xuất rồi đăng nhập tài khoản khác) |
| C – Chrome ẩn danh (Ctrl + Shift + N) | Sinh viên `SV230033`, cuối buổi dùng cho `lanhdao` |

Phóng to chữ (Ctrl + dấu cộng) để hội đồng nhìn rõ trên máy chiếu.

### 1.5 Tệp Excel điểm thi (có sẵn trong thư mục `demo/`)

| Tệp | Nội dung | Dùng ở |
|---|---|---|
| `demo/Diem_thi_LHP_2627_K1_001.xlsx` | Điểm thi của 28 sinh viên lớp `LHP_2627_K1_001`. Hai sinh viên bị cấm thi để trống; SV240019 và SV240084 có điểm thi thấp (sẽ không đạt) | Bước 4.6 |
| `demo/Diem_thi_LHP_2627_K1_001_CO_LOI.xlsx` | Cùng tệp trên nhưng có 3 lỗi: điểm thi 11 (dòng 4), điểm TX2 là chữ (dòng 6), một mã sinh viên không thuộc lớp (dòng 32) | Bước 4.5 |

Hai tệp được tạo từ chính nút **Xuất Excel** của ứng dụng, nên cột giống hệt tệp xuất: Mã SV, Họ tên, Số buổi vắng, Điểm TX1, Điểm TX2, Điểm Thi, Tổng kết, Điểm chữ. Khi nhập, hệ thống chỉ đọc 6 cột đầu, và ô trống giữ nguyên điểm cũ.

Muốn tự làm tệp: đăng nhập `GV01` → lớp `LHP_2627_K1_001` → **Xuất Excel** → điền cột "Điểm Thi" → lưu.

### 1.6 Hai mốc ngày ảnh hưởng tới dữ liệu mẫu

- **Hạn phúc khảo 15 ngày.** Lớp `LHP_2627_K1_004` có ngày công bố cố định 04/12/2026, nên sinh viên chỉ gửi phúc khảo lớp này được đến hết 19/12/2026. Các lớp cũ đã khóa có ngày công bố là 14 ngày sau khi học kỳ của lớp kết thúc (script v2 ghi đủ ngày gửi duyệt, ngày duyệt và ngày công bố), nên đã hết hạn phúc khảo và không hiện trong ô phúc khảo của sinh viên. Kịch bản dưới đây gửi phúc khảo cho lớp được công bố ngay trong buổi demo, nên chạy được vào bất kỳ ngày nào.
- **Quá hạn nhập điểm.** Lớp đã qua ngày kết thúc học kỳ 30 ngày mà bảng điểm còn "Đang nhập" sẽ hiện ở thẻ "Lớp quá hạn nhập điểm" (trang Tổng quan của Phòng Đào tạo) và ở dòng cảnh báo vàng trên trang Lớp học phần. Dữ liệu mẫu cố ý để 2 lớp Kỳ 2 năm 2025-2026 ở trạng thái này: `LHP_2526_K2_001` (GV20) và `LHP_2526_K2_002` (GV12). Từ 31/01/2027, các lớp Kỳ 1 năm 2026-2027 còn "Đang nhập" cũng hiện thêm.

---

## 2. Tài khoản và dữ liệu mẫu

### 2.1 Tài khoản dùng trong demo

| Vai trò trong demo | Tên đăng nhập | Mật khẩu | Người |
|---|---|---|---|
| Quản trị hệ thống | `admin` | `123456` | |
| Phòng Đào tạo | `pdt` | `123456` | |
| Lãnh đạo (chỉ xem) | `lanhdao` | `123456` | |
| Giảng viên, cố vấn lớp KTPM19 | `GV01` | `1` | Nguyễn Văn An (khoa CNPM) |
| Trưởng khoa Công nghệ phần mềm | `GV08` | `123456` | Bùi Tuấn Kiệt |
| Giảng viên dạy Mạng máy tính | `GV04` | `123456` | Phạm Thu Hà (khoa MMT) |
| Giảng viên dạy Cơ sở dữ liệu | `GV09` | `123456` | Đỗ Phương Thảo (khoa KHMT) |
| Sinh viên | `SV230033` | `SV230033`, phải đổi ở lần đăng nhập đầu | Ngô Đình Trường, lớp MMTT18 |

Các tài khoản dự phòng:

- `GV02` … `GV20`, mật khẩu `123456`. `GV17` đến `GV20` là giảng viên thuần (không làm cố vấn, không làm Trưởng khoa), menu chỉ có nhóm "Giảng dạy". Ba Trưởng khoa `GV03`, `GV08`, `GV10` cũng không làm cố vấn. Các giảng viên còn lại kiêm cố vấn một đến ba lớp hành chính. Dùng `GV17` hoặc `GV18` nếu muốn cho thấy menu khác nhau giữa giảng viên thường và giảng viên kiêm cố vấn (`GV20`, `GV19` đã dùng ở bước 1).
- Trưởng khoa KHMT là `GV03`, Trưởng khoa MMT là `GV10`.
- Sinh viên bất kỳ: tên đăng nhập và mật khẩu ban đầu đều là mã sinh viên.
- Mật khẩu mới phải có 6–100 ký tự và khác mật khẩu cũ, ví dụ `Demo@2026`. Ghi lại mật khẩu đã đổi để dùng ở các bước sau.

### 2.2 Bốn lớp học phần minh họa (học kỳ 1, năm học 2026-2027)

Mỗi lớp có 30 sinh viên và 15 buổi học, nên vắng từ 4 buổi trở lên (quá 20%) là bị cấm thi.

| Lớp | Môn (khoa) | Giảng viên | Trạng thái ban đầu | Dùng ở bước |
|---|---|---|---|---|
| `LHP_2627_K1_001` | Kỹ thuật phần mềm (CNPM) | GV01 Nguyễn Văn An | **Đang nhập**: có TX1, TX2, còn thiếu điểm thi. SV240025 vắng 4/15 và SV240048 vắng 6/15 bị cấm thi | 4 → 5 → 6 → 13 |
| `LHP_2627_K1_002` | Lập trình Web ASP.NET MVC (CNPM) | GV11 Ngô Tiến Thành | **Chờ duyệt** (gửi 05/12/2026). Đạt 25, không đạt 3, cấm thi 2 | 3 |
| `LHP_2627_K1_003` | Mạng máy tính (MMT) | GV04 Phạm Thu Hà | **Đã duyệt** (Trưởng khoa MMT duyệt 03/12/2026). SV230033 được 2,9 điểm (không đạt); SV230086 bị cấm thi | 6 → 7 → 9 |
| `LHP_2627_K1_004` | Cơ sở dữ liệu (KHMT) | GV09 Đỗ Phương Thảo | **Đã công bố** (04/12/2026). SV240001 không đạt (3,4) | 8, 10 |

### 2.3 Dữ liệu khác

- **Khoa**:
  - Công nghệ phần mềm (CNPM), Trưởng khoa GV08 Bùi Tuấn Kiệt;
  - Khoa học máy tính (KHMT), Trưởng khoa GV03 Lê Hoàng Long;
  - Mạng máy tính và An toàn thông tin (MMT), Trưởng khoa GV10 Hồ Hải Quân.
- **24 lớp hành chính** (khóa K16–K19), mỗi lớp có cố vấn học tập; 1.000 sinh viên đều đã có lớp và có tài khoản.
- **Phúc khảo mẫu** (cùng lớp `LHP_2627_K1_004`):
  - đơn #1 của SV240007 Đoàn Đình Bình, điểm thi 3,5, trạng thái "Chờ tiếp nhận";
  - đơn #2 của SV240002 Hồ Văn Tùng, điểm thi 3,0, trạng thái "Đã chuyển GV" (GV09).
- **Lớp học phần khác** (năm học 2023-2024 → 2026-2027, chi tiết ở [DU_LIEU_MAU_SOVIA.md](DU_LIEU_MAU_SOVIA.md)):
  - các học kỳ trước: lớp đã khóa, bảng điểm đã công bố;
  - Kỳ 1 năm 2026-2027: 16 lớp `LHP_2627_K1_005` → `_020` đang học, có điểm TX1 (một nửa số lớp có cả TX2), chưa có điểm thi;
  - Kỳ Xuân và Kỳ 2 năm 2026-2027: mới mở đăng ký, chưa có điểm;
  - 2 lớp Kỳ 2 năm 2025-2026 quá hạn nộp điểm (mục 1.6).

---

## 3. Kịch bản demo đầy đủ (khoảng 30 phút)

Kịch bản đi theo vòng đời một bảng điểm, đúng quy trình trong báo cáo: Phòng Đào tạo mở lớp → Trưởng khoa phân công → giảng viên nhập và gửi điểm → Trưởng khoa duyệt → Phòng Đào tạo công bố → sinh viên xem điểm và phúc khảo → giảng viên chấm lại → cố vấn theo dõi → báo cáo.

| Bước | Vai trò | Nội dung | Thời gian |
|---|---|---|---|
| 1 | Admin | Đăng nhập, tài khoản, khoa, nhật ký | 3 phút |
| 2 | Phòng Đào tạo | Tổng quan, thêm sinh viên, xếp lớp tự động, mở lớp chưa có giảng viên | 4 phút |
| 3 | Trưởng khoa | Phân công giảng viên (có chặn trùng lịch), trả lại bảng điểm | 3 phút |
| 4 | Giảng viên | Nhập điểm, nhập Excel, gửi duyệt | 4 phút |
| 5 | Trưởng khoa | Duyệt bảng điểm | 1 phút |
| 6 | Phòng Đào tạo | Công bố nhiều bảng điểm | 1 phút |
| 7 | Sinh viên | Đổi mật khẩu lần đầu, xem điểm, gửi phúc khảo | 3 phút |
| 8 | Phòng Đào tạo | Tiếp nhận / từ chối phúc khảo | 1 phút |
| 9 | Giảng viên, Sinh viên | Chấm phúc khảo, sinh viên xem kết quả | 2 phút |
| 10 | Cố vấn học tập | Theo dõi lớp, hồ sơ sinh viên | 2 phút |
| 11 | Phòng Đào tạo | Báo cáo không đạt / cấm thi, phổ điểm | 2 phút |
| 12 | Lãnh đạo | Chỉ xem | 1 phút |
| 13 | Phòng Đào tạo, Giảng viên | Mở lại bảng điểm, lịch sử sửa điểm, nhật ký | 2 phút |
| 14 | — | Điểm nhấn bảo mật | 1 phút |

Quy ước trong các bước: **chữ đậm** là tên nút / menu trên màn hình; "Kết quả đúng" là thông báo hệ thống hiện ra; "Nói" là ý nên trình bày với hội đồng.

### Bước 1 – Đăng nhập và quản trị hệ thống (cửa sổ A)

1. Ở trang đăng nhập, gõ `admin` với một mật khẩu sai.
   Kết quả đúng: "Tên đăng nhập hoặc mật khẩu không chính xác."
2. Đăng nhập `admin` / `123456`. Hệ thống mở thẳng trang **Tài khoản & phân quyền** (trang chủ của Admin). Menu chỉ có nhóm "Quản trị hệ thống": Tài khoản, Khoa, Nhật ký hệ thống, Lịch sử sửa điểm.
   Nói: mỗi vai trò có menu và trang chủ riêng; Admin không còn quản lý điểm hay sinh viên.
3. Chỉ vào các thẻ thống kê: Quản trị hệ thống 1, Phòng Đào tạo 1, Giảng viên 20, Sinh viên 1000, Lãnh đạo trường 1, Đang bị khóa 0.
4. (Tùy chọn) Khung **Tạo tài khoản cán bộ**: tên đăng nhập `pdt2`, họ tên bất kỳ, quyền "Phòng Đào tạo", mật khẩu, đánh dấu ô bắt đổi mật khẩu → **Tạo tài khoản**.
   Kết quả đúng: "Đã tạo tài khoản pdt2 (Phòng Đào tạo)."
   Nói: ô quyền chỉ có Quản trị / Phòng Đào tạo / Lãnh đạo; tài khoản giảng viên và sinh viên được tạo cùng hồ sơ.
5. Lọc vai trò "Giảng viên", ở dòng `GV20` bấm biểu tượng khóa.
   Kết quả đúng: "Đã khóa tài khoản GV20."
   Thử đăng nhập `GV20` ở cửa sổ C: "Tài khoản đã bị khóa. Vui lòng liên hệ quản trị hệ thống." Quay lại bấm biểu tượng lần nữa: "Đã mở khóa tài khoản GV20."
6. Ở dòng `GV20` bấm **Đặt lại mật khẩu**.
   Kết quả đúng: khung vàng "Mật khẩu tạm của GV20: …", có nút **Sao chép**, kèm dòng "Mật khẩu chỉ hiển thị một lần. Hãy gửi cho người dùng; họ phải đổi mật khẩu ở lần đăng nhập tới."
   Sau bước này GV20 chỉ đăng nhập được bằng mật khẩu tạm; kịch bản không dùng GV20 nữa.
7. Menu **Khoa**: 3 khoa kèm Trưởng khoa và số giảng viên / môn học / lớp hành chính. Bấm biểu tượng sửa để thấy ô bổ nhiệm Trưởng khoa.
   Nói: Trưởng khoa phải là giảng viên của khoa; hệ thống không cho một người làm Trưởng khoa hai khoa.
8. Menu **Nhật ký hệ thống**: có các lần đăng nhập, khóa / mở tài khoản, đặt lại mật khẩu vừa làm, kèm thời gian, người làm, địa chỉ IP.
9. (Tùy chọn) Khóa khi đăng nhập sai. Ở cửa sổ C, đăng nhập `GV19` sai mật khẩu 5 lần. Lần thứ 6, kể cả gõ đúng mật khẩu:
   Kết quả đúng: "Tài khoản tạm bị khóa do đăng nhập sai nhiều lần. Vui lòng thử lại sau 5 phút."
   Chỉ thử với tài khoản không dùng ở các bước sau.
10. Đăng xuất (góc trên bên phải → **Đăng xuất**).

### Bước 2 – Phòng Đào tạo: tổng quan, sinh viên, lớp hành chính, mở lớp (cửa sổ A)

1. Đăng nhập `pdt` / `123456` → trang **Tổng quan**. Menu gồm:
   - Tổng quan;
   - "Quản lý đào tạo": Sinh viên, Lớp hành chính, Giảng viên, Môn học, Lớp học phần;
   - "Kết quả học tập": Duyệt & công bố điểm, Phúc khảo, SV không đạt / cấm thi, Phổ điểm & tỷ lệ đạt, Lịch sử sửa điểm.
2. Trên Tổng quan, chỉ vào:
   - các thẻ việc cần xử lý: Bảng điểm chờ công bố **1**, Phúc khảo chờ tiếp nhận **1**, Lớp quá hạn nhập điểm **2**, Lớp chưa phân công **0**;
   - Tổng sinh viên 1000, Tổng giảng viên 20, Lớp HP đang mở (lúc chạy thử: 38);
   - **Tiến độ bảng điểm toàn trường** (lúc chạy thử): Đang nhập 36, Chờ duyệt 1, Đã duyệt 1, Đã công bố 184.

   Nói: Phòng Đào tạo nhìn một trang là biết việc cần làm.
3. **Sinh viên → Thêm sinh viên**:
   - Họ tên `Trần Minh Khang`, giới tính Nam, ngày sinh 15/03/2006;
   - Khóa nhập học gõ đúng `K19 (2024-2028)` (mã sinh viên tự hiện khi gõ khóa);
   - Ngành `Kỹ thuật phần mềm`;
   - **để trống Lớp hành chính**.

   Bấm **Lưu dữ liệu**.
   Kết quả đúng: "Thêm mới sinh viên thành công. Mã sinh viên: SV240251. Tài khoản đăng nhập: SV240251, mật khẩu ban đầu là mã sinh viên."
   Nói: mã sinh viên do server sinh, không trùng; tài khoản sinh viên được tạo tự động.
4. **Lớp hành chính**: xuất hiện nút **Xếp lớp tự động (1 SV)** → bấm → xác nhận.
   Kết quả đúng: "Đã xếp 1 sinh viên vào lớp." Sinh viên vừa thêm vào lớp KTPM19 (cùng khóa K19, cùng ngành), sĩ số lớp lên 43.
   Nói: nút chỉ hiện khi có sinh viên chưa có lớp; hệ thống ghép theo khóa và ngành.
5. **Lớp học phần → Tạo lớp học phần**:
   - Môn `IT112 – Phát triển ứng dụng di động`, năm học `2026-2027`, học kỳ `Kỳ 1`, `Thứ 2`, buổi `Sáng`, sĩ số tối đa `40`;
   - Giảng viên chọn **-- Chưa phân công (Trưởng khoa phân công sau) --**;
   - Số buổi học để trống (tự lấy số tín chỉ × 5 = 15).

   Bấm **Lưu dữ liệu**.
   Kết quả đúng: "Tạo lớp học phần LHP_2627_K1_021 thành công." (mã tự sinh tiếp sau các lớp `_001` → `_020` có sẵn). Trang Lớp học phần còn có dòng cảnh báo vàng: "Có 2 lớp đã quá hạn nộp điểm (kết thúc học kỳ + 30 ngày) nhưng giảng viên chưa gửi duyệt bảng điểm." Quay lại Tổng quan: thẻ "Lớp chưa phân công" thành **1**.

### Bước 3 – Trưởng khoa: phân công giảng viên, trả lại bảng điểm (cửa sổ B)

1. Đăng nhập `GV08` / `123456` → trang Lớp học phần (như mọi giảng viên).
   Chỉ vào menu: ngoài nhóm "Giảng dạy" có thêm nhóm **Trưởng khoa** (Tổng quan khoa, Phân công giảng dạy). GV08 không kiêm cố vấn nên không có nhóm Cố vấn học tập.
   Nói: Trưởng khoa không phải tài khoản riêng; hệ thống nhận ra vì GV08 là Trưởng khoa trong danh mục Khoa.
2. **Trưởng khoa → Tổng quan khoa** (Khoa Công nghệ phần mềm, Kỳ 1 2026-2027):
   - các thẻ: Giảng viên của khoa 6, Lớp học phần trong kỳ 11, Chưa phân công GV 1, Bảng điểm chờ duyệt 1;
   - "Bảng điểm chờ Trưởng khoa duyệt": `LHP_2627_K1_002` – Lập trình Web ASP.NET MVC – Ngô Tiến Thành, gửi 05/12/2026 16:45;
   - "Lớp học phần chưa phân công giảng viên (Kỳ 1 2026-2027)": `LHP_2627_K1_021` vừa mở.
3. Bấm **Phân công** ở lớp `LHP_2627_K1_021`, chọn **Nguyễn Văn An (GV01)** → **Lưu**.
   Kết quả đúng (bị chặn): "Nguyễn Văn An đã dạy lớp LHP_2627_K1_001 vào Thứ 2 buổi sáng (Kỳ 1 2026-2027). Hãy chọn giảng viên khác."
4. Chọn **Lý Đình Phúc (GV15)** → **Lưu**.
   Kết quả đúng: "Đã phân công Lý Đình Phúc dạy lớp LHP_2627_K1_021."
5. Về **Tổng quan khoa** → dòng `LHP_2627_K1_002` → **Xem & duyệt**. Trang bảng điểm có:
   - thống kê: sĩ số 30, Đạt 25, Không đạt 3, Cấm thi 2, Chưa có điểm 0;
   - phổ điểm chữ;
   - cột Vắng dạng "4/15", cột Kết quả. Hai sinh viên cấm thi là SV230058 Lâm Công Phong (vắng 4/15) và SV230077 Đoàn Đức Bình (vắng 5/15).
6. Bấm **Trả lại giảng viên**, để trống lý do → **Trả lại**.
   Kết quả đúng (bị chặn): "Vui lòng ghi lý do trả lại (từ 5 đến 450 ký tự) để giảng viên biết cần sửa gì."
   Ghi lý do, ví dụ "Điểm TX2 của SV230017 chưa khớp sổ điểm, thầy kiểm tra lại." → **Trả lại**.
   Kết quả đúng: "Đã trả lại bảng điểm lớp LHP_2627_K1_002 cho giảng viên." Trang hiện khung đỏ "Bảng điểm bị trả lại. Trưởng khoa: …" và trạng thái về "Đang nhập".
   Muốn trình bày luồng duyệt ngay ở lớp này thì bấm **Duyệt** thay vì trả lại.
7. Đăng xuất.

### Bước 4 – Giảng viên: nhập điểm, nhập Excel, gửi duyệt (cửa sổ B)

1. Đăng nhập `GV01` / `1` → trang **Lớp học phần**. Menu: "Giảng dạy" (Lớp học phần, Bảng điểm, Phúc khảo, SV không đạt / cấm thi, Phổ điểm) và "Cố vấn học tập" (Lớp cố vấn).
2. Ở lớp `LHP_2627_K1_001` – Kỹ thuật phần mềm, bấm biểu tượng **Danh sách sinh viên**. Chỉ vào:
   - dòng đầu trang: "Số buổi học: 15 (cấm thi khi vắng quá 3 buổi) | Bảng điểm: Đang nhập";
   - sĩ số 30 / 50; thẻ Cấm thi 2, Chưa có điểm 28;
   - SV240025 Lý Gia Phúc (vắng 4) và SV240048 Lâm Công Hiếu (vắng 6) bị cấm thi. SV240067 Đoàn Đức Thịnh vắng 3/15, đúng 20%, vẫn được thi, vì quy chế là vắng **quá** 20%.
3. Dòng **SV240001 Đỗ Tiến Tuấn**: ô Thi gõ `11`. Trình duyệt không cho lưu vì ô chỉ nhận 0–10; nếu gửi thẳng request, server vẫn chặn: "Sinh viên SV240001: Điểm thi phải từ 0 đến 10."
   Sửa thành `7.5` → bấm biểu tượng **Lưu điểm** ở cuối dòng.
   Kết quả đúng: "Cập nhật điểm sinh viên SV240001 thành công." Cột Tổng kết hiện 7, điểm chữ B (20% TX1 + 20% TX2 + 60% Thi, làm tròn 1 chữ số).
4. Bấm **Kiểm tra & gửi duyệt** → xác nhận.
   Kết quả đúng (bị chặn): "Chưa gửi duyệt được: Còn 27 sinh viên chưa đủ điểm: SV240006, SV240007, …"
   Nói: không gửi được bảng điểm còn thiếu; sinh viên cấm thi không bị tính là thiếu.
5. Bấm **Nhập điểm từ Excel** → chọn `demo/Diem_thi_LHP_2627_K1_001_CO_LOI.xlsx`.
   Kết quả đúng: "Chưa lưu dữ liệu nào vì tệp có 3 lỗi. Hãy sửa các dòng dưới đây rồi nhập lại.", kèm:
   - "Dòng 4: điểm thi phải từ 0 đến 10."
   - "Dòng 6: điểm TX2 không phải số."
   - "Dòng 32: sinh viên SV230001 không thuộc lớp này (danh sách lớp do Phòng Đào tạo quản lý)."

   Nói: nhập Excel theo kiểu "tất cả hoặc không"; giảng viên không thêm được sinh viên vào lớp qua Excel.
6. **Nhập điểm từ Excel** → chọn `demo/Diem_thi_LHP_2627_K1_001.xlsx`.
   Kết quả đúng: "Đã cập nhật điểm cho 30 sinh viên từ tệp Excel." Thẻ "Chưa có điểm" về 0; SV240019 Đặng Đức Long (3,8) và SV240084 Dương Quốc Hiếu (3,5) không đạt.
7. Bấm **Kiểm tra & gửi duyệt**. Hộp xác nhận nói rõ: "…Sau khi gửi bạn không sửa được điểm (trừ khi bị trả lại). Sinh viên vắng quá quy định sẽ được ghi điểm thi 0." → **OK**.
   Kết quả đúng: "Đã gửi bảng điểm lớp LHP_2627_K1_001 cho Trưởng khoa duyệt. 2 sinh viên bị cấm thi đã được ghi điểm thi 0."
8. Mở lại danh sách lớp: các ô điểm bị khóa. Nếu cố gửi request sửa điểm, server trả: "Bảng điểm đang ở trạng thái "Chờ duyệt", không thể sửa điểm. Cần Trưởng khoa / Phòng Đào tạo trả lại hoặc mở lại bảng điểm."
9. Đăng xuất.

### Bước 5 – Trưởng khoa duyệt bảng điểm (cửa sổ B)

1. Đăng nhập `GV08` → **Trưởng khoa → Tổng quan khoa** → dòng `LHP_2627_K1_001` → **Xem & duyệt**.
   Thống kê: sĩ số 30, Đạt 26, Không đạt 2, Cấm thi 2.
2. Bấm **Duyệt** → xác nhận.
   Kết quả đúng: "Đã duyệt bảng điểm lớp LHP_2627_K1_001. Bảng điểm chuyển sang Phòng Đào tạo để công bố."
   Nói: chỉ Trưởng khoa của khoa quản lý môn học mới duyệt được. Trưởng khoa khoa khác (ví dụ `GV03`, khoa KHMT) không mở được bảng điểm này; gõ thẳng đường dẫn hay gửi thẳng request duyệt đều nhận trang "Không có quyền truy cập" (mã lỗi 403) với lý do "Bạn không có quyền xem bảng điểm lớp này."
3. Đăng xuất.

### Bước 6 – Phòng Đào tạo công bố điểm (cửa sổ A)

1. `pdt` → **Kết quả học tập → Duyệt & công bố điểm** → tab **Bảng điểm chờ công bố**. Có hai lớp:
   - `LHP_2627_K1_001` – Kỹ thuật phần mềm (vừa duyệt);
   - `LHP_2627_K1_003` – Mạng máy tính – Phạm Thu Hà (duyệt 03/12/2026).
2. Đánh dấu cả hai → **Công bố các bảng điểm đã chọn** → xác nhận.
   Kết quả đúng: "Đã công bố 2 bảng điểm."
   Nói: từ lúc này sinh viên mới thấy điểm, bảng điểm bị khóa và hạn phúc khảo 15 ngày bắt đầu tính. Cũng có thể mở từng bảng điểm và bấm **Công bố điểm**.

### Bước 7 – Sinh viên: đổi mật khẩu lần đầu, xem điểm, gửi phúc khảo (cửa sổ C)

1. Đăng nhập `SV230033` / `SV230033`. Hệ thống chuyển thẳng tới trang **Thay đổi mật khẩu**, menu bị ẩn, có dòng: "Tài khoản đang dùng mật khẩu được cấp (lần đăng nhập đầu hoặc vừa được đặt lại). Vui lòng đặt mật khẩu mới để tiếp tục sử dụng hệ thống."
2. Nhập mật khẩu hiện tại `SV230033` và mật khẩu mới (ví dụ `Demo@2026`) hai lần → **Cập nhật mật khẩu**.
   Kết quả đúng: "Đổi mật khẩu thành công." Hệ thống mở **Trang của tôi**, kèm khung đỏ "Cảnh báo kết quả học tập – Kỳ 1 – 2026-2027": học phần duy nhất đã công bố của kỳ này (Mạng máy tính) đang không đạt, nên "Số tín chỉ không đạt trong học kỳ (3/3) vượt quá 50%." và "Điểm trung bình học kỳ 0 < 1."
3. **Trang của tôi** cho thấy:
   - "Xin chào, Ngô Đình Trường" – SV230033 · MMTT18 · Khoa Mạng máy tính và An toàn thông tin;
   - cố vấn học tập Phan Trọng Vũ, kèm email;
   - tín chỉ tích lũy, ĐTB tích lũy hệ 4 / hệ 10, xếp loại, học phần nợ (lúc chạy thử: 30 TC, 1.89 / 5.83, Yếu, nợ 1 học phần – 3 TC).
4. **Kết quả học tập**: bảng "Học phần chưa đạt (cần học lại)" có IT105 Mạng máy tính – Kỳ 1 2026-2027 – 2.9 – Không đạt. Bên dưới là bảng điểm theo từng học kỳ, có nút **In**.
   Nói: sinh viên chỉ thấy học phần đã công bố; GPA và cảnh báo học vụ tính theo Thông tư 08/2021.
5. **Lịch học**: lịch học kỳ hiện tại.
6. **Phúc khảo**: ô "Học phần" chỉ liệt kê học phần còn hạn, ví dụ "Mạng máy tính (Kỳ 1 2026-2027) – thi 2, tổng kết 2.9 – hạn …" (hạn = ngày công bố + 15 ngày). Lúc chạy thử, danh sách chỉ có đúng dòng này vì học phần các năm trước đã hết hạn (mục 1.6). Nếu mở trang này trước bước 6 (lúc lớp chưa công bố), trang báo "Hiện không có học phần nào có thể phúc khảo."
   Chọn học phần đó, ghi lý do (ít nhất 10 ký tự), ví dụ "Em làm đủ các câu tự luận nhưng điểm thi chỉ 2.0, mong thầy cô chấm lại." → **Gửi đơn** → xác nhận.
   Kết quả đúng: "Đã gửi đơn phúc khảo. Phòng Đào tạo sẽ tiếp nhận và chuyển cho giảng viên chấm lại." Đơn hiện ở mục "Đơn đã gửi" với trạng thái "Chờ tiếp nhận".
   Gửi lần nữa cho cùng học phần: "Bạn đã gửi phúc khảo cho học phần này."

### Bước 8 – Phòng Đào tạo tiếp nhận phúc khảo (cửa sổ A)

1. `pdt` → **Phúc khảo** (trang "Tiếp nhận phúc khảo"): thẻ Chờ tiếp nhận 2, Đã chuyển GV 1. Mỗi đơn có điểm thi / tổng kết hiện tại và lý do của sinh viên.
2. Đơn **#3** (SV230033, Mạng máy tính) → **Chuyển GV**.
   Kết quả đúng: "Đã chuyển đơn phúc khảo #3 cho giảng viên GV04."
3. Đơn **#1** (SV240007, Cơ sở dữ liệu) → **Từ chối** → ghi lý do (ít nhất 5 ký tự).
   Kết quả đúng: "Đã từ chối đơn phúc khảo #1."

### Bước 9 – Giảng viên chấm phúc khảo; sinh viên xem kết quả (cửa sổ B, rồi C)

1. Cửa sổ B đăng nhập `GV04` / `123456` → **Phúc khảo** (trang "Phúc khảo cần chấm lại"): đơn #3.
2. Bấm **Nhập kết quả** → điểm thi sau phúc khảo `4`, ghi chú "Cộng thêm điểm câu 3 bị chấm sót." → **Lưu kết quả** → xác nhận "Điểm tổng kết sẽ được tính lại."
   Kết quả đúng: "Đã cập nhật kết quả phúc khảo: điểm thi 2 → 4." Tổng kết của SV230033 từ 2.9 lên 4.1 (D, đạt).
3. (Tùy chọn) Đăng nhập `GV09` → **Phúc khảo** → đơn #2 → **Nhập kết quả** `5`. Kết quả đúng: "Đã cập nhật kết quả phúc khảo: điểm thi 3 → 5."
4. Cửa sổ C (sinh viên) tải lại trang **Phúc khảo**: đơn chuyển "Đã có kết quả", hiện "2 → 4" và ghi chú của giảng viên.
   Trang **Kết quả học tập**: Mạng máy tính thành 4.1 (D, Đạt), không còn trong danh sách học phần chưa đạt, học phần nợ về 0. Lúc chạy thử, khung cảnh báo học vụ cũng biến mất (33 TC, ĐTB 1.98 / 5.94).

### Bước 10 – Cố vấn học tập (cửa sổ B)

1. Đăng nhập `GV01` → **Cố vấn học tập → Lớp cố vấn**. GV01 chỉ cố vấn một lớp nên hệ thống mở thẳng lớp **KTPM19**:
   - thẻ: Tất cả 43, Có học phần nợ, Bị cảnh báo học vụ (lúc chạy thử: 7 và 2);
   - bảng: TC tích lũy, ĐTB tích lũy hệ 4 / hệ 10, xếp loại, học phần nợ, cột Cảnh báo học vụ.
2. Dòng SV240001 Đỗ Tiến Tuấn: nợ 1 học phần (3 TC) (lúc chạy thử: 24 TC tích lũy, ĐTB 2.46 / 6.67, xếp loại Trung bình). Bấm biểu tượng **Hồ sơ học tập**: "Học phần chưa đạt (cần học lại)" là IT103 Cơ sở dữ liệu – Kỳ 1 2026-2027 – 3.4. Trang có bảng điểm theo học kỳ và nút **In**.
3. Quay lại, bấm **Xuất Excel** để tải kết quả học tập cả lớp.
   Nói: cố vấn theo dõi được sinh viên rớt môn và bị cảnh báo của lớp mình, đúng yêu cầu của giáo viên hướng dẫn.

### Bước 11 – Báo cáo không đạt / cấm thi, phổ điểm (cửa sổ A)

1. `pdt` → **SV không đạt / cấm thi** → chọn năm học `2026-2027`, học kỳ `Kỳ 1` → **Lọc**. Bảng "Sinh viên không đạt học phần" liệt kê từng sinh viên, học phần, điểm và lý do.
   Bộ lọc còn có khoa, môn học, lớp học phần, lớp hành chính.
2. Bấm **Cấm thi kỳ này** → "Danh sách sinh viên bị cấm thi" (vắng quá 20% số buổi).
3. Bấm **Xuất Excel** để tải danh sách đang xem.
4. **Phổ điểm & tỷ lệ đạt**: số lượt theo điểm chữ A … F, số đạt / không đạt / cấm thi, tỷ lệ đạt; có **Xuất Excel**.
   Nói: giảng viên vào cùng các trang này chỉ thấy lớp mình dạy; Trưởng khoa thấy thêm các lớp của khoa.

### Bước 12 – Lãnh đạo chỉ xem (cửa sổ C)

1. Đăng xuất sinh viên, đăng nhập `lanhdao` / `123456` → **Tổng quan**: cùng số liệu và biểu đồ như Phòng Đào tạo, nhưng không có các thẻ việc cần xử lý.
2. Menu **Báo cáo**: Bảng điểm, SV không đạt / cấm thi, Phổ điểm & tỷ lệ đạt, Lớp hành chính. Mở một bảng điểm, ví dụ `LHP_2627_K1_001`: không có nút Duyệt, Công bố, Mở lại.
   Nói: Lãnh đạo chỉ xem. Kể cả gửi thẳng request thao tác, server cũng trả lỗi 403.

### Bước 13 – Mở lại bảng điểm, lịch sử sửa điểm, nhật ký (cửa sổ A và B)

1. `pdt` → **Duyệt & công bố điểm** → tab **Đã công bố** → mở `LHP_2627_K1_001` → **Mở lại bảng điểm** → ghi lý do, ví dụ "Giảng viên báo nhầm điểm thi của SV240019." → **Mở lại**.
   Kết quả đúng: "Đã mở lại bảng điểm lớp LHP_2627_K1_001. Giảng viên sửa xong cần gửi duyệt lại." Sinh viên tạm không thấy điểm lớp này.
2. Cửa sổ B (`GV01`): mở lại danh sách lớp, ô điểm đã mở khóa và có khung đỏ ghi lý do mở lại. Sửa điểm thi SV240019 thành `4.5` → **Lưu điểm**.
   Kết quả đúng: "Cập nhật điểm sinh viên SV240019 thành công." Tổng kết 3.8 → 5.
3. `pdt` → **Lịch sử sửa điểm**, lọc lớp `LHP_2627_K1_001`. Mỗi thay đổi ghi người sửa, thời gian, nội dung và lý do. Ví dụ:
   - "Thi: 2.5 → 4.5; Tổng kết: 3.8 → 5" – Nhập điểm trên web;
   - "Thi: trống → 0; Tổng kết: trống → 1.9" – Cấm thi (vắng quá 20% số buổi) – điểm thi 0;
   - các dòng "Nhập điểm từ Excel".

   Thay đổi do phúc khảo nằm ở lớp `LHP_2627_K1_003`.
4. (Tùy chọn) `admin` → **Nhật ký hệ thống**: có đủ các bước gửi duyệt, trả lại, duyệt, công bố, mở lại, phúc khảo vừa làm.

### Bước 14 – Điểm nhấn bảo mật (nói kèm thao tác nhanh)

- **Mật khẩu**: trong SSMS chạy

  ```sql
  SELECT TenDangNhap, MatKhau FROM QuanLiSinhVien_SOVIA.dbo.TaiKhoan WHERE TenDangNhap IN ('admin', 'SV230033');
  ```

  Kết quả dạng `PBKDF2$100000$…`: băm PBKDF2, 100.000 vòng, mỗi tài khoản một salt. Mật khẩu SHA-256 trong dữ liệu mẫu tự nâng cấp ở lần đăng nhập đầu.
- **Khóa đăng nhập sai**: 5 lần liên tiếp thì khóa 5 phút (bước 1.9).
- **Phân quyền ở server**: mỗi controller / action gắn `[YeuCauQuyen]`. Giảng viên gõ URL xuất Excel lớp người khác, hay sinh viên gõ `/SinhVien/Index`, đều nhận trang "Không có quyền truy cập" (mã lỗi 403) ghi rõ lý do, có nút quay về trang chính của vai trò. Gõ mã lớp không tồn tại thì nhận trang "Không tìm thấy dữ liệu" (mã lỗi 404); gõ sai tên trang (ví dụ `/KhongCo/Trang`, `/abc.html`) thì nhận trang "Không tìm thấy trang" (mã lỗi 404). Chưa đăng nhập mà gõ sai đường dẫn thì về trang đăng nhập.
- **CSRF**: mọi form POST có `__RequestVerificationToken` (F12 → Elements để chỉ ra ô ẩn này).
- **XSS**: dữ liệu người dùng không ghép vào JavaScript mà đặt trong thuộc tính `data-*`.
- **Upload ảnh**: đổi tên một tệp `.txt` thành `.jpg` rồi tải lên làm ảnh đại diện sinh viên. Kết quả đúng: "Nội dung tệp không phải là ảnh hợp lệ."
- **Chạy không cần mạng**: rút mạng / tắt Wi-Fi, giao diện vẫn đầy đủ.

---

## 4. Kịch bản rút gọn (khoảng 10 phút)

Dùng khi hội đồng chỉ cho ít thời gian. Vẫn cần chuẩn bị như mục 1.

| Thứ tự | Làm | Theo bước |
|---|---|---|
| 1 | `GV01`: nhập 1 điểm tay, **Kiểm tra & gửi duyệt** bị chặn, nhập Excel đúng, gửi duyệt | 4.2–4.7 |
| 2 | `GV08`: menu Trưởng khoa, **Duyệt** `LHP_2627_K1_001` | 5 |
| 3 | `pdt`: công bố `LHP_2627_K1_001` và `LHP_2627_K1_003` | 6 |
| 4 | `SV230033`: đổi mật khẩu lần đầu, kết quả học tập (môn không đạt), gửi phúc khảo | 7 |
| 5 | `pdt`: **SV không đạt / cấm thi** → **Cấm thi kỳ này** → **Xuất Excel** | 11.1–11.3 |
| 6 | `GV01`: Lớp cố vấn KTPM19 | 10.1 |

---

## 5. Câu hỏi hội đồng hay hỏi

| Câu hỏi | Gợi ý trả lời |
|---|---|
| Hệ thống có những tác nhân nào? | 5 quyền đăng nhập: Quản trị, Phòng Đào tạo, Giảng viên, Sinh viên, Lãnh đạo. Thêm 2 vai trò kế thừa Giảng viên: Trưởng khoa, Cố vấn học tập |
| Sao Trưởng khoa / Cố vấn không có tài khoản riêng? | Họ vẫn là giảng viên, vẫn dạy và nhập điểm. Hệ thống suy ra vai trò từ `Khoa.MaTruongKhoa` và `LopHanhChinh.MaGVCoVan`. Bổ nhiệm người khác thì quyền tự đổi theo, không phải tạo hay xóa tài khoản |
| Làm sao giảng viên không sửa được điểm sau khi gửi? | Mỗi bảng điểm có trạng thái; server chỉ cho sửa khi "Đang nhập", không chỉ ẩn nút trên giao diện. Muốn sửa phải được Trưởng khoa / Phòng Đào tạo trả lại hoặc mở lại, kèm lý do. Mọi thay đổi điểm ghi vào lịch sử sửa điểm |
| Cấm thi tính thế nào? | Vắng quá 20% số buổi học của lớp (số buổi khai báo theo lớp, mặc định số tín chỉ × 5). Khi gửi duyệt, sinh viên cấm thi tự nhận điểm thi 0 và có ghi lịch sử. Ngưỡng 20% chỉnh được trong `Web.config` (`QuyChe:TyLeVangToiDa`) |
| Cảnh báo học vụ dựa vào đâu? | Điều 11 Thông tư 08/2021/TT-BGDĐT. Xét theo học kỳ: tín chỉ không đạt quá 50% hoặc nợ quá 24 tín chỉ; ĐTB học kỳ dưới 0,8 (học kỳ đầu) / 1,0; ĐTB tích lũy dưới 1,2 / 1,4 / 1,6 / 1,8 theo năm học |
| Điểm tổng kết làm tròn thế nào? | Theo tỷ lệ TX1 / TX2 / Thi của từng môn (tổng phải bằng 100), làm tròn 1 chữ số. Quy đổi điểm chữ và thang 4 theo quy chế tín chỉ |
| Sinh viên phúc khảo quá hạn thì sao? | Hệ thống chặn: học phần không còn trong danh sách, gửi thẳng request thì báo "đã hết hạn phúc khảo (15 ngày kể từ ngày công bố)". Mỗi học phần chỉ một đơn còn hiệu lực; sinh viên bị cấm thi không gửi được |
| Nhập Excel sai một dòng thì sao? | Không lưu dòng nào, báo lỗi từng dòng (bước 4.5). Ô trống giữ nguyên điểm cũ, không ghi đè bằng 0 |
| Sao nhập Excel không thêm sinh viên vào lớp được? | Danh sách lớp do Phòng Đào tạo quản lý (kiểm tra sĩ số, trùng lịch). Giảng viên chỉ chịu trách nhiệm điểm |
| Mật khẩu lưu thế nào? | PBKDF2 100.000 vòng, salt riêng; khóa 5 phút sau 5 lần sai; sinh viên mới và tài khoản được đặt lại phải đổi mật khẩu |
| Chống tấn công web ra sao? | Phân quyền ở server cho mọi action, kể cả JSON; chống CSRF bằng AntiForgeryToken; chống XSS; kiểm tra nội dung ảnh upload; đổi Session ID sau đăng nhập; cookie HttpOnly; header bảo mật |
| Hệ thống còn hạn chế gì? | Chưa điểm danh từng buổi (giảng viên nhập tổng số buổi vắng); chưa đổi được vai trò của tài khoản đã có; bộ đếm đăng nhập sai nằm trong bộ nhớ, mất khi khởi động lại ứng dụng |

---

## 6. Xử lý sự cố

| Hiện tượng | Cách xử lý |
|---|---|
| Lỗi kết nối CSDL ngay khi mở trang | Kiểm tra dịch vụ SQL Server (SQLEXPRESS) đang chạy; sửa `data source=` trong `Web.config` nếu instance khác `.\SQLEXPRESS` |
| Lỗi kiểu "Invalid column name 'TrangThaiBangDiem'" hoặc thiếu bảng `Khoa` | Chưa chạy `QuanLiSinhVien_SOVIA_v2_TacNhan.sql` |
| Quên mật khẩu sinh viên vừa đổi | `admin` → Tài khoản → lọc Sinh viên → **Đặt lại mật khẩu**; hoặc tạo lại CSDL (mục 1.2) |
| "Tài khoản tạm bị khóa do đăng nhập sai nhiều lần" | Chờ 5 phút, hoặc dừng rồi chạy lại ứng dụng (bộ đếm nằm trong bộ nhớ) |
| Sinh viên không thấy học phần trong ô phúc khảo | Học phần chưa công bố, đã quá 15 ngày, sinh viên bị cấm thi, hoặc đã gửi đơn cho học phần đó |
| Không thấy nút **Xếp lớp tự động** | Không còn sinh viên nào chưa có lớp. Khi thêm sinh viên, phải gõ khóa đúng `K19 (2024-2028)` và ngành đúng tên lớp hành chính thì mới ghép được |
| Trưởng khoa không thấy bảng điểm chờ duyệt | Bảng điểm thuộc môn của khoa khác, hoặc đang xem học kỳ khác (đổi năm học / học kỳ ở bộ lọc) |
| Build lỗi thiếu gói | Chuột phải Solution → **Restore NuGet Packages** rồi build lại |

---

## 7. Checklist trước giờ demo

- [ ] Tạo lại CSDL bằng 2 script (mục 1.2). Câu kiểm tra trả về 1000.
- [ ] Rebuild Solution, chạy Ctrl + F5, đăng nhập thử `admin`.
- [ ] Mở sẵn 3 cửa sổ trình duyệt (mục 1.4), phóng to chữ.
- [ ] Thư mục `demo/` có 2 tệp Excel; biết đường dẫn để chọn nhanh.
- [ ] SSMS mở sẵn câu truy vấn xem mật khẩu (bước 14).
- [ ] Chuẩn bị tệp `.txt` đổi tên `.jpg` nếu định demo upload ảnh.
- [ ] Tắt thông báo hệ thống, sạc pin, thử máy chiếu.
- [ ] Không thử khóa đăng nhập bằng tài khoản sẽ dùng trong kịch bản (`admin`, `pdt`, `GV01`, `GV04`, `GV08`, `SV230033`, `lanhdao`).
- [ ] Nếu vừa sinh lại dữ liệu mẫu, chạy thử kịch bản một lượt để biết các con số mới (các số ghi "lúc chạy thử").
- [ ] Demo thử xong thì tạo lại CSDL trước giờ demo chính thức.

---

## Phụ lục – Kết quả chạy thử

Kịch bản mục 3 đã chạy trọn vẹn tối 07/12/2026 trên bản chạy thử: CSDL tạo mới đúng như mục 1.2 (`QuanLiSinhVien_SOVIA.sql` bản dữ liệu mẫu sinh lại lúc 22:38, rồi `QuanLiSinhVien_SOVIA_v2_TacNhan.sql` bản sửa lúc 22:49), SQL Server LocalDB, IIS Express, mã nguồn đã có trang báo lỗi 403/404 (lần chạy này chưa có trang "Không tìm thấy trang" cho đường dẫn sai; phần đó kiểm tra riêng lúc 23:25, kèm bộ kiểm thử phân quyền 125/125). Lần chạy cuối lúc 23:01. Ở cả 14 bước, mọi thao tác cho đúng thông báo ghi trong file; các thao tác phải bị chặn đều bị chặn và hiện trang "Không có quyền truy cập".

4 lớp minh họa `LHP_2627_K1_001..004` và 2 đơn phúc khảo mẫu do script v2 tạo, nên số liệu của 4 lớp này và mọi thông báo không đổi khi sinh lại dữ liệu mẫu. Các số ghi "lúc chạy thử" (tổng số lớp, tiến độ bảng điểm, chỉ số tích lũy của SV230033 và SV240001, số sinh viên nợ môn / bị cảnh báo của lớp KTPM19) lấy từ dữ liệu mẫu, nên sẽ đổi nếu sinh lại dữ liệu.
