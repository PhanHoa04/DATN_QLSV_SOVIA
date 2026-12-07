# 📋 TÀI LIỆU DỮ LIỆU MẪU HỆ THỐNG QUẢN LÝ ĐÀO TẠO - ĐẠI HỌC SOVIA

Tài liệu này ghi chú chi tiết toàn bộ dữ liệu mẫu (Mock Data) đã được khởi tạo tự động trong cơ sở dữ liệu **`QuanLiSinhVien_SOVIA`** (SQL Server). Dữ liệu này được thiết kế theo tỷ lệ thực tế, hỗ trợ tối đa cho việc kiểm thử, chạy thử nghiệm và báo cáo bảo vệ đồ án tốt nghiệp.

Tạo CSDL mới: chạy `QuanLiSinhVien_SOVIA.sql`, sau đó chạy `QuanLiSinhVien_SOVIA_v2_TacNhan.sql`.

---

## 1. 📊 Tổng quan số lượng dữ liệu

| STT | Bảng dữ liệu (Table) | Số lượng bản ghi | Mục đích / Ý nghĩa |
| :-: | :--- | :-: | :--- |
| 1 | **Sinh viên** (`Sinhvien`) | **1.000** | Dữ liệu sinh viên đầy đủ thông tin cá nhân, phân bố qua 4 khóa học |
| 2 | **Giảng viên** (`GiangVien`) | **20** | Thầy cô thuộc 3 khoa: Công nghệ phần mềm, Khoa học máy tính, Mạng máy tính và An toàn thông tin |
| 3 | **Tài khoản** (`TaiKhoan`) | **21** | 1 tài khoản Quản trị viên (`admin`) + 20 tài khoản Giảng viên |
| 4 | **Môn học** (`Monhoc`) | **12** | Các môn học cơ sở ngành và chuyên ngành CNTT |
| 5 | **Lớp học phần** (`LopHP`) | **218** | Lớp học phần năm học 2023-2024 đến 2026-2027 (Kỳ 1, Kỳ 2, Kỳ Hè, Kỳ Xuân), phân công giảng viên |
| 6 | **Bảng điểm & Ghi danh** (`ChiTietLopHP`) | **8.958** | Lượt sinh viên đăng ký học phần kèm điểm TX1, TX2, Thi, Tổng kết, số buổi vắng |

Sau khi chạy thêm `QuanLiSinhVien_SOVIA_v2_TacNhan.sql` (chi tiết ở mục 6):

| Dữ liệu | Số lượng |
| :--- | :-: |
| Khoa (có Trưởng khoa) | 3 |
| Lớp hành chính (có cố vấn học tập) | 24 |
| Tài khoản | 1.023 (thêm `pdt`, `lanhdao` và 1.000 tài khoản sinh viên) |
| Lớp học phần | 222 (thêm 4 lớp minh họa `LHP_2627_K1_001` đến `_004`) |
| Bảng điểm & Ghi danh | 9.078 (thêm 120 lượt) |
| Đơn phúc khảo | 2 |
| Lịch sử sửa điểm | 91 |
| Nhật ký hệ thống | 9 |

---

## 2. 🔑 Danh sách tài khoản đăng nhập (Credentials)

Mật khẩu trong dữ liệu mẫu lưu bằng SHA-256; hệ thống tự nâng cấp lên PBKDF2 ở lần đăng nhập đầu tiên.

| Vai trò | Tên đăng nhập | Mật khẩu | Ghi chú |
| :--- | :--- | :---: | :--- |
| Quản trị hệ thống | `admin` | `123456` | Tài khoản & phân quyền, khoa, nhật ký hệ thống, lịch sử sửa điểm |
| Phòng Đào tạo | `pdt` | `123456` | Có sau khi chạy v2. Quản lý sinh viên, lớp, môn, lớp học phần; công bố điểm, phúc khảo |
| Lãnh đạo (chỉ xem) | `lanhdao` | `123456` | Có sau khi chạy v2 |
| Giảng viên, cố vấn lớp KTPM19 | `GV01` | `1` | PGS. TS. Nguyễn Văn An (khoa CNPM) |
| Giảng viên | `GV02` đến `GV20` | `123456` | `GV17` đến `GV20` không làm cố vấn (chỉ có menu Giảng dạy) |
| Trưởng khoa CNPM / KHMT / MMT | `GV08` / `GV03` / `GV10` | `123456` | Là giảng viên được gán ở danh mục Khoa, không phải tài khoản riêng |
| Sinh viên | mã sinh viên, ví dụ `SV230033` | mã sinh viên | Có sau khi chạy v2, bắt buộc đổi mật khẩu ở lần đăng nhập đầu |

---

## 3. 🎓 Cơ cấu 1.000 Sinh viên (`Sinhvien`)

### A. Quy tắc đặt Mã sinh viên (MSSV)
Mã sinh viên được sinh chuẩn theo năm nhập học:
- **Khóa K16 (2021-2025)**: `SV210001` ➜ `SV210250` (250 sinh viên)
- **Khóa K17 (2022-2026)**: `SV220001` ➜ `SV220250` (250 sinh viên)
- **Khóa K18 (2023-2027)**: `SV230001` ➜ `SV230250` (250 sinh viên)
- **Khóa K19 (2024-2028)**: `SV240001` ➜ `SV240250` (250 sinh viên)

### B. Phân bổ theo 6 Chuyên ngành
| Chuyên ngành đào tạo | Số lượng sinh viên | Tỷ lệ (%) |
| :--- | :-: | :-: |
| **Công nghệ thông tin** | 166 | ~16.6% |
| **Kỹ thuật phần mềm** | 167 | ~16.7% |
| **Khoa học máy tính** | 167 | ~16.7% |
| **Hệ thống thông tin** | 167 | ~16.7% |
| **An toàn thông tin** | 167 | ~16.7% |
| **Mạng máy tính & Truyền thông** | 166 | ~16.6% |
| **TỔNG CỘNG** | **1.000** | **100%** |

### C. Phân bổ theo Trạng thái học tập
*(Tỷ lệ được thiết kế sát thực tế để vẽ biểu đồ tròn trên trang Tổng quan rất đẹp mắt)*:
- 🟢 **Đang học**: **509** sinh viên (~50.9%), gồm gần hết K18, K19 và 39 SV K16/K17 chậm tiến độ (còn nợ học phần)
- 🎓 **Đã tốt nghiệp**: **442** sinh viên (~44.2%, K16: 228, K17: 214)
- 🟡 **Bảo lưu**: **41** sinh viên (~4.1%)
- 🔴 **Đình chỉ**: **8** sinh viên (~0.8%)

Kết quả học tập tính đúng như trang Kết quả học tập của hệ thống (lấy lần học tốt nhất của mỗi môn, chỉ tính bảng điểm đã công bố):
- SV đã tốt nghiệp: không còn học phần nợ, điểm TB tích lũy từ 2,0 trở lên, không bị cảnh báo học vụ (môn trượt đã học lại ở Kỳ Hè).
- SV đang học: 70 SV bị cảnh báo học vụ và 110 SV còn học phần nợ. Mỗi lớp hành chính K18, K19 có 3 đến 6 SV bị cảnh báo và 4 đến 9 SV nợ học phần, nên trang Cố vấn học tập lớp nào cũng có dữ liệu để lọc.
- SV bảo lưu / đình chỉ chỉ có điểm đến kỳ họ dừng học.

### D. Thông tin liên hệ sinh viên
- **Email**: Định dạng chuẩn trường `sv<masv>@sovia.edu.vn` (ví dụ: `sv210001@sovia.edu.vn`).
- **Số điện thoại**: Định dạng 10 chữ số đầu số di động Việt Nam (`09xxxxxxxx`).
- **Họ và tên**: Kết hợp tự nhiên giữa các Họ phổ biến (*Nguyễn, Trần, Lê, Phạm, Hoàng, Vũ, Đặng, Bùi, Đỗ,...*) và Tên tiếng Việt phân biệt Nam/Nữ chuẩn mực.

---

## 4. 📚 Danh mục 12 Môn học (`Monhoc`)

| Mã MH | Tên môn học | Số tín chỉ | Tỷ lệ TX1 | Tỷ lệ TX2 | Tỷ lệ Thi |
| :---: | :--- | :-: | :-: | :-: | :-: |
| `IT101` | Lập trình C/C++ | 3 | 20% | 20% | 60% |
| `IT102` | Cấu trúc dữ liệu và giải thuật | 4 | 15% | 15% | 70% |
| `IT103` | Cơ sở dữ liệu | 3 | 20% | 20% | 60% |
| `IT104` | Lập trình Web ASP.NET MVC | 3 | 20% | 20% | 60% |
| `IT105` | Mạng máy tính | 3 | 20% | 20% | 60% |
| `IT106` | Kỹ thuật phần mềm | 3 | 20% | 20% | 60% |
| `IT107` | Trí tuệ nhân tạo | 3 | 10% | 20% | 70% |
| `IT108` | An toàn và bảo mật hệ thống | 2 | 30% | 30% | 40% |
| `IT109` | Lập trình hướng đối tượng với Java | 4 | 15% | 15% | 70% |
| `IT110` | Điện toán đám mây | 2 | 20% | 30% | 50% |
| `IT111` | Khai phá dữ liệu & Học máy | 3 | 10% | 20% | 70% |
| `IT112` | Phát triển ứng dụng di động | 3 | 30% | 30% | 40% |

**Chương trình theo kỳ của mỗi khóa:** kỳ 1 IT101 · kỳ 2 IT102, IT109 · kỳ 3 IT108, IT110 · kỳ 4 IT107, IT112 · kỳ 5 IT103, IT106 · kỳ 6 IT111 · kỳ 7 IT104, IT105.

Khoa quản lý môn: KHMT có IT101, IT102, IT103, IT107, IT111; CNPM có IT104, IT106, IT109, IT112; MMT có IT105, IT108, IT110.

---

## 5. 👥 Lớp học phần & Điểm số (`LopHP` & `ChiTietLopHP`)

- **Tổng số Lớp học phần**: **218 lớp**, mã dạng `LHP_<yy><YY>_<K1|K2|KH|KX>_<nnn>` (ví dụ `LHP_2526_K2_007`), năm học 2023-2024 đến 2026-2027.
- **Mốc "hôm nay"**: Kỳ 1 năm 2026-2027.

| Nhóm lớp | Số lớp | Trạng thái lớp / bảng điểm | Điểm |
| :--- | :-: | :--- | :--- |
| Các kỳ đã qua (Kỳ 1, Kỳ 2 năm 2023-2024 đến 2025-2026) | 153 | Đã khóa / Đã công bố | Đầy đủ |
| `LHP_2526_K2_001` (GV20), `LHP_2526_K2_002` (GV12) | 2 | Mở đăng ký / Đang nhập, **quá hạn nộp điểm** | Đủ điểm nhưng giảng viên chưa gửi duyệt. Hiện ở thẻ "Lớp quá hạn nhập điểm" của Phòng Đào tạo và dòng cảnh báo trên trang Lớp học phần |
| Kỳ Hè (học lại môn bị F) | 30 | Đã khóa / Đã công bố | Đầy đủ |
| **Kỳ 1 năm 2026-2027 (đang học)** | 16 (`_005` đến `_020`) | Mở đăng ký / Đang nhập | Có TX1 (một nửa số lớp có cả TX2), **chưa có điểm thi** |
| Kỳ Xuân 2026-2027 (đăng ký học lại) | 12 | Mở đăng ký / Đang nhập | Chưa có điểm |
| Kỳ 2 năm 2026-2027 (K19 học IT111) | 5 | Mở đăng ký / Đang nhập | Chưa có điểm |

- `LHP_2627_K1_001..004` để trống cho script v2 (4 lớp minh họa quy trình duyệt điểm). Lớp Kỳ 1 2026-2027 của dữ liệu chính không dùng các khung giờ Thứ 2 Sáng, Thứ 4 Sáng, Thứ 5 Sáng, Thứ 6 Chiều của 4 lớp này.
- Mọi lớp đều đã có giảng viên. Lớp "chưa phân công" được Phòng Đào tạo tạo ngay khi demo, rồi Trưởng khoa phân công.
- **Sĩ số tối đa** 30 đến 55 tùy lớp; lớp học Sáng/Chiều/Tối, Thứ 2 đến Chủ nhật; không SV nào hay GV nào bị trùng lịch trong cùng kỳ.
- **Số lớp của mỗi SV đang học** (tính cả lớp học lại, lớp đang học, lớp đã đăng ký và 4 lớp của v2): K18 có 12 đến 18 lớp, K19 có 10 đến 13 lớp, đủ để xem bảng điểm và GPA theo kỳ. K16 chỉ có dữ liệu từ năm 2023-2024 nên ít lớp hơn.
- **Phân bố kết quả** (7.773 lượt đã có điểm tổng kết): A ~12%, B/B+ ~38%, C/C+ ~34%, D/D+ ~11%, F ~3,6%, cấm thi ~1,5% (115 lượt). Còn 1.185 lượt chưa có điểm (lớp đang học, lớp mới mở).
- **Cấm thi**: số buổi học của lớp = số tín chỉ × 5 (2 TC: 10 buổi, 3 TC: 15 buổi, 4 TC: 20 buổi). Vắng quá 20% số buổi thì bị cấm thi: điểm thi 0, tổng kết tính với điểm thi 0, điểm chữ F. Ở lớp chưa gửi duyệt, điểm thi của SV cấm thi còn trống; hệ thống tự ghi 0 khi giảng viên gửi duyệt.
- **Quy tắc tính điểm** (theo tỷ lệ của từng môn, làm tròn 1 chữ số thập phân, 0,05 làm tròn lên):
  $$\text{Điểm Tổng Kết} = \frac{\text{DiemTX1} \times \text{TyLeTX1} + \text{DiemTX2} \times \text{TyLeTX2} + \text{DiemThi} \times \text{TyLeThi}}{100}$$
- Dữ liệu sinh bằng bộ sinh ngẫu nhiên có seed cố định: chạy lại cho đúng cùng kết quả.

---

## 6. 🧩 Dữ liệu do script v2 (`QuanLiSinhVien_SOVIA_v2_TacNhan.sql`) thêm

- **3 khoa**: CNPM (Trưởng khoa GV08), KHMT (GV03), MMT (GV10). **24 lớp hành chính** khóa K16 đến K19, mỗi lớp có cố vấn học tập (ví dụ KTPM19: GV01). 13 giảng viên làm cố vấn. Ba Trưởng khoa không kiêm cố vấn, `GV17` đến `GV20` cũng cố ý không làm cố vấn để có tài khoản giảng viên thuần khi demo.
- **4 lớp minh họa** học kỳ 1 năm 2026-2027, mỗi lớp 30 SV, 15 buổi học:

| Lớp | Môn | Giảng viên | Bảng điểm |
| :--- | :--- | :--- | :--- |
| `LHP_2627_K1_001` | IT106 Kỹ thuật phần mềm | GV01 | Đang nhập: có TX1, TX2, chưa có điểm thi; SV240025, SV240048 bị cấm thi |
| `LHP_2627_K1_002` | IT104 Lập trình Web ASP.NET MVC | GV11 | Chờ duyệt (gửi 05/12/2026 16:45) |
| `LHP_2627_K1_003` | IT105 Mạng máy tính | GV04 | Đã duyệt (GV10 duyệt 03/12/2026) |
| `LHP_2627_K1_004` | IT103 Cơ sở dữ liệu | GV09 | Đã công bố 04/12/2026; SV240001 không đạt |

- **Phúc khảo**: đơn #1 của SV240007 "Chờ tiếp nhận", đơn #2 của SV240002 "Đã chuyển GV" (GV09), cùng lớp `LHP_2627_K1_004`. Đơn "Đã có kết quả" và "Từ chối" sinh ra khi demo (Phòng Đào tạo từ chối đơn #1, giảng viên chấm lại đơn mới).
- **Lớp cũ đã khóa**: bảng điểm chuyển sang "Đã công bố" với ngày tính theo ngày kết thúc học kỳ (Kỳ 1: 31/12, Kỳ Xuân: cuối tháng 2, Kỳ 2: 30/06, Kỳ Hè: 31/08). Giảng viên gửi sau 7 ngày, Trưởng khoa của khoa quản lý môn duyệt sau 10 ngày, Phòng Đào tạo công bố sau 14 ngày. Vì vậy các lớp cũ đã hết hạn phúc khảo 15 ngày; chỉ lớp `LHP_2627_K1_004` còn hạn.
- **Lịch sử sửa điểm** (91 dòng) cho 3 lớp đã gửi duyệt `LHP_2627_K1_002..004`: giảng viên nhập điểm thi từ Excel, hệ thống ghi điểm thi 0 cho SV cấm thi lúc gửi duyệt, GV11 sửa tay điểm thi của SV230083 (4.5 thành 4.8). Lớp `LHP_2627_K1_001` chưa có dòng nào; lịch sử của lớp này sinh ra khi demo nhập điểm.
- Trang chi tiết bảng điểm lấy mục "Quá trình xử lý bảng điểm" từ nhật ký hệ thống, nên chỉ 4 lớp minh họa có mục này; lớp cũ hiện "Chưa có thao tác nào".

**Các mốc ngày ảnh hưởng tới dữ liệu** (hệ thống dùng ngày thật của máy):
- Hết 19/12/2026: hết hạn phúc khảo lớp `LHP_2627_K1_004`.
- Từ 01/01/2027: học kỳ hiện tại chuyển sang kỳ sau, các trang mặc định theo học kỳ hiện tại sẽ đổi.
- Từ 31/01/2027: các lớp Kỳ 1 năm 2026-2027 còn "Đang nhập" bị tính là quá hạn nộp điểm.

---

## 7. 💡 Gợi ý dùng dữ liệu khi demo

Kịch bản chi tiết từng bước, kèm kết quả đúng của từng thao tác: [HUONG_DAN_DEMO_SOVIA.md](HUONG_DAN_DEMO_SOVIA.md). Một số điểm dữ liệu hay dùng:
1. **Phòng Đào tạo** (`pdt`), trang Tổng quan: thẻ việc cần xử lý gồm 1 bảng điểm chờ công bố, 1 phúc khảo chờ tiếp nhận, 2 lớp quá hạn nhập điểm, 0 lớp chưa phân công; 38 lớp học phần đang mở; tiến độ bảng điểm: Đang nhập 36, Chờ duyệt 1, Đã duyệt 1, Đã công bố 184.
2. **Bảng điểm lớp cũ** có đủ điểm D, F và cấm thi, ví dụ `LHP_2526_KH_001`.
3. **Giảng viên nhập điểm**: `GV01` dạy `LHP_2627_K1_001` (đang nhập) và `LHP_2627_K1_013` (IT103, chưa có điểm thi); `GV02` dạy `LHP_2627_K1_014` (chưa có TX2 và điểm thi).
4. **Cố vấn học tập**: `GV01`, lớp KTPM19, có SV nợ học phần và SV bị cảnh báo học vụ.
5. **Lịch sử sửa điểm**: lọc lớp `LHP_2627_K1_002` để thấy đủ ba loại: nhập từ Excel, sửa trên web, cấm thi.
