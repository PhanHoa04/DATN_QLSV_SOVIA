# 📋 TÀI LIỆU DỮ LIỆU MẪU HỆ THỐNG QUẢN LÝ ĐÀO TẠO - ĐẠI HỌC SOVIA

Tài liệu này ghi chú chi tiết toàn bộ dữ liệu mẫu (Mock Data) đã được khởi tạo tự động trong cơ sở dữ liệu **`QuanLiSinhVien_SOVIA`** (SQL Server). Dữ liệu này được thiết kế theo tỷ lệ thực tế, hỗ trợ tối đa cho việc kiểm thử, chạy thử nghiệm và báo cáo bảo vệ đồ án tốt nghiệp.

---

## 1. 📊 Tổng quan số lượng dữ liệu

| STT | Bảng dữ liệu (Table) | Số lượng bản ghi | Mục đích / Ý nghĩa |
| :-: | :--- | :-: | :--- |
| 1 | **Sinh viên** (`Sinhvien`) | **1.000** | Dữ liệu sinh viên đầy đủ thông tin cá nhân, phân bố qua 4 khóa học |
| 2 | **Giảng viên** (`GiangVien`) | **20** | Thầy cô phụ trách các bộ môn thuộc khoa CNTT |
| 3 | **Tài khoản** (`TaiKhoan`) | **21** | 1 tài khoản Quản trị viên (`Admin`) + 20 tài khoản Giảng viên |
| 4 | **Môn học** (`Monhoc`) | **12** | Các môn học cơ sở ngành và chuyên ngành CNTT |
| 5 | **Lớp học phần** (`LopHP`) | **40** | Lớp học phần mở trong các kỳ học, phân công giảng viên |
| 6 | **Bảng điểm & Ghi danh** (`ChiTietLopHP`) | **2.000** | Lượt sinh viên đăng ký học phần kèm điểm TX1, TX2, Thi, Tổng kết |

---

## 2. 🔑 Danh sách tài khoản đăng nhập (Credentials)

Tất cả mật khẩu mặc định đều là: **`123456`** (được mã hóa SHA-256 trong CSDL).

### A. Tài khoản Quản trị viên (Admin)
- **Tên đăng nhập**: `admin`
- **Mật khẩu**: `123456`
- **Quyền hạn**: Quản lý toàn bộ sinh viên, giảng viên, môn học, lớp học phần, xuất/nhập Excel và xem Dashboard tổng quan.

### B. Tài khoản Giảng viên mẫu
| Tên đăng nhập | Mật khẩu | Giảng viên | Chuyên ngành | Học vị |
| :--- | :---: | :--- | :--- | :--- |
| `GV01` | `123456` | PGS. TS. Nguyễn Văn An | Công nghệ phần mềm | Phó Giáo sư / Tiến sĩ |
| `GV02` | `123456` | TS. Trần Thị Mai | Hệ thống thông tin | Tiến sĩ |
| `GV03` | `123456` | GS. TS. Lê Hoàng Long | Trí tuệ nhân tạo | Giáo sư / Tiến sĩ |
| `GV04` | `123456` | ThS. Phạm Thu Hà | Mạng máy tính | Thạc sĩ |
| `GV05` | `123456` | PGS. TS. Vũ Quốc Cường | Khoa học máy tính | Phó Giáo sư / Tiến sĩ |
| *(và các tài khoản từ `GV06` đến `GV20`)* | `123456` | ... | ... | ... |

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
- 🟢 **Đang học**: **755** sinh viên (~75.5%)
- 🎓 **Tốt nghiệp**: **175** sinh viên (~17.5% - tập trung ở khóa K16)
- 🟡 **Bảo lưu**: **63** sinh viên (~6.3%)
- 🔴 **Đình chỉ**: **7** sinh viên (~0.7%)

### D. Thông tin liên hệ sinh viên
- **Email**: Định dạng chuẩn trường `sv<masv>@sovia.edu.vn` (ví dụ: `sv210001@sovia.edu.vn`).
- **Số điện thoại**: Định dạng 10 chữ số đầu số di động Việt Nam (`09xxxxxxxx`).
- **Họ và tên**: Kết hợp tự nhiên giữa các Họ phổ biến (*Nguyễn, Trần, Lê, Phạm, Hoàng, Vũ, Đặng, Bùi, Đỗ,...*) và Tên tiếng Việt phân biệt Nam/Nữ chuẩn mực.

---

## 4. 📚 Danh mục 12 Môn học (`Monhoc`)

| Mã MH | Tên môn học | Số tín chỉ | Tỷ lệ TX1 | Tỷ lệ TX2 | Tỷ lệ Thi |
| :---: | :--- | :-: | :-: | :-: | :-: |
| `IT101` | Lập trình C/C++ | 3 | 20% | 20% | 60% |
| `IT102` | Cấu trúc dữ liệu và giải thuật | 3 | 20% | 20% | 60% |
| `IT103` | Cơ sở dữ liệu | 3 | 20% | 20% | 60% |
| `IT104` | Lập trình Web ASP.NET MVC | 3 | 20% | 20% | 60% |
| `IT105` | Mạng máy tính | 3 | 20% | 20% | 60% |
| `IT106` | Kỹ thuật phần mềm | 3 | 20% | 20% | 60% |
| `IT107` | Trí tuệ nhân tạo | 3 | 20% | 20% | 60% |
| `IT108` | An toàn và bảo mật hệ thống | 3 | 20% | 20% | 60% |
| `IT109` | Lập trình hướng đối tượng với Java | 3 | 20% | 20% | 60% |
| `IT110` | Điện toán đám mây | 3 | 20% | 20% | 60% |
| `IT111` | Khai phá dữ liệu & Học máy | 3 | 20% | 20% | 60% |
| `IT112` | Phát triển ứng dụng di động | 3 | 20% | 20% | 60% |

---

## 5. 👥 Lớp học phần & Điểm số (`LopHP` & `ChiTietLopHP`)

- **Tổng số Lớp học phần**: **40 lớp** (mã dạng `LHP_<MaMH>_01`, `LHP_<MaMH>_02`,...).
- **Quy mô mỗi lớp**: Sĩ số tối đa 60 sinh viên; thực tế mỗi lớp đã được xếp **50 sinh viên**.
- **Tổng số lượt ghi danh**: **2.000 bản ghi điểm**.
- **Quy tắc tính điểm**:
  $$\text{Điểm Tổng Kết} = \text{DiemTX1} \times 0.2 + \text{DiemTX2} \times 0.2 + \text{DiemThi} \times 0.6$$
- Dải điểm được rải tự nhiên (từ 5.0 đến 9.8) phản ánh năng lực học tập thực tế của sinh viên.

---

## 6. 💡 Hướng dẫn kịch bản Demo khi báo cáo Đồ án

Khi trình bày đồ án với thầy cô, bạn có thể thực hiện theo các bước sau:
1. **Đăng nhập**: Dùng tài khoản `admin` / `123456` để đăng nhập vào trang chủ **Đại học SOVIA**.
2. **Trang Tổng quan (Dashboard)**:
   - Chỉ cho thầy cô thấy 3 Card thống kê nhanh: **1.000 Sinh viên**, **20 Giảng viên**, **40 Lớp học phần**.
   - Xem biểu đồ tròn phân bố trạng thái học tập (Đang học, Tốt nghiệp, Bảo lưu, Đình chỉ).
   - Xem biểu đồ cột thống kê sinh viên theo 6 chuyên ngành đào tạo.
   - Chọn bộ lọc theo ngành để biểu đồ cập nhật động qua Ajax (`GetThongKeKhoa`).
3. **Quản lý Lớp học phần**:
   - Xem 40 lớp học phần, lọc theo năm học hoặc học kỳ.
   - Bấm xem chi tiết 1 lớp học phần bất kỳ để xem danh sách 50 sinh viên cùng bảng điểm đầy đủ.
4. **Quản lý Sinh viên & Giảng viên**:
   - Thử nghiệm chức năng tìm kiếm sinh viên theo tên hoặc MSSV.
   - Thử chức năng phân trang (Pagination) với 1.000 sinh viên mượt mà.
   - Thử chức năng **Xuất Excel** và **Nhập Excel** danh sách sinh viên.
