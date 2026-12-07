<!-- Chuyển đổi tự động từ "ĐỒ ÁN Báo Cáo.docx" (giữ nguyên nội dung, thứ tự, bảng biểu và hình ảnh). -->

<div align="center">

**BỘ CÔNG THƯƠNG**

**ĐẠI HỌC CÔNG NGHIỆP HÀ NỘI**

––––––––––––––––––––––––––

![Logo Trường CNTT&TT – Đại học Công nghiệp Hà Nội (HaUI)](images/image1.png)

**ĐỒ ÁN TỐT NGHIỆP ĐẠI HỌC**

**NGÀNH CÔNG NGHỆ THÔNG TIN**

**XÂY DỰNG ỨNG DỤNG WEB QUẢN LÝ SINH VIÊN TRƯỜNG ĐẠI HỌC SOVIA**

**Giảng viên hướng dẫn: ThS. Vũ Thị Dương**

**Sinh viên thực hiện: Phan Văn Hòa**

**Mã sinh viên: 2022603088**

**Lớp: 2022DHCNTT03**

**Khóa: 17**

**Hà Nội, 2026**

</div>

---

# LỜI CẢM ƠN

Trong suốt quá trình học tập và rèn luyện tại Trường Đại học Công nghiệp Hà Nội, em đã nhận được sự quan tâm, giảng dạy và chỉ bảo tận tình của các thầy cô giáo. Em xin gửi lời cảm ơn sâu sắc đến Ban Giám hiệu nhà trường cùng toàn thể quý thầy cô Trường Công nghệ Thông tin và Truyền thông đã truyền đạt cho em những kiến thức chuyên môn quý báu, tạo nền tảng vững chắc cho em trong suốt thời gian qua.

Đặc biệt, em xin bày tỏ lòng biết ơn sâu sắc đến ThS.Vũ Thị Dương. Cô đã dành nhiều thời gian quý báu để trực tiếp hướng dẫn, định hướng và tận tình giúp đỡ em tháo gỡ những khó khăn trong suốt quá trình nghiên cứu, phát triển và hoàn thiện đồ án tốt nghiệp xây dựng ứng dụng web quản lý sinh viên trường đại học SOVIA.

Dù đã nỗ lực hết mình để hoàn thành đồ án, nhưng do những hạn chế về mặt thời gian cũng như kinh nghiệm thực tiễn, sản phẩm và bản báo cáo chắc chắn không tránh khỏi những thiếu sót. Em rất mong nhận được sự quan tâm, đánh giá và những lời góp ý quý báu từ hội đồng bảo vệ và quý thầy cô để đồ án được hoàn thiện hơn, đồng thời giúp em tích lũy thêm kinh nghiệm phục vụ cho công việc trong tương lai.

Em xin chân thành cảm ơn.

Sinh viên thực hiện

Phan Văn Hòa

---

# MỤC LỤC

- [LỜI CẢM ƠN](#lời-cảm-ơn)
- [DANH MỤC VIẾT TẮT](#danh-mục-viết-tắt)
- [DANH MỤC HÌNH ẢNH](#danh-mục-hình-ảnh)
- [DANH MỤC BẢNG BIỂU](#danh-mục-bảng-biểu)
- [MỞ ĐẦU](#mở-đầu)
  - [1. LÍ DO CHỌN ĐỀ TÀI](#1-lí-do-chọn-đề-tài)
  - [2. MỤC ĐÍCH](#2-mục-đích)
  - [3. ĐỐI TƯỢNG VÀ PHẠM VI NGHIÊN CỨU](#3-đối-tượng-và-phạm-vi-nghiên-cứu)
  - [4. BỐ CỤC CỦA BÁO CÁO](#4-bố-cục-của-báo-cáo)
- [CHƯƠNG 1: TỔNG QUAN VỀ DỰ ÁN XÂY DỰNG ỨNG DỤNG WEB QUẢN LÝ SINH VIÊN TRƯỜNG ĐẠI HỌC SOVIA](#chương-1-tổng-quan-về-dự-án-xây-dựng-ứng-dụng-web-quản-lý-sinh-viên-trường-đại-học-sovia)
  - [1.1. GIỚI THIỆU VỀ DỰ ÁN XÂY DỰNG ỨNG DỤNG WEB QUẢN LÝ SINH VIÊN TRƯỜNG ĐẠI HỌC SOVIA](#11-giới-thiệu-về-dự-án-xây-dựng-ứng-dụng-web-quản-lý-sinh-viên-trường-đại-học-sovia)
    - [1.1.1. Giới thiệu chung](#111-giới-thiệu-chung)
    - [1.1.2. Phác thảo dự án](#112-phác-thảo-dự-án)
    - [1.1.3. Mô tả bài toán](#113-mô-tả-bài-toán)
  - [1.2. GIỚI THIỆU VỀ CÔNG NGHỆ, NGÔN NGỮ SỬ DỤNG](#12-giới-thiệu-về-công-nghệ-ngôn-ngữ-sử-dụng)
    - [1.2.1. Nền tảng phát triển phía Server (Backend)](#121-nền-tảng-phát-triển-phía-server-backend)
    - [1.2.2. Quản trị cơ sở dữ liệu và truy xuất dữ liệu](#122-quản-trị-cơ-sở-dữ-liệu-và-truy-xuất-dữ-liệu)
    - [1.2.3. Nền tảng giao diện và tương tác (Frontend)](#123-nền-tảng-giao-diện-và-tương-tác-frontend)
    - [1.2.4. Các thư viện tiện ích và bảo mật nâng cao](#124-các-thư-viện-tiện-ích-và-bảo-mật-nâng-cao)
- [CHƯƠNG 2: PHÂN TÍCH YÊU CẦU WEBSITE QUẢN LÍ SINH VIÊN CHO TRƯỜNG ĐẠI HỌC SOVIA](#chương-2-phân-tích-yêu-cầu-website-quản-lí-sinh-viên-cho-trường-đại-học-sovia)
  - [2.1. CÁC TÁC NHÂN HỆ THỐNG](#21-các-tác-nhân-hệ-thống)
    - [2.1.1. Quản trị hệ thống](#211-quản-trị-hệ-thống)
    - [2.1.2. Cán bộ Phòng Đào tạo](#212-cán-bộ-phòng-đào-tạo)
    - [2.1.3. Giảng viên](#213-giảng-viên)
    - [2.1.4. Trưởng khoa](#214-trưởng-khoa)
    - [2.1.5. Cố vấn học tập](#215-cố-vấn-học-tập)
    - [2.1.6. Sinh viên](#216-sinh-viên)
    - [2.1.7. Lãnh đạo trường](#217-lãnh-đạo-trường)
  - [2.2. CÁC YÊU CẦU CHỨC NĂNG](#22-các-yêu-cầu-chức-năng)
    - [2.2.1. Giới thiệu về các yêu cầu chức năng hệ thống](#221-giới-thiệu-về-các-yêu-cầu-chức-năng-hệ-thống)
    - [2.2.2. Đặc tả chi tiết các chức năng](#222-đặc-tả-chi-tiết-các-chức-năng)
  - [2.3. YÊU CẦU PHI CHỨC NĂNG](#23-yêu-cầu-phi-chức-năng)
    - [2.3.1. Giao diện người dùng](#231-giao-diện-người-dùng)
    - [2.3.2. Yêu cầu về hiệu năng và vận hành](#232-yêu-cầu-về-hiệu-năng-và-vận-hành)
    - [2.3.3. Yêu cầu về bảo mật và an toàn dữ liệu](#233-yêu-cầu-về-bảo-mật-và-an-toàn-dữ-liệu)
- [CHƯƠNG 3: THIẾT KẾ WEBSITE QUẢN LÍ SINH VIÊN CHO TRƯỜNG ĐẠI HỌC SOVIA](#chương-3-thiết-kế-website-quản-lí-sinh-viên-cho-trường-đại-học-sovia)
  - [3.1. THIẾT KẾ KIẾN TRÚC WEBSITE](#31-thiết-kế-kiến-trúc-website)
  - [3.2. THIẾT KẾ CẤU TRÚC WEBSITE](#32-thiết-kế-cấu-trúc-website)
    - [3.2.1. Chức năng “Đăng nhập”](#321-chức-năng-đăng-nhập)
    - [3.2.2. Chức năng “Quản lí sinh viên”](#322-chức-năng-quản-lí-sinh-viên)
    - [3.2.3. Chức năng “Quản lí môn học”](#323-chức-năng-quản-lí-môn-học)
    - [3.2.4. Chức năng “Quản lí giảng viên”](#324-chức-năng-quản-lí-giảng-viên)
    - [3.2.5. Chức năng “Quản lí lớp học phần”](#325-chức-năng-quản-lí-lớp-học-phần)
    - [3.2.6. Chức năng “Quản lí sinh viên trong lớp học phần”](#326-chức-năng-quản-lí-sinh-viên-trong-lớp-học-phần)
    - [3.2.7. Chức năng “Phân công giảng dạy”](#327-chức-năng-phân-công-giảng-dạy)
    - [3.2.8. Chức năng “Duyệt và công bố bảng điểm”](#328-chức-năng-duyệt-và-công-bố-bảng-điểm)
    - [3.2.9. Chức năng “Phúc khảo”](#329-chức-năng-phúc-khảo)
    - [3.2.10. Chức năng “Tra cứu, theo dõi kết quả học tập”](#3210-chức-năng-tra-cứu-theo-dõi-kết-quả-học-tập)
    - [3.2.11. Chức năng “Báo cáo sinh viên không đạt, bị cấm thi”](#3211-chức-năng-báo-cáo-sinh-viên-không-đạt-bị-cấm-thi)
  - [3.3. THIẾT KẾ DỮ LIỆU](#33-thiết-kế-dữ-liệu)
  - [3.4. THIẾT KẾ GIAO DIỆN NGƯỜI SỬ DỤNG](#34-thiết-kế-giao-diện-người-sử-dụng)
    - [3.4.1. Minh họa màn hình “Đăng nhập”](#341-minh-họa-màn-hình-đăng-nhập)
    - [3.4.2. Minh họa màn hình “Quản lí sinh viên”](#342-minh-họa-màn-hình-quản-lí-sinh-viên)
    - [3.4.3. Minh họa màn hình “Quản lí môn học”](#343-minh-họa-màn-hình-quản-lí-môn-học)
    - [3.4.4. Minh họa màn hình “Quản lí giảng viên”](#344-minh-họa-màn-hình-quản-lí-giảng-viên)
    - [3.4.5. Minh họa màn hình “Quản lí lớp học phần”](#345-minh-họa-màn-hình-quản-lí-lớp-học-phần)
    - [3.4.6. Minh họa màn hình “Quản lí sinh viên trong lớp học phần”](#346-minh-họa-màn-hình-quản-lí-sinh-viên-trong-lớp-học-phần)
- [CHƯƠNG 4: CÀI ĐẶT VÀ KIỂM THỬ WEBSITE QUẢN LÍ SINH VIÊN CHO TRƯỜNG ĐẠI HỌC SOVIA](#chương-4-cài-đặt-và-kiểm-thử-website-quản-lí-sinh-viên-cho-trường-đại-học-sovia)
  - [4.1. CÀI ĐẶT PHẦN MỀM](#41-cài-đặt-phần-mềm)
    - [4.1.1. Môi trường phát triển](#411-môi-trường-phát-triển)
    - [4.1.2. Công nghệ và thư viện sử dụng](#412-công-nghệ-và-thư-viện-sử-dụng)
    - [4.1.3. Cấu hình máy tính đề xuất](#413-cấu-hình-máy-tính-đề-xuất)
    - [4.1.4. Các công cụ hỗ trợ](#414-các-công-cụ-hỗ-trợ)
    - [4.1.5. Cài đặt website](#415-cài-đặt-website)
  - [4.2. KIỂM THỬ PHẦN MỀM](#42-kiểm-thử-phần-mềm)
    - [4.2.1. Kế hoạch kiểm thử](#421-kế-hoạch-kiểm-thử)
    - [4.2.2. Thực hiện kiểm thử](#422-thực-hiện-kiểm-thử)
    - [4.2.3. Kết quả kiểm thử](#423-kết-quả-kiểm-thử)
- [KẾT LUẬN](#kết-luận)
  - [1. Kết quả đạt được](#1-kết-quả-đạt-được)
  - [2. Hướng phát triển](#2-hướng-phát-triển)
- [TÀI LIỆU THAM KHẢO](#tài-liệu-tham-khảo)

---

# DANH MỤC VIẾT TẮT

| **STT** | **Ký hiệu viết tắt** | **Cụm từ đầy đủ / Ý nghĩa tiếng Việt** |
|---|---|---|
| 1 | **AJAX** | Asynchronous JavaScript and XML (Kỹ thuật tải dữ liệu không đồng bộ) |
| 2 | **API** | Application Programming Interface (Giao diện lập trình ứng dụng) |
| 3 | **ASP.NET** | Active Server Pages .NET (Nền tảng phát triển ứng dụng web của Microsoft) |
| 4 | **CSDL** | Cơ sở dữ liệu |
| 5 | **CNTT** | Công nghệ thông tin |
| 6 | **GV** | Giảng viên |
| 7 | **IDE** | Integrated Development Environment (Môi trường phát triển tích hợp) |
| 8 | **LHP** | Lớp học phần |
| 9 | **MH** | Môn học |
| 10 | **MVC** | Model - View - Controller (Mô hình kiến trúc phần mềm) |
| 11 | **ORM** | Object-Relational Mapping (Kỹ thuật ánh xạ dữ liệu quan hệ đối tượng) |
| 12 | **SV** | Sinh viên |
| 13 | **TC** | Test Case (Kịch bản kiểm thử) / Tín chỉ (Trong ngữ cảnh môn học) |
| 14 | **TX** | Thường xuyên (Áp dụng cho điểm TX1, TX2) |
| 15 | **UC** | Use Case (Ca sử dụng) |
| 16 | **UI** | User Interface (Giao diện người dùng) |
| 17 | **URL** | Uniform Resource Locator (Đường dẫn định vị tài nguyên) |

---

# DANH MỤC HÌNH ẢNH

- Hình 3.1. Biểu đồ trình tự “Đăng nhập”
- Hình 3.2. Biểu đồ xác định lớp thực thể từ UC “Đăng nhập”
- Hình 3.3. Biểu đồ trình tự “Xem danh sách sinh viên”
- Hình 3.4. Biểu đồ trình tự “Thêm sinh viên”
- Hình 3.5. Biểu đồ trình tự “Sửa thông tin sinh viên”
- Hình 3.6. Biểu đồ trình tự “Xóa sinh viên”
- Hình 3.7. Biểu đồ xác định lớp thực thể từ UC “Quản lí sinh viên”
- Hình 3.8. Biểu đồ trình tự “Xem danh sách môn học”
- Hình 3.9. Biểu đồ trình tự “Thêm môn học”
- Hình 3.10. Biểu đồ trình tự “Sửa môn học”
- Hình 3.11. Biểu đồ trình tự “Xóa môn học”
- Hình 3.12. Biểu đồ xác định lớp thực thể từ UC “Quản lí môn học”
- Hình 3.13. Biểu đồ trình tự “Xem danh sách giảng viên”
- Hình 3.14. Biểu đồ trình tự “Thêm giảng viên”
- Hình 3.15. Biểu đồ trình tự “Sửa thông tin giảng viên”
- Hình 3.16. Biểu đồ trình tự “Xóa giảng viên”
- Hình 3.17. Biểu đồ xác định lớp thực thể từ UC “Quản lí giảng viên”
- Hình 3.18. Biểu đồ trình tự “Xem danh sách lớp học phần”
- Hình 3.19. Biểu đồ trình tự “Tạo lớp học phần”
- Hình 3.20. Biểu đồ trình tự “Sửa lớp học phần”
- Hình 3.21. Biểu đồ trình tự “Xóa lớp học phần”
- Hình 3.22. Biểu đồ xác định lớp thực thể từ UC “Quản lí lớp học phần”
- Hình 3.23. Biểu đồ trình tự “Xem danh sách sinh viên trong lớp học phần”
- Hình 3.24. Biểu đồ trình tự “Thêm sinh viên vào lớp học phần”
- Hình 3.25. Biểu đồ trình tự “Cập nhật điểm, số buổi vắng”
- Hình 3.26. Biểu đồ trình tự “Xóa sinh viên khỏi lớp học phần”
- Hình 3.27. Biểu đồ trình tự “Nhập điểm lớp học phần từ Excel”
- Hình 3.28. Biểu đồ trình tự “Xuất Excel danh sách / điểm lớp học phần”
- Hình 3.29. Biểu đồ xác định lớp thực thể từ UC “Quản lí sinh viên trong lớp học phần”
- Hình 3.30. Biểu đồ trình tự “Phân công giảng viên dạy lớp học phần”
- Hình 3.31. Biểu đồ trình tự “Gửi bảng điểm cho Trưởng khoa duyệt”
- Hình 3.32. Biểu đồ trình tự “Duyệt / trả lại bảng điểm”
- Hình 3.33. Biểu đồ trình tự “Công bố bảng điểm”
- Hình 3.34. Biểu đồ trình tự “Mở lại bảng điểm đã công bố”
- Hình 3.35. Biểu đồ trình tự “Gửi đơn phúc khảo”
- Hình 3.36. Biểu đồ trình tự “Tiếp nhận đơn phúc khảo (chuyển giảng viên / từ chối)”
- Hình 3.37. Biểu đồ trình tự “Chấm lại bài thi phúc khảo”
- Hình 3.38. Biểu đồ trình tự “Xem kết quả học tập”
- Hình 3.39. Biểu đồ trình tự “Theo dõi kết quả học tập lớp cố vấn”
- Hình 3.40. Biểu đồ trình tự “Xem danh sách sinh viên không đạt / bị cấm thi”
- Hình 3.41. Biểu đồ thực thể liên kết.
- Hình 3.42. Minh họa màn hình Đăng nhập
- Hình 3.43. Minh họa màn hình Quản lí sinh viên
- Hình 3.44. Minh họa màn hình Quản lí môn học
- Hình 3.45. Minh họa màn hình Quản lí giảng viên
- Hình 3.46. Minh họa màn hình Quản lí lớp học phần
- Hình 3.47. Minh họa màn hình Quản lí sinh viên trong lớp học phần

---

# DANH MỤC BẢNG BIỂU

- Bảng 1.1. Bảng phác thảo dự án
- Bảng 2.1. Các tác nhân của hệ thống
- Bảng 2.2. Danh sách use case chính
- Bảng 2.3. Các chức năng hỗ trợ
- Bảng 2.4. Đặc tả use case “Đăng nhập”
- Bảng 2.5. Đặc tả use case “Quản lí sinh viên”
- Bảng 2.6. Đặc tả use case “Quản lí môn học”
- Bảng 2.7. Đặc tả use case “Quản lí giảng viên”
- Bảng 2.8. Đặc tả use case “Quản lí lớp học phần”
- Bảng 2.9. Đặc tả use case “Quản lí sinh viên trong lớp học phần”
- Bảng 2.10. Đặc tả use case “Phân công giảng dạy”
- Bảng 2.11. Đặc tả use case “Duyệt và công bố bảng điểm”
- Bảng 2.12. Đặc tả use case “Phúc khảo”
- Bảng 2.13. Đặc tả use case “Tra cứu, theo dõi kết quả học tập”
- Bảng 2.14. Đặc tả use case “Báo cáo sinh viên không đạt, bị cấm thi”
- Bảng 3.1. Bảng TaiKhoan
- Bảng 3.2. Bảng Khoa
- Bảng 3.3. Bảng GiangVien
- Bảng 3.4. Bảng LopHanhChinh
- Bảng 3.5. Bảng Sinhvien
- Bảng 3.6. Bảng Monhoc
- Bảng 3.7. Bảng LopHP
- Bảng 3.8. Bảng ChiTietLopHP
- Bảng 3.9. Bảng PhucKhao
- Bảng 3.10. Bảng LichSuSuaDiem
- Bảng 3.11. Bảng NhatKyHeThong
- Bảng 4.1. Bảng kiểm thử chức năng Đăng nhập, đăng xuất và phân quyền
- Bảng 4.2. Bảng kiểm thử chức năng Quản trị tài khoản
- Bảng 4.3. Bảng kiểm thử chức năng Quản lí sinh viên
- Bảng 4.4. Bảng kiểm thử chức năng Quản lí môn học
- Bảng 4.5. Bảng kiểm thử chức năng Quản lí giảng viên
- Bảng 4.6. Bảng kiểm thử chức năng Quản lí lớp học phần và phân công giảng viên
- Bảng 4.7. Bảng kiểm thử chức năng Nhập điểm
- Bảng 4.8. Bảng kiểm thử chức năng Duyệt và công bố bảng điểm
- Bảng 4.9. Bảng kiểm thử chức năng Phúc khảo điểm
- Bảng 4.10. Bảng kiểm thử chức năng Cổng sinh viên, cố vấn học tập và lãnh đạo

---

# MỞ ĐẦU

## 1. LÍ DO CHỌN ĐỀ TÀI

Trong bối cảnh công nghệ thông tin ngày càng phát triển mạnh mẽ và đóng vai trò quan trọng trong hầu hết các lĩnh vực của đời sống xã hội, việc ứng dụng công nghệ vào công tác quản lí đã trở thành một xu hướng tất yếu. Đặc biệt trong lĩnh vực giáo dục, nơi phải xử lí một khối lượng lớn dữ liệu liên quan đến sinh viên, việc áp dụng các hệ thống phần mềm vào quản lí không chỉ giúp nâng cao hiệu quả công việc mà còn góp phần hiện đại hóa quy trình quản lí, đáp ứng yêu cầu chuyển đổi số trong giai đoạn hiện nay.

Tại các trường đại học, công tác quản lí sinh viên bao gồm nhiều hoạt động như lưu trữ thông tin cá nhân, quản lí lớp học, theo dõi quá trình học tập và cập nhật các dữ liệu liên quan. Tuy nhiên, trong thực tế, nhiều đơn vị vẫn sử dụng các phương pháp quản lí truyền thống như lưu trữ hồ sơ giấy hoặc sử dụng bảng tính Excel. Những phương pháp này tồn tại nhiều hạn chế như dữ liệu phân tán, khó kiểm soát, dễ xảy ra sai sót khi nhập liệu và mất nhiều thời gian khi cần tìm kiếm hoặc thống kê thông tin. Khi số lượng sinh viên ngày càng tăng, các hạn chế này càng trở nên rõ rệt và ảnh hưởng trực tiếp đến hiệu quả quản lí.

Trước thực trạng đó, việc xây dựng một hệ thống quản lí sinh viên trên nền tảng web là một giải pháp cần thiết. Hệ thống cho phép lưu trữ dữ liệu tập trung, hỗ trợ các thao tác quản lí nhanh chóng và chính xác, đồng thời giúp người quản trị dễ dàng truy cập và xử lí thông tin thông qua trình duyệt web. Ngoài ra, hệ thống còn giúp tự động hóa nhiều quy trình quản lí, giảm thiểu sai sót và nâng cao hiệu suất làm việc.

Bên cạnh lợi ích đối với công tác quản lí, việc xây dựng hệ thống còn mang lại nhiều giá trị thực tiễn cho nhà trường. Thông qua hệ thống, các cán bộ quản lí có thể dễ dàng theo dõi thông tin sinh viên, quản lí danh sách lớp và thực hiện các thao tác cập nhật dữ liệu một cách thuận tiện. Đồng thời, hệ thống cũng tạo nền tảng cho việc mở rộng các chức năng trong tương lai như đăng ký học phần trực tuyến, quản lí học phí hoặc tích hợp với các hệ thống khác.

Từ góc độ học tập và nghiên cứu, đề tài “Xây dựng hệ thống quản lí sinh viên” là một bài toán thực tế có phạm vi phù hợp để sinh viên có thể vận dụng các kiến thức đã học trong quá trình đào tạo. Việc thực hiện đề tài giúp sinh viên hiểu rõ hơn về quy trình phát triển phần mềm, từ phân tích yêu cầu, thiết kế hệ thống đến xây dựng và triển khai ứng dụng. Đồng thời, đây cũng là cơ hội để tiếp cận với các công nghệ phổ biến trong phát triển ứng dụng web.

Từ những lí do trên, việc lựa chọn đề tài “XÂY DỰNG ỨNG DỤNG WEB QUẢN LÝ SINH VIÊN TRƯỜNG ĐẠI HỌC SOVIA” không chỉ có ý nghĩa thực tiễn trong việc nâng cao hiệu quả quản lí mà còn mang lại giá trị học thuật, giúp củng cố và vận dụng kiến thức vào việc xây dựng một hệ thống phần mềm hoàn chỉnh.

## 2. MỤC ĐÍCH

Để giải quyết những vướng mắc trong công tác hành chính học vụ hiện tại, đề tài xác định mục tiêu nghiên cứu trên hai phương diện chính: nền tảng kiến thức công nghệ và nghiệp vụ hệ thống. Về mặt kiến thức, đề tài hướng tới việc nghiên cứu và vận dụng linh hoạt mô hình kiến trúc MVC thông qua nền tảng phát triển ASP.NET. Trọng tâm nghiên cứu là quá trình phân tích, thiết kế một ứng dụng web hoàn chỉnh, kết hợp cùng hệ quản trị cơ sở dữ liệu SQL Server và Entity Framework để tổ chức lưu trữ, truy xuất dữ liệu an toàn, tối ưu. Đồng thời, đề tài cũng tạo không gian thực hành để củng cố các kỹ năng thiết kế giao diện (UI/UX) với Bootstrap và xử lý tương tác động thông qua JavaScript/AJAX.

Về mặt nghiệp vụ, đề tài đặt mục tiêu xây dựng thành công một website quản lý giáo vụ toàn diện, trực quan cho TRƯỜNG ĐẠI HỌC SOVIA. Hệ thống sẽ số hóa toàn bộ quy trình cốt lõi từ quản lý hồ sơ sinh viên, hồ sơ giảng viên, danh mục môn học cho đến việc tổ chức và theo dõi các lớp học phần. Hơn thế nữa, website hướng tới việc giảm tải các tác vụ thủ công thông qua phân hệ quản lý điểm có các bước duyệt, công bố bảng điểm và phúc khảo, tự động hóa tính toán kết quả và đặc biệt là tích hợp công cụ Import/Export dữ liệu hàng loạt qua tệp Excel. Qua đó, hệ thống được kỳ vọng sẽ giúp phòng đào tạo giải quyết triệt để bài toán phân tán dữ liệu, giảm thiểu sai sót do con người và nâng cao hiệu suất làm việc của cán bộ giáo vụ cũng như giảng viên.

## 3. ĐỐI TƯỢNG VÀ PHẠM VI NGHIÊN CỨU

Để hiện thực hóa các mục tiêu đã đề ra, đối tượng nghiên cứu của đề tài bao quát từ các quy trình nghiệp vụ giáo dục thực tế cho đến các nền tảng công nghệ chuyên dụng. Cụ thể, đề tài đi sâu tìm hiểu hệ sinh thái phát triển ứng dụng của Microsoft, với trọng tâm là ngôn ngữ lập trình C# và nền tảng ASP.NET MVC. Song song đó, việc thiết kế cơ sở dữ liệu quan hệ bằng SQL Server và kỹ thuật ánh xạ dữ liệu đối tượng (ORM) cũng là những đối tượng nghiên cứu then chốt nhằm đảm bảo tính toàn vẹn, bảo mật của dữ liệu học vụ. Ngoài ra, các phương pháp xây dựng giao diện thân thiện với người dùng dựa trên HTML, CSS và Bootstrap cũng được nghiên cứu và áp dụng.

Về phạm vi ứng dụng, đề tài tập trung giải quyết bài toán quản lý quy mô nội bộ, lấy bối cảnh mô phỏng tại TRƯỜNG ĐẠI HỌC SOVIA. Chức năng của hệ thống được khoanh vùng trong việc số hóa luồng thông tin đào tạo cơ bản: quản lý hồ sơ cá nhân, khoa và lớp hành chính, tổ chức lớp học phần, ghi nhận điểm số, duyệt và công bố bảng điểm, phúc khảo. Người dùng hệ thống gồm Quản trị hệ thống, Cán bộ Phòng Đào tạo, Giảng viên, Sinh viên và Lãnh đạo trường. Trong số giảng viên có người làm thêm Trưởng khoa hoặc Cố vấn học tập. Trong giai đoạn này, dự án tạm thời chưa mở rộng đến các phân hệ phức tạp khác của trường đại học như cổng đăng ký tín chỉ tự động cho sinh viên, quản lý thu học phí hay các dịch vụ thanh toán điện tử.

## 4. BỐ CỤC CỦA BÁO CÁO

Ngoài hai phần Mở đầu và Kết luận, báo cáo được chia làm bốn chương như sau:

**Chương 1:** Tổng quan về dự án xây dựng ứng dụng web quản lý sinh viên Trường Đại học SOVIA

Giới thiệu tổng quan về dự án XÂY DỰNG ỨNG DỤNG WEB QUẢN LÝ SINH VIÊN TRƯỜNG ĐẠI HỌC SOVIA, gồm giới thiệu chung, phác thảo dự án, mô tả bài toán và các công nghệ sử dụng.

**Chương 2:** Phân tích yêu cầu website quản lí sinh viên cho Trường Đại học SOVIA

Trình bày các tác nhân tham gia hệ thống, các yêu cầu chức năng và phi chức năng của hệ thống quản lí sinh viên.

**Chương 3:** Thiết kế website quản lí sinh viên cho Trường Đại học SOVIA

Trình bày các hoạt động thiết kế hệ thống bao gồm: thiết kế kiến trúc website, thiết kế cấu trúc website, thiết kế dữ liệu và thiết kế giao diện người sử dụng.

**Chương 4:** Cài đặt và kiểm thử website quản lí sinh viên cho Trường Đại học SOVIA

Trình bày quá trình xây dựng và kiểm thử các chức năng chính của website quản lí sinh viên.

---

# CHƯƠNG 1: TỔNG QUAN VỀ DỰ ÁN XÂY DỰNG ỨNG DỤNG WEB QUẢN LÝ SINH VIÊN TRƯỜNG ĐẠI HỌC SOVIA

## 1.1. GIỚI THIỆU VỀ DỰ ÁN XÂY DỰNG ỨNG DỤNG WEB QUẢN LÝ SINH VIÊN TRƯỜNG ĐẠI HỌC SOVIA

### 1.1.1. Giới thiệu chung

Trong bối cảnh chuyển đổi số giáo dục, việc ứng dụng công nghệ thông tin đã trở thành yêu cầu tất yếu trong các trường đại học. Phương thức quản lý hồ sơ truyền thống bằng sổ sách, giấy tờ đang dần được thay thế bằng các nền tảng trực tuyến nhằm tiết kiệm thời gian và đảm bảo độ chính xác của dữ liệu. Đặc biệt, công tác quản lý sinh viên là khâu trọng tâm, đòi hỏi sự sắp xếp khoa học để xử lý lượng lớn thông tin cá nhân và phân bổ lớp học một cách nhanh chóng, hiệu quả.

Bên cạnh đó, quy mô đào tạo ngày càng mở rộng kéo theo nhu cầu cấp thiết về việc quản lý dữ liệu tập trung và đồng bộ. Ứng dụng phần mềm không chỉ giúp giảm tải khối lượng công việc hành chính thủ công cho cán bộ giáo vụ, mà còn góp phần nâng cao chất lượng dịch vụ giáo dục của nhà trường. Do đó, việc xây dựng một hệ thống thông tin nội bộ tin cậy, tiện ích là giải pháp then chốt để chuẩn hóa quy trình và tối ưu hóa hiệu suất làm việc hàng ngày.

Xuất phát từ yêu cầu thực tiễn đó, đề tài “XÂY DỰNG ỨNG DỤNG WEB QUẢN LÝ SINH VIÊN TRƯỜNG ĐẠI HỌC SOVIA” được lựa chọn nghiên cứu và phát triển. Hệ thống đóng vai trò là cơ sở dữ liệu trung tâm, cho phép số hóa và lưu trữ an toàn toàn bộ dữ liệu học vụ của nhà trường. Thông qua nền tảng web, cán bộ quản lý có thể dễ dàng theo dõi hồ sơ sinh viên, quản lý danh mục môn học và tổ chức các lớp học phần một cách thuận tiện, minh bạch.

Mục tiêu chính của đề tài là xây dựng một hệ thống website có khả năng quản lí các nghiệp vụ cốt lõi một cách hiệu quả. Hệ thống sẽ được thiết kế với giao diện đơn giản, dễ sử dụng, phù hợp với cán bộ quản lí, giảng viên và sinh viên. Đồng thời, website cũng tích hợp các chức năng tìm kiếm thông tin, thêm, sửa, xóa dữ liệu an toàn. Ngoài ra, hệ thống còn có khả năng hỗ trợ phân sinh viên vào các lớp học tương ứng và theo dõi danh sách lớp. Thông qua việc ứng dụng công nghệ vào quy trình quản lí, đề tài hướng tới việc tối ưu hóa quy trình vận hành của TRƯỜNG ĐẠI HỌC SOVIA. Qua đó, website không chỉ mang đến lợi ích cho cán bộ quản lí, giảng viên, sinh viên mà còn đóng góp vào sự phát triển bền vững của nhà trường trong thời đại số hóa. Nắm bắt được thế mạnh của việc ứng dụng công nghệ thông tin, em đã quyết định tạo ra một website mô phỏng việc quản lí nội bộ nhằm nâng cao chất lượng vận hành.

### 1.1.2. Phác thảo dự án

<p align="center"><b>Bảng 1.1. Bảng phác thảo dự án</b></p>

<table>
  <tr>
    <td>Tên dự án</td>
    <td>XÂY DỰNG ỨNG DỤNG WEB QUẢN LÝ SINH VIÊN TRƯỜNG ĐẠI HỌC SOVIA</td>
  </tr>
  <tr>
    <td>Mã dự án</td>
    <td>QLSV_SOVIA</td>
  </tr>
  <tr>
    <td>Chủ đầu tư</td>
    <td>TRƯỜNG ĐẠI HỌC SOVIA</td>
  </tr>
  <tr>
    <td>Người sử dụng</td>
    <td>Quản trị hệ thống, Cán bộ Phòng Đào tạo, Giảng viên (có Trưởng khoa, Cố vấn học tập), Sinh viên, Lãnh đạo trường</td>
  </tr>
  <tr>
    <td>Lĩnh vực hoạt động</td>
    <td>Quản lí giáo dục</td>
  </tr>
  <tr>
    <td>Sản phẩm</td>
    <td>Bao gồm các chức năng quản lí tài khoản, khoa, lớp hành chính, sinh viên, giảng viên, môn học, lớp học phần, sinh viên trong lớp học phần; phân công giảng dạy; nhập điểm, duyệt và công bố bảng điểm; phúc khảo; tra cứu kết quả học tập cho sinh viên; báo cáo sinh viên không đạt, cấm thi; nhập, xuất Excel; lọc và tìm kiếm thông tin.</td>
  </tr>
  <tr>
    <td>Địa chỉ hoạt động</td>
    <td>TRƯỜNG ĐẠI HỌC SOVIA</td>
  </tr>
  <tr>
    <td rowspan="2">Thời gian</td>
    <td>9 tuần</td>
  </tr>
  <tr>
    <td>Bắt đầu: 12/10/2026<br>Kết thúc: 12/12/2026</td>
  </tr>
</table>

### 1.1.3. Mô tả bài toán

Trong bối cảnh số lượng sinh viên không ngừng tăng lên, các phương pháp quản lí bằng giấy tờ hoặc file văn bản rời rạc không còn đáp ứng được yêu cầu về tốc độ và tính đồng bộ. Các cơ sở giáo dục không chỉ cần lưu trữ mà còn phải đối mặt với sự mở rộng về quy mô đào tạo. Để thích ứng với xu hướng này, trường đại học SOVIA mong muốn xây dựng một hệ thống website quản lí sinh viên nhằm nâng cao hiệu quả công việc cho cán bộ quản lí, tiết kiệm thời gian và giảm thiểu sai sót. Dự án "XÂY DỰNG ỨNG DỤNG WEB QUẢN LÝ SINH VIÊN TRƯỜNG ĐẠI HỌC SOVIA" ra đời với mục tiêu chính là phát triển một nền tảng phần mềm giúp cán bộ, giảng viên và sinh viên làm các công việc của mình một cách dễ dàng, thuận tiện và chính xác.

Thông qua hệ thống website, người quản lí không cần phải tìm kiếm trên nhiều tài liệu vật lý mà vẫn có thể xem hồ sơ sinh viên, tìm hiểu thông tin chi tiết nhanh chóng. Bên cạnh đó, website còn giúp nhà trường mở rộng khả năng số hóa, tiếp cận cách thức vận hành mới từ đó tối ưu hóa hoạt động quản lí đào tạo. Hệ thống website SOVIA sẽ cung cấp các tính năng quản lí cơ bản nhằm đáp ứng nhu cầu xử lý thông tin của cán bộ, giảng viên và sinh viên.

Hệ thống cung cấp các chức năng chính bao gồm:

- Quản lý tài khoản và phân quyền theo vai trò
- Quản lý khoa, lớp hành chính, giảng viên và sinh viên
- Quản lý môn học, lớp học phần và phân công giảng dạy
- Quản lý danh sách sinh viên theo lớp học phần
- Nhập điểm, duyệt và công bố bảng điểm
- Phúc khảo điểm thi
- Tra cứu kết quả học tập cho sinh viên
- Báo cáo sinh viên không đạt, bị cấm thi
- Hỗ trợ import/export dữ liệu thông qua file Excel

Các dữ liệu được phân loại theo từng lớp học giúp người quản lí dễ dàng lựa chọn và theo dõi theo nhu cầu.

Hệ thống được xây dựng phục vụ cho người dùng nội bộ trong nhà trường. Mỗi tài khoản có một vai trò và chỉ thấy các chức năng của vai trò đó. Hệ thống có các nhóm người dùng sau (mô tả chi tiết ở mục 2.1):

- Quản trị hệ thống: tạo, khóa, mở khóa tài khoản và đặt lại mật khẩu; quản lý danh mục khoa, bổ nhiệm Trưởng khoa; xem nhật ký hệ thống và lịch sử sửa điểm.
- Cán bộ Phòng Đào tạo: thêm, sửa, xóa thông tin sinh viên, giảng viên, lớp hành chính, môn học và lớp học phần; quản lý danh sách sinh viên theo lớp; công bố bảng điểm; tiếp nhận đơn phúc khảo; import/export dữ liệu và xem báo cáo.
- Giảng viên: xem các lớp học phần được phân công, theo dõi sinh viên trong lớp, nhập và cập nhật điểm rồi gửi bảng điểm đi duyệt, chấm lại bài phúc khảo. Giảng viên làm Trưởng khoa thì phân công giảng dạy và duyệt bảng điểm các môn của khoa. Giảng viên làm Cố vấn học tập thì theo dõi kết quả học tập của lớp hành chính mình phụ trách.
- Sinh viên: xem thông tin cá nhân, lịch học, kết quả học tập của mình và gửi đơn phúc khảo.
- Lãnh đạo trường: xem số liệu tổng quan, bảng điểm và báo cáo của toàn trường, không sửa dữ liệu.

## 1.2. GIỚI THIỆU VỀ CÔNG NGHỆ, NGÔN NGỮ SỬ DỤNG

Để hiện thực hóa các yêu cầu bài toán quản lý sinh viên tại TRƯỜNG ĐẠI HỌC SOVIA, hệ thống được thiết kế và xây dựng dựa trên một hệ sinh thái công nghệ toàn diện. Sự kết hợp giữa các nền tảng phát triển phía Server (Backend), hệ thống cơ sở dữ liệu mạnh mẽ cùng các thư viện tương tác giao diện (Frontend) tiên tiến đã giúp tối ưu hóa hiệu năng, đảm bảo tính bảo mật và mang lại trải nghiệm mượt mà cho người dùng. Dưới đây là chi tiết các công nghệ cốt lõi được triển khai trong đồ án:

### 1.2.1. Nền tảng phát triển phía Server (Backend)

ASP.NET MVC 5: Đây là khung làm việc (framework) nền tảng được Microsoft phát triển, cung cấp kiến trúc thiết kế phân lớp vững chắc để xây dựng các ứng dụng web chuyên nghiệp. Việc áp dụng mô hình **MVC (Model - View - Controller)** trong đồ án giúp phân tách rạch ròi ba luồng xử lý: Model chịu trách nhiệm giao tiếp và biểu diễn dữ liệu; View xử lý phần hiển thị giao diện cho người dùng cuối; và Controller đóng vai trò trung tâm điều phối, tiếp nhận các yêu cầu (Request), xử lý logic nghiệp vụ và trả về kết quả tương ứng. Sự phân tách này không chỉ giúp mã nguồn trở nên gọn gàng, dễ kiểm soát mà còn tạo điều kiện thuận lợi cho việc bảo trì, sửa lỗi và nâng cấp các tính năng mới trong tương lai mà không làm ảnh hưởng đến cấu trúc tổng thể của hệ thống.

**Ngôn ngữ C#:** Đóng vai trò là ngôn ngữ lập trình hướng đối tượng chủ đạo tại tầng Backend. Toàn bộ các thuật toán xử lý nghiệp vụ phức tạp – từ việc xác thực người dùng, phân quyền truy cập theo vai trò, tính điểm tổng kết và điểm trung bình, chuyển trạng thái bảng điểm, cho đến việc kiểm tra và xử lý các ràng buộc dữ liệu (trùng lịch học, xóa dữ liệu an toàn) – đều được triển khai bằng C#.

### 1.2.2. Quản trị cơ sở dữ liệu và truy xuất dữ liệu

**SQL Server:** Được lựa chọn làm hệ quản trị cơ sở dữ liệu quan hệ (RDBMS) trung tâm của toàn bộ hệ thống nhờ tính bảo mật cao, khả năng xử lý giao dịch đồng thời tốt và độ tin cậy vượt trội. Cơ sở dữ liệu của hệ thống có 11 bảng: TaiKhoan (lưu mật khẩu đã băm), Khoa, LopHanhChinh, Sinhvien, GiangVien, Monhoc, LopHP, bảng ChiTietLopHP để quản lý điểm số, PhucKhao lưu đơn phúc khảo, LichSuSuaDiem và NhatKyHeThong để ghi lại các lần sửa điểm và thao tác của người dùng. Thiết kế chi tiết của từng bảng được trình bày ở mục 3.3.

**Entity Framework (EF 6.2):** Là một công cụ ánh xạ dữ liệu quan hệ đối tượng (ORM - Object-Relational Mapping) mạnh mẽ do Microsoft cung cấp. Thay vì phải làm việc trực tiếp với các câu truy vấn SQL thô cứng và tiềm ẩn nhiều nguy cơ bảo mật, Entity Framework cho phép các lập trình viên thao tác trực tiếp với cơ sở dữ liệu thông qua các đối tượng (Objects) trong C#. Bằng việc kết hợp với công nghệ truy vấn **LINQ (Language Integrated Query)**, quá trình tìm kiếm, trích xuất dữ liệu đa bảng, thêm mới (Insert), cập nhật (Update) và xóa (Delete) thông tin hồ sơ sinh viên hay điểm số được thực hiện một cách trực quan, nhanh chóng và an toàn tuyệt đối trước các cuộc tấn công SQL Injection.

### 1.2.3. Nền tảng giao diện và tương tác (Frontend)

**HTML5 và CSS3:** Bộ tiêu chuẩn ngôn ngữ cốt lõi tạo nên bộ khung cấu trúc dữ liệu và định dạng phong cách hiển thị trực quan cho toàn bộ các trang web trong hệ thống.

**Bootstrap 5:** Khung giao diện (UI framework) hàng đầu hiện nay, cung cấp sẵn một hệ thống bố cục lưới (Grid System) vô cùng linh hoạt. Bootstrap được ứng dụng xuyên suốt trong đồ án để xây dựng giao diện tổng quan (Layout) mang phong cách Dashboard, với Sidebar điều hướng khoa học. Việc sử dụng các thành phần (components) dựng sẵn như bảng biểu (Tables), hộp thoại nổi (Modals) hiển thị form thêm/sửa, và các cảnh báo (Alerts) giúp hệ thống sở hữu thiết kế hiện đại, nhất quán và có khả năng tương thích hiển thị (Responsive) trên nhiều kích thước thiết bị khác nhau.

**JavaScript và jQuery (Kỹ thuật AJAX):** JavaScript và thư viện jQuery được sử dụng để xử lý các sự kiện tương tác ngay tại phía máy khách (client-side). Đặc biệt, kỹ thuật **AJAX (Asynchronous JavaScript and XML)** được áp dụng triệt để nhằm mang lại trải nghiệm không gián đoạn. AJAX được dùng để lấy mã sinh viên, mã lớp học phần dự kiến ngay khi người dùng chọn khóa hoặc học kỳ, không phải tải lại trang. Ảnh đại diện được xem trước ngay trên trình duyệt trước khi gửi lên máy chủ.

**DataTables (v1.13.5):** Một tiện ích mở rộng (plug-in) mạnh mẽ của jQuery, hỗ trợ xử lý và hiển thị các bảng dữ liệu có quy mô lớn. DataTables tự động cung cấp các tính năng ưu việt như: phân trang dữ liệu (Pagination), thanh tìm kiếm nhanh (Live Search) và sắp xếp cột (Sorting). Nhờ đó, việc tra cứu danh sách hàng nghìn sinh viên hay môn học nhanh hơn. Ngoài ra, thư viện Chart.js được dùng để vẽ biểu đồ ở trang Tổng quan, Phổ điểm và Chi tiết bảng điểm.

**Font Awesome 6:** Cung cấp bộ sưu tập biểu tượng (vector icons) phong phú, được nhúng trực tiếp vào các thanh điều hướng (Navbar) và các nút bấm thao tác (Thêm, Sửa, Xóa, Nhập/Xuất), góp phần tăng tính thẩm mỹ và định hướng thị giác hiệu quả cho người quản trị.

### 1.2.4. Các thư viện tiện ích và bảo mật nâng cao

**Thư viện EPPlus:** Là thư viện đọc, ghi tệp Excel (.xlsx) trong môi trường .NET. Đồ án dùng EPPlus 8, bản miễn phí cho mục đích phi thương mại. EPPlus giúp nhập và xuất dữ liệu số lượng lớn. Cụ thể, thư viện hỗ trợ luồng nghiệp vụ xuất (Export) dữ liệu báo cáo danh sách và điểm số ra tệp Excel, đồng thời đọc và phân tích dữ liệu để nhập (Import) hàng loạt hồ sơ sinh viên, danh mục môn học hoặc điểm của một lớp học phần từ tệp Excel vào cơ sở dữ liệu một cách chính xác.

**Băm mật khẩu bằng PBKDF2:** Mật khẩu không được lưu dạng rõ mà được băm bằng thuật toán PBKDF2 với hàm HMAC-SHA256, 100.000 vòng lặp và một chuỗi salt ngẫu nhiên 16 byte riêng cho mỗi tài khoản. Nhờ có salt, hai tài khoản đặt cùng mật khẩu vẫn có chuỗi băm khác nhau. Số vòng lặp lớn làm việc thử mật khẩu hàng loạt chậm đi rất nhiều nếu chẳng may cơ sở dữ liệu bị lộ. Riêng mật khẩu ban đầu của tài khoản sinh viên được băm với ít vòng lặp hơn để việc nhập danh sách sinh viên không bị chậm, vì mật khẩu này phải đổi ngay ở lần đăng nhập đầu tiên. Các tài khoản cũ còn lưu mật khẩu băm bằng SHA-256 vẫn đăng nhập được, và ngay sau khi đăng nhập thành công thì mật khẩu được băm lại theo PBKDF2. Ngoài ra, tài khoản nhập sai mật khẩu 5 lần liên tiếp sẽ bị tạm khóa 5 phút.

---

# CHƯƠNG 2: PHÂN TÍCH YÊU CẦU WEBSITE QUẢN LÍ SINH VIÊN CHO TRƯỜNG ĐẠI HỌC SOVIA

## 2.1. CÁC TÁC NHÂN HỆ THỐNG

Tất cả tác nhân đều là Người dùng của hệ thống nên đều đăng nhập, đổi mật khẩu và đăng xuất được. Mỗi tài khoản có một quyền: Quản trị, Phòng Đào tạo, Giảng viên, Sinh viên hoặc Lãnh đạo. Trưởng khoa và Cố vấn học tập không có quyền đăng nhập riêng. Đây là các giảng viên được gán thêm vai trò trong dữ liệu khoa hoặc lớp hành chính, vì vậy họ kế thừa các chức năng của Giảng viên. Menu bên trái chỉ hiện chức năng của vai trò đang đăng nhập, còn quyền thì server vẫn kiểm tra lại ở mỗi thao tác.

<p align="center"><b>Bảng 2.1. Các tác nhân của hệ thống</b></p>

| **Tác nhân** | **Cách xác định** | **Chức năng chính** |
|---|---|---|
| Quản trị hệ thống | Tài khoản có quyền Admin | Quản lí tài khoản, khoa (bổ nhiệm Trưởng khoa); xem nhật ký hệ thống, lịch sử sửa điểm. |
| Cán bộ Phòng Đào tạo | Tài khoản có quyền Phòng Đào tạo | Quản lí sinh viên, lớp hành chính, giảng viên, môn học, lớp học phần và danh sách lớp; công bố, mở lại bảng điểm; tiếp nhận phúc khảo; xem tổng quan, báo cáo. |
| Giảng viên | Tài khoản có quyền Giảng viên, gắn với hồ sơ giảng viên | Xem lớp được phân công; nhập điểm, số buổi vắng; gửi bảng điểm duyệt; chấm phúc khảo; xem báo cáo lớp mình dạy. |
| Trưởng khoa | Giảng viên được bổ nhiệm làm trưởng một khoa | Kế thừa Giảng viên; xem tổng quan khoa; phân công giảng dạy; duyệt, trả lại bảng điểm các môn của khoa. |
| Cố vấn học tập | Giảng viên được phân công cố vấn lớp hành chính | Kế thừa Giảng viên; theo dõi kết quả học tập của lớp hành chính mình cố vấn. |
| Sinh viên | Tài khoản có quyền Sinh viên, gắn với hồ sơ sinh viên | Xem trang cá nhân, lịch học, kết quả học tập; gửi đơn phúc khảo. |
| Lãnh đạo trường | Tài khoản có quyền Lãnh đạo | Chỉ xem: tổng quan, bảng điểm, báo cáo, lớp hành chính. |

Việc quản lý điểm cần nhiều tác nhân cùng tham gia. Đầu học kỳ, Phòng Đào tạo mở lớp học phần và có thể chọn sẵn giảng viên, Trưởng khoa phân công hoặc đổi giảng viên dạy các lớp của khoa, sau đó Phòng Đào tạo xếp sinh viên vào lớp. Cuối học kỳ giảng viên nhập điểm rồi gửi Trưởng khoa duyệt, bảng điểm đã duyệt thì Phòng Đào tạo công bố. Sinh viên xem điểm và nếu thấy chưa đúng thì gửi đơn phúc khảo để giảng viên chấm lại. Từ kết quả đã công bố, cố vấn học tập theo dõi những sinh viên nợ môn hoặc bị cảnh báo học vụ trong lớp mình.

### 2.1.1. Quản trị hệ thống

Quản trị hệ thống lo phần vận hành của website: cấp và quản lý tài khoản, khai báo các khoa, xem nhật ký để biết ai đã làm gì trên hệ thống. Quản trị không trực tiếp quản lý hồ sơ đào tạo hay điểm số, phần việc này do Phòng Đào tạo và giảng viên làm.

Quản trị hệ thống có các chức năng sau:

- Quản lí tài khoản: tạo tài khoản cho cán bộ Phòng Đào tạo, Lãnh đạo và quản trị viên khác; khóa, mở khóa tài khoản; đặt lại mật khẩu. Khi đặt lại, hệ thống sinh một mật khẩu tạm và người dùng phải đổi ở lần đăng nhập sau. Quản trị cũng có thể tạo tài khoản một lượt cho các sinh viên chưa có. Tài khoản giảng viên và sinh viên thì được tạo luôn khi Phòng Đào tạo thêm hồ sơ.
- Quản lí khoa: thêm, sửa, xóa khoa và bổ nhiệm Trưởng khoa. Người được bổ nhiệm phải là giảng viên của khoa đó và chưa làm trưởng khoa khác.
- Xem nhật ký hệ thống, gồm các lần đăng nhập và thao tác quan trọng, có thể lọc theo thời gian, tài khoản hoặc hành động.
- Xem lịch sử sửa điểm của mọi lớp học phần.

Hệ thống luôn giữ lại ít nhất một tài khoản quản trị còn hoạt động, và không ai tự khóa được tài khoản mình đang dùng.

### 2.1.2. Cán bộ Phòng Đào tạo

Cán bộ Phòng Đào tạo (chuyên viên phòng đào tạo, bộ phận giáo vụ) là những người trực tiếp vận hành nghiệp vụ đào tạo của trường. Trong thực tế, khối lượng công việc của bộ phận này rất lớn: xử lý hồ sơ của hàng nghìn sinh viên, từ khâu tiếp nhận ban đầu, cập nhật thông tin biến động trong suốt quá trình học, cho đến tổ chức hàng trăm lớp học phần mỗi học kỳ. Việc quản lý thủ công qua giấy tờ hoặc các bảng tính rời rạc vừa tốn nhân lực vừa dễ sai sót, thất lạc dữ liệu. Công tác xếp sinh viên vào lớp, theo dõi tiến độ nộp điểm và công bố kết quả cũng đòi hỏi độ chính xác, tính đồng bộ cao và khả năng truy xuất dữ liệu tức thời để phục vụ thống kê, báo cáo.

Hệ thống cung cấp cho Cán bộ Phòng Đào tạo các chức năng sau:

- Quản lí sinh viên: thêm, sửa, xóa hồ sơ; nhập danh sách sinh viên từ tệp Excel, xuất Excel. Sinh viên mới được cấp tài khoản đăng nhập ngay khi thêm hồ sơ.
- Quản lí lớp hành chính: thêm, sửa, xóa lớp; phân công cố vấn học tập; xếp lớp tự động cho sinh viên chưa có lớp theo khóa và ngành.
- Quản lí giảng viên, mỗi giảng viên có kèm một tài khoản đăng nhập.
- Quản lí môn học, gồm khoa quản lý môn và tỷ lệ điểm TX1, TX2, Thi của môn.
- Quản lí lớp học phần: mở lớp theo năm học, học kỳ, xếp lịch học, sĩ số, có thể chọn sẵn giảng viên hoặc để Trưởng khoa phân công; thêm, xóa sinh viên trong lớp.
- Công bố bảng điểm đã được Trưởng khoa duyệt; trả lại hoặc mở lại bảng điểm khi cần sửa.
- Tiếp nhận đơn phúc khảo: chuyển cho giảng viên chấm lại hoặc từ chối kèm lý do.
- Xem tổng quan, báo cáo sinh viên không đạt, bị cấm thi, phổ điểm và tỷ lệ đạt, lịch sử sửa điểm.

Cán bộ Phòng Đào tạo không nhập điểm thay giảng viên: điểm chỉ do giảng viên phụ trách lớp nhập.

### 2.1.3. Giảng viên

Trong hệ thống quản lý đào tạo tại TRƯỜNG ĐẠI HỌC SOVIA, giảng viên là đối tượng trực tiếp tham gia vào quá trình giảng dạy và đánh giá kết quả học tập của sinh viên. Giảng viên có nhu cầu theo dõi danh sách lớp học phần được phân công, theo dõi sinh viên trong từng lớp và nhập, cập nhật điểm một cách chính xác, kịp thời.

Việc sử dụng các phương pháp thủ công trong quản lý điểm dễ dẫn đến sai sót, mất thời gian và khó tổng hợp dữ liệu. Do đó, hệ thống cung cấp cho giảng viên một nền tảng trực tuyến giúp thao tác nhanh chóng, thuận tiện và bảo đảm tính chính xác của thông tin. Giảng viên có các chức năng sau:

- Xem các lớp học phần được phân công và danh sách sinh viên của từng lớp.
- Nhập, cập nhật điểm TX1, TX2, Thi và số buổi vắng trên web hoặc từ tệp Excel; xuất Excel danh sách, điểm của lớp.
- Gửi bảng điểm cho Trưởng khoa duyệt; xem lý do khi bảng điểm bị trả lại.
- Chấm lại bài thi phúc khảo của lớp mình dạy.
- Xem báo cáo sinh viên không đạt, bị cấm thi và phổ điểm của các lớp mình dạy.

Giảng viên chỉ thao tác trên lớp học phần mình phụ trách, không thay đổi được danh mục sinh viên, môn học hay lớp học phần, và chỉ sửa được điểm khi bảng điểm còn “Đang nhập”, trừ khi chấm lại bài phúc khảo. Mọi lần sửa điểm đều được ghi lịch sử.

### 2.1.4. Trưởng khoa

Trưởng khoa là giảng viên được Quản trị hệ thống bổ nhiệm làm trưởng một khoa. Mỗi khoa có tối đa một Trưởng khoa và người đó phải là giảng viên của khoa. Trưởng khoa không có quyền đăng nhập riêng, hệ thống biết ai là Trưởng khoa nhờ dữ liệu của khoa và kiểm tra lại mỗi lần thao tác. Trưởng khoa kế thừa mọi chức năng của Giảng viên và có thêm các chức năng sau:

- Xem tổng quan khoa: số giảng viên, số lớp học phần trong học kỳ, các lớp chưa phân công giảng viên, số bảng điểm theo trạng thái và các bảng điểm đang chờ duyệt.
- Phân công, đổi giảng viên dạy các lớp học phần có môn thuộc khoa.
- Duyệt hoặc trả lại (kèm lý do) bảng điểm các lớp có môn thuộc khoa.
- Xem bảng điểm, xuất Excel và báo cáo của các lớp thuộc khoa.

### 2.1.5. Cố vấn học tập

Cố vấn học tập là giảng viên được Phòng Đào tạo phân công phụ trách một hoặc nhiều lớp hành chính. Giống Trưởng khoa, vai trò này được gán qua dữ liệu lớp hành chính chứ không phải một quyền đăng nhập riêng. Cố vấn học tập kế thừa chức năng của Giảng viên và có thêm các chức năng sau:

- Xem danh sách sinh viên của lớp cố vấn kèm điểm trung bình, số học phần nợ, cảnh báo học vụ; lọc nhanh sinh viên có học phần nợ hoặc bị cảnh báo.
- Xem hồ sơ học tập toàn khóa của từng sinh viên trong lớp; xuất Excel kết quả học tập của lớp.
- Xem sinh viên không đạt, bị cấm thi thuộc các lớp mình cố vấn.

### 2.1.6. Sinh viên

Sinh viên được cấp tài khoản khi Phòng Đào tạo thêm hồ sơ: tên đăng nhập và mật khẩu ban đầu là mã sinh viên, và sinh viên phải đổi mật khẩu ở lần đăng nhập đầu tiên. Sinh viên có các chức năng sau:

- Xem trang cá nhân: thông tin hồ sơ, các lớp học trong học kỳ hiện tại, số đơn phúc khảo đang được xử lý.
- Xem lịch học theo từng học kỳ.
- Xem kết quả học tập: điểm từng học phần, điểm trung bình học kỳ và tích lũy, xếp loại, học phần còn nợ, cảnh báo học vụ.
- Gửi đơn phúc khảo trong thời hạn quy định và theo dõi kết quả.

Sinh viên chỉ xem được dữ liệu của chính mình và chỉ thấy điểm của các bảng điểm đã công bố.

### 2.1.7. Lãnh đạo trường

Lãnh đạo trường (Ban giám hiệu) cần số liệu tổng hợp để nắm tình hình đào tạo và ra quyết định, nhưng không trực tiếp thay đổi dữ liệu. Tác nhân này chỉ có quyền xem:

- Tổng quan: số sinh viên, giảng viên, lớp học phần, tiến độ bảng điểm; thống kê sinh viên theo trạng thái học tập, ngành, khoa.
- Danh sách và chi tiết bảng điểm toàn trường.
- Báo cáo sinh viên không đạt, bị cấm thi; phổ điểm và tỷ lệ đạt theo môn học, giảng viên, lớp học phần.
- Danh sách lớp hành chính và kết quả học tập của từng lớp.

## 2.2. CÁC YÊU CẦU CHỨC NĂNG

### 2.2.1. Giới thiệu về các yêu cầu chức năng hệ thống

Trong hệ thống, các tác nhân đóng vai trò tương tác trực tiếp với các chức năng để thực hiện các nghiệp vụ cụ thể. Các yêu cầu chức năng mô tả chi tiết những gì hệ thống cần phải thực hiện để đáp ứng nhu cầu của người dùng và đảm bảo hoạt động hiệu quả. Mỗi chức năng đều gắn liền với một hoặc nhiều tác nhân, phản ánh mối quan hệ giữa người dùng và hệ thống. Việc xác định rõ ràng các yêu cầu chức năng giúp đảm bảo hệ thống đáp ứng đúng các nghiệp vụ cần thiết, đồng thời hỗ trợ quá trình thiết kế.

Bảng 2.2 liệt kê các use case chính; mỗi use case được đặc tả ở mục 2.2.2 và có biểu đồ trình tự ở mục 3.2. Bảng 2.3 liệt kê các chức năng hỗ trợ của hệ thống.

<p align="center"><b>Bảng 2.2. Danh sách use case chính</b></p>

| **Mã** | **Use case** | **Tác nhân** | **Biểu đồ trình tự** |
|---|---|---|---|
| UC01 | Đăng nhập | Người dùng (Quản trị hệ thống, Cán bộ Phòng Đào tạo, Giảng viên, Sinh viên, Lãnh đạo trường) | Hình 3.1 |
| UC02 | Quản lí sinh viên | Cán bộ Phòng Đào tạo | Hình 3.3–3.6 |
| UC03 | Quản lí môn học | Cán bộ Phòng Đào tạo | Hình 3.8–3.11 |
| UC04 | Quản lí giảng viên | Cán bộ Phòng Đào tạo | Hình 3.13–3.16 |
| UC05 | Quản lí lớp học phần | Cán bộ Phòng Đào tạo; Giảng viên (chỉ xem lớp mình phụ trách) | Hình 3.18–3.21 |
| UC06 | Quản lí sinh viên trong lớp học phần | Cán bộ Phòng Đào tạo; Giảng viên phụ trách lớp | Hình 3.23–3.28 |
| UC07 | Phân công giảng dạy | Trưởng khoa | Hình 3.30 |
| UC08 | Duyệt và công bố bảng điểm | Giảng viên, Trưởng khoa, Cán bộ Phòng Đào tạo | Hình 3.31–3.34 |
| UC09 | Phúc khảo | Sinh viên, Cán bộ Phòng Đào tạo, Giảng viên | Hình 3.35–3.37 |
| UC10 | Tra cứu, theo dõi kết quả học tập | Sinh viên, Cố vấn học tập | Hình 3.38–3.39 |
| UC11 | Báo cáo sinh viên không đạt, bị cấm thi | Cán bộ Phòng Đào tạo, Lãnh đạo trường, Giảng viên | Hình 3.40 |

<p align="center"><b>Bảng 2.3. Các chức năng hỗ trợ</b></p>

| **Chức năng** | **Tác nhân** | **Mô tả** |
|---|---|---|
| Quản lí tài khoản | Quản trị hệ thống | Tạo tài khoản cán bộ; khóa, mở khóa; đặt lại mật khẩu; tạo tài khoản cho sinh viên chưa có. |
| Quản lí khoa | Quản trị hệ thống | Thêm, sửa, xóa khoa; bổ nhiệm Trưởng khoa. |
| Nhật ký hệ thống | Quản trị hệ thống | Xem nhật ký đăng nhập và thao tác theo thời gian, tài khoản, hành động. |
| Lịch sử sửa điểm | Quản trị hệ thống, Cán bộ Phòng Đào tạo | Tra cứu mọi lần sửa điểm: người sửa, thời gian, giá trị cũ, giá trị mới và lý do. |
| Quản lí lớp hành chính | Cán bộ Phòng Đào tạo (Lãnh đạo trường chỉ xem) | Thêm, sửa, xóa lớp; phân công cố vấn học tập; xếp lớp tự động; xem, xuất kết quả học tập của lớp. |
| Tổng quan | Cán bộ Phòng Đào tạo, Lãnh đạo trường | Số liệu tổng hợp về sinh viên, giảng viên, lớp học phần và tiến độ bảng điểm. |
| Tổng quan khoa | Trưởng khoa | Số giảng viên, lớp học phần, lớp chưa phân công, bảng điểm theo trạng thái và bảng điểm chờ duyệt của khoa. |
| Phổ điểm và tỷ lệ đạt | Cán bộ Phòng Đào tạo, Lãnh đạo trường, Giảng viên | Phổ điểm, tỷ lệ đạt theo môn học, giảng viên, lớp học phần; xuất Excel. |
| Cổng sinh viên, lịch học | Sinh viên | Trang cá nhân, các lớp trong học kỳ, lịch học theo học kỳ. |
| Đổi mật khẩu, đăng xuất | Người dùng (mọi tác nhân) | Đổi mật khẩu (bắt buộc với tài khoản sinh viên mới cấp, tài khoản vừa được đặt lại mật khẩu, và tài khoản cán bộ khi Quản trị hệ thống chọn bắt buộc đổi mật khẩu); kết thúc phiên làm việc. |

### 2.2.2. Đặc tả chi tiết các chức năng

#### 2.2.2.1. Đặc tả chức năng “Đăng nhập”

<p align="center"><b>Bảng 2.4. Đặc tả use case “Đăng nhập”</b></p>

<table>
  <tr>
    <td>Mã Use case</td>
    <td colspan="3">UC01</td>
    <td colspan="2">Tên Use case</td>
    <td colspan="2">Đăng nhập</td>
  </tr>
  <tr>
    <td>Tác nhân</td>
    <td colspan="7">Người dùng (Quản trị hệ thống, Cán bộ Phòng Đào tạo, Giảng viên, Sinh viên, Lãnh đạo trường)</td>
  </tr>
  <tr>
    <td>Mô tả</td>
    <td colspan="7">UC này cho phép người dùng đăng nhập vào hệ thống bằng tài khoản được cấp; sau khi đăng nhập, người dùng được chuyển tới trang chủ và menu theo vai trò của mình.</td>
  </tr>
  <tr>
    <td>Sự kiện kích hoạt<br>chức năng</td>
    <td colspan="7">UC bắt đầu khi người dùng truy cập website mà chưa đăng nhập.</td>
  </tr>
  <tr>
    <td>Tiền điều kiện</td>
    <td colspan="7">Người dùng đã có tài khoản (tài khoản cán bộ do Quản trị hệ thống tạo; tài khoản giảng viên, sinh viên được tạo cùng hồ sơ).</td>
  </tr>
  <tr>
    <td rowspan="7">Luồng sự kiện chính</td>
    <td>#</td>
    <td colspan="2"><b>Thực hiện bởi</b></td>
    <td colspan="4"><b>Hành động</b></td>
  </tr>
  <tr>
    <td>1</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Kiểm tra phiên làm việc; nếu chưa đăng nhập thì chuyển người dùng tới trang đăng nhập.</td>
  </tr>
  <tr>
    <td>2</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Hiển thị form đăng nhập.</td>
  </tr>
  <tr>
    <td>3</td>
    <td colspan="2">Người dùng</td>
    <td colspan="4">Nhập tên đăng nhập, mật khẩu và chọn “Đăng nhập”.</td>
  </tr>
  <tr>
    <td>4</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Kiểm tra tên đăng nhập, mật khẩu và trạng thái tài khoản.</td>
  </tr>
  <tr>
    <td>5</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Nạp thông tin theo vai trò: hồ sơ giảng viên (kèm vai trò Trưởng khoa, Cố vấn học tập nếu có) hoặc hồ sơ sinh viên; tạo phiên làm việc mới và ghi nhật ký đăng nhập.</td>
  </tr>
  <tr>
    <td>6</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Chuyển tới trang chủ theo vai trò: Quản trị vào trang Tài khoản, Phòng Đào tạo và Lãnh đạo vào trang Tổng quan, Giảng viên vào trang Lớp học phần, Sinh viên vào Cổng sinh viên. Menu chỉ hiển thị chức năng của vai trò đó.</td>
  </tr>
  <tr>
    <td rowspan="6">Luồng sự kiện thay thế</td>
    <td>#</td>
    <td colspan="2"><b>Thực hiện bởi</b></td>
    <td colspan="4"><b>Hành động</b></td>
  </tr>
  <tr>
    <td>4a</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Nếu bỏ trống tên đăng nhập hoặc mật khẩu, hiển thị thông báo lỗi.</td>
  </tr>
  <tr>
    <td>4b</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Nếu sai tên đăng nhập hoặc mật khẩu, hiển thị thông báo lỗi và ghi nhận lần sai; sai 5 lần liên tiếp thì tài khoản bị tạm khóa 5 phút.</td>
  </tr>
  <tr>
    <td>4c</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Nếu tài khoản đã bị Quản trị hệ thống khóa, hiển thị thông báo “Tài khoản đã bị khóa”.</td>
  </tr>
  <tr>
    <td>5a</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Nếu tài khoản giảng viên hoặc sinh viên chưa được gắn hồ sơ, hiển thị thông báo lỗi và không đăng nhập.</td>
  </tr>
  <tr>
    <td>6a</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Nếu tài khoản phải đổi mật khẩu (tài khoản sinh viên mới cấp, tài khoản vừa được đặt lại mật khẩu, và tài khoản cán bộ khi Quản trị hệ thống chọn bắt buộc đổi mật khẩu), chuyển tới trang Đổi mật khẩu; người dùng phải đổi xong mới dùng được các chức năng khác.</td>
  </tr>
  <tr>
    <td>Hậu điều kiện</td>
    <td colspan="7">Phiên làm việc được khởi tạo với quyền và vai trò của người dùng; người dùng ở trang chủ theo vai trò.</td>
  </tr>
</table>

#### 2.2.2.2. Đặc tả chức năng “Quản lí sinh viên”

<p align="center"><b>Bảng 2.5. Đặc tả use case “Quản lí sinh viên”</b></p>

<table>
  <tr>
    <td>Mã Use case</td>
    <td colspan="3">UC02</td>
    <td colspan="2">Tên Use case</td>
    <td colspan="2">Quản lí sinh viên</td>
  </tr>
  <tr>
    <td>Tác nhân</td>
    <td colspan="7">Cán bộ Phòng Đào tạo</td>
  </tr>
  <tr>
    <td>Mô tả</td>
    <td colspan="7">UC này cho phép Cán bộ Phòng Đào tạo xem, thêm, sửa, xóa hồ sơ sinh viên, nhập danh sách sinh viên từ tệp Excel và xuất Excel. Sinh viên mới được cấp tài khoản đăng nhập ngay khi thêm hồ sơ.</td>
  </tr>
  <tr>
    <td>Sự kiện kích hoạt<br>chức năng</td>
    <td colspan="7">UC bắt đầu khi Cán bộ Phòng Đào tạo chọn menu “Quản lý đào tạo › Sinh viên”.</td>
  </tr>
  <tr>
    <td>Tiền điều kiện</td>
    <td colspan="7">Cán bộ đã đăng nhập với quyền Phòng Đào tạo.</td>
  </tr>
  <tr>
    <td rowspan="11">Luồng sự kiện chính</td>
    <td>#</td>
    <td colspan="2"><b>Thực hiện bởi</b></td>
    <td colspan="4"><b>Hành động</b></td>
  </tr>
  <tr>
    <td>1</td>
    <td colspan="2">Cán bộ Phòng Đào tạo</td>
    <td colspan="4">Chọn menu Sinh viên.</td>
  </tr>
  <tr>
    <td>2</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Hiển thị danh sách sinh viên, thống kê theo trạng thái học tập và bộ lọc khóa, ngành, trạng thái.</td>
  </tr>
  <tr>
    <td>3</td>
    <td colspan="2">Cán bộ Phòng Đào tạo</td>
    <td colspan="4">Luồng thêm sinh viên: chọn “Thêm sinh viên”, nhập khóa nhập học.</td>
  </tr>
  <tr>
    <td>4</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Hiển thị form thêm sinh viên kèm mã sinh viên dự kiến.</td>
  </tr>
  <tr>
    <td>5</td>
    <td colspan="2">Cán bộ Phòng Đào tạo</td>
    <td colspan="4">Nhập thông tin, chọn lớp hành chính, ảnh đại diện và nhấn “Lưu”.</td>
  </tr>
  <tr>
    <td>6</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Kiểm tra dữ liệu, sinh mã sinh viên, lưu hồ sơ và cấp tài khoản (tên đăng nhập, mật khẩu ban đầu là mã sinh viên, buộc đổi mật khẩu ở lần đăng nhập đầu); thông báo thành công.</td>
  </tr>
  <tr>
    <td>7</td>
    <td colspan="2">Cán bộ Phòng Đào tạo</td>
    <td colspan="4">Luồng sửa sinh viên: chọn “Sửa” ở dòng sinh viên, chỉnh thông tin và nhấn “Lưu”.</td>
  </tr>
  <tr>
    <td>8</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Kiểm tra dữ liệu, cập nhật hồ sơ và họ tên trên tài khoản; thông báo thành công.</td>
  </tr>
  <tr>
    <td>9</td>
    <td colspan="2">Cán bộ Phòng Đào tạo</td>
    <td colspan="4">Luồng xóa sinh viên: chọn “Xóa” ở dòng sinh viên và xác nhận.</td>
  </tr>
  <tr>
    <td>10</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Xóa hồ sơ, tài khoản đăng nhập và ảnh đại diện của sinh viên; thông báo thành công.</td>
  </tr>
  <tr>
    <td rowspan="7">Luồng sự kiện thay thế</td>
    <td>#</td>
    <td colspan="2"><b>Thực hiện bởi</b></td>
    <td colspan="4"><b>Hành động</b></td>
  </tr>
  <tr>
    <td>2a</td>
    <td colspan="2">Cán bộ Phòng Đào tạo</td>
    <td colspan="4">Chọn điều kiện lọc hoặc nhập từ khóa tìm kiếm; hệ thống hiển thị danh sách đã lọc.</td>
  </tr>
  <tr>
    <td>2b</td>
    <td colspan="2">Cán bộ Phòng Đào tạo</td>
    <td colspan="4">Chọn “Nhập Excel” và tải lên tệp danh sách sinh viên; hệ thống kiểm tra toàn bộ tệp, sinh mã và cấp tài khoản cho từng sinh viên. Tệp có dòng lỗi thì không nhập dòng nào và báo lỗi theo từng dòng.</td>
  </tr>
  <tr>
    <td>2c</td>
    <td colspan="2">Cán bộ Phòng Đào tạo</td>
    <td colspan="4">Chọn “Xuất Excel”; hệ thống tạo tệp danh sách sinh viên theo bộ lọc đang chọn.</td>
  </tr>
  <tr>
    <td>6a, 8a</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Nếu dữ liệu không hợp lệ (khóa sai định dạng, lớp hành chính không tồn tại, ảnh sai định dạng hoặc quá 2 MB), hiển thị thông báo lỗi và không lưu.</td>
  </tr>
  <tr>
    <td>9a</td>
    <td colspan="2">Cán bộ Phòng Đào tạo</td>
    <td colspan="4">Chọn “Hủy” ở hộp thoại xác nhận; hệ thống không xóa.</td>
  </tr>
  <tr>
    <td>10a</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Nếu sinh viên đã tham gia lớp học phần, từ chối xóa và hiển thị thông báo lỗi.</td>
  </tr>
  <tr>
    <td>Hậu điều kiện</td>
    <td colspan="7">Hồ sơ và tài khoản sinh viên được cập nhật trong cơ sở dữ liệu.</td>
  </tr>
</table>

#### 2.2.2.3. Đặc tả chức năng “Quản lí môn học”

<p align="center"><b>Bảng 2.6. Đặc tả use case “Quản lí môn học”</b></p>

<table>
  <tr>
    <td>Mã Use case</td>
    <td colspan="3">UC03</td>
    <td colspan="2">Tên Use case</td>
    <td colspan="2">Quản lí môn học</td>
  </tr>
  <tr>
    <td>Tác nhân</td>
    <td colspan="7">Cán bộ Phòng Đào tạo</td>
  </tr>
  <tr>
    <td>Mô tả</td>
    <td colspan="7">UC này cho phép Cán bộ Phòng Đào tạo xem, thêm, sửa, xóa môn học. Mỗi môn học thuộc một khoa và có tỷ lệ điểm TX1, TX2, Thi riêng.</td>
  </tr>
  <tr>
    <td>Sự kiện kích hoạt<br>chức năng</td>
    <td colspan="7">UC bắt đầu khi Cán bộ Phòng Đào tạo chọn menu “Quản lý đào tạo › Môn học”.</td>
  </tr>
  <tr>
    <td>Tiền điều kiện</td>
    <td colspan="7">Cán bộ đã đăng nhập với quyền Phòng Đào tạo.</td>
  </tr>
  <tr>
    <td rowspan="11">Luồng sự kiện chính</td>
    <td>#</td>
    <td colspan="2"><b>Thực hiện bởi</b></td>
    <td colspan="4"><b>Hành động</b></td>
  </tr>
  <tr>
    <td>1</td>
    <td colspan="2">Cán bộ Phòng Đào tạo</td>
    <td colspan="4">Chọn menu Môn học.</td>
  </tr>
  <tr>
    <td>2</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Hiển thị danh sách môn học.</td>
  </tr>
  <tr>
    <td>3</td>
    <td colspan="2">Cán bộ Phòng Đào tạo</td>
    <td colspan="4">Luồng thêm môn học: chọn “Thêm môn học”.</td>
  </tr>
  <tr>
    <td>4</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Hiển thị form thêm môn học kèm mã môn dự kiến.</td>
  </tr>
  <tr>
    <td>5</td>
    <td colspan="2">Cán bộ Phòng Đào tạo</td>
    <td colspan="4">Nhập tên môn, số tín chỉ, khoa quản lý, tỷ lệ điểm TX1, TX2, Thi và nhấn “Lưu”.</td>
  </tr>
  <tr>
    <td>6</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Kiểm tra dữ liệu, sinh mã môn, lưu môn học và thông báo thành công.</td>
  </tr>
  <tr>
    <td>7</td>
    <td colspan="2">Cán bộ Phòng Đào tạo</td>
    <td colspan="4">Luồng sửa môn học: chọn “Sửa” ở dòng môn học, chỉnh thông tin và nhấn “Lưu”.</td>
  </tr>
  <tr>
    <td>8</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Kiểm tra dữ liệu, cập nhật môn học; nếu tỷ lệ điểm thay đổi thì tính lại điểm tổng kết các lớp của môn có bảng điểm còn “Đang nhập” và ghi lịch sử sửa điểm; thông báo thành công.</td>
  </tr>
  <tr>
    <td>9</td>
    <td colspan="2">Cán bộ Phòng Đào tạo</td>
    <td colspan="4">Luồng xóa môn học: chọn “Xóa” ở dòng môn học và xác nhận.</td>
  </tr>
  <tr>
    <td>10</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Xóa môn học và thông báo thành công.</td>
  </tr>
  <tr>
    <td rowspan="4">Luồng sự kiện thay thế</td>
    <td>#</td>
    <td colspan="2"><b>Thực hiện bởi</b></td>
    <td colspan="4"><b>Hành động</b></td>
  </tr>
  <tr>
    <td>6a, 8a</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Nếu dữ liệu không hợp lệ (tổng tỷ lệ điểm khác 100%, khoa không tồn tại), hiển thị thông báo lỗi và không lưu.</td>
  </tr>
  <tr>
    <td>9a</td>
    <td colspan="2">Cán bộ Phòng Đào tạo</td>
    <td colspan="4">Chọn “Hủy” ở hộp thoại xác nhận; hệ thống không xóa.</td>
  </tr>
  <tr>
    <td>10a</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Nếu môn học đã có lớp học phần, từ chối xóa và hiển thị thông báo lỗi.</td>
  </tr>
  <tr>
    <td>Hậu điều kiện</td>
    <td colspan="7">Danh mục môn học được cập nhật; bảng điểm đã gửi duyệt hoặc đã công bố giữ nguyên kết quả.</td>
  </tr>
</table>

#### 2.2.2.4. Đặc tả chức năng “Quản lí giảng viên”

<p align="center"><b>Bảng 2.7. Đặc tả use case “Quản lí giảng viên”</b></p>

<table>
  <tr>
    <td>Mã Use case</td>
    <td colspan="3">UC04</td>
    <td colspan="2">Tên Use case</td>
    <td colspan="2">Quản lí giảng viên</td>
  </tr>
  <tr>
    <td>Tác nhân</td>
    <td colspan="7">Cán bộ Phòng Đào tạo</td>
  </tr>
  <tr>
    <td>Mô tả</td>
    <td colspan="7">UC này cho phép Cán bộ Phòng Đào tạo xem, thêm, sửa, xóa giảng viên. Mỗi giảng viên thuộc một khoa và có một tài khoản đăng nhập với quyền Giảng viên.</td>
  </tr>
  <tr>
    <td>Sự kiện kích hoạt<br>chức năng</td>
    <td colspan="7">UC bắt đầu khi Cán bộ Phòng Đào tạo chọn menu “Quản lý đào tạo › Giảng viên”.</td>
  </tr>
  <tr>
    <td>Tiền điều kiện</td>
    <td colspan="7">Cán bộ đã đăng nhập với quyền Phòng Đào tạo.</td>
  </tr>
  <tr>
    <td rowspan="11">Luồng sự kiện chính</td>
    <td>#</td>
    <td colspan="2"><b>Thực hiện bởi</b></td>
    <td colspan="4"><b>Hành động</b></td>
  </tr>
  <tr>
    <td>1</td>
    <td colspan="2">Cán bộ Phòng Đào tạo</td>
    <td colspan="4">Chọn menu Giảng viên.</td>
  </tr>
  <tr>
    <td>2</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Hiển thị danh sách giảng viên, cho lọc theo học hàm, học vị.</td>
  </tr>
  <tr>
    <td>3</td>
    <td colspan="2">Cán bộ Phòng Đào tạo</td>
    <td colspan="4">Luồng thêm giảng viên: chọn “Thêm giảng viên”.</td>
  </tr>
  <tr>
    <td>4</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Hiển thị form thêm giảng viên kèm mã giảng viên dự kiến.</td>
  </tr>
  <tr>
    <td>5</td>
    <td colspan="2">Cán bộ Phòng Đào tạo</td>
    <td colspan="4">Nhập thông tin, chọn khoa, nhập mật khẩu ban đầu, chọn ảnh và nhấn “Lưu”.</td>
  </tr>
  <tr>
    <td>6</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Kiểm tra dữ liệu; trong một giao dịch, tạo tài khoản quyền Giảng viên (tên đăng nhập là mã giảng viên) và hồ sơ giảng viên; thông báo thành công kèm tên đăng nhập.</td>
  </tr>
  <tr>
    <td>7</td>
    <td colspan="2">Cán bộ Phòng Đào tạo</td>
    <td colspan="4">Luồng sửa giảng viên: chọn “Sửa”, chỉnh thông tin, khoa, có thể nhập mật khẩu mới, rồi nhấn “Lưu”.</td>
  </tr>
  <tr>
    <td>8</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Kiểm tra dữ liệu, cập nhật hồ sơ, mật khẩu (nếu có) và họ tên trên tài khoản; thông báo thành công.</td>
  </tr>
  <tr>
    <td>9</td>
    <td colspan="2">Cán bộ Phòng Đào tạo</td>
    <td colspan="4">Luồng xóa giảng viên: chọn “Xóa” ở dòng giảng viên và xác nhận.</td>
  </tr>
  <tr>
    <td>10</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Xóa hồ sơ, tài khoản và ảnh đại diện của giảng viên; thông báo thành công.</td>
  </tr>
  <tr>
    <td rowspan="6">Luồng sự kiện thay thế</td>
    <td>#</td>
    <td colspan="2"><b>Thực hiện bởi</b></td>
    <td colspan="4"><b>Hành động</b></td>
  </tr>
  <tr>
    <td>6a, 8a</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Nếu dữ liệu không hợp lệ hoặc khoa không tồn tại, hiển thị thông báo lỗi; giao dịch bị hủy, dữ liệu không thay đổi.</td>
  </tr>
  <tr>
    <td>6b</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Nếu tên đăng nhập đã tồn tại, hiển thị thông báo lỗi và không lưu.</td>
  </tr>
  <tr>
    <td>8b</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Nếu giảng viên đang là Trưởng khoa mà bị chuyển sang khoa khác, từ chối và yêu cầu đổi Trưởng khoa trước.</td>
  </tr>
  <tr>
    <td>9a</td>
    <td colspan="2">Cán bộ Phòng Đào tạo</td>
    <td colspan="4">Chọn “Hủy” ở hộp thoại xác nhận; hệ thống không xóa.</td>
  </tr>
  <tr>
    <td>10a</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Nếu giảng viên đang phụ trách lớp học phần, hoặc đang là Trưởng khoa hay cố vấn học tập, từ chối xóa và yêu cầu đổi người phụ trách trước.</td>
  </tr>
  <tr>
    <td>Hậu điều kiện</td>
    <td colspan="7">Hồ sơ và tài khoản giảng viên được cập nhật trong cơ sở dữ liệu.</td>
  </tr>
</table>

#### 2.2.2.5. Đặc tả chức năng “Quản lí lớp học phần”

<p align="center"><b>Bảng 2.8. Đặc tả use case “Quản lí lớp học phần”</b></p>

<table>
  <tr>
    <td>Mã Use case</td>
    <td colspan="3">UC05</td>
    <td colspan="2">Tên Use case</td>
    <td colspan="2">Quản lí lớp học phần</td>
  </tr>
  <tr>
    <td>Tác nhân</td>
    <td colspan="7">Cán bộ Phòng Đào tạo; Giảng viên (chỉ xem lớp mình phụ trách)</td>
  </tr>
  <tr>
    <td>Mô tả</td>
    <td colspan="7">UC này cho phép Cán bộ Phòng Đào tạo mở lớp học phần theo năm học, học kỳ, sửa và xóa lớp; giảng viên xem các lớp mình được phân công.</td>
  </tr>
  <tr>
    <td>Sự kiện kích hoạt<br>chức năng</td>
    <td colspan="7">UC bắt đầu khi người dùng chọn menu “Lớp học phần”.</td>
  </tr>
  <tr>
    <td>Tiền điều kiện</td>
    <td colspan="7">Người dùng đã đăng nhập với quyền Phòng Đào tạo hoặc Giảng viên.</td>
  </tr>
  <tr>
    <td rowspan="11">Luồng sự kiện chính</td>
    <td>#</td>
    <td colspan="2"><b>Thực hiện bởi</b></td>
    <td colspan="4"><b>Hành động</b></td>
  </tr>
  <tr>
    <td>1</td>
    <td colspan="2">Người dùng</td>
    <td colspan="4">Chọn menu Lớp học phần.</td>
  </tr>
  <tr>
    <td>2</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Hiển thị danh sách lớp (lọc theo năm học, học kỳ, thứ) kèm sĩ số và trạng thái bảng điểm; Phòng Đào tạo thấy mọi lớp và cảnh báo các lớp quá hạn nộp điểm.</td>
  </tr>
  <tr>
    <td>3</td>
    <td colspan="2">Cán bộ Phòng Đào tạo</td>
    <td colspan="4">Luồng tạo lớp: chọn “Tạo lớp học phần”, chọn năm học, học kỳ.</td>
  </tr>
  <tr>
    <td>4</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Hiển thị form kèm mã lớp dự kiến.</td>
  </tr>
  <tr>
    <td>5</td>
    <td colspan="2">Cán bộ Phòng Đào tạo</td>
    <td colspan="4">Chọn môn học, giảng viên (có thể để trống), lịch học (thứ, buổi), sĩ số tối đa, số buổi học và nhấn “Lưu”.</td>
  </tr>
  <tr>
    <td>6</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Kiểm tra dữ liệu và lịch dạy của giảng viên, lưu lớp với trạng thái “Mở đăng ký”, bảng điểm “Đang nhập”; thông báo thành công.</td>
  </tr>
  <tr>
    <td>7</td>
    <td colspan="2">Cán bộ Phòng Đào tạo</td>
    <td colspan="4">Luồng sửa lớp: chọn “Sửa” ở dòng lớp, chỉnh thông tin và nhấn “Lưu”.</td>
  </tr>
  <tr>
    <td>8</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Kiểm tra dữ liệu, cập nhật lớp; nếu đổi môn học thì tính lại điểm tổng kết theo tỷ lệ của môn mới và ghi lịch sử sửa điểm; thông báo thành công.</td>
  </tr>
  <tr>
    <td>9</td>
    <td colspan="2">Cán bộ Phòng Đào tạo</td>
    <td colspan="4">Luồng xóa lớp: chọn “Xóa” ở dòng lớp và xác nhận.</td>
  </tr>
  <tr>
    <td>10</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Xóa lớp học phần và thông báo thành công.</td>
  </tr>
  <tr>
    <td rowspan="7">Luồng sự kiện thay thế</td>
    <td>#</td>
    <td colspan="2"><b>Thực hiện bởi</b></td>
    <td colspan="4"><b>Hành động</b></td>
  </tr>
  <tr>
    <td>2a</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Nếu người dùng là Giảng viên, chỉ hiển thị các lớp mình phụ trách và không có chức năng tạo, sửa, xóa.</td>
  </tr>
  <tr>
    <td>6a, 8a</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Nếu dữ liệu không hợp lệ hoặc môn học, giảng viên không tồn tại, hiển thị thông báo lỗi.</td>
  </tr>
  <tr>
    <td>6b, 8b</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Nếu giảng viên đã có lịch dạy lớp khác cùng năm học, học kỳ, thứ, buổi, hiển thị thông báo trùng lịch.</td>
  </tr>
  <tr>
    <td>7a, 9a</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Nếu bảng điểm của lớp không còn “Đang nhập”, nút Sửa, Xóa bị ẩn; hệ thống vẫn kiểm tra lại và từ chối.</td>
  </tr>
  <tr>
    <td>8c</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Nếu sĩ số tối đa nhỏ hơn số sinh viên đang có trong lớp, hiển thị thông báo lỗi.</td>
  </tr>
  <tr>
    <td>10a</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Nếu lớp đã có sinh viên (dù chưa có điểm), từ chối xóa.</td>
  </tr>
  <tr>
    <td>Hậu điều kiện</td>
    <td colspan="7">Lớp học phần được cập nhật; lớp chưa có giảng viên chờ Trưởng khoa phân công (UC07).</td>
  </tr>
</table>

#### 2.2.2.6. Đặc tả chức năng “Quản lí sinh viên trong lớp học phần”

<p align="center"><b>Bảng 2.9. Đặc tả use case “Quản lí sinh viên trong lớp học phần”</b></p>

<table>
  <tr>
    <td>Mã Use case</td>
    <td colspan="3">UC06</td>
    <td colspan="2">Tên Use case</td>
    <td colspan="2">Quản lí sinh viên trong lớp học phần</td>
  </tr>
  <tr>
    <td>Tác nhân</td>
    <td colspan="7">Cán bộ Phòng Đào tạo; Giảng viên phụ trách lớp</td>
  </tr>
  <tr>
    <td>Mô tả</td>
    <td colspan="7">UC này cho phép Cán bộ Phòng Đào tạo thêm, xóa sinh viên trong lớp học phần; giảng viên phụ trách nhập điểm TX1, TX2, Thi và số buổi vắng trên web hoặc từ tệp Excel; người dùng xem kết quả từng sinh viên và xuất Excel.</td>
  </tr>
  <tr>
    <td>Sự kiện kích hoạt<br>chức năng</td>
    <td colspan="7">UC bắt đầu khi người dùng chọn “Danh sách sinh viên” ở một lớp trong danh sách lớp học phần.</td>
  </tr>
  <tr>
    <td>Tiền điều kiện</td>
    <td colspan="7">Người dùng đã đăng nhập với quyền Phòng Đào tạo hoặc Giảng viên.</td>
  </tr>
  <tr>
    <td rowspan="13">Luồng sự kiện chính</td>
    <td>#</td>
    <td colspan="2"><b>Thực hiện bởi</b></td>
    <td colspan="4"><b>Hành động</b></td>
  </tr>
  <tr>
    <td>1</td>
    <td colspan="2">Người dùng</td>
    <td colspan="4">Chọn lớp học phần và nhấn “Danh sách sinh viên”.</td>
  </tr>
  <tr>
    <td>2</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Hiển thị sinh viên trong lớp, điểm, kết quả (Đạt, Không đạt, Cấm thi, Chưa có điểm), điểm trung bình, tỷ lệ đạt và trạng thái bảng điểm.</td>
  </tr>
  <tr>
    <td>3</td>
    <td colspan="2">Cán bộ Phòng Đào tạo</td>
    <td colspan="4">Luồng thêm sinh viên: nhấn “Thêm sinh viên”, chọn các sinh viên chưa có trong lớp và nhấn “Thêm vào lớp”.</td>
  </tr>
  <tr>
    <td>4</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Bỏ qua sinh viên đã trong lớp hoặc bị trùng lịch, thêm các sinh viên còn lại với điểm để trống, số buổi vắng bằng 0; thông báo số sinh viên đã thêm.</td>
  </tr>
  <tr>
    <td>5</td>
    <td colspan="2">Cán bộ Phòng Đào tạo</td>
    <td colspan="4">Luồng xóa sinh viên: nhấn “Xóa khỏi lớp” ở dòng sinh viên và xác nhận.</td>
  </tr>
  <tr>
    <td>6</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Xóa sinh viên (kèm điểm) khỏi lớp và thông báo thành công.</td>
  </tr>
  <tr>
    <td>7</td>
    <td colspan="2">Giảng viên</td>
    <td colspan="4">Luồng nhập điểm: nhập TX1, TX2, Thi, số buổi vắng của một sinh viên và nhấn “Lưu điểm”.</td>
  </tr>
  <tr>
    <td>8</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Kiểm tra dữ liệu, tính điểm tổng kết theo tỷ lệ của môn, ghi lịch sử sửa điểm; hiển thị điểm tổng kết, điểm chữ mới.</td>
  </tr>
  <tr>
    <td>9</td>
    <td colspan="2">Giảng viên</td>
    <td colspan="4">Luồng nhập điểm từ Excel: chọn tệp (Mã SV, Họ tên, Số buổi vắng, TX1, TX2, Thi) và nhấn “Nhập Excel”.</td>
  </tr>
  <tr>
    <td>10</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Kiểm tra từng dòng, cập nhật điểm của các sinh viên trong lớp, ghi lịch sử sửa điểm; thông báo số sinh viên đã cập nhật.</td>
  </tr>
  <tr>
    <td>11</td>
    <td colspan="2">Người dùng</td>
    <td colspan="4">Luồng xuất Excel: nhấn “Xuất Excel”.</td>
  </tr>
  <tr>
    <td>12</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Tạo tệp .xlsx danh sách, điểm của lớp để người dùng tải về.</td>
  </tr>
  <tr>
    <td rowspan="9">Luồng sự kiện thay thế</td>
    <td>#</td>
    <td colspan="2"><b>Thực hiện bởi</b></td>
    <td colspan="4"><b>Hành động</b></td>
  </tr>
  <tr>
    <td>1a</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Nếu giảng viên mở lớp không do mình phụ trách, trả về mã lỗi 403 “Bạn không có quyền truy cập lớp này”.</td>
  </tr>
  <tr>
    <td>3a, 5a, 7a, 9a</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Nếu bảng điểm không còn “Đang nhập”, các chức năng thêm, xóa sinh viên và nhập điểm bị ẩn, và bị từ chối nếu được gọi trực tiếp.</td>
  </tr>
  <tr>
    <td>4a</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Nếu tổng số sinh viên vượt sĩ số tối đa, không thêm sinh viên nào và hiển thị thông báo lỗi.</td>
  </tr>
  <tr>
    <td>6a</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Nếu sinh viên đã có đơn phúc khảo ở lớp này, từ chối xóa.</td>
  </tr>
  <tr>
    <td>7b</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Nếu Cán bộ Phòng Đào tạo hoặc giảng viên không phụ trách lớp gọi chức năng nhập điểm, trả về mã lỗi 403.</td>
  </tr>
  <tr>
    <td>8a</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Nếu điểm ngoài khoảng 0–10 hoặc sinh viên không thuộc lớp, hiển thị thông báo lỗi và không lưu.</td>
  </tr>
  <tr>
    <td>10a</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Nếu tệp có dòng lỗi (điểm sai, mã sinh viên lặp hoặc không thuộc lớp), hiển thị lỗi theo từng dòng và không lưu dòng nào.</td>
  </tr>
  <tr>
    <td>12a</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Trưởng khoa xuất được cả các lớp có môn thuộc khoa mình; người dùng không có quyền với lớp nhận mã lỗi 403.</td>
  </tr>
  <tr>
    <td>Hậu điều kiện</td>
    <td colspan="7">Danh sách lớp và điểm được cập nhật; mỗi lần sửa điểm có một dòng lịch sử ghi người sửa, thời gian, giá trị cũ và giá trị mới.</td>
  </tr>
</table>

#### 2.2.2.7. Đặc tả chức năng “Phân công giảng dạy”

<p align="center"><b>Bảng 2.10. Đặc tả use case “Phân công giảng dạy”</b></p>

<table>
  <tr>
    <td>Mã Use case</td>
    <td colspan="3">UC07</td>
    <td colspan="2">Tên Use case</td>
    <td colspan="2">Phân công giảng dạy</td>
  </tr>
  <tr>
    <td>Tác nhân</td>
    <td colspan="7">Trưởng khoa</td>
  </tr>
  <tr>
    <td>Mô tả</td>
    <td colspan="7">UC này cho phép Trưởng khoa phân công hoặc đổi giảng viên của khoa dạy các lớp học phần có môn thuộc khoa.</td>
  </tr>
  <tr>
    <td>Sự kiện kích hoạt<br>chức năng</td>
    <td colspan="7">UC bắt đầu khi Trưởng khoa chọn menu “Trưởng khoa › Phân công giảng dạy”.</td>
  </tr>
  <tr>
    <td>Tiền điều kiện</td>
    <td colspan="7">Người dùng đã đăng nhập với quyền Giảng viên và đang là Trưởng khoa; lớp học phần đã được Phòng Đào tạo mở.</td>
  </tr>
  <tr>
    <td rowspan="5">Luồng sự kiện chính</td>
    <td>#</td>
    <td colspan="2"><b>Thực hiện bởi</b></td>
    <td colspan="4"><b>Hành động</b></td>
  </tr>
  <tr>
    <td>1</td>
    <td colspan="2">Trưởng khoa</td>
    <td colspan="4">Chọn menu Phân công giảng dạy, chọn năm học, học kỳ.</td>
  </tr>
  <tr>
    <td>2</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Hiển thị các lớp học phần của khoa, giảng viên đang dạy và số lớp của mỗi giảng viên.</td>
  </tr>
  <tr>
    <td>3</td>
    <td colspan="2">Trưởng khoa</td>
    <td colspan="4">Chọn giảng viên cho một lớp và nhấn “Lưu”.</td>
  </tr>
  <tr>
    <td>4</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Kiểm tra dữ liệu, lưu phân công, ghi nhật ký; hiển thị bảng phân công đã cập nhật.</td>
  </tr>
  <tr>
    <td rowspan="7">Luồng sự kiện thay thế</td>
    <td>#</td>
    <td colspan="2"><b>Thực hiện bởi</b></td>
    <td colspan="4"><b>Hành động</b></td>
  </tr>
  <tr>
    <td>1a</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Nếu người dùng không phải Trưởng khoa, trả về mã lỗi 403.</td>
  </tr>
  <tr>
    <td>4a</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Nếu lớp không thuộc khoa, trả về mã lỗi 403.</td>
  </tr>
  <tr>
    <td>4b</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Nếu bảng điểm của lớp đã gửi duyệt hoặc đã công bố, thông báo không thể đổi giảng viên.</td>
  </tr>
  <tr>
    <td>4c</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Nếu giảng viên được chọn không thuộc khoa, yêu cầu chọn giảng viên thuộc khoa.</td>
  </tr>
  <tr>
    <td>4d</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Nếu giảng viên bị trùng lịch (cùng năm học, học kỳ, thứ, buổi), hiển thị thông báo trùng lịch.</td>
  </tr>
  <tr>
    <td>4e</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Nếu chọn lại đúng giảng viên đang dạy, chỉ thông báo lớp đã do giảng viên đó phụ trách, không lưu.</td>
  </tr>
  <tr>
    <td>Hậu điều kiện</td>
    <td colspan="7">Lớp học phần có giảng viên phụ trách; lớp xuất hiện trong danh sách lớp của giảng viên đó.</td>
  </tr>
</table>

#### 2.2.2.8. Đặc tả chức năng “Duyệt và công bố bảng điểm”

<p align="center"><b>Bảng 2.11. Đặc tả use case “Duyệt và công bố bảng điểm”</b></p>

<table>
  <tr>
    <td>Mã Use case</td>
    <td colspan="3">UC08</td>
    <td colspan="2">Tên Use case</td>
    <td colspan="2">Duyệt và công bố bảng điểm</td>
  </tr>
  <tr>
    <td>Tác nhân</td>
    <td colspan="7">Giảng viên, Trưởng khoa, Cán bộ Phòng Đào tạo</td>
  </tr>
  <tr>
    <td>Mô tả</td>
    <td colspan="7">UC này mô tả quy trình bảng điểm của một lớp học phần: giảng viên gửi duyệt, Trưởng khoa của khoa quản lý môn duyệt hoặc trả lại, Phòng Đào tạo công bố, trả lại bảng điểm đã duyệt hoặc mở lại bảng điểm đã công bố. Bảng điểm lần lượt đi qua các trạng thái Đang nhập, Chờ duyệt, Đã duyệt và Đã công bố.</td>
  </tr>
  <tr>
    <td>Sự kiện kích hoạt<br>chức năng</td>
    <td colspan="7">UC bắt đầu khi giảng viên mở bảng điểm lớp mình dạy (menu “Bảng điểm”) và chọn gửi duyệt.</td>
  </tr>
  <tr>
    <td>Tiền điều kiện</td>
    <td colspan="7">Giảng viên đã nhập điểm cho lớp; bảng điểm đang ở trạng thái “Đang nhập”.</td>
  </tr>
  <tr>
    <td rowspan="7">Luồng sự kiện chính</td>
    <td>#</td>
    <td colspan="2"><b>Thực hiện bởi</b></td>
    <td colspan="4"><b>Hành động</b></td>
  </tr>
  <tr>
    <td>1</td>
    <td colspan="2">Giảng viên</td>
    <td colspan="4">Mở bảng điểm lớp mình dạy, nhấn “Gửi duyệt” và xác nhận.</td>
  </tr>
  <tr>
    <td>2</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Kiểm tra đủ điểm; sinh viên vắng quá tỷ lệ quy định được ghi điểm thi 0 (cấm thi); chuyển bảng điểm sang “Chờ duyệt” và ghi nhật ký.</td>
  </tr>
  <tr>
    <td>3</td>
    <td colspan="2">Trưởng khoa</td>
    <td colspan="4">Mở bảng điểm chờ duyệt của lớp thuộc khoa, nhấn “Duyệt” và xác nhận.</td>
  </tr>
  <tr>
    <td>4</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Chuyển bảng điểm sang “Đã duyệt” và ghi nhật ký.</td>
  </tr>
  <tr>
    <td>5</td>
    <td colspan="2">Cán bộ Phòng Đào tạo</td>
    <td colspan="4">Mở bảng điểm đã duyệt (menu “Duyệt &amp; công bố điểm”), nhấn “Công bố” và xác nhận; có thể chọn nhiều lớp để công bố một lần.</td>
  </tr>
  <tr>
    <td>6</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Chuyển bảng điểm sang “Đã công bố”, khóa lớp, ghi ngày và người công bố; sinh viên xem được điểm và bắt đầu tính hạn phúc khảo.</td>
  </tr>
  <tr>
    <td rowspan="8">Luồng sự kiện thay thế</td>
    <td>#</td>
    <td colspan="2"><b>Thực hiện bởi</b></td>
    <td colspan="4"><b>Hành động</b></td>
  </tr>
  <tr>
    <td>2a</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Nếu lớp chưa có sinh viên hoặc còn sinh viên thiếu điểm, hiển thị danh sách sinh viên còn thiếu điểm và không gửi.</td>
  </tr>
  <tr>
    <td>2b</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Nếu người gửi không dạy lớp hoặc bảng điểm không ở “Đang nhập”, từ chối gửi.</td>
  </tr>
  <tr>
    <td>3a</td>
    <td colspan="2">Trưởng khoa</td>
    <td colspan="4">Chọn “Trả lại” và nhập lý do (5–450 ký tự); hệ thống chuyển bảng điểm về “Đang nhập” kèm lý do; giảng viên sửa điểm rồi gửi lại từ bước 1.</td>
  </tr>
  <tr>
    <td>4a</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Nếu người duyệt không phải Trưởng khoa của khoa quản lý môn, hoặc bảng điểm không ở “Chờ duyệt”, hiển thị thông báo lỗi.</td>
  </tr>
  <tr>
    <td>5a</td>
    <td colspan="2">Cán bộ Phòng Đào tạo</td>
    <td colspan="4">Trả lại bảng điểm đã duyệt cho giảng viên kèm lý do (như bước 3a).</td>
  </tr>
  <tr>
    <td>6a</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Nếu bảng điểm chưa được duyệt, thông báo chỉ công bố được bảng điểm đã duyệt.</td>
  </tr>
  <tr>
    <td>6b</td>
    <td colspan="2">Cán bộ Phòng Đào tạo</td>
    <td colspan="4">Mở lại bảng điểm đã công bố kèm lý do; bảng điểm về “Đang nhập”, lớp về “Mở đăng ký”, sinh viên tạm không xem được điểm; quy trình lặp lại từ bước 1.</td>
  </tr>
  <tr>
    <td>Hậu điều kiện</td>
    <td colspan="7">Bảng điểm ở trạng thái mới; mỗi lần đổi trạng thái có một dòng nhật ký, hiển thị ở mục “Quá trình” của trang bảng điểm.</td>
  </tr>
</table>

#### 2.2.2.9. Đặc tả chức năng “Phúc khảo”

<p align="center"><b>Bảng 2.12. Đặc tả use case “Phúc khảo”</b></p>

<table>
  <tr>
    <td>Mã Use case</td>
    <td colspan="3">UC09</td>
    <td colspan="2">Tên Use case</td>
    <td colspan="2">Phúc khảo</td>
  </tr>
  <tr>
    <td>Tác nhân</td>
    <td colspan="7">Sinh viên, Cán bộ Phòng Đào tạo, Giảng viên</td>
  </tr>
  <tr>
    <td>Mô tả</td>
    <td colspan="7">UC này cho phép sinh viên gửi đơn phúc khảo điểm thi, Phòng Đào tạo tiếp nhận đơn và giảng viên dạy lớp chấm lại. Đơn có các trạng thái Chờ tiếp nhận, Đã chuyển GV, Đã có kết quả hoặc Từ chối.</td>
  </tr>
  <tr>
    <td>Sự kiện kích hoạt<br>chức năng</td>
    <td colspan="7">UC bắt đầu khi sinh viên chọn menu “Phúc khảo” ở cổng sinh viên.</td>
  </tr>
  <tr>
    <td>Tiền điều kiện</td>
    <td colspan="7">Bảng điểm của học phần đã được công bố và còn trong thời hạn phúc khảo.</td>
  </tr>
  <tr>
    <td rowspan="10">Luồng sự kiện chính</td>
    <td>#</td>
    <td colspan="2"><b>Thực hiện bởi</b></td>
    <td colspan="4"><b>Hành động</b></td>
  </tr>
  <tr>
    <td>1</td>
    <td colspan="2">Sinh viên</td>
    <td colspan="4">Chọn menu Phúc khảo.</td>
  </tr>
  <tr>
    <td>2</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Hiển thị các đơn đã gửi và form gửi đơn với các học phần được phép phúc khảo.</td>
  </tr>
  <tr>
    <td>3</td>
    <td colspan="2">Sinh viên</td>
    <td colspan="4">Chọn học phần, nhập lý do, nhấn “Gửi” và xác nhận.</td>
  </tr>
  <tr>
    <td>4</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Kiểm tra điều kiện, lưu đơn với trạng thái “Chờ tiếp nhận” kèm điểm thi hiện tại.</td>
  </tr>
  <tr>
    <td>5</td>
    <td colspan="2">Cán bộ Phòng Đào tạo</td>
    <td colspan="4">Mở danh sách đơn chờ tiếp nhận, nhấn “Chuyển GV” và xác nhận.</td>
  </tr>
  <tr>
    <td>6</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Chuyển đơn sang “Đã chuyển GV”; đơn hiện trong danh sách phúc khảo của giảng viên dạy lớp.</td>
  </tr>
  <tr>
    <td>7</td>
    <td colspan="2">Giảng viên</td>
    <td colspan="4">Mở đơn cần chấm lại, nhập điểm thi mới, ghi chú, nhấn “Lưu kết quả” và xác nhận.</td>
  </tr>
  <tr>
    <td>8</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Cập nhật điểm thi, tính lại điểm tổng kết, ghi lịch sử sửa điểm với lý do “Phúc khảo” và chuyển đơn sang “Đã có kết quả”.</td>
  </tr>
  <tr>
    <td>9</td>
    <td colspan="2">Sinh viên</td>
    <td colspan="4">Xem kết quả phúc khảo ở trang Phúc khảo.</td>
  </tr>
  <tr>
    <td rowspan="7">Luồng sự kiện thay thế</td>
    <td>#</td>
    <td colspan="2"><b>Thực hiện bởi</b></td>
    <td colspan="4"><b>Hành động</b></td>
  </tr>
  <tr>
    <td>4a</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Nếu lý do dưới 10 hoặc trên 500 ký tự, yêu cầu nêu rõ lý do phúc khảo.</td>
  </tr>
  <tr>
    <td>4b</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Nếu sinh viên không học lớp, đã hết hạn phúc khảo, bị cấm thi hoặc đã có đơn chưa bị từ chối cho học phần này, từ chối và nêu lý do.</td>
  </tr>
  <tr>
    <td>5a</td>
    <td colspan="2">Cán bộ Phòng Đào tạo</td>
    <td colspan="4">Chọn “Từ chối” và nhập lý do (5–450 ký tự); đơn chuyển “Từ chối”, sinh viên đọc được lý do và có thể gửi đơn mới. Cán bộ cũng từ chối được đơn đã chuyển cho giảng viên nếu giảng viên chưa chấm.</td>
  </tr>
  <tr>
    <td>6a</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Nếu đơn đã được xử lý hoặc lớp chưa có giảng viên phụ trách, không chuyển được đơn.</td>
  </tr>
  <tr>
    <td>8a</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Nếu giảng viên không dạy lớp của đơn, từ chối.</td>
  </tr>
  <tr>
    <td>8b</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Nếu đơn không ở “Đã chuyển GV” hoặc điểm ngoài khoảng 0–10, hiển thị thông báo lỗi.</td>
  </tr>
  <tr>
    <td>Hậu điều kiện</td>
    <td colspan="7">Đơn phúc khảo có kết quả; điểm mới được dùng trong kết quả học tập của sinh viên. Đây là trường hợp duy nhất điểm được sửa khi bảng điểm đã công bố.</td>
  </tr>
</table>

#### 2.2.2.10. Đặc tả chức năng “Tra cứu, theo dõi kết quả học tập”

<p align="center"><b>Bảng 2.13. Đặc tả use case “Tra cứu, theo dõi kết quả học tập”</b></p>

<table>
  <tr>
    <td>Mã Use case</td>
    <td colspan="3">UC10</td>
    <td colspan="2">Tên Use case</td>
    <td colspan="2">Tra cứu, theo dõi kết quả học tập</td>
  </tr>
  <tr>
    <td>Tác nhân</td>
    <td colspan="7">Sinh viên, Cố vấn học tập</td>
  </tr>
  <tr>
    <td>Mô tả</td>
    <td colspan="7">UC này cho phép sinh viên tra cứu kết quả học tập của mình và cố vấn học tập theo dõi kết quả học tập của lớp hành chính mình cố vấn. Chỉ các bảng điểm đã công bố được tính.</td>
  </tr>
  <tr>
    <td>Sự kiện kích hoạt<br>chức năng</td>
    <td colspan="7">UC bắt đầu khi sinh viên chọn menu “Kết quả học tập”, hoặc cố vấn học tập chọn menu “Lớp cố vấn”.</td>
  </tr>
  <tr>
    <td>Tiền điều kiện</td>
    <td colspan="7">Sinh viên đã đăng nhập với quyền Sinh viên; cố vấn học tập là giảng viên được gán làm cố vấn của lớp hành chính.</td>
  </tr>
  <tr>
    <td rowspan="7">Luồng sự kiện chính</td>
    <td>#</td>
    <td colspan="2"><b>Thực hiện bởi</b></td>
    <td colspan="4"><b>Hành động</b></td>
  </tr>
  <tr>
    <td>1</td>
    <td colspan="2">Sinh viên</td>
    <td colspan="4">Chọn menu Kết quả học tập.</td>
  </tr>
  <tr>
    <td>2</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Hiển thị điểm theo học kỳ, điểm trung bình học kỳ và tích lũy (hệ 4), xếp loại, các học phần còn nợ và cảnh báo học vụ.</td>
  </tr>
  <tr>
    <td>3</td>
    <td colspan="2">Cố vấn học tập</td>
    <td colspan="4">Chọn menu Lớp cố vấn.</td>
  </tr>
  <tr>
    <td>4</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Hiển thị lớp hành chính được cố vấn (cố vấn một lớp thì mở thẳng lớp đó): danh sách sinh viên, số sinh viên nợ môn và số sinh viên bị cảnh báo.</td>
  </tr>
  <tr>
    <td>5</td>
    <td colspan="2">Cố vấn học tập</td>
    <td colspan="4">Chọn tab “Có học phần nợ” hoặc “Bị cảnh báo”, hoặc chọn một sinh viên.</td>
  </tr>
  <tr>
    <td>6</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Hiển thị các sinh viên cần theo dõi, hoặc hồ sơ học tập toàn khóa của sinh viên được chọn.</td>
  </tr>
  <tr>
    <td rowspan="5">Luồng sự kiện thay thế</td>
    <td>#</td>
    <td colspan="2"><b>Thực hiện bởi</b></td>
    <td colspan="4"><b>Hành động</b></td>
  </tr>
  <tr>
    <td>2a</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Nếu không tìm thấy hồ sơ sinh viên của tài khoản, đăng xuất người dùng.</td>
  </tr>
  <tr>
    <td>4a</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Nếu giảng viên chưa cố vấn lớp nào, thông báo chưa được phân công làm cố vấn.</td>
  </tr>
  <tr>
    <td>4b</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Nếu mở lớp không phải lớp mình cố vấn, trả về mã lỗi 403.</td>
  </tr>
  <tr>
    <td>5a</td>
    <td colspan="2">Cố vấn học tập</td>
    <td colspan="4">Chọn “Xuất Excel”; hệ thống tạo tệp kết quả học tập của lớp.</td>
  </tr>
  <tr>
    <td>Hậu điều kiện</td>
    <td colspan="7">Không thay đổi dữ liệu.</td>
  </tr>
</table>

#### 2.2.2.11. Đặc tả chức năng “Báo cáo sinh viên không đạt, bị cấm thi”

<p align="center"><b>Bảng 2.14. Đặc tả use case “Báo cáo sinh viên không đạt, bị cấm thi”</b></p>

<table>
  <tr>
    <td>Mã Use case</td>
    <td colspan="3">UC11</td>
    <td colspan="2">Tên Use case</td>
    <td colspan="2">Báo cáo sinh viên không đạt, bị cấm thi</td>
  </tr>
  <tr>
    <td>Tác nhân</td>
    <td colspan="7">Cán bộ Phòng Đào tạo, Lãnh đạo trường, Giảng viên</td>
  </tr>
  <tr>
    <td>Mô tả</td>
    <td colspan="7">UC này cho phép người dùng xem và xuất danh sách sinh viên không đạt hoặc bị cấm thi theo các tiêu chí lọc. Mặc định chỉ tính các bảng điểm đã công bố, người dùng có thể chọn tính mọi trạng thái.</td>
  </tr>
  <tr>
    <td>Sự kiện kích hoạt<br>chức năng</td>
    <td colspan="7">UC bắt đầu khi người dùng chọn menu “SV không đạt / cấm thi”.</td>
  </tr>
  <tr>
    <td>Tiền điều kiện</td>
    <td colspan="7">Người dùng đã đăng nhập với quyền Phòng Đào tạo, Lãnh đạo hoặc Giảng viên.</td>
  </tr>
  <tr>
    <td rowspan="5">Luồng sự kiện chính</td>
    <td>#</td>
    <td colspan="2"><b>Thực hiện bởi</b></td>
    <td colspan="4"><b>Hành động</b></td>
  </tr>
  <tr>
    <td>1</td>
    <td colspan="2">Người dùng</td>
    <td colspan="4">Chọn menu SV không đạt / cấm thi; chọn bộ lọc: năm học, học kỳ, khoa, môn học, lớp học phần, lớp hành chính, loại (không đạt, cấm thi hoặc cả hai), phạm vi bảng điểm (đã công bố hoặc mọi trạng thái).</td>
  </tr>
  <tr>
    <td>2</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Xác định phạm vi dữ liệu theo vai trò, đánh giá sinh viên theo quy chế (cấm thi khi vắng quá tỷ lệ quy định; không đạt khi điểm tổng kết dưới 4,0 hoặc điểm thi dưới ngưỡng nếu có cấu hình) và hiển thị danh sách.</td>
  </tr>
  <tr>
    <td>3</td>
    <td colspan="2">Người dùng</td>
    <td colspan="4">Nhấn “Xuất Excel”.</td>
  </tr>
  <tr>
    <td>4</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Tạo tệp Excel danh sách sinh viên theo bộ lọc đang chọn để người dùng tải về.</td>
  </tr>
  <tr>
    <td rowspan="2">Luồng sự kiện thay thế</td>
    <td>#</td>
    <td colspan="2"><b>Thực hiện bởi</b></td>
    <td colspan="4"><b>Hành động</b></td>
  </tr>
  <tr>
    <td>2a</td>
    <td colspan="2">Hệ thống</td>
    <td colspan="4">Nếu người dùng là Giảng viên, chỉ hiển thị sinh viên các lớp mình dạy, các lớp thuộc khoa mình làm Trưởng khoa và sinh viên các lớp mình cố vấn; Phòng Đào tạo và Lãnh đạo xem toàn trường.</td>
  </tr>
  <tr>
    <td>Hậu điều kiện</td>
    <td colspan="7">Không thay đổi dữ liệu.</td>
  </tr>
</table>

## 2.3. YÊU CẦU PHI CHỨC NĂNG

### 2.3.1. Giao diện người dùng

- Thiết kế giao diện thân thiện, trực quan theo phong cách trang quản trị tổng quan, giúp người dùng dễ dàng thao tác và tìm kiếm thông tin.
- Hệ thống phải có khả năng hiển thị tốt và tương thích trên nhiều kích thước màn hình khác nhau như máy tính bàn, máy tính bảng và điện thoại di động thông qua việc ứng dụng hệ thống lưới của bộ khung thiết kế giao diện.
- Các bảng biểu dữ liệu phải tích hợp công cụ phân trang, tìm kiếm tức thời và sắp xếp cột mượt mà để hỗ trợ quản lý danh sách quy mô lớn.
- Các thông báo lỗi, cảnh báo hệ thống hoặc thông báo thành công phải được hiển thị rõ ràng, giúp người dùng nhận biết ngay lập tức kết quả của thao tác vừa thực hiện.

### 2.3.2. Yêu cầu về hiệu năng và vận hành

- Thời gian phản hồi của hệ thống đối với các thao tác truy xuất dữ liệu thông thường phải nhanh chóng, không gây độ trễ lớn.
- Mã sinh viên, mã lớp học phần dự kiến được lấy bằng AJAX mà không tải lại trang; ảnh đại diện được xem trước ngay trên trình duyệt.
- Hệ thống phải đảm bảo độ ổn định và chính xác khi thực hiện các tác vụ đòi hỏi tài nguyên lớn như trích xuất báo cáo điểm số ra tệp Excel hoặc nhập hàng loạt hàng trăm hồ sơ sinh viên từ tệp Excel vào cơ sở dữ liệu.

### 2.3.3. Yêu cầu về bảo mật và an toàn dữ liệu

- Mật khẩu của mọi tài khoản được băm bằng PBKDF2 (HMAC-SHA256, salt ngẫu nhiên riêng cho từng tài khoản) trước khi lưu, tuyệt đối không lưu dưới dạng văn bản thuần. Tài khoản sinh viên mới cấp và tài khoản vừa được đặt lại mật khẩu phải đổi mật khẩu ở lần đăng nhập đầu tiên. Tài khoản cán bộ do Quản trị hệ thống tạo phải đổi mật khẩu nếu được chọn bắt buộc đổi.
- Chống dò mật khẩu: sai 5 lần liên tiếp thì tài khoản bị tạm khóa 5 phút; thông báo lỗi không cho biết tài khoản có tồn tại hay không. Sau khi đăng nhập, hệ thống tạo phiên làm việc mới để chống chiếm phiên (session fixation).
- Phân quyền theo vai trò ở phía server: mọi bộ điều khiển đều có bộ lọc kiểm tra quyền; vai trò Trưởng khoa, Cố vấn học tập được tra lại trong cơ sở dữ liệu ở mỗi thao tác; giảng viên chỉ được xem và sửa điểm các lớp học phần do chính họ phụ trách. Truy cập chưa xác thực được chuyển về trang đăng nhập, truy cập vượt quyền nhận mã lỗi 403.
- Toàn vẹn điểm số: điểm chỉ sửa được khi bảng điểm còn “Đang nhập”, trừ khi giảng viên chấm lại bài phúc khảo; mọi lần sửa điểm được ghi lịch sử (người sửa, thời gian, giá trị cũ, giá trị mới, lý do); các thao tác quan trọng được ghi nhật ký hệ thống.
- Các form thay đổi dữ liệu dùng phương thức POST kèm mã chống giả mạo yêu cầu (AntiForgeryToken). Cơ sở dữ liệu có ràng buộc khóa ngoại chặt chẽ, ngăn chặn việc xóa nhầm các dữ liệu đang có tham chiếu.

---

# CHƯƠNG 3: THIẾT KẾ WEBSITE QUẢN LÍ SINH VIÊN CHO TRƯỜNG ĐẠI HỌC SOVIA

## 3.1. THIẾT KẾ KIẾN TRÚC WEBSITE

Hệ thống được phát triển theo mô hình **MVC(Model-View-Controller)**, giúp tách biệt rõ ràng giữa giao diện người dùng, logic nghiệp vụ, và quản lí dữ liệu, đảm bảo hệ thống dễ bảo trì và mở rộng.

Hệ thống được phân rã theo mô hình MVC như sau:

| **Thành phần** | **Mô tả** |
|---|---|
| Model (Dữ liệu) | Quản lí dữ liệu và logic liên quan đến cơ sở dữ liệu. Dữ<br>liệu được lưu trữ bằng SQL Server thông qua Emtity Framework(EF). |
| View (Giao diện) | Hiển thị thông tin cho người dùng, sử dụng Bootstrap để<br>thiết kế giao diện và jQuery, JavaScript, AJAX để xử lí giao diện động. |
| Controller (Điều khiển) | Xử lí logic nghiệp vụ, tương tác giữa View và Model.<br>ASP.NET MVC Framework được sử dụng. |

## 3.2. THIẾT KẾ CẤU TRÚC WEBSITE

Mục này trình bày biểu đồ trình tự của các chức năng chính trong hệ thống. Các biểu đồ được vẽ theo mã nguồn hiện tại của website, với các tác nhân sau:

- **Quản trị hệ thống**: quản lý tài khoản, danh mục khoa và xem nhật ký hệ thống.
- **Cán bộ Phòng Đào tạo**: quản lý sinh viên, giảng viên, môn học, lớp học phần và danh sách sinh viên của từng lớp; công bố, trả lại hoặc mở lại bảng điểm; tiếp nhận đơn phúc khảo.
- **Giảng viên**: nhập điểm cho lớp mình dạy, gửi bảng điểm cho Trưởng khoa duyệt và chấm lại bài thi phúc khảo.
- **Trưởng khoa** và **Cố vấn học tập**: là giảng viên được giao thêm nhiệm vụ chứ không phải một loại tài khoản riêng. Trưởng khoa phân công giảng dạy và duyệt bảng điểm các môn của khoa. Phòng Đào tạo cũng có thể chọn giảng viên ngay khi mở lớp. Cố vấn học tập theo dõi kết quả học tập của lớp hành chính mình phụ trách.
- **Sinh viên**: xem kết quả học tập và gửi đơn phúc khảo.
- **Lãnh đạo trường**: chỉ xem số liệu tổng hợp, bảng điểm và báo cáo.

Mỗi biểu đồ gồm tác nhân, lớp giao diện (UI), lớp điều khiển (Controller) và các lớp thực thể liên quan. Thông điệp gọi được vẽ bằng nét liền, thông điệp trả về vẽ bằng nét đứt, và kết quả cuối cùng luôn được trả về cho tác nhân. Trường hợp dữ liệu không hợp lệ hoặc người dùng không được phép thao tác được vẽ trong khung alt. Việc kiểm tra đăng nhập và quyền theo vai trò diễn ra trước mọi chức năng nên không vẽ lại trong từng biểu đồ. Biểu đồ xác định lớp thực thể đi kèm gom các lớp có mặt trong những biểu đồ trình tự của cùng chức năng. Thông điệp gửi tới lớp nào thì được ghi thành phương thức của lớp đó. Thuộc tính của lớp thực thể lấy theo các bảng ở mục 3.3. Lớp giao diện có thuộc tính là các ô nhập, ô chọn, bảng và nút trên màn hình mà tác nhân thao tác. Lớp điều khiển có thuộc tính db là kết nối tới cơ sở dữ liệu, cùng với các đối tượng mà nó nhận về từ lớp thực thể như danh sách sinh viên hay tài khoản.

### 3.2.1. Chức năng “Đăng nhập”

Người dùng chọn Đăng nhập, giao diện hiển thị form đăng nhập. Sau khi người dùng nhập tên đăng nhập và mật khẩu, bộ điều khiển tìm tài khoản trong bảng TaiKhoan rồi kiểm tra mật khẩu. Nếu sai mật khẩu hoặc tài khoản đang bị khóa thì hệ thống trả về thông báo lỗi; nhập sai 5 lần liên tiếp thì tài khoản bị tạm khóa 5 phút. Nếu đúng, hệ thống lưu phiên đăng nhập và đưa người dùng tới trang chủ của vai trò tương ứng. Tài khoản sinh viên mới cấp, tài khoản vừa được đặt lại mật khẩu và tài khoản cán bộ được Quản trị hệ thống chọn bắt buộc đổi mật khẩu sẽ phải qua trang đổi mật khẩu trước.

![Biểu đồ trình tự – Đăng nhập](BieuDoTrinhTu/anh_rut_gon/01-dang-nhap.png)

<p align="center"><i>Hình 3.1. Biểu đồ trình tự “Đăng nhập”</i></p>

![Biểu đồ xác định lớp thực thể Đăng nhập](BieuDoTrinhTu/anh_lop/01-lop-thuc-the-dang-nhap.png)

<p align="center"><i>Hình 3.2. Biểu đồ xác định lớp thực thể từ UC “Đăng nhập”</i></p>

### 3.2.2. Chức năng “Quản lí sinh viên”

Tác nhân của các chức năng trong mục này là Cán bộ Phòng Đào tạo.

**a) Xem danh sách sinh viên.** Khi cán bộ chọn menu Sinh viên, bộ điều khiển lấy danh sách sinh viên và trả về giao diện để hiển thị. Cán bộ có thể lọc theo khóa, ngành hoặc trạng thái học tập; khi đó yêu cầu được gửi lại và hệ thống trả về danh sách đã lọc.

![Biểu đồ trình tự – Xem danh sách sinh viên](BieuDoTrinhTu/anh_rut_gon/02-xem-danh-sach-sinh-vien.png)

<p align="center"><i>Hình 3.3. Biểu đồ trình tự “Xem danh sách sinh viên”</i></p>

**b) Thêm sinh viên.** Cán bộ nhập thông tin sinh viên trên form rồi nhấn Lưu. Bộ điều khiển kiểm tra dữ liệu, nếu không hợp lệ thì báo lỗi về giao diện. Nếu hợp lệ, hệ thống sinh mã sinh viên, tạo tài khoản đăng nhập cho sinh viên rồi lưu hồ sơ. Tên đăng nhập và mật khẩu ban đầu của tài khoản này đều là mã sinh viên, sinh viên phải đổi mật khẩu ở lần đăng nhập đầu tiên.

![Biểu đồ trình tự – Thêm sinh viên](BieuDoTrinhTu/anh_rut_gon/03-them-sinh-vien.png)

<p align="center"><i>Hình 3.4. Biểu đồ trình tự “Thêm sinh viên”</i></p>

**c) Sửa thông tin sinh viên.** Form sửa hiện sẵn thông tin hiện tại của sinh viên. Sau khi cán bộ sửa và nhấn Lưu, bộ điều khiển kiểm tra dữ liệu và tìm sinh viên theo mã. Không hợp lệ hoặc không tìm thấy thì báo lỗi, ngược lại hệ thống cập nhật hồ sơ và hiển thị lại danh sách.

![Biểu đồ trình tự – Sửa thông tin sinh viên](BieuDoTrinhTu/anh_rut_gon/04-sua-sinh-vien.png)

<p align="center"><i>Hình 3.5. Biểu đồ trình tự “Sửa thông tin sinh viên”</i></p>

**d) Xóa sinh viên.** Cán bộ chọn nút xóa và xác nhận. Bộ điều khiển kiểm tra sinh viên đã học lớp học phần nào chưa. Nếu đã có thì không cho xóa, nếu chưa thì xóa hồ sơ cùng tài khoản đăng nhập của sinh viên.

![Biểu đồ trình tự – Xóa sinh viên](BieuDoTrinhTu/anh_rut_gon/05-xoa-sinh-vien.png)

<p align="center"><i>Hình 3.6. Biểu đồ trình tự “Xóa sinh viên”</i></p>

![Biểu đồ xác định lớp thực thể Quản lí sinh viên](BieuDoTrinhTu/anh_lop/02-lop-thuc-the-quan-li-sinh-vien.png)

<p align="center"><i>Hình 3.7. Biểu đồ xác định lớp thực thể từ UC “Quản lí sinh viên”</i></p>

### 3.2.3. Chức năng “Quản lí môn học”

Tác nhân là Cán bộ Phòng Đào tạo. Mỗi môn học thuộc một khoa, và Trưởng khoa của khoa đó là người phân công giảng viên, duyệt bảng điểm các lớp của môn.

**a) Xem danh sách môn học.** Hệ thống lấy danh sách môn học và danh sách khoa (dùng cho form thêm, sửa) rồi hiển thị. Ô tìm kiếm lọc ngay trên trang, không cần gửi lại yêu cầu.

![Biểu đồ trình tự – Xem danh sách môn học](BieuDoTrinhTu/anh_rut_gon/06-xem-danh-sach-mon-hoc.png)

<p align="center"><i>Hình 3.8. Biểu đồ trình tự “Xem danh sách môn học”</i></p>

**b) Thêm môn học.** Cán bộ nhập tên môn, số tín chỉ, khoa và tỷ lệ điểm TX1, TX2, Thi. Bộ điều khiển kiểm tra dữ liệu, trong đó tổng ba tỷ lệ phải bằng 100. Hợp lệ thì hệ thống sinh mã môn và lưu môn học mới.

![Biểu đồ trình tự – Thêm môn học](BieuDoTrinhTu/anh_rut_gon/07-them-mon-hoc.png)

<p align="center"><i>Hình 3.9. Biểu đồ trình tự “Thêm môn học”</i></p>

**c) Sửa môn học.** Sau khi kiểm tra dữ liệu và tìm thấy môn học, nếu tỷ lệ điểm bị thay đổi thì hệ thống tính lại điểm tổng kết của các lớp còn đang nhập điểm rồi mới lưu thông tin môn. Bảng điểm đã gửi duyệt hoặc đã công bố không bị tính lại.

![Biểu đồ trình tự – Sửa môn học](BieuDoTrinhTu/anh_rut_gon/08-sua-mon-hoc.png)

<p align="center"><i>Hình 3.10. Biểu đồ trình tự “Sửa môn học”</i></p>

**d) Xóa môn học.** Chỉ xóa được môn chưa có lớp học phần nào. Môn đã mở lớp thì hệ thống báo không thể xóa.

![Biểu đồ trình tự – Xóa môn học](BieuDoTrinhTu/anh_rut_gon/09-xoa-mon-hoc.png)

<p align="center"><i>Hình 3.11. Biểu đồ trình tự “Xóa môn học”</i></p>

![Biểu đồ xác định lớp thực thể Quản lí môn học](BieuDoTrinhTu/anh_lop/03-lop-thuc-the-quan-li-mon-hoc.png)

<p align="center"><i>Hình 3.12. Biểu đồ xác định lớp thực thể từ UC “Quản lí môn học”</i></p>

### 3.2.4. Chức năng “Quản lí giảng viên”

Tác nhân là Cán bộ Phòng Đào tạo. Mỗi giảng viên thuộc một khoa, Trưởng khoa chỉ phân công được giảng viên trong khoa mình.

**a) Xem danh sách giảng viên.** Tương tự danh sách sinh viên, cán bộ xem danh sách giảng viên và có thể lọc theo học hàm, học vị.

![Biểu đồ trình tự – Xem danh sách giảng viên](BieuDoTrinhTu/anh_rut_gon/10-xem-danh-sach-giang-vien.png)

<p align="center"><i>Hình 3.13. Biểu đồ trình tự “Xem danh sách giảng viên”</i></p>

**b) Thêm giảng viên.** Cán bộ nhập thông tin giảng viên và mật khẩu ban đầu. Nếu dữ liệu hợp lệ, hệ thống sinh mã giảng viên, tạo tài khoản đăng nhập với quyền Giảng viên rồi lưu hồ sơ. Tên đăng nhập của giảng viên chính là mã giảng viên.

![Biểu đồ trình tự – Thêm giảng viên](BieuDoTrinhTu/anh_rut_gon/11-them-giang-vien.png)

<p align="center"><i>Hình 3.14. Biểu đồ trình tự “Thêm giảng viên”</i></p>

**c) Sửa thông tin giảng viên.** Ngoài việc kiểm tra dữ liệu, hệ thống không cho chuyển giảng viên sang khoa khác khi người đó đang là Trưởng khoa. Khi lưu, họ tên và mật khẩu mới (nếu cán bộ có nhập) được cập nhật vào tài khoản đăng nhập, sau đó mới cập nhật hồ sơ giảng viên.

![Biểu đồ trình tự – Sửa thông tin giảng viên](BieuDoTrinhTu/anh_rut_gon/12-sua-giang-vien.png)

<p align="center"><i>Hình 3.15. Biểu đồ trình tự “Sửa thông tin giảng viên”</i></p>

**d) Xóa giảng viên.** Hệ thống không cho xóa giảng viên đang dạy lớp học phần, đang là Trưởng khoa hoặc đang làm cố vấn học tập; cán bộ phải đổi người phụ trách trước. Xóa được thì hồ sơ và tài khoản của giảng viên cùng bị xóa.

![Biểu đồ trình tự – Xóa giảng viên](BieuDoTrinhTu/anh_rut_gon/13-xoa-giang-vien.png)

<p align="center"><i>Hình 3.16. Biểu đồ trình tự “Xóa giảng viên”</i></p>

![Biểu đồ xác định lớp thực thể Quản lí giảng viên](BieuDoTrinhTu/anh_lop/04-lop-thuc-the-quan-li-giang-vien.png)

<p align="center"><i>Hình 3.17. Biểu đồ xác định lớp thực thể từ UC “Quản lí giảng viên”</i></p>

### 3.2.5. Chức năng “Quản lí lớp học phần”

Danh sách lớp học phần dùng chung cho Cán bộ Phòng Đào tạo và Giảng viên, còn tạo, sửa, xóa lớp chỉ dành cho Cán bộ Phòng Đào tạo. Hệ thống không còn chức năng khóa, mở khóa lớp bằng tay: lớp chỉ sửa được khi bảng điểm của lớp còn ở trạng thái Đang nhập.

**a) Xem danh sách lớp học phần.** Giảng viên chỉ nhận được các lớp mình dạy, còn Phòng Đào tạo nhận toàn bộ danh sách lớp. Mỗi lớp được hiển thị kèm sĩ số và trạng thái bảng điểm.

![Biểu đồ trình tự – Xem danh sách lớp học phần](BieuDoTrinhTu/anh_rut_gon/14-xem-danh-sach-lop-hoc-phan.png)

<p align="center"><i>Hình 3.18. Biểu đồ trình tự “Xem danh sách lớp học phần”</i></p>

**b) Tạo lớp học phần.** Cán bộ chọn môn học, giảng viên, lịch học (thứ, buổi) và sĩ số. Bộ điều khiển kiểm tra dữ liệu và xem giảng viên có bị trùng lịch dạy trong cùng học kỳ hay không. Hợp lệ thì hệ thống sinh mã lớp và lưu lớp mới. Ô giảng viên có thể để trống để Trưởng khoa phân công sau (Hình 3.30).

![Biểu đồ trình tự – Tạo lớp học phần](BieuDoTrinhTu/anh_rut_gon/15-tao-lop-hoc-phan.png)

<p align="center"><i>Hình 3.19. Biểu đồ trình tự “Tạo lớp học phần”</i></p>

**c) Sửa lớp học phần.** Bộ điều khiển tìm lớp rồi kiểm tra: bảng điểm còn Đang nhập, giảng viên không trùng lịch và sĩ số tối đa không nhỏ hơn số sinh viên đang có. Nếu lớp được đổi sang môn khác, điểm tổng kết của lớp được tính lại theo tỷ lệ điểm của môn mới.

![Biểu đồ trình tự – Sửa lớp học phần](BieuDoTrinhTu/anh_rut_gon/16-sua-lop-hoc-phan.png)

<p align="center"><i>Hình 3.20. Biểu đồ trình tự “Sửa lớp học phần”</i></p>

**d) Xóa lớp học phần.** Lớp đã có sinh viên hoặc bảng điểm đã gửi duyệt thì không xóa được.

![Biểu đồ trình tự – Xóa lớp học phần](BieuDoTrinhTu/anh_rut_gon/17-xoa-lop-hoc-phan.png)

<p align="center"><i>Hình 3.21. Biểu đồ trình tự “Xóa lớp học phần”</i></p>

![Biểu đồ xác định lớp thực thể Quản lí lớp học phần](BieuDoTrinhTu/anh_lop/05-lop-thuc-the-quan-li-lop-hoc-phan.png)

<p align="center"><i>Hình 3.22. Biểu đồ xác định lớp thực thể từ UC “Quản lí lớp học phần”</i></p>

### 3.2.6. Chức năng “Quản lí sinh viên trong lớp học phần”

Các chức năng trong mục này nằm trên trang danh sách sinh viên của một lớp học phần. Cán bộ Phòng Đào tạo thêm, xóa sinh viên trong lớp, còn điểm chỉ do giảng viên dạy lớp đó nhập. Mọi thay đổi chỉ làm được khi bảng điểm còn Đang nhập.

**a) Xem danh sách sinh viên trong lớp học phần.** Tác nhân là Cán bộ Phòng Đào tạo hoặc Giảng viên. Bộ điều khiển tìm lớp trước; không có lớp hoặc giảng viên không dạy lớp này thì hiển thị trang lỗi. Ngược lại hệ thống lấy danh sách sinh viên, tính điểm trung bình, tỷ lệ đạt của lớp và hiển thị kết quả của từng sinh viên (Đạt, Không đạt, Cấm thi hoặc Chưa có điểm).

![Biểu đồ trình tự – Xem danh sách sinh viên trong lớp học phần](BieuDoTrinhTu/anh_rut_gon/18-xem-ds-sinh-vien-trong-lop-hp.png)

<p align="center"><i>Hình 3.23. Biểu đồ trình tự “Xem danh sách sinh viên trong lớp học phần”</i></p>

**b) Thêm sinh viên vào lớp học phần.** Cán bộ chọn một hoặc nhiều sinh viên chưa có trong lớp. Hệ thống bỏ qua những sinh viên bị trùng lịch học, và nếu tổng số sinh viên vượt sĩ số tối đa thì không thêm ai. Sinh viên mới vào lớp chưa có điểm, số buổi vắng bằng 0.

![Biểu đồ trình tự – Thêm sinh viên vào lớp học phần](BieuDoTrinhTu/anh_rut_gon/19-them-sv-vao-lop-hp.png)

<p align="center"><i>Hình 3.24. Biểu đồ trình tự “Thêm sinh viên vào lớp học phần”</i></p>

**c) Cập nhật điểm, số buổi vắng.** Giảng viên nhập điểm TX1, TX2, Thi, số buổi vắng rồi nhấn Lưu. Bộ điều khiển kiểm tra giảng viên có dạy lớp không, bảng điểm còn Đang nhập không và điểm có nằm trong khoảng 0 đến 10 không. Nếu hợp lệ, hệ thống tính điểm tổng kết theo tỷ lệ của môn, ghi lịch sử sửa điểm (giá trị cũ và giá trị mới) rồi lưu điểm.

![Biểu đồ trình tự – Cập nhật điểm, số buổi vắng](BieuDoTrinhTu/anh_rut_gon/20-cap-nhat-diem-so-buoi-vang.png)

<p align="center"><i>Hình 3.25. Biểu đồ trình tự “Cập nhật điểm, số buổi vắng”</i></p>

**d) Xóa sinh viên khỏi lớp học phần.** Cán bộ chọn sinh viên cần xóa và xác nhận. Hệ thống không cho xóa khi bảng điểm đã gửi duyệt hoặc sinh viên đã có đơn phúc khảo ở lớp này.

![Biểu đồ trình tự – Xóa sinh viên khỏi lớp học phần](BieuDoTrinhTu/anh_rut_gon/21-xoa-sv-khoi-lop-hp.png)

<p align="center"><i>Hình 3.26. Biểu đồ trình tự “Xóa sinh viên khỏi lớp học phần”</i></p>

**e) Nhập điểm lớp học phần từ Excel.** Giảng viên tải lên tệp Excel có các cột Mã SV, Họ tên, Số buổi vắng, TX1, TX2, Thi. Hệ thống đọc tệp và kiểm tra từng dòng. Chỉ cần có một dòng lỗi thì không dòng nào được lưu, giảng viên nhận danh sách lỗi theo từng dòng để sửa lại tệp. Không có lỗi thì hệ thống ghi lịch sử sửa điểm và cập nhật điểm cho cả lớp.

![Biểu đồ trình tự – Nhập điểm lớp học phần từ Excel](BieuDoTrinhTu/anh_rut_gon/22-nhap-diem-tu-excel.png)

<p align="center"><i>Hình 3.27. Biểu đồ trình tự “Nhập điểm lớp học phần từ Excel”</i></p>

**f) Xuất Excel danh sách / điểm lớp học phần.** Phòng Đào tạo xuất được mọi lớp, giảng viên xuất được lớp mình dạy, Trưởng khoa xuất được các lớp có môn thuộc khoa mình. Tệp xuất ra có cùng thứ tự cột với tệp nhập điểm, vì vậy giảng viên có thể xuất ra, điền điểm rồi nhập lại.

![Biểu đồ trình tự – Xuất Excel danh sách / điểm lớp học phần](BieuDoTrinhTu/anh_rut_gon/23-xuat-excel-ds-diem-lop.png)

<p align="center"><i>Hình 3.28. Biểu đồ trình tự “Xuất Excel danh sách / điểm lớp học phần”</i></p>

![Biểu đồ xác định lớp thực thể Quản lí sinh viên trong lớp học phần](BieuDoTrinhTu/anh_lop/06-lop-thuc-the-quan-li-sv-trong-lop-hp.png)

<p align="center"><i>Hình 3.29. Biểu đồ xác định lớp thực thể từ UC “Quản lí sinh viên trong lớp học phần”</i></p>

### 3.2.7. Chức năng “Phân công giảng dạy”

Tác nhân là Trưởng khoa. Trưởng khoa xem các lớp học phần thuộc khoa mình cùng danh sách giảng viên của khoa, sau đó chọn giảng viên cho từng lớp. Hệ thống không cho phân công khi lớp không thuộc khoa, bảng điểm đã gửi duyệt, giảng viên không thuộc khoa hoặc bị trùng lịch. Phân công hợp lệ được lưu lại và ghi vào nhật ký hệ thống.

![Biểu đồ trình tự – Phân công giảng viên dạy lớp học phần](BieuDoTrinhTu/anh_rut_gon/24-phan-cong-giang-vien.png)

<p align="center"><i>Hình 3.30. Biểu đồ trình tự “Phân công giảng viên dạy lớp học phần”</i></p>

### 3.2.8. Chức năng “Duyệt và công bố bảng điểm”

Bảng điểm của mỗi lớp lần lượt đi qua bốn trạng thái: Đang nhập, Chờ duyệt, Đã duyệt và Đã công bố. Giảng viên gửi duyệt, Trưởng khoa duyệt hoặc trả lại. Phòng Đào tạo công bố bảng điểm đã duyệt, cũng có thể trả lại bảng điểm đã duyệt cho giảng viên, hoặc mở lại bảng điểm đã công bố. Mỗi lần chuyển trạng thái đều được ghi nhật ký. Quy trình này thay cho chức năng khóa, mở khóa lớp ở phiên bản trước.

**a) Gửi bảng điểm cho Trưởng khoa duyệt.** Giảng viên mở bảng điểm lớp mình dạy, nhấn Gửi duyệt và xác nhận. Bộ điều khiển lấy điểm của lớp và kiểm tra đã đủ điểm chưa; còn sinh viên thiếu điểm thì hệ thống báo lại kèm danh sách các sinh viên đó. Sinh viên bị cấm thi do vắng quá số buổi quy định được tự động ghi điểm thi 0. Gửi được thì bảng điểm chuyển sang Chờ duyệt, từ lúc này giảng viên không sửa điểm được nữa.

![Biểu đồ trình tự – Gửi bảng điểm cho Trưởng khoa duyệt](BieuDoTrinhTu/anh_rut_gon/25-gui-duyet-bang-diem.png)

<p align="center"><i>Hình 3.31. Biểu đồ trình tự “Gửi bảng điểm cho Trưởng khoa duyệt”</i></p>

**b) Duyệt / trả lại bảng điểm.** Trưởng khoa mở bảng điểm đang chờ duyệt của lớp thuộc khoa mình để xem điểm và thống kê. Chọn Duyệt thì bảng điểm chuyển sang Đã duyệt và chờ Phòng Đào tạo công bố. Chọn Trả lại thì Trưởng khoa phải ghi lý do, bảng điểm quay về Đang nhập để giảng viên sửa và gửi lại.

![Biểu đồ trình tự – Duyệt / trả lại bảng điểm](BieuDoTrinhTu/anh_rut_gon/26-duyet-tra-lai-bang-diem.png)

<p align="center"><i>Hình 3.32. Biểu đồ trình tự “Duyệt / trả lại bảng điểm”</i></p>

**c) Công bố bảng điểm.** Cán bộ Phòng Đào tạo chỉ công bố được bảng điểm đã duyệt. Sau khi công bố, sinh viên xem được điểm và bắt đầu tính hạn phúc khảo.

![Biểu đồ trình tự – Công bố bảng điểm](BieuDoTrinhTu/anh_rut_gon/27-cong-bo-bang-diem.png)

<p align="center"><i>Hình 3.33. Biểu đồ trình tự “Công bố bảng điểm”</i></p>

**d) Mở lại bảng điểm đã công bố.** Khi cần sửa điểm đã công bố, cán bộ nhập lý do và nhấn Mở lại. Bảng điểm quay về Đang nhập và sinh viên tạm thời không xem được điểm của lớp này. Giảng viên sửa xong phải gửi duyệt lại từ đầu.

![Biểu đồ trình tự – Mở lại bảng điểm đã công bố](BieuDoTrinhTu/anh_rut_gon/28-mo-lai-bang-diem.png)

<p align="center"><i>Hình 3.34. Biểu đồ trình tự “Mở lại bảng điểm đã công bố”</i></p>

### 3.2.9. Chức năng “Phúc khảo”

Quy trình phúc khảo có ba bước: sinh viên gửi đơn, Phòng Đào tạo tiếp nhận (chuyển cho giảng viên hoặc từ chối), sau đó giảng viên dạy lớp chấm lại.

**a) Gửi đơn phúc khảo.** Sinh viên chọn học phần đã có điểm công bố và nhập lý do. Hệ thống chỉ nhận đơn khi còn trong hạn phúc khảo, sinh viên không bị cấm thi và chưa có đơn nào cho học phần đó, trừ đơn đã bị từ chối. Đơn mới có trạng thái Chờ tiếp nhận.

![Biểu đồ trình tự – Gửi đơn phúc khảo](BieuDoTrinhTu/anh_rut_gon/29-gui-don-phuc-khao.png)

<p align="center"><i>Hình 3.35. Biểu đồ trình tự “Gửi đơn phúc khảo”</i></p>

**b) Tiếp nhận đơn phúc khảo (chuyển giảng viên / từ chối).** Cán bộ Phòng Đào tạo xem các đơn đang chờ. Chọn Chuyển GV thì đơn được chuyển tới giảng viên dạy lớp. Chọn Từ chối thì cán bộ phải ghi lý do để sinh viên biết. Đơn đã chuyển cho giảng viên mà chưa chấm vẫn có thể bị từ chối.

![Biểu đồ trình tự – Tiếp nhận đơn phúc khảo (chuyển giảng viên / từ chối)](BieuDoTrinhTu/anh_rut_gon/30-tiep-nhan-don-phuc-khao.png)

<p align="center"><i>Hình 3.36. Biểu đồ trình tự “Tiếp nhận đơn phúc khảo (chuyển giảng viên / từ chối)”</i></p>

**c) Chấm lại bài thi phúc khảo.** Giảng viên nhập điểm thi mới cho đơn được chuyển tới mình. Hệ thống cập nhật điểm thi, tính lại điểm tổng kết, ghi lịch sử sửa điểm và chuyển đơn sang Đã có kết quả. Đây là trường hợp duy nhất điểm được sửa sau khi bảng điểm đã công bố.

![Biểu đồ trình tự – Chấm lại bài thi phúc khảo](BieuDoTrinhTu/anh_rut_gon/31-cham-phuc-khao.png)

<p align="center"><i>Hình 3.37. Biểu đồ trình tự “Chấm lại bài thi phúc khảo”</i></p>

### 3.2.10. Chức năng “Tra cứu, theo dõi kết quả học tập”

Kết quả học tập chỉ tính các bảng điểm đã công bố.

**a) Xem kết quả học tập.** Sinh viên chọn menu Kết quả học tập. Hệ thống lấy điểm các học phần đã công bố của sinh viên, tính điểm trung bình rồi hiển thị điểm theo từng học kỳ, điểm trung bình tích lũy, các học phần còn nợ và cảnh báo học vụ nếu có. Học phần học nhiều lần thì lấy lần có điểm cao nhất.

![Biểu đồ trình tự – Xem kết quả học tập](BieuDoTrinhTu/anh_rut_gon/32-xem-ket-qua-hoc-tap.png)

<p align="center"><i>Hình 3.38. Biểu đồ trình tự “Xem kết quả học tập”</i></p>

**b) Theo dõi kết quả học tập lớp cố vấn.** Cố vấn học tập chọn menu Lớp cố vấn. Nếu giảng viên chưa được phân công cố vấn lớp nào thì hệ thống báo lại. Ngược lại hệ thống lấy danh sách sinh viên của lớp và điểm đã công bố, tính kết quả học tập rồi hiển thị số học phần nợ và cảnh báo học vụ của từng sinh viên.

![Biểu đồ trình tự – Theo dõi kết quả học tập lớp cố vấn](BieuDoTrinhTu/anh_rut_gon/33-theo-doi-lop-co-van.png)

<p align="center"><i>Hình 3.39. Biểu đồ trình tự “Theo dõi kết quả học tập lớp cố vấn”</i></p>

### 3.2.11. Chức năng “Báo cáo sinh viên không đạt, bị cấm thi”

Tác nhân là Cán bộ Phòng Đào tạo, Lãnh đạo trường hoặc Giảng viên. Người dùng chọn bộ lọc (năm học, học kỳ, khoa, môn, lớp, phạm vi bảng điểm). Trước khi lấy dữ liệu, hệ thống xác định phạm vi được xem: Phòng Đào tạo và Lãnh đạo xem toàn trường, giảng viên chỉ xem lớp mình dạy, các lớp thuộc khoa mình làm Trưởng khoa và sinh viên lớp mình cố vấn. Sau đó hệ thống đánh giá từng lượt học và giữ lại sinh viên không đạt (điểm tổng kết dưới 4,0) hoặc bị cấm thi. Danh sách này có thể xuất ra tệp Excel.

![Biểu đồ trình tự – Xem danh sách sinh viên không đạt / bị cấm thi](BieuDoTrinhTu/anh_rut_gon/34-ds-sv-khong-dat-cam-thi.png)

<p align="center"><i>Hình 3.40. Biểu đồ trình tự “Xem danh sách sinh viên không đạt / bị cấm thi”</i></p>

## 3.3. THIẾT KẾ DỮ LIỆU

![Biểu đồ thực thể liên kết (ERD)](BieuDoTrinhTu/anh/erd-sovia.png)

<p align="center"><i>Hình 3.41. Biểu đồ thực thể liên kết.</i></p>

Cơ sở dữ liệu gồm 11 bảng. Các thành phần có trong bảng:

- **TaiKhoan**: Là bảng lưu trữ thông tin tài khoản đăng nhập hệ thống và quyền của tài khoản. Mỗi giảng viên hoặc sinh viên gắn với tối đa một tài khoản, tài khoản của cán bộ Phòng Đào tạo, Lãnh đạo và Quản trị thì không gắn với hồ sơ nào.
- **Khoa**: Là bảng lưu trữ danh mục các khoa. Mỗi khoa có nhiều giảng viên, nhiều môn học và nhiều lớp hành chính. Mỗi khoa có tối đa một Trưởng khoa là một giảng viên của khoa.
- **GiangVien**: Là bảng lưu trữ thông tin hồ sơ của giảng viên. Mỗi giảng viên thuộc một khoa và có thể phụ trách nhiều lớp học phần, cố vấn nhiều lớp hành chính. Mỗi lớp học phần chỉ do một giảng viên phụ trách.
- **LopHanhChinh**: Là bảng lưu trữ các lớp hành chính (lớp sinh hoạt) theo khóa và ngành. Mỗi lớp thuộc một khoa, có một giảng viên cố vấn và có nhiều sinh viên.
- **Sinhvien**: Là bảng lưu trữ thông tin chi tiết về hồ sơ của sinh viên. Mỗi sinh viên thuộc một lớp hành chính và có thể học nhiều lớp học phần. Một lớp học phần có nhiều sinh viên.
- **Monhoc**: Là bảng lưu trữ danh mục các môn học cùng tỷ lệ điểm TX1, TX2, Thi. Mỗi môn học do một khoa quản lý và có thể được mở thành nhiều lớp học phần. Mỗi lớp học phần chỉ thuộc về một môn học.
- **LopHP**: Là bảng lưu trữ thông tin các lớp học phần được mở theo năm học, học kỳ. Ngoài lịch học và sĩ số, bảng còn lưu trạng thái bảng điểm của lớp cùng ngày gửi, người duyệt, người công bố và lý do trả lại.
- **ChiTietLopHP**: Là bảng lưu trữ danh sách sinh viên và điểm số của từng sinh viên trong lớp học phần. Đây là bảng trung gian giữa Sinhvien và LopHP, mỗi bản ghi ứng với một sinh viên trong một lớp.
- **PhucKhao**: Là bảng lưu trữ đơn phúc khảo của sinh viên. Mỗi đơn gắn với một dòng của ChiTietLopHP, lưu lý do, trạng thái đơn, điểm thi cũ và điểm thi mới sau khi chấm lại.
- **LichSuSuaDiem**: Là bảng lưu lại mỗi lần điểm của sinh viên bị thay đổi: ai sửa, lúc nào, sửa gì và vì sao. Bảng này không đặt khóa ngoại để lịch sử vẫn còn khi lớp hoặc sinh viên bị xóa.
- **NhatKyHeThong**: Là bảng ghi nhật ký đăng nhập và các thao tác quan trọng của người dùng, dùng cho chức năng xem nhật ký của Quản trị hệ thống.

Dưới đây là các thành phần chi tiết trong mỗi bảng:

<p align="center"><b>Bảng 3.1. Bảng TaiKhoan</b></p>

| **Tên trường** | **Kiểu dữ liệu** | **Bắt buộc (Y/N)** | **Mô tả** |
|---|---|---|---|
| **Id** | INT | Y | Khóa chính (Tự tăng). Số định danh tài khoản. |
| TenDangNhap | NVARCHAR(50) | Y | Tên dùng để đăng nhập hệ thống, không được trùng. |
| MatKhau | NVARCHAR(256) | Y | Mật khẩu đã băm bằng PBKDF2. |
| Quyen | NVARCHAR(20) | Y | Quyền của tài khoản: Admin, PhongDaoTao, GiangVien, SinhVien hoặc LanhDao. |
| HoTen | NVARCHAR(100) | N | Họ tên của cán bộ dùng tài khoản. |
| HoatDong | BIT | Y | Tài khoản còn hoạt động hay đã bị khóa (mặc định 1). |
| PhaiDoiMatKhau | BIT | Y | Bằng 1 thì người dùng phải đổi mật khẩu ở lần đăng nhập tới. |
| LanDangNhapCuoi | DATETIME | N | Thời điểm đăng nhập gần nhất. |

<p align="center"><b>Bảng 3.2. Bảng Khoa</b></p>

| **Tên trường** | **Kiểu dữ liệu** | **Bắt buộc (Y/N)** | **Mô tả** |
|---|---|---|---|
| **MaKhoa** | VARCHAR(20) | Y | Khóa chính. Mã khoa. |
| TenKhoa | NVARCHAR(100) | Y | Tên khoa. |
| MaTruongKhoa | VARCHAR(50) | N | Khóa ngoại tham chiếu bảng GiangVien. Giảng viên làm Trưởng khoa. |

<p align="center"><b>Bảng 3.3. Bảng GiangVien</b></p>

| **Tên trường** | **Kiểu dữ liệu** | **Bắt buộc (Y/N)** | **Mô tả** |
|---|---|---|---|
| **MaGV** | VARCHAR(50) | Y | Khóa chính. Mã số của giảng viên. |
| HoTen | NVARCHAR(100) | N | Họ và tên đầy đủ của giảng viên. |
| GioiTinh | NVARCHAR(10) | N | Giới tính của giảng viên. |
| NgaySinh | DATE | N | Ngày tháng năm sinh. |
| SoDT | NVARCHAR(15) | N | Số điện thoại liên hệ. |
| Email | NVARCHAR(100) | N | Địa chỉ thư điện tử. |
| HocHam | NVARCHAR(50) | N | Học hàm của giảng viên. |
| HocVi | NVARCHAR(50) | N | Học vị của giảng viên. |
| ChuyenNganh | NVARCHAR(100) | N | Chuyên ngành giảng dạy. |
| AnhDaiDien | NVARCHAR(MAX) | N | Đường dẫn lưu ảnh đại diện. |
| MaTK | INT | N | Khóa ngoại tham chiếu bảng TaiKhoan. |
| MaKhoa | VARCHAR(20) | N | Khóa ngoại tham chiếu bảng Khoa. |

<p align="center"><b>Bảng 3.4. Bảng LopHanhChinh</b></p>

| **Tên trường** | **Kiểu dữ liệu** | **Bắt buộc (Y/N)** | **Mô tả** |
|---|---|---|---|
| **MaLop** | VARCHAR(20) | Y | Khóa chính. Mã lớp hành chính. |
| TenLop | NVARCHAR(100) | Y | Tên lớp. |
| MaKhoa | VARCHAR(20) | N | Khóa ngoại tham chiếu bảng Khoa. |
| KhoaHoc | NVARCHAR(20) | N | Khóa học của lớp (VD: K19 (2024-2028)). |
| NganhHoc | NVARCHAR(100) | N | Ngành học của lớp. |
| MaGVCoVan | VARCHAR(50) | N | Khóa ngoại tham chiếu bảng GiangVien. Giảng viên cố vấn học tập của lớp. |

<p align="center"><b>Bảng 3.5. Bảng Sinhvien</b></p>

| **Tên trường** | **Kiểu dữ liệu** | **Bắt buộc (Y/N)** | **Mô tả** |
|---|---|---|---|
| **MaSV** | VARCHAR(50) | Y | Khóa chính. Mã số sinh viên. |
| HoTen | NVARCHAR(100) | N | Họ và tên đầy đủ của sinh viên. |
| GioiTinh | NVARCHAR(10) | N | Giới tính. |
| NgaySinh | DATE | N | Ngày tháng năm sinh. |
| SoDT | NVARCHAR(15) | N | Số điện thoại liên hệ. |
| Email | NVARCHAR(100) | N | Địa chỉ thư điện tử của sinh viên. |
| KhoaNhapHoc | NVARCHAR(20) | N | Khóa nhập học của sinh viên (VD: K19 (2024-2028)). |
| NganhHoc | NVARCHAR(100) | N | Ngành học của sinh viên. |
| TrangThaiHocTap | NVARCHAR(50) | N | Trạng thái (Đang học, Bảo lưu, Đình chỉ, Đã tốt nghiệp). |
| AnhDaiDien | NVARCHAR(MAX) | N | Đường dẫn lưu ảnh đại diện. |
| MaLop | VARCHAR(20) | N | Khóa ngoại tham chiếu bảng LopHanhChinh. |
| MaTK | INT | N | Khóa ngoại tham chiếu bảng TaiKhoan. |

<p align="center"><b>Bảng 3.6. Bảng Monhoc</b></p>

| **Tên trường** | **Kiểu dữ liệu** | **Bắt buộc (Y/N)** | **Mô tả** |
|---|---|---|---|
| **MaMH** | VARCHAR(50) | Y | Khóa chính. Mã môn học. |
| TenMH | NVARCHAR(100) | N | Tên đầy đủ của môn học. |
| SoTinChi | INT | Y | Số tín chỉ của môn học, lớn hơn 0. |
| TyLeTX1 | INT | N | Phần trăm điểm đánh giá thường xuyên 1. |
| TyLeTX2 | INT | N | Phần trăm điểm đánh giá thường xuyên 2. |
| TyLeThi | INT | N | Phần trăm điểm thi. Ba tỷ lệ cộng lại phải bằng 100. |
| MaKhoa | VARCHAR(20) | N | Khóa ngoại tham chiếu bảng Khoa. Khoa quản lý môn học. |

<p align="center"><b>Bảng 3.7. Bảng LopHP</b></p>

| **Tên trường** | **Kiểu dữ liệu** | **Bắt buộc (Y/N)** | **Mô tả** |
|---|---|---|---|
| **MaLHP** | VARCHAR(50) | Y | Khóa chính. Mã lớp học phần. |
| MaMH | VARCHAR(50) | Y | Khóa ngoại tham chiếu bảng Monhoc. |
| MaGV | VARCHAR(50) | N | Khóa ngoại tham chiếu bảng GiangVien. Giảng viên phụ trách lớp. |
| Thu | NVARCHAR(20) | N | Thứ trong tuần tổ chức buổi học. |
| Buoi | NVARCHAR(20) | N | Buổi học trong ngày (Sáng/Chiều/Tối). |
| SiSoToiDa | INT | N | Số lượng sinh viên tối đa của lớp. |
| NamHoc | NVARCHAR(20) | N | Năm học tổ chức lớp (VD: 2026-2027). |
| HocKi | NVARCHAR(20) | N | Học kỳ (Kỳ 1, Kỳ Xuân, Kỳ 2, Kỳ Hè). |
| TrangThai | NVARCHAR(50) | N | Trạng thái lớp (Mở đăng ký, Đã khóa). |
| TrangThaiBangDiem | NVARCHAR(30) | Y | Trạng thái bảng điểm: Đang nhập, Chờ duyệt, Đã duyệt hoặc Đã công bố. |
| SoBuoiHoc | INT | N | Tổng số buổi học, dùng để xét cấm thi. |
| NgayGui | DATETIME | N | Ngày giảng viên gửi bảng điểm đi duyệt. |
| NgayDuyet | DATETIME | N | Ngày Trưởng khoa duyệt bảng điểm. |
| NguoiDuyet | NVARCHAR(50) | N | Mã giảng viên của Trưởng khoa đã duyệt. |
| NgayCongBo | DATETIME | N | Ngày công bố bảng điểm. |
| NguoiCongBo | NVARCHAR(50) | N | Tên đăng nhập của người công bố. |
| LyDoTraLai | NVARCHAR(500) | N | Lý do khi bảng điểm bị trả lại hoặc mở lại. |

<p align="center"><b>Bảng 3.8. Bảng ChiTietLopHP</b></p>

| **Tên trường** | **Kiểu dữ liệu** | **Bắt buộc (Y/N)** | **Mô tả** |
|---|---|---|---|
| **MaLHP** | VARCHAR(50) | Y | Khóa chính. Tham chiếu bảng LopHP. |
| **MaSV** | VARCHAR(50) | Y | Khóa chính. Tham chiếu bảng Sinhvien. |
| DiemTX1 | FLOAT | N | Điểm đánh giá thường xuyên 1 (0 đến 10). |
| DiemTX2 | FLOAT | N | Điểm đánh giá thường xuyên 2 (0 đến 10). |
| DiemThi | FLOAT | N | Điểm bài thi kết thúc học phần (0 đến 10). |
| DiemTongKet | FLOAT | N | Điểm tổng kết, tính theo tỷ lệ điểm của môn học. |
| SoBuoiVang | INT | N | Tổng số buổi sinh viên vắng mặt. |

<p align="center"><b>Bảng 3.9. Bảng PhucKhao</b></p>

| **Tên trường** | **Kiểu dữ liệu** | **Bắt buộc (Y/N)** | **Mô tả** |
|---|---|---|---|
| **Id** | INT | Y | Khóa chính (Tự tăng). Mã đơn phúc khảo. |
| MaLHP | VARCHAR(50) | Y | Cùng MaSV tạo thành khóa ngoại tham chiếu bảng ChiTietLopHP. |
| MaSV | VARCHAR(50) | Y | Mã sinh viên gửi đơn. |
| LyDo | NVARCHAR(500) | Y | Lý do sinh viên xin phúc khảo. |
| TrangThai | NVARCHAR(30) | Y | Trạng thái đơn: Chờ tiếp nhận, Đã chuyển GV, Đã có kết quả hoặc Từ chối. |
| NgayGui | DATETIME | Y | Ngày sinh viên gửi đơn. |
| NgayChuyenGV | DATETIME | N | Ngày Phòng Đào tạo chuyển đơn cho giảng viên. |
| NgayXuLy | DATETIME | N | Ngày có kết quả hoặc bị từ chối. |
| NguoiXuLy | NVARCHAR(50) | N | Tên đăng nhập của người xử lý đơn. |
| DiemThiCu | FLOAT | N | Điểm thi trước khi phúc khảo. |
| DiemThiMoi | FLOAT | N | Điểm thi sau khi chấm lại. |
| GhiChu | NVARCHAR(500) | N | Ghi chú khi xử lý đơn của Phòng Đào tạo, giảng viên, hoặc lý do từ chối. |

<p align="center"><b>Bảng 3.10. Bảng LichSuSuaDiem</b></p>

| **Tên trường** | **Kiểu dữ liệu** | **Bắt buộc (Y/N)** | **Mô tả** |
|---|---|---|---|
| **Id** | INT | Y | Khóa chính (Tự tăng). |
| MaLHP | VARCHAR(50) | Y | Mã lớp học phần có điểm bị sửa. |
| MaSV | VARCHAR(50) | Y | Mã sinh viên có điểm bị sửa. |
| ThoiGian | DATETIME | Y | Thời điểm sửa điểm. |
| NguoiSua | NVARCHAR(50) | Y | Tên đăng nhập của người sửa. |
| NoiDung | NVARCHAR(1000) | Y | Điểm cũ và điểm mới của từng cột bị thay đổi. |
| LyDo | NVARCHAR(200) | N | Lý do sửa: nhập điểm trên web, nhập điểm từ Excel, cấm thi, phúc khảo (kèm số đơn), đổi tỷ lệ điểm của môn, đổi môn học của lớp. |

<p align="center"><b>Bảng 3.11. Bảng NhatKyHeThong</b></p>

| **Tên trường** | **Kiểu dữ liệu** | **Bắt buộc (Y/N)** | **Mô tả** |
|---|---|---|---|
| **Id** | INT | Y | Khóa chính (Tự tăng). |
| ThoiGian | DATETIME | Y | Thời điểm thực hiện thao tác. |
| TenDangNhap | NVARCHAR(50) | N | Tài khoản thực hiện thao tác. |
| HanhDong | NVARCHAR(100) | Y | Tên thao tác (đăng nhập, gửi duyệt, công bố...). |
| DoiTuong | NVARCHAR(100) | N | Đối tượng bị tác động (mã lớp, mã sinh viên...). |
| ChiTiet | NVARCHAR(1000) | N | Mô tả chi tiết thao tác. |
| DiaChiIP | VARCHAR(45) | N | Địa chỉ IP của máy thực hiện. |

## 3.4. THIẾT KẾ GIAO DIỆN NGƯỜI SỬ DỤNG

### 3.4.1. Minh họa màn hình “Đăng nhập”

![Màn hình Đăng nhập](BieuDoTrinhTu/anh_giao_dien/01-man-hinh-dang-nhap.png)

<p align="center"><i>Hình 3.42. Minh họa màn hình Đăng nhập</i></p>

### 3.4.2. Minh họa màn hình “Quản lí sinh viên”

![Màn hình Quản lí sinh viên](BieuDoTrinhTu/anh_giao_dien/02-man-hinh-quan-li-sinh-vien.png)

<p align="center"><i>Hình 3.43. Minh họa màn hình Quản lí sinh viên</i></p>

### 3.4.3. Minh họa màn hình “Quản lí môn học”

![Màn hình Quản lí môn học](BieuDoTrinhTu/anh_giao_dien/03-man-hinh-quan-li-mon-hoc.png)

<p align="center"><i>Hình 3.44. Minh họa màn hình Quản lí môn học</i></p>

### 3.4.4. Minh họa màn hình “Quản lí giảng viên”

![Màn hình Quản lí giảng viên](BieuDoTrinhTu/anh_giao_dien/04-man-hinh-quan-li-giang-vien.png)

<p align="center"><i>Hình 3.45. Minh họa màn hình Quản lí giảng viên</i></p>

### 3.4.5. Minh họa màn hình “Quản lí lớp học phần”

![Màn hình Quản lí lớp học phần](BieuDoTrinhTu/anh_giao_dien/05-man-hinh-quan-li-lop-hoc-phan.png)

<p align="center"><i>Hình 3.46. Minh họa màn hình Quản lí lớp học phần</i></p>

### 3.4.6. Minh họa màn hình “Quản lí sinh viên trong lớp học phần”

![Màn hình Quản lí sinh viên trong lớp học phần](BieuDoTrinhTu/anh_giao_dien/06-man-hinh-quan-li-sinh-vien-trong-lop-hoc-phan.png)

<p align="center"><i>Hình 3.47. Minh họa màn hình Quản lí sinh viên trong lớp học phần</i></p>

---

# CHƯƠNG 4: CÀI ĐẶT VÀ KIỂM THỬ WEBSITE QUẢN LÍ SINH VIÊN CHO TRƯỜNG ĐẠI HỌC SOVIA

## 4.1. CÀI ĐẶT PHẦN MỀM

### 4.1.1. Môi trường phát triển

Hệ thống quản lí sinh viên SOVIA được phát triển và chạy thử trên môi trường sau:

- Hệ điều hành: Windows 10 hoặc Windows 11 (64-bit).
- Công cụ lập trình: Visual Studio 2022, nền tảng .NET Framework 4.7.2.
- Trình duyệt kiểm thử: Google Chrome, Microsoft Edge.
- Hệ quản trị cơ sở dữ liệu: Microsoft SQL Server 2019 (bản Express hoặc LocalDB) và SQL Server Management Studio.

### 4.1.2. Công nghệ và thư viện sử dụng

- Ngôn ngữ lập trình: C# ở phía máy chủ, JavaScript và jQuery 3.7 ở phía trình duyệt.
- Nền tảng: ASP.NET MVC 5.2 kết hợp Entity Framework 6.2 theo hướng Database First.
- Bootstrap 5.2: dựng bố cục, biểu mẫu, hộp thoại và các thông báo.
- Font Awesome: biểu tượng cho menu và các nút thao tác.
- DataTables 1.13.5: hiển thị danh sách dài, có phân trang, tìm kiếm và sắp xếp ngay trên trình duyệt.
- EPPlus 8.5: đọc và ghi tệp Excel cho các chức năng nhập, xuất dữ liệu (giấy phép miễn phí cho mục đích phi thương mại).
- Chart.js: vẽ biểu đồ ở trang Tổng quan, Phổ điểm và Chi tiết bảng điểm.
- PBKDF2 (SHA-256, mỗi tài khoản một chuỗi muối riêng): băm mật khẩu trước khi lưu vào cơ sở dữ liệu.

### 4.1.3. Cấu hình máy tính đề xuất

Để làm việc ổn định, máy tính dùng để phát triển nên có cấu hình tối thiểu như sau:

- CPU: Intel Core i5 thế hệ 8.
- RAM: 8 GB.
- Ổ cứng: SSD 256 GB.
- Hệ điều hành: Windows 10 (64-bit).
- Độ phân giải màn hình: 1366x768.

### 4.1.4. Các công cụ hỗ trợ

- Visual Studio: soạn thảo, biên dịch và gỡ lỗi ứng dụng.
- SQL Server Management Studio: tạo và quản lí cơ sở dữ liệu.
- Git và GitHub: quản lí phiên bản mã nguồn.
- IIS Express: máy chủ web đi kèm Visual Studio để chạy thử website.

### 4.1.5. Cài đặt website

#### 4.1.5.1. Mã nguồn và các bước cài đặt

Mã nguồn được lưu trữ tại GitHub: https://github.com/PhanHoa04/DATN_QLSV_SOVIA

Các bước cài đặt trên một máy mới:

- Bước 1: tải mã nguồn về máy và mở tệp solution bằng Visual Studio, để Visual Studio tự khôi phục các gói NuGet.
- Bước 2: trong SQL Server Management Studio, chạy lần lượt hai tệp QuanLiSinhVien_SOVIA.sql (tạo cơ sở dữ liệu và dữ liệu mẫu) và QuanLiSinhVien_SOVIA_v2_TacNhan.sql (bổ sung bảng và dữ liệu cho sáu tác nhân).
- Bước 3: sửa chuỗi kết nối trong tệp Web.config cho đúng tên máy chủ SQL Server đang dùng.
- Bước 4: chạy website bằng IIS Express và đăng nhập bằng tài khoản mẫu, ví dụ admin, pdt hoặc lanhdao với mật khẩu 123456. Tài khoản sinh viên có mật khẩu ban đầu là mã sinh viên và phải đổi mật khẩu ở lần đăng nhập đầu.

#### 4.1.5.2. Triển khai các thành phần mã nguồn cốt lõi

Mã nguồn được tổ chức theo mô hình MVC. Các phần xử lý dùng chung được tách thành các lớp hỗ trợ trong thư mục Helpers để nhiều controller cùng dùng.

**a) Giao diện chung và menu theo vai trò**

- Trang dùng một bố cục chung gồm menu bên trái và thanh tiêu đề phía trên. Thanh tiêu đề hiện họ tên, vai trò của người đang đăng nhập và các nút Đổi mật khẩu, Đăng xuất.
- Menu được dựng theo vai trò của người dùng. Quản trị hệ thống thấy các mục tài khoản, khoa, nhật ký hệ thống và lịch sử sửa điểm. Phòng Đào tạo thấy các chức năng quản lí dữ liệu, bảng điểm, phúc khảo và báo cáo. Giảng viên thấy lớp mình dạy, bảng điểm, phúc khảo và báo cáo của lớp mình, và thấy thêm mục Trưởng khoa hoặc Cố vấn học tập nếu được giao. Sinh viên chỉ thấy cổng sinh viên. Lãnh đạo thấy tổng quan, báo cáo, bảng điểm và lớp hành chính ở chế độ chỉ xem.

**b) Kiểm soát đăng nhập và quyền truy cập**

- Mỗi controller khai báo những vai trò được phép dùng. Trước khi chạy một chức năng, hệ thống kiểm tra phiên đăng nhập và vai trò. Người chưa đăng nhập được đưa về trang đăng nhập, người sai vai trò nhận trang lỗi 403.
- Ngoài vai trò, hệ thống còn kiểm tra quyền trên từng dòng dữ liệu, ví dụ giảng viên chỉ mở được lớp mình dạy, Trưởng khoa chỉ duyệt bảng điểm của môn thuộc khoa mình, cố vấn chỉ xem được lớp mình cố vấn.
- Tài khoản đăng nhập sai 5 lần liên tiếp bị khóa tạm 5 phút. Tài khoản sinh viên mới cấp, tài khoản vừa được đặt lại mật khẩu và tài khoản cán bộ được Quản trị hệ thống chọn bắt buộc đổi mật khẩu phải đổi mật khẩu trước khi dùng các chức năng khác.

**c) Quản lí hồ sơ và tài khoản**

- Mã sinh viên, mã giảng viên, mã môn học và mã lớp học phần được sinh tự động theo quy tắc định sẵn. Mã sinh viên gồm SV, hai số cuối của năm nhập học và số thứ tự. Mã lớp học phần gợi ý ngay trên biểu mẫu khi người dùng chọn năm học và học kỳ.
- Khi thêm sinh viên hoặc giảng viên, hệ thống tạo luôn tài khoản đăng nhập tương ứng, mật khẩu được băm bằng PBKDF2. Khi xóa hồ sơ, tài khoản đi kèm cũng bị xóa.
- Ảnh đại diện được kiểm tra định dạng và dung lượng, lưu trên máy chủ, còn cơ sở dữ liệu chỉ lưu đường dẫn ảnh.

**d) Quản lí lớp học phần và điểm**

- Khi mở lớp, thêm sinh viên vào lớp hoặc phân công giảng viên, hệ thống kiểm tra trùng lịch theo thứ, buổi, học kỳ và năm học, đồng thời kiểm tra sĩ số tối đa.
- Điểm tổng kết được tính tự động theo tỷ lệ TX1, TX2 và Thi của từng môn, làm tròn một chữ số thập phân. Mỗi lần sửa điểm đều được ghi vào lịch sử sửa điểm kèm người sửa, thời gian và lý do.
- Nhập điểm từ Excel được kiểm tra toàn bộ tệp trước khi lưu. Chỉ cần một dòng lỗi thì chưa dòng nào được lưu, và hệ thống liệt kê lỗi theo từng dòng.

**e) Quy trình bảng điểm và phúc khảo**

- Bảng điểm của một lớp đi qua các trạng thái Đang nhập, Chờ duyệt, Đã duyệt và Đã công bố. Giảng viên chỉ sửa được điểm khi bảng điểm đang ở trạng thái Đang nhập. Trường hợp duy nhất được sửa sau khi công bố là chấm lại bài phúc khảo.
- Khi giảng viên gửi duyệt, sinh viên vắng quá 20% số buổi học bị cấm thi và được ghi điểm thi 0. Trưởng khoa duyệt hoặc trả lại kèm lý do. Phòng Đào tạo công bố bảng điểm đã duyệt, trả lại nếu phát hiện sai, hoặc mở lại bảng điểm đã công bố khi cần sửa.
- Sau khi điểm được công bố, sinh viên có 15 ngày để gửi đơn phúc khảo. Phòng Đào tạo chuyển đơn cho giảng viên chấm lại, điểm mới được cập nhật vào bảng điểm và ghi vào lịch sử sửa điểm.

## 4.2. KIỂM THỬ PHẦN MỀM

### 4.2.1. Kế hoạch kiểm thử

Phạm vi kiểm thử gồm các chức năng của cả sáu tác nhân:

- Đăng nhập, đăng xuất, đổi mật khẩu và phân quyền.
- Quản trị tài khoản và nhật ký hệ thống.
- Quản lí sinh viên, môn học và giảng viên, gồm cả nhập và xuất Excel.
- Quản lí lớp học phần, phân công giảng viên và danh sách sinh viên trong lớp.
- Nhập điểm, duyệt và công bố bảng điểm, phúc khảo điểm.
- Cổng sinh viên, cố vấn học tập, tổng quan và báo cáo cho lãnh đạo.

Môi trường thực hiện kiểm thử:

- Thiết bị: máy tính chạy Windows 11.
- Website chạy trên IIS Express, cơ sở dữ liệu SQL Server LocalDB.
- Trình duyệt: Google Chrome và Microsoft Edge.

Chiến lược kiểm thử:

- Mức độ: kiểm thử hệ thống, đi theo đúng quy trình nghiệp vụ từ lúc mở lớp, nhập điểm đến khi công bố điểm và phúc khảo.
- Phương pháp: kiểm thử hộp đen. Mỗi chức năng có trường hợp đúng và các trường hợp nhập sai, sai quyền hoặc vi phạm ràng buộc dữ liệu.
- Với các ràng buộc đã chặn ở trình duyệt (ô bắt buộc, điểm tối đa 10), người kiểm thử gửi thẳng dữ liệu sai lên máy chủ để chắc chắn máy chủ cũng chặn.

Dữ liệu kiểm thử:

- Cơ sở dữ liệu được tạo mới từ hai tệp script ở mục 4.1.5.1 trước mỗi lần chạy, nên mọi lần chạy đều bắt đầu từ cùng một bộ dữ liệu.
- Tài khoản dùng để kiểm thử: admin, pdt, lanhdao, giảng viên GV02, GV03 (Trưởng khoa KHMT), GV08 (Trưởng khoa CNPM), GV20, tất cả có mật khẩu 123456. Giảng viên GV01 (cố vấn lớp KTPM19) có mật khẩu mẫu là 1. Sinh viên SV240001 và SV240102 có mật khẩu ban đầu là mã sinh viên.

Tài nguyên:

- Microsoft Word để lập kế hoạch và báo cáo kiểm thử.
- Microsoft Excel để soạn các tệp dữ liệu mẫu cho chức năng nhập Excel.
- Một kịch bản Python gửi yêu cầu tới website theo đúng các bước trong bảng, dùng để chạy lại toàn bộ test case sau mỗi lần sửa mã nguồn.

**Nhân lực**

- Người kiểm thử: Phan Văn Hòa.
- Nhiệm vụ: viết kịch bản, thực hiện và viết báo cáo kiểm thử.

### 4.2.2. Thực hiện kiểm thử

#### 4.2.2.1. Kiểm thử chức năng "Đăng nhập, đăng xuất và phân quyền"

Mô tả: Kiểm tra giao diện đăng nhập, các trường hợp nhập sai, khóa tạm khi đăng nhập sai nhiều lần, trang chủ của từng vai trò, buộc đổi mật khẩu lần đầu và chặn truy cập sai quyền.

<p align="center"><b>Bảng 4.1. Bảng kiểm thử chức năng Đăng nhập, đăng xuất và phân quyền</b></p>

| **Test Case ID** | **Mục đích kiểm thử** | **Các bước thực hiện** | **Kết quả mong đợi** | **Kết quả thực tế** |
|---|---|---|---|---|
| TC_01 | Giao diện đăng nhập | Mở trang đăng nhập của hệ thống | Hiển thị ô Tên đăng nhập, Mật khẩu và nút Đăng nhập | Đạt |
| TC_02 | Bỏ trống tên đăng nhập và mật khẩu | Để trống hai ô, nhấn Đăng nhập | Trình duyệt yêu cầu nhập hai ô. Nếu gửi thẳng lên máy chủ thì báo "Vui lòng nhập tên đăng nhập và mật khẩu." | Đạt |
| TC_03 | Sai mật khẩu | Nhập pdt, mật khẩu sai, nhấn Đăng nhập | Báo "Tên đăng nhập hoặc mật khẩu không chính xác.", vẫn ở trang đăng nhập | Đạt |
| TC_04 | Khóa tạm khi đăng nhập sai nhiều lần | Nhập sai mật khẩu GV20 5 lần liên tiếp, lần thứ 6 nhập đúng mật khẩu | Báo "Tài khoản tạm bị khóa do đăng nhập sai nhiều lần. Vui lòng thử lại sau 5 phút." | Đạt |
| TC_05 | Đăng nhập Quản trị hệ thống | Nhập admin / 123456, nhấn Đăng nhập | Vào trang Tài khoản & phân quyền, menu chỉ có nhóm Quản trị hệ thống | Đạt |
| TC_06 | Đăng nhập Giảng viên | Nhập GV02 / 123456, nhấn Đăng nhập | Vào trang Lớp học phần, chỉ thấy các lớp GV02 dạy (có LHP_2627_K1_014, không có LHP_2627_K1_013) | Đạt |
| TC_07 | Sinh viên đăng nhập lần đầu | Nhập SV240001 / SV240001 (mật khẩu ban đầu là mã SV), sau đó thử mở Cổng sinh viên | Hệ thống chuyển sang trang Đổi mật khẩu; chưa đổi thì chưa vào được trang khác | Đạt |
| TC_08 | Đổi mật khẩu thành công | Nhập đúng mật khẩu cũ, mật khẩu mới Sv240001@ và xác nhận trùng khớp; đăng xuất rồi đăng nhập lại bằng mật khẩu mới | Báo "Đổi mật khẩu thành công.", vào Cổng sinh viên; đăng nhập lại bằng mật khẩu mới được | Đạt |
| TC_09 | Vào chức năng không đúng quyền | Đăng nhập GV02, gõ địa chỉ trang Quản lí sinh viên | Trang lỗi 403 "Bạn không có quyền thực hiện chức năng này." | Đạt |

#### 4.2.2.2. Kiểm thử chức năng "Quản trị tài khoản"

Mô tả: Kiểm tra các thao tác của Quản trị hệ thống: tạo tài khoản, khóa và mở khóa, đặt lại mật khẩu, xem nhật ký hệ thống.

<p align="center"><b>Bảng 4.2. Bảng kiểm thử chức năng Quản trị tài khoản</b></p>

| **Test Case ID** | **Mục đích kiểm thử** | **Các bước thực hiện** | **Kết quả mong đợi** | **Kết quả thực tế** |
|---|---|---|---|---|
| TC_10 | Tạo tài khoản Phòng Đào tạo | Đăng nhập admin. Chọn Thêm tài khoản, nhập pdt2, họ tên, quyền Phòng Đào tạo, mật khẩu ban đầu, tích bắt buộc đổi mật khẩu, nhấn Lưu. Đăng nhập thử pdt2 | Báo "Đã tạo tài khoản pdt2 (Phòng Đào tạo)."; pdt2 đăng nhập lần đầu bị chuyển sang trang Đổi mật khẩu | Đạt |
| TC_11 | Khóa và mở khóa tài khoản | Nhấn Khóa ở dòng pdt2, đăng nhập thử pdt2 bằng mật khẩu đúng; sau đó nhấn Mở khóa | Báo "Đã khóa tài khoản pdt2."; pdt2 đăng nhập bị báo "Tài khoản đã bị khóa. Vui lòng liên hệ quản trị hệ thống."; mở khóa xong đăng nhập lại được | Đạt |
| TC_12 | Đặt lại mật khẩu | Nhấn Đặt lại mật khẩu ở dòng pdt2, dùng mật khẩu tạm hiển thị để đăng nhập | Hiển thị mật khẩu tạm; đăng nhập bằng mật khẩu tạm được và bị buộc đổi mật khẩu | Đạt |
| TC_13 | Nhật ký hệ thống | admin mở Nhật ký hệ thống | Có các dòng đăng nhập, tạo tài khoản, khóa tài khoản pdt2 vừa thực hiện, kèm người làm và thời gian | Đạt |

#### 4.2.2.3. Kiểm thử chức năng "Quản lí sinh viên"

Mô tả: Kiểm tra thêm, sửa, xóa sinh viên, sinh mã và tài khoản tự động, ảnh đại diện, bộ lọc, xuất và nhập Excel. Người thực hiện là cán bộ Phòng Đào tạo (tài khoản pdt).

<p align="center"><b>Bảng 4.3. Bảng kiểm thử chức năng Quản lí sinh viên</b></p>

| **Test Case ID** | **Mục đích kiểm thử** | **Các bước thực hiện** | **Kết quả mong đợi** | **Kết quả thực tế** |
|---|---|---|---|---|
| TC_14 | Thêm sinh viên, tự sinh mã và tài khoản | Chọn Thêm, nhập họ tên, khóa K20, ngành, nhấn Lưu | Báo thêm thành công với mã SV250001 (SV + 2 số cuối năm nhập học + số thứ tự); tạo tài khoản SV250001, mật khẩu ban đầu là mã sinh viên | Đạt |
| TC_15 | Thêm sinh viên bỏ trống họ tên | Để trống Họ tên, nhấn Lưu | Báo "Vui lòng nhập họ tên.", không thêm sinh viên | Đạt |
| TC_16 | Thêm sinh viên có ảnh đại diện | Nhập đủ thông tin, chọn ảnh .png, nhấn Lưu | Thêm thành công mã SV250002, ảnh được lưu và hiện trong danh sách | Đạt |
| TC_17 | Xóa sinh viên chưa học lớp nào | Nhấn Xóa ở dòng SV250001, xác nhận | Báo "Xóa sinh viên thành công."; tài khoản của sinh viên cũng bị xóa | Đạt |
| TC_18 | Xóa sinh viên đã học lớp học phần | Nhấn Xóa ở dòng SV240001 | Báo "Không thể xóa vì sinh viên đã tham gia lớp học phần.", dữ liệu giữ nguyên | Đạt |
| TC_19 | Xuất Excel danh sách sinh viên | Nhấn Xuất Excel | Tải về tệp DanhSachSinhVien_[thời gian].xlsx, đủ số sinh viên đang hiển thị | Đạt |
| TC_20 | Nhập sinh viên từ Excel hợp lệ | Chọn Nhập Excel, tải lên tệp 2 dòng đủ họ tên, khóa K20 | Báo "Đã thêm thành công 2 sinh viên từ tệp Excel", mỗi sinh viên có mã và tài khoản riêng | Đạt |
| TC_21 | Nhập sinh viên từ Excel có dòng thiếu họ tên | Tải lên tệp 2 dòng, dòng thứ hai bỏ trống họ tên | Không nhập dòng nào; báo "Chưa nhập sinh viên nào vì tệp có 1 dòng lỗi" và liệt kê "Dòng 3: thiếu họ tên." | Đạt |

#### 4.2.2.4. Kiểm thử chức năng "Quản lí môn học"

Mô tả: Kiểm tra thêm, sửa, xóa môn học, ràng buộc tỷ lệ điểm và số tín chỉ, xuất và nhập Excel. Người thực hiện là cán bộ Phòng Đào tạo.

<p align="center"><b>Bảng 4.4. Bảng kiểm thử chức năng Quản lí môn học</b></p>

| **Test Case ID** | **Mục đích kiểm thử** | **Các bước thực hiện** | **Kết quả mong đợi** | **Kết quả thực tế** |
|---|---|---|---|---|
| TC_22 | Thêm môn học, tự sinh mã | Nhập tên môn, 3 tín chỉ, tỷ lệ 20/20/60, khoa CNPM, nhấn Lưu | Báo "Thêm mới môn học thành công. Mã môn: IT113." | Đạt |
| TC_23 | Tổng tỷ lệ điểm khác 100 | Nhập tỷ lệ TX1 20, TX2 20, Thi 50, nhấn Lưu | Báo "Tổng tỷ lệ TX1 + TX2 + Thi phải bằng 100%.", không lưu | Đạt |
| TC_24 | Sửa môn học | Sửa IT113: đổi tên và tỷ lệ thành 10/30/60, nhấn Lưu | Báo "Cập nhật môn học thành công.", tên và tỷ lệ mới được lưu | Đạt |
| TC_25 | Xóa môn học đã có lớp | Nhấn Xóa ở dòng IT101 | Báo "Không thể xóa vì môn học đã có lớp học phần." | Đạt |
| TC_26 | Nhập môn học từ Excel có môn trùng tên | Tải lên tệp 2 dòng, một dòng trùng tên môn đã có | Không nhập dòng nào, báo lỗi dòng đó "môn học đã tồn tại trong hệ thống" | Đạt |

#### 4.2.2.5. Kiểm thử chức năng "Quản lí giảng viên"

Mô tả: Kiểm tra thêm, sửa, xóa giảng viên kèm tài khoản đăng nhập, ảnh đại diện, bộ lọc và xuất Excel. Người thực hiện là cán bộ Phòng Đào tạo.

<p align="center"><b>Bảng 4.5. Bảng kiểm thử chức năng Quản lí giảng viên</b></p>

| **Test Case ID** | **Mục đích kiểm thử** | **Các bước thực hiện** | **Kết quả mong đợi** | **Kết quả thực tế** |
|---|---|---|---|---|
| TC_27 | Thêm giảng viên không đặt mật khẩu | Nhập thông tin, để trống Mật khẩu, nhấn Lưu | Báo "Vui lòng đặt mật khẩu ban đầu (tối thiểu 6 ký tự) cho tài khoản giảng viên.", không thêm | Đạt |
| TC_28 | Thêm giảng viên có mật khẩu và ảnh | Nhập thông tin, khoa CNPM, mật khẩu Gv21@2026, chọn ảnh .jpg, nhấn Lưu; đăng nhập thử GV21 | Báo "Thêm mới giảng viên thành công. Mã GV / tên đăng nhập: GV21."; ảnh được lưu; GV21 đăng nhập được | Đạt |
| TC_29 | Sửa giảng viên, để trống mật khẩu | Sửa GV21: đổi học hàm, học vị, để trống ô Mật khẩu, nhấn Lưu | Báo "Cập nhật giảng viên thành công."; GV21 vẫn đăng nhập bằng mật khẩu cũ | Đạt |
| TC_30 | Xóa giảng viên đang dạy lớp | Nhấn Xóa ở dòng GV01 | Báo "Không thể xóa vì giảng viên đang phụ trách lớp học phần." | Đạt |
| TC_31 | Xóa giảng viên chưa dạy lớp nào | Nhấn Xóa ở dòng GV21; đăng nhập thử GV21 | Báo "Xóa giảng viên thành công."; tài khoản GV21 cũng bị xóa, không đăng nhập được | Đạt |

#### 4.2.2.6. Kiểm thử chức năng "Quản lí lớp học phần và phân công giảng viên"

Mô tả: Kiểm tra mở lớp, kiểm tra trùng lịch, sửa và xóa lớp theo trạng thái bảng điểm, Trưởng khoa phân công giảng viên, thêm và xóa sinh viên trong lớp.

<p align="center"><b>Bảng 4.6. Bảng kiểm thử chức năng Quản lí lớp học phần và phân công giảng viên</b></p>

| **Test Case ID** | **Mục đích kiểm thử** | **Các bước thực hiện** | **Kết quả mong đợi** | **Kết quả thực tế** |
|---|---|---|---|---|
| TC_32 | Mở lớp chưa phân công giảng viên | Chọn Thêm lớp: môn IT104, năm học 2026-2027, Kỳ 1, Thứ 2, buổi Sáng, sĩ số 3, để trống giảng viên, nhấn Lưu | Báo "Tạo lớp học phần LHP_2627_K1_021 thành công."; lớp hiện nhãn "Chưa phân công" | Đạt |
| TC_33 | Xếp lịch trùng cho giảng viên | Thêm lớp cho GV01 vào Thứ 2 buổi Sáng Kỳ 1 2026-2027 (GV01 đã dạy LHP_2627_K1_001 giờ này) | Báo "Giảng viên đã có lịch dạy lớp LHP_2627_K1_001 vào Thứ 2 - Sáng (Kỳ 1, 2026-2027). Không thể xếp lịch trùng." | Đạt |
| TC_34 | Sửa lớp đã gửi duyệt bảng điểm | Xem dòng lớp LHP_2627_K1_002 (bảng điểm Chờ duyệt); thử gửi yêu cầu sửa lớp này | Không có nút Sửa, Xóa ở dòng lớp; gửi thẳng lên máy chủ bị báo bảng điểm đang ở trạng thái "Chờ duyệt" nên không thể sửa thông tin lớp | Đạt |
| TC_35 | Trưởng khoa phân công giảng viên | Đăng nhập GV08 (Trưởng khoa CNPM). Mở Phân công giảng viên, chọn giảng viên của khoa cho lớp LHP_2627_K1_021 | Báo "Đã phân công [họ tên] dạy lớp LHP_2627_K1_021."; lớp không còn nhãn "Chưa phân công" | Đạt |
| TC_36 | Trưởng khoa phân công lớp của khoa khác | GV08 gửi yêu cầu phân công lớp LHP_2627_K1_013 (môn IT103 của khoa KHMT) | Trang lỗi 403 "Lớp học phần không thuộc khoa bạn quản lý." | Đạt |
| TC_37 | Thêm nhiều sinh viên vào lớp | pdt mở danh sách lớp LHP_2627_K1_021, tìm và tích chọn 2 sinh viên, nhấn Thêm | Báo "Đã thêm thành công 2 sinh viên vào lớp."; điểm của hai sinh viên để trống (chưa có điểm) | Đạt |
| TC_38 | Thêm sinh viên trùng lịch học | Tích chọn SV240001 (đang học LHP_2627_K1_001 cùng Thứ 2 buổi Sáng), nhấn Thêm | Sinh viên bị bỏ qua, báo "Có 1 sinh viên bị bỏ qua do trùng lịch (cùng thứ, buổi, học kỳ, năm học)." | Đạt |
| TC_39 | Thêm sinh viên vượt sĩ số | Lớp sĩ số tối đa 3 đã có 2 sinh viên; tích chọn thêm 2 sinh viên, nhấn Thêm | Báo "Vượt sĩ số tối đa (3): lớp chỉ còn 1 chỗ trống nhưng có 2 sinh viên cần thêm. Chưa thêm sinh viên nào." | Đạt |

#### 4.2.2.7. Kiểm thử chức năng "Nhập điểm"

Mô tả: Kiểm tra giảng viên nhập điểm trên web và từ tệp Excel, cách tính điểm tổng kết, giới hạn điểm, quyền nhập điểm và lịch sử sửa điểm. Lớp dùng để kiểm thử là LHP_2627_K1_001 (môn IT106, tỷ lệ 20/20/60, giảng viên GV01).

<p align="center"><b>Bảng 4.7. Bảng kiểm thử chức năng Nhập điểm</b></p>

| **Test Case ID** | **Mục đích kiểm thử** | **Các bước thực hiện** | **Kết quả mong đợi** | **Kết quả thực tế** |
|---|---|---|---|---|
| TC_40 | Giảng viên mở lớp của giảng viên khác | GV01 gõ địa chỉ danh sách lớp LHP_2627_K1_014 (lớp của GV02) | Trang lỗi 403 "Bạn không có quyền truy cập lớp này." | Đạt |
| TC_41 | Nhập điểm và tính điểm tổng kết | Ở dòng SV240001 nhập TX1 8, TX2 7, Thi 6,5, vắng 1 buổi, nhấn Lưu (môn IT106 tỷ lệ 20/20/60) | Báo "Cập nhật điểm sinh viên SV240001 thành công."; điểm tổng kết 6,9 (8×0,2 + 7×0,2 + 6,5×0,6) | Đạt |
| TC_42 | Nhập điểm ngoài khoảng 0 đến 10 | Nhập TX1 bằng 11 (ô điểm có giới hạn max=10 nên trình duyệt chặn); gửi thẳng giá trị 11 lên máy chủ | Máy chủ cũng chặn, báo "Điểm TX1 phải từ 0 đến 10.", điểm cũ giữ nguyên | Đạt |
| TC_43 | Nhập điểm từ Excel có dòng lỗi | GV01 chọn Nhập điểm Excel, tải lên tệp có một dòng điểm thi 12 và một dòng mã SV không thuộc lớp | Không lưu dòng nào, báo "Chưa lưu dữ liệu nào vì tệp có 2 lỗi" và liệt kê lỗi theo dòng | Đạt |
| TC_44 | Nhập điểm từ Excel hợp lệ | Tải lên tệp điểm thi của cả lớp (30 dòng); một sinh viên vắng 4/15 buổi để trống điểm thi, một sinh viên vắng 3/15 buổi | Báo "Đã cập nhật điểm cho 30 sinh viên từ tệp Excel."; điểm tổng kết được tính cho các sinh viên đủ điểm | Đạt |
| TC_45 | Lịch sử sửa điểm | Đăng nhập pdt, mở Lịch sử sửa điểm, lọc lớp LHP_2627_K1_001 | Mỗi lần lưu điểm có một dòng: người sửa GV01, thời gian, nội dung thay đổi, lý do "Nhập điểm trên web" hoặc "Nhập điểm từ Excel" | Đạt |

#### 4.2.2.8. Kiểm thử chức năng "Duyệt và công bố bảng điểm"

Mô tả: Kiểm tra quy trình bảng điểm: giảng viên gửi duyệt, xét cấm thi, Trưởng khoa duyệt hoặc trả lại, Phòng Đào tạo công bố và mở lại bảng điểm.

<p align="center"><b>Bảng 4.8. Bảng kiểm thử chức năng Duyệt và công bố bảng điểm</b></p>

| **Test Case ID** | **Mục đích kiểm thử** | **Các bước thực hiện** | **Kết quả mong đợi** | **Kết quả thực tế** |
|---|---|---|---|---|
| TC_46 | Gửi duyệt khi còn sinh viên thiếu điểm | GV01 nhấn Gửi duyệt ở lớp LHP_2627_K1_013 (nhiều sinh viên chưa có điểm thi; sinh viên bị cấm thi không tính) | Báo "Chưa gửi duyệt được: Còn [số] sinh viên chưa đủ điểm: [danh sách mã SV]", bảng điểm vẫn Đang nhập | Đạt |
| TC_47 | Gửi duyệt và xét cấm thi | GV01 nhấn Gửi duyệt ở lớp LHP_2627_K1_001 (đủ điểm; một sinh viên vắng 4/15 buổi, một sinh viên vắng 3/15 buổi) | Báo "Đã gửi bảng điểm lớp LHP_2627_K1_001 cho Trưởng khoa duyệt. 1 sinh viên bị cấm thi đã được ghi điểm thi 0."; sinh viên vắng 4 buổi (trên 20%) có điểm thi 0, điểm chữ F; sinh viên vắng 3 buổi (đúng 20%) giữ điểm thi | Đạt |
| TC_48 | Trưởng khoa khác duyệt bảng điểm | Đăng nhập GV03 (Trưởng khoa KHMT), gửi yêu cầu duyệt lớp LHP_2627_K1_001 (môn của khoa CNPM) | Báo "Chỉ Trưởng khoa quản lý môn học mới được duyệt, và chỉ khi bảng điểm đang chờ duyệt." | Đạt |
| TC_49 | Trưởng khoa trả lại bảng điểm | GV08 nhấn Trả lại ở lớp LHP_2627_K1_002, ghi lý do, xác nhận | Báo "Đã trả lại bảng điểm lớp LHP_2627_K1_002 cho giảng viên."; bảng điểm về Đang nhập, giảng viên thấy lý do trả lại | Đạt |
| TC_50 | Trưởng khoa duyệt bảng điểm | GV08 mở bảng điểm lớp LHP_2627_K1_001, nhấn Duyệt | Báo "Đã duyệt bảng điểm lớp LHP_2627_K1_001. Bảng điểm chuyển sang Phòng Đào tạo để công bố." | Đạt |
| TC_51 | Công bố bảng điểm | pdt mở bảng điểm lớp LHP_2627_K1_001, nhấn Công bố | Báo "Đã công bố bảng điểm lớp LHP_2627_K1_001. Sinh viên đã xem được điểm."; lớp chuyển Đã khóa, ô điểm của giảng viên bị khóa | Đạt |
| TC_52 | Mở lại bảng điểm đã công bố | pdt công bố bảng điểm lớp LHP_2627_K1_003 (đã được duyệt), sau đó nhấn Mở lại, ghi lý do, xác nhận | Báo "Đã mở lại bảng điểm lớp LHP_2627_K1_003. Giảng viên sửa xong cần gửi duyệt lại."; bảng điểm về Đang nhập | Đạt |

#### 4.2.2.9. Kiểm thử chức năng "Phúc khảo điểm"

Mô tả: Kiểm tra sinh viên xem điểm và gửi đơn phúc khảo, Phòng Đào tạo tiếp nhận hoặc từ chối đơn, giảng viên chấm lại và hệ thống cập nhật điểm.

<p align="center"><b>Bảng 4.9. Bảng kiểm thử chức năng Phúc khảo điểm</b></p>

| **Test Case ID** | **Mục đích kiểm thử** | **Các bước thực hiện** | **Kết quả mong đợi** | **Kết quả thực tế** |
|---|---|---|---|---|
| TC_53 | Gửi phúc khảo trong hạn | Chọn học phần vừa công bố (còn trong 15 ngày), ghi lý do đủ dài, nhấn Gửi | Báo "Đã gửi đơn phúc khảo. Phòng Đào tạo sẽ tiếp nhận và chuyển cho giảng viên chấm lại."; đơn ở trạng thái Chờ tiếp nhận | Đạt |
| TC_54 | Gửi phúc khảo học phần đã hết hạn | Gửi yêu cầu phúc khảo một học phần của năm học trước (công bố quá 15 ngày) | Báo "Học phần chưa công bố điểm hoặc đã hết hạn phúc khảo (15 ngày kể từ ngày công bố)." | Đạt |
| TC_55 | Sinh viên bị cấm thi gửi phúc khảo | Đăng nhập sinh viên vắng 4/15 buổi ở lớp LHP_2627_K1_001 (đổi mật khẩu lần đầu), gửi phúc khảo học phần này | Báo "Bạn bị cấm thi học phần này nên không có bài thi để phúc khảo." | Đạt |
| TC_56 | Chuyển đơn cho giảng viên | pdt nhấn Chuyển giảng viên ở đơn vừa gửi của SV240001 | Báo "Đã chuyển đơn phúc khảo #[số đơn] cho giảng viên GV01." | Đạt |
| TC_57 | Chấm phúc khảo | GV01 nhập điểm thi mới 7,5, nhấn Lưu | Báo "Đã cập nhật kết quả phúc khảo: điểm thi 6.5 thành 7.5."; điểm tổng kết của SV240001 thành 7,5; đơn chuyển Đã có kết quả; lịch sử sửa điểm ghi "Phúc khảo (đơn #...)" | Đạt |

#### 4.2.2.10. Kiểm thử chức năng "Cổng sinh viên, cố vấn học tập và lãnh đạo"

Mô tả: Kiểm tra các chức năng chỉ xem: lịch học của sinh viên, lớp của cố vấn học tập, báo cáo của lãnh đạo, và việc chặn các vai trò này khỏi chức năng quản lí.

<p align="center"><b>Bảng 4.10. Bảng kiểm thử chức năng Cổng sinh viên, cố vấn học tập và lãnh đạo</b></p>

| **Test Case ID** | **Mục đích kiểm thử** | **Các bước thực hiện** | **Kết quả mong đợi** | **Kết quả thực tế** |
|---|---|---|---|---|
| TC_58 | Sinh viên xem lịch học | SV240001 mở Lịch học, chọn Kỳ 1 năm 2026-2027 | Hiển thị các lớp đang học kèm thứ, buổi, giảng viên | Đạt |
| TC_59 | Cố vấn xem lớp mình cố vấn | GV01 mở Cố vấn học tập, chọn lớp KTPM19 | Hiển thị sinh viên lớp KTPM19 kèm điểm trung bình, cảnh báo học vụ, tín chỉ nợ | Đạt |
| TC_60 | Lãnh đạo xem báo cáo | Đăng nhập lanhdao, mở Phổ điểm và Sinh viên không đạt / cấm thi, nhấn Xuất Excel | Hiển thị phổ điểm, danh sách sinh viên không đạt và cấm thi; tải được tệp Excel | Đạt |

### 4.2.3. Kết quả kiểm thử

Chương này trình bày 60 test case quan trọng nhất, chia theo các bảng như sau:

- Bảng 4.1 (Đăng nhập, đăng xuất và phân quyền): 9 test case.
- Bảng 4.2 (Quản trị tài khoản): 4 test case.
- Bảng 4.3 (Quản lí sinh viên): 8 test case.
- Bảng 4.4 (Quản lí môn học): 5 test case.
- Bảng 4.5 (Quản lí giảng viên): 5 test case.
- Bảng 4.6 (Quản lí lớp học phần và phân công giảng viên): 8 test case.
- Bảng 4.7 (Nhập điểm): 6 test case.
- Bảng 4.8 (Duyệt và công bố bảng điểm): 7 test case.
- Bảng 4.9 (Phúc khảo điểm): 5 test case.
- Bảng 4.10 (Cổng sinh viên, cố vấn học tập và lãnh đạo): 3 test case.

Kết quả lần chạy cuối trên cơ sở dữ liệu mới tạo:

- Số test case đạt: 60 trên 60, tỷ lệ đạt 100%.
- Số test case không đạt: 0.

Hai trường hợp không đạt ở lần kiểm thử trước đã được xử lí trong mã nguồn. Nhập sinh viên từ tệp Excel có dòng lỗi giờ không nhập dòng nào và báo lỗi theo từng dòng (TC_21). Chức năng nhập Excel ở danh sách lớp được đổi thành nhập điểm, còn việc thêm sinh viên vào lớp do Phòng Đào tạo làm trên giao diện (TC_37, TC_43, TC_44). Sau khi sửa, toàn bộ test case được chạy lại từ đầu.

---

# KẾT LUẬN

## 1. Kết quả đạt được

- Đã hoàn thành các chức năng theo đề cương, có thêm quy trình duyệt, công bố bảng điểm và phúc khảo điểm.
- Hệ thống chạy ổn định, giao diện thân thiện, hỗ trợ tốt cho công tác quản lí giáo vụ.
- Phân quyền theo 5 vai trò đăng nhập: Quản trị hệ thống, Phòng Đào tạo, Giảng viên, Sinh viên, Lãnh đạo. Trưởng khoa và Cố vấn học tập được xác định từ dữ liệu khoa và lớp hành chính.
- Sinh viên có cổng riêng để xem lịch học, kết quả học tập và gửi đơn phúc khảo.
- Tích hợp các tính năng: Import/Export Excel (cả nhập điểm từ Excel), tự động sinh mã, tính điểm tổng kết tự động, xét cấm thi theo số buổi vắng.
- Mật khẩu được băm bằng PBKDF2, tài khoản bị tạm khóa khi nhập sai mật khẩu nhiều lần; mọi lần sửa điểm đều được ghi lịch sử.

## 2. Hướng phát triển

- Triển khai module Đăng ký học phần trực tuyến cho sinh viên.
- Thêm các báo cáo theo đúng biểu mẫu của nhà trường.
- Tích hợp thông báo (Email/SMS) khi bảng điểm được công bố hoặc đơn phúc khảo có kết quả.
- Xây dựng ứng dụng Mobile (Flutter/React Native).
- Triển khai lên hosting/server thực tế và tích hợp xác thực 2 lớp (2FA).

---

# TÀI LIỆU THAM KHẢO

**Tiếng Anh**

[1] Duckett, J. (2011), *HTML and CSS: Design and Build Websites*, Wiley.

**Tiếng Việt**

[2] Hoàng Quang Huy (2016), *Giáo trình kiểm thử phần mềm*, NXB Thống kê.

[3] Đỗ Ngọc Sơn, Phạm Văn Biên, Nguyễn Phương Nga (2015), *Hệ quản trị cơ sở dữ liệu*, NXB Khoa học và Kỹ thuật.

[4] Nguyễn Văn Vỵ (2007), *Phân tích thiết kế hệ thống thông tin quản lý*, NXB Giáo dục.

[5] Trương Công Tuấn, Trần Vĩnh Đức (2014), *Giáo trình Lập trình Web cơ bản*, NXB Thông tin và Truyền thông.
