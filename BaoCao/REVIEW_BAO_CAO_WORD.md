# Review file "ĐỒ ÁN Báo Cáo - cập nhật.docx" (08/12/2026)

Bản được review là bản Word copy 134 trang, gồm Chương 4 với 60 test case. Nội dung từng chương được đối chiếu với mã nguồn hiện tại và hai file SQL. Bố cục được xem trên bản PDF xuất từ Word.

Cách ghi vị trí: "trang in" là số in ở đầu trang. Từ trang Mở đầu trở đi, trang in bằng số trang PDF trừ 10.

Những phần đã đúng, không cần sửa:

- Số hình (3.1 đến 3.47) và số bảng liền mạch. Danh mục hình, danh mục bảng và số trang trong mục lục đều khớp.
- Mục 3.3 khớp với cơ sở dữ liệu thật: 11 bảng, đủ cột, đúng kiểu, độ dài và NULL.
- Các số liệu quy chế khớp với mã nguồn: khóa 5 phút sau 5 lần đăng nhập sai, cấm thi khi vắng quá 20%, hạn phúc khảo 15 ngày, PBKDF2, làm tròn điểm 1 chữ số.
- Phiên bản thư viện ở 4.1.2 đúng. Link GitHub và tên hai file SQL đúng.
- Số test case trong từng bảng của Chương 4 đúng, các mã TC được nhắc ở 4.2.3 trỏ đúng test case.

## 1. Sai so với mã nguồn (nên sửa)

Đã sửa ngày 08/12/2026 trong md và bản Word copy, trừ dòng 16 (hình minh họa giữ nguyên theo ý bạn). Dòng 1 được sửa theo hướng sửa câu chữ cho đúng hệ thống hiện tại, mã nguồn không đổi.

| # | Vị trí | Đang viết | Thực tế trong mã nguồn |
|---|---|---|---|
| 1 | 2.2 (trang in 23, 24, 42), 3.2.1 (trang in 45), 4.1.5.2 b (trang in 103) | Tài khoản mới cấp phải đổi mật khẩu ở lần đăng nhập đầu | Chỉ tài khoản sinh viên và tài khoản vừa đặt lại mật khẩu luôn bị buộc đổi. Tài khoản giảng viên do Phòng Đào tạo tạo thì không. Tài khoản do Quản trị tạo chỉ bị buộc đổi khi tích ô "Phải đổi mật khẩu". |
| 2 | 2.1.3 và 2.3 (trang in 18, 42) | Giảng viên chỉ sửa được điểm khi bảng điểm còn "Đang nhập" | Chấm phúc khảo vẫn sửa được điểm sau khi bảng điểm đã công bố. Chính trang in 38 cũng nói vậy, nên hai đoạn mâu thuẫn nhau. |
| 3 | 2.1, UC07 (trang in 15, 18) | Chỉ Trưởng khoa phân công giảng viên | Phòng Đào tạo cũng chọn hoặc đổi được giảng viên khi tạo hay sửa lớp, và không bị kiểm tra giảng viên có thuộc khoa của môn hay không. |
| 4 | 3.2.8 và 3.2 mở đầu (trang in 44, 74) | Phòng Đào tạo công bố hoặc mở lại bảng điểm | Phòng Đào tạo còn trả lại được bảng điểm đã duyệt. |
| 5 | UC05 (trang in 31) | Lớp đã có sinh viên và điểm thì không xóa được | Lớp chỉ cần có sinh viên, dù chưa có điểm, là đã không xóa được. |
| 6 | UC09 (trang in 37), 3.2.9 (trang in 78, 79) | Sinh viên được gửi lại đơn nếu đơn trước chưa xử lý xong. Phòng Đào tạo chỉ từ chối đơn ở bước tiếp nhận. | Sinh viên chỉ gửi lại được khi đơn trước bị từ chối, kể cả khi đơn trước đã có kết quả. Phòng Đào tạo từ chối được cả đơn đã chuyển cho giảng viên. |
| 7 | Bảng 3.7 (trang in 91) | NguoiDuyet là tên đăng nhập người duyệt | Cột này lưu mã giảng viên của Trưởng khoa. |
| 8 | Bảng 3.10 (trang in 93) | Liệt kê các lý do sửa điểm | Thiếu hai lý do "Đổi tỷ lệ điểm môn" và "Đổi môn học của lớp". Câu chữ của các lý do còn lại cũng khác bản thật. |
| 9 | Bảng 3.4, 3.5 (trang in 88, 89) | Ví dụ khóa "K19" | Giá trị lưu có dạng "K19 (2024-2028)". |
| 10 | 2.2.2.11 (trang in 39) | Báo cáo chỉ tính bảng điểm đã công bố | Bộ lọc có thêm ô "Phạm vi bảng điểm", chọn được "Mọi trạng thái". |
| 11 | 1.2 (trang in 11, 12), 2.3.1 (trang in 41) | Xem trước ảnh đại diện làm bằng AJAX | Ảnh được đọc ngay trên trình duyệt. AJAX chỉ dùng để lấy mã dự kiến. |
| 12 | 1.2 (trang in 12) | DataTables 1.13.6; EPPlus là mã nguồn mở | File trong dự án là DataTables 1.13.5. EPPlus 8 không còn là mã nguồn mở, chỉ miễn phí cho mục đích phi thương mại. |
| 13 | 1.2 và 4.1.2 | Không nhắc Chart.js | Chart.js được dùng để vẽ biểu đồ ở Tổng quan, Phổ điểm và Chi tiết bảng điểm. |
| 14 | 4.1.5.2 a (trang in 103) | Menu của Quản trị chỉ có tài khoản và nhật ký | Menu Quản trị còn có Khoa và Lịch sử sửa điểm. Menu giảng viên còn có Bảng điểm, Phúc khảo, Báo cáo. Menu lãnh đạo còn có Bảng điểm và Lớp hành chính. |
| 15 | 4.2.1 (trang in 107) | GV01 đứng ngay sau "(mật khẩu 123456)" | Mật khẩu mẫu của GV01 là "1". |
| 16 | Hình 3.43, 3.46, 3.47 (trang in 96 đến 100) | Mã mẫu như LHP2026001, SV17001, học kỳ "1"; Hình 3.47 có điểm tổng kết 0.9 | Mã thật có dạng LHP_2627_K1_001 và SV240001, học kỳ ghi "Kỳ 1". Với điểm trong hình, tổng kết đúng phải là 1.3. Hình 3.47 cũng gộp nút của Phòng Đào tạo và nút của giảng viên vào một màn hình. |
| 17 | Bố cục báo cáo trong Mở đầu (trang in 3, 4) | Tên chương ghi gọn; Chương 1 "gồm hiện trạng, giải pháp"; Chương 3 ghi giao diện trước dữ liệu | Tên chương không khớp tên thật. Chương 1 không có mục hiện trạng. Chương 3 có 3.3 là dữ liệu, 3.4 là giao diện. |

## 2. Chương 4: các chỗ do rút còn 60 test case

- TC_53, TC_54 không ghi ai thực hiện, trong khi dòng ngay trước là pdt. Cần thêm "SV240001 ...".
- TC_55 không có mã sinh viên bị cấm thi (là SV240102). TC_54 ghi "năm học trước", đúng ra là năm học 2024-2025.
- TC_57 đặt câu thông báo trong ngoặc kép như thể nguyên văn, nhưng thông báo thật khác chữ.
- Phần mô tả của vài bảng nhắc những việc không còn test case nào, ví dụ bộ lọc, xuất Excel, xóa lớp, từ chối đơn. Cần rút gọn cho khớp.
- Một số kết quả mong đợi ghi nhiều hơn những gì đã kiểm tra thật: TC_13, TC_47, TC_49, TC_58, TC_59. Cần thu hẹp lại.
- Tên nút trong bước thực hiện khác giao diện thật. Ví dụ "Thêm tài khoản" thật ra là "Tạo tài khoản", "Nhập Excel" là "Nhập từ Excel", "Chuyển giảng viên" là "Chuyển GV".
- 4.2.1 ghi trình duyệt và Excel. Cần nói rõ cột kết quả lấy từ kịch bản chạy tự động. 4.2.3 nhắc "lần kiểm thử trước" mà trước đó chưa giới thiệu lần nào.

## 3. Không nhất quán

- Mục lục thiếu "DANH MỤC VIẾT TẮT" và "TÀI LIỆU THAM KHẢO", và chỉ hiện "CHƯƠNG 1" mà không có tên chương. Lý do là các dòng này chưa dùng style tiêu đề.
- Bốn tiêu đề mục trong Mở đầu dùng bốn style khác nhau. Các mục 2.2.2.x dùng cùng cấp với 2.2.2.
- Danh mục viết tắt có mục không dùng tới (API, IDE, LHP, MH, URL...) và thiếu mục có dùng (EF, PBKDF2, IIS, LINQ...).
- Tên tác nhân dùng lẫn lộn, ví dụ "Quản trị" và "Quản trị hệ thống", "Phòng Đào tạo" và "Cán bộ Phòng Đào tạo", "Lãnh đạo" và "Lãnh đạo trường", có chỗ ghi "Admin".
- Tên đề tài: bìa ghi "ỨNG DỤNG WEB QUẢN LÝ", tên các chương ghi "WEBSITE QUẢN LÍ". Có chỗ viết "TRƯỜNG ĐẠI HỌC SOVIA" in hoa giữa câu.
- "quản lí" (khoảng 128 chỗ) và "quản lý" (khoảng 41 chỗ) dùng lẫn. Tương tự "xử lí" và "xử lý".
- Ngoặc kép: Chương 4 dùng ngoặc thẳng "...", các chương khác dùng ngoặc cong “...”.
- Chương 2 không có biểu đồ use case. Từ 3.2.7 đến 3.2.11 không có biểu đồ lớp thực thể, dù đoạn mở đầu 3.2 nói chức năng nào cũng có.
- 3.4 chỉ có hình, không có câu mô tả nào.
- Tài liệu tham khảo không được trích dẫn ở đâu trong bài, và không có tài liệu nào về ASP.NET MVC hay Entity Framework.
- Kết luận chưa có phần hạn chế.

## 4. Chính tả, văn phong

- "ThS.Vũ" thiếu dấu cách. "Emtity Framework(EF)" và "MVC(Model-View-Controller)" sai chính tả và thiếu dấu cách.
- Tiêu đề 3.3 và 3.4 có ký tự tab thừa ở đầu. Caption Hình 3.41 có dấu chấm thừa ở cuối. Bảng MVC ở 3.1 chưa có tên bảng. Trong ô của bảng MVC có chỗ xuống dòng giữa câu.
- Còn câu sáo kiểu văn máy ở 1.2, Mở đầu, 2.1 và 2.3, ví dụ "hệ sinh thái toàn diện", "mượt mà", "giải quyết triệt để", "an toàn tuyệt đối".
- Dùng "–" và "›" làm dấu nối ở Chương 2. Có từ tiếng Anh như "server", "import/export".

## 5. Bố cục trang

- Có một trang trắng giữa Kết luận và Tài liệu tham khảo (trang in 123).
- Danh mục hình có một trang chỉ chứa đúng một dòng (trang vii). Các dòng dài trong danh mục bị xuống dòng lệch.
- Tiêu đề hoặc dòng đầu bảng bị kẹt ở cuối trang:
  - tiêu đề 1.2.1 (trang in 9);
  - dòng "Luồng sự kiện" của Bảng 2.6, 2.9, 2.11, 2.13;
  - Bảng 3.2, 3.5, 3.8, 3.11.
- Nhiều trang trống từ 1/3 trang trở lên vì mỗi đặc tả ở 2.2.2 bắt đầu bằng trang mới: trang in 6, 20, 24, 26, 29, 34, 40.
- Hình ERD 3.41 và các biểu đồ lớp có chữ quá nhỏ khi in.
- Bảng kiểm thử ở Chương 4 có cột "Kết quả thực tế" quá hẹp, tiêu đề cột bị gãy thành 3 đến 4 dòng.
- Dòng "Mã nguồn được lưu trữ tại GitHub:" bị căn đều nên chữ giãn rất rộng.
