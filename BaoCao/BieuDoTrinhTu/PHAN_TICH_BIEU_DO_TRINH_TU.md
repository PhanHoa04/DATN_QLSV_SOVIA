# PHÂN TÍCH LẠI CÁC BIỂU ĐỒ TRÌNH TỰ – SOVIA

File vẽ: `BieuDoTrinhTu_SOVIA.drawio` (mở bằng draw.io, mỗi biểu đồ một trang). File này mô tả chi tiết từng luồng, đánh số giống hệt số thứ tự thông điệp trên biểu đồ.

Tất cả biểu đồ vẽ theo mã nguồn nhánh `feature/tac-nhan` (commit 02e2734) – mô hình 6 tác nhân. Trang 01–23 là 23 biểu đồ của báo cáo §3.2, đã cập nhật theo mô hình 6 tác nhân; trang 24–34 là các chức năng mới; trang 35–41 bổ sung các ca sử dụng còn lại để tác nhân nào cũng có biểu đồ.

## Tác nhân

- **Quản trị hệ thống** (quyền `Admin`): tài khoản, khoa, nhật ký – không còn quản lý danh mục đào tạo.
- **Cán bộ Phòng Đào tạo** (`PhongDaoTao`): sinh viên, giảng viên, môn học, lớp học phần, danh sách lớp; công bố / mở lại bảng điểm; tiếp nhận phúc khảo.
- **Giảng viên** (`GiangVien`): nhập điểm lớp mình phụ trách, gửi bảng điểm duyệt, chấm phúc khảo.
- **Trưởng khoa**, **Cố vấn học tập**: là Giảng viên được gán thêm vai trò qua dữ liệu (`Khoa.MaTruongKhoa`, `LopHanhChinh.MaGVCoVan`); hệ thống tra lại CSDL ở mỗi thao tác.
- **Sinh viên** (`SinhVien`): xem kết quả, lịch học, gửi phúc khảo. **Lãnh đạo trường** (`LanhDao`): xem bảng điểm và báo cáo.

**Biểu đồ theo tác nhân** (tác nhân ghi chung như "Phòng Đào tạo / Giảng viên" được tính cho cả hai):

| Tác nhân | Trang |
|---|---|
| Người dùng | 01, 35 |
| Quản trị hệ thống | 38–40 |
| Cán bộ Phòng Đào tạo | 02–19, 21, 23, 27–28, 30, 34, 41 |
| Giảng viên | 14, 18, 20, 22–23, 25, 31, 34 |
| Trưởng khoa | 24, 26 |
| Cố vấn học tập | 33 |
| Sinh viên | 29, 32, 36 |
| Lãnh đạo trường | 34, 37 |

## Quy ước vẽ

- Lifeline theo mô hình **Boundary – Control – Entity**, tên trùng với mã nguồn: giao diện `:XxxView` = view Razor tương ứng, điều khiển = controller thật (`:HeThongController`, `:SinhVienController`, …), thực thể = lớp Entity Framework (`:Sinhvien`, `:TaiKhoan`, `:LopHP`, …).
- **Mũi tên nét liền, đầu đặc** = thông điệp gọi. **Mũi tên nét đứt, đầu mở** = thông điệp trả về. Mọi lời gọi tới controller / thực thể đều có thông điệp trả về; kết quả cuối cùng luôn quay về tác nhân.
- **Thanh kích hoạt** bắt đầu khi đối tượng nhận lời gọi và kết thúc khi đối tượng trả về.
- **alt** = các nhánh rẽ (luồng lỗi / luồng đúng), **opt** = bước tùy chọn, **loop** = lặp. Thông điệp có điều kiện ngắn ghi dạng `[điều kiện] thông điệp`.
- Phân quyền theo vai trò do bộ lọc `[YeuCauQuyen]` xử lý **trước** khi vào action, nên được ghi là tiền điều kiện trong ô ghi chú dưới mỗi biểu đồ (riêng biểu đồ 35 vẽ bộ lọc thành lifeline `:YeuCauQuyenAttribute` vì chính bộ lọc là nội dung của ca sử dụng).
- Kiểm tra quyền theo dữ liệu (giảng viên chỉ thao tác lớp mình dạy – `CoQuyenVoiLop`, `CoTheNhapDiem`; Trưởng khoa của khoa quản lý môn – `CoTheXemLop`, `CoTheDuyet`; cố vấn của lớp hành chính) **không vẽ thành controller tự gọi**: controller đọc dữ liệu cần xét từ thực thể (`:LopHP`, `:Khoa` – `MaKhoaTruongKhoa`, `:LopHanhChinh`) rồi rẽ nhánh bằng khối alt có điều kiện ghi trên dữ liệu đó, ví dụ `[lhp.MaGV ≠ MaGV đăng nhập]` → HTTP 403. Cờ hiển thị nút (`CoTheGuiDuyet`, `CoTheDuyet`, `CoTheCongBo`, `CoTheMoLai`, …) ghi trên thông điệp trả về `View(...)`.
- Controller tự gọi chỉ dùng cho xử lý nội bộ không phải kiểm tra quyền: kiểm tra dữ liệu nhập (`ModelState`), tính toán (tổng kết, thống kê), gán giá trị và ghi nhật ký `GhiNhatKy(...)` (dòng `NhatKyHeThong` được lưu cùng lần `SaveChanges()` với thao tác chính).
- `Redirect(Index) + TempData["Error"]` nghĩa là controller chuyển hướng về trang danh sách kèm thông báo; trang danh sách được nạp lại và hiển thị thông báo cho người dùng.

## Những lỗi của bộ biểu đồ cũ đã được sửa

1. Lời gọi tới thực thể (`findTaiKhoan()`, `findSV()`, `createSinhVien()`, …) không có thông điệp trả về → nay mọi lời gọi đều có trả về.
2. Kết quả không quay về tác nhân (luồng dừng ở giao diện tự gọi `hienThi...()`) → nay giao diện luôn trả kết quả cho tác nhân.
3. Không có luồng lỗi → nay có khối alt cho: sai mật khẩu / tạm khóa, dữ liệu không hợp lệ, không tìm thấy, đã có dữ liệu liên quan, trùng lịch, bảng điểm đã gửi duyệt / công bố, vượt sĩ số, không có quyền với lớp, hủy xác nhận xóa.
4. Tên lớp không khớp mã nguồn (`DangNhapController`, `DangNhapUI`, …) → nay dùng đúng tên controller, view, entity.
5. `kiemTraQuyen()` vẽ như controller tự gọi → nay phân quyền theo vai trò là bộ lọc `[YeuCauQuyen]` (tiền điều kiện); kiểm tra quyền theo dữ liệu là điều kiện của khối alt, xét trên dữ liệu vừa đọc từ thực thể – không còn controller tự gọi để kiểm tra quyền.
6. Luồng cũ theo mã nguồn cũ (xóa bằng GET, mã do client gửi, …) → nay theo mã nguồn đã sửa (xóa bằng POST + xác nhận, mã sinh ở server, transaction, kiểm tra sĩ số, …).
7. Theo mô hình 6 tác nhân: danh mục đào tạo do Cán bộ Phòng Đào tạo quản lý (không còn Admin); đăng nhập chuyển tới trang chủ theo vai trò và buộc đổi mật khẩu lần đầu; chỉ giảng viên phụ trách lớp được nhập điểm, mỗi lần sửa điểm ghi lịch sử; khóa / mở khóa lớp được thay bằng quy trình bảng điểm (trang 25–28); nhập Excel chỉ cập nhật điểm, không thêm sinh viên vào lớp.

## Danh sách biểu đồ

Cột "So với bộ cũ" so với 23 biểu đồ cũ của báo cáo (vẽ cho quyền Admin): **Cập nhật** = biểu đồ cũ vẽ lại theo mô hình 6 tác nhân, **Thêm mới** = chức năng chưa có biểu đồ.

| Trang | Biểu đồ | Tác nhân | Controller / action | So với bộ cũ |
|---|---|---|---|---|
| 01 | Đăng nhập | Người dùng | `HeThongController.DangNhap [GET, POST]` | Cập nhật: thêm nhánh tài khoản bị khóa; tra vai trò Trưởng khoa (:Khoa), cố vấn (:LopHanhChinh), hồ sơ sinh viên (:Sinhvien); chuyển tới trang chủ theo vai trò hoặc buộc đổi mật khẩu lần đầu. |
| 02 | Xem danh sách sinh viên | Cán bộ Phòng Đào tạo | `SinhVienController.Index, LocSinhVien` | Cập nhật: tác nhân Admin → Cán bộ Phòng Đào tạo; nạp lớp hành chính cho form. |
| 03 | Thêm sinh viên | Cán bộ Phòng Đào tạo | `SinhVienController.GetNextMaSV [AJAX], LuuThongTin [POST]` | Cập nhật: tác nhân → Phòng Đào tạo; kiểm tra lớp hành chính; tạo tài khoản sinh viên (tên đăng nhập = mã SV, bắt buộc đổi mật khẩu) cùng hồ sơ. |
| 04 | Sửa thông tin sinh viên | Cán bộ Phòng Đào tạo | `SinhVienController.LuuThongTin [POST]` | Cập nhật: tác nhân → Phòng Đào tạo; kiểm tra lớp hành chính; đồng bộ họ tên sang tài khoản. |
| 05 | Xóa sinh viên | Cán bộ Phòng Đào tạo | `SinhVienController.Xoa [POST]` | Cập nhật: tác nhân → Phòng Đào tạo; xóa kèm tài khoản sinh viên. |
| 06 | Xem danh sách môn học | Cán bộ Phòng Đào tạo | `MonHocController.Index` | Cập nhật: tác nhân → Phòng Đào tạo; môn học thuộc khoa (nạp danh sách khoa). |
| 07 | Thêm môn học | Cán bộ Phòng Đào tạo | `MonHocController.LuuThongTin [POST]` | Cập nhật: tác nhân → Phòng Đào tạo; kiểm tra khoa của môn. |
| 08 | Sửa môn học | Cán bộ Phòng Đào tạo | `MonHocController.LuuThongTin [POST]` | Cập nhật: tác nhân → Phòng Đào tạo; kiểm tra khoa; tính lại tổng kết các lớp có bảng điểm "Đang nhập" và ghi lịch sử sửa điểm (loop). |
| 09 | Xóa môn học | Cán bộ Phòng Đào tạo | `MonHocController.Xoa [POST]` | Cập nhật: tác nhân → Phòng Đào tạo. |
| 10 | Xem danh sách giảng viên | Cán bộ Phòng Đào tạo | `GiangVienController.Index` | Cập nhật: tác nhân → Phòng Đào tạo; giảng viên thuộc khoa (nạp danh sách khoa). |
| 11 | Thêm giảng viên | Cán bộ Phòng Đào tạo | `GiangVienController.LuuThongTin [POST]` | Cập nhật: tác nhân → Phòng Đào tạo; kiểm tra khoa; tài khoản giảng viên tạo ở trạng thái hoạt động. |
| 12 | Sửa thông tin giảng viên | Cán bộ Phòng Đào tạo | `GiangVienController.LuuThongTin [POST]` | Cập nhật: tác nhân → Phòng Đào tạo; kiểm tra khoa; chặn chuyển khoa giảng viên đang là Trưởng khoa. |
| 13 | Xóa giảng viên | Cán bộ Phòng Đào tạo | `GiangVienController.Xoa [POST]` | Cập nhật: tác nhân → Phòng Đào tạo; chặn xóa giảng viên đang là Trưởng khoa hoặc cố vấn học tập. |
| 14 | Xem danh sách lớp học phần | Phòng Đào tạo / Giảng viên | `LopHPController.Index` | Cập nhật: Admin → Phòng Đào tạo; giảng viên chỉ thấy lớp mình dạy; hiện trạng thái bảng điểm. |
| 15 | Tạo lớp học phần | Cán bộ Phòng Đào tạo | `LopHPController.GetNextMaLHP [AJAX], LuuThongTin [POST]` | Cập nhật: tác nhân → Phòng Đào tạo; nhập thêm số buổi học. |
| 16 | Sửa lớp học phần | Cán bộ Phòng Đào tạo | `LopHPController.LuuThongTin [POST]` | Cập nhật: tác nhân → Phòng Đào tạo; "lớp đã khóa" → bảng điểm không còn "Đang nhập"; tính lại tổng kết, ghi lịch sử sửa điểm. |
| 17 | Xóa lớp học phần | Cán bộ Phòng Đào tạo | `LopHPController.Xoa [POST]` | Cập nhật: tác nhân → Phòng Đào tạo; "lớp đã khóa" → bảng điểm đã gửi duyệt / công bố. |
| 18 | Xem danh sách sinh viên trong lớp học phần | Phòng Đào tạo / Giảng viên | `LopHPController.DanhSachSinhVien` | Cập nhật: Admin → Phòng Đào tạo; giảng viên chỉ xem lớp mình dạy; Phòng Đào tạo thêm SV khi bảng điểm "Đang nhập". |
| 19 | Thêm sinh viên vào lớp học phần | Cán bộ Phòng Đào tạo | `LopHPController.ThemNhieuSinhVien [POST]` | Cập nhật: tác nhân → Phòng Đào tạo; "lớp đã khóa" → bảng điểm đã gửi duyệt / công bố. |
| 20 | Cập nhật điểm, số buổi vắng | Giảng viên | `LopHPController.CapNhatDiem [POST]` | Cập nhật: chỉ giảng viên dạy lớp, khi bảng điểm "Đang nhập"; mỗi lần sửa ghi lịch sử sửa điểm. |
| 21 | Xóa sinh viên khỏi lớp học phần | Cán bộ Phòng Đào tạo | `LopHPController.XoaSinhVienKhoiLop [POST]` | Cập nhật: tác nhân → Phòng Đào tạo; chặn khi bảng điểm đã gửi duyệt / công bố hoặc SV đã có đơn phúc khảo. |
| 22 | Nhập điểm lớp học phần từ Excel | Giảng viên | `LopHPController.ImportExcelSinhVien [POST]` | Cập nhật (đổi tên từ "Nhập SV, điểm từ Excel"): chỉ giảng viên dạy lớp; chỉ cập nhật điểm SV có trong lớp, không thêm SV; ghi lịch sử sửa điểm. |
| 23 | Xuất Excel danh sách / điểm lớp học phần | Phòng Đào tạo / Giảng viên | `LopHPController.XuatExcelSinhVien [GET]` | Cập nhật: Phòng Đào tạo, giảng viên dạy lớp hoặc Trưởng khoa của khoa quản lý môn. |
| 24 | Phân công giảng viên dạy lớp học phần | Trưởng khoa | `TruongKhoaController.PhanCong [GET], LuuPhanCong [POST]` | Thêm mới: Trưởng khoa phân công giảng viên cho lớp học phần của khoa (kiểm tra trùng lịch). |
| 25 | Gửi bảng điểm cho Trưởng khoa duyệt | Giảng viên | `BangDiemController.ChiTiet [GET], GuiDuyet [POST]` | Thêm mới: giảng viên gửi bảng điểm cho Trưởng khoa duyệt (Đang nhập → Chờ duyệt). |
| 26 | Duyệt / trả lại bảng điểm | Trưởng khoa | `BangDiemController.ChiTiet [GET], Duyet [POST], TraLai [POST]` | Thêm mới: Trưởng khoa duyệt (→ Đã duyệt) hoặc trả lại (→ Đang nhập) bảng điểm. |
| 27 | Công bố bảng điểm | Cán bộ Phòng Đào tạo | `BangDiemController.ChiTiet [GET], CongBo [POST], CongBoNhieu [POST]` | Thêm mới: Phòng Đào tạo công bố bảng điểm đã duyệt (→ Đã công bố), thay cho khóa lớp. |
| 28 | Mở lại bảng điểm đã công bố | Cán bộ Phòng Đào tạo | `BangDiemController.ChiTiet [GET], MoLai [POST]` | Thêm mới: Phòng Đào tạo mở lại bảng điểm đã công bố (→ Đang nhập) kèm lý do. |
| 29 | Gửi đơn phúc khảo | Sinh viên | `CongSinhVienController.PhucKhao [GET], GuiPhucKhao [POST]` | Thêm mới: sinh viên gửi đơn phúc khảo trong thời hạn. |
| 30 | Tiếp nhận đơn phúc khảo (chuyển giảng viên / từ chối) | Cán bộ Phòng Đào tạo | `PhucKhaoController.Index [GET], ChuyenGV [POST], TuChoi [POST]` | Thêm mới: Phòng Đào tạo chuyển đơn phúc khảo cho giảng viên hoặc từ chối. |
| 31 | Chấm lại bài thi phúc khảo | Giảng viên | `PhucKhaoController.Index [GET], ChamLai [POST]` | Thêm mới: giảng viên chấm phúc khảo, cập nhật điểm thi và ghi lịch sử sửa điểm. |
| 32 | Xem kết quả học tập | Sinh viên | `CongSinhVienController.KetQua [GET]` | Thêm mới: sinh viên xem kết quả học tập, điểm tích lũy, cảnh báo học vụ. |
| 33 | Theo dõi kết quả học tập lớp cố vấn | Cố vấn học tập | `CoVanController.Index [GET], Lop [GET]` | Thêm mới: cố vấn học tập theo dõi kết quả sinh viên lớp mình. |
| 34 | Xem danh sách sinh viên không đạt / bị cấm thi | Phòng Đào tạo / Lãnh đạo / Giảng viên | `BaoCaoController.KhongDat [GET], XuatKhongDat [GET]` | Thêm mới: danh sách sinh viên không đạt, cấm thi theo phạm vi của vai trò; xuất Excel. |
| 35 | Đổi mật khẩu (bắt buộc ở lần đăng nhập đầu) | Người dùng | `HeThongController.DoiMatKhau [GET, POST]; bộ lọc YeuCauQuyenAttribute` | Thêm mới: đổi mật khẩu; bộ lọc [YeuCauQuyen] buộc đổi mật khẩu được cấp trước khi dùng chức năng khác. |
| 36 | Xem lịch học theo học kỳ | Sinh viên | `CongSinhVienController.LichHoc [GET]` | Thêm mới: sinh viên xem lịch học theo học kỳ. |
| 37 | Xem phổ điểm và tỷ lệ đạt | Lãnh đạo trường | `BaoCaoController.PhoDiem [GET], XuatThongKe [GET]` | Thêm mới: Lãnh đạo trường xem phổ điểm, tỷ lệ đạt theo môn / giảng viên / lớp; xuất Excel. |
| 38 | Xem danh sách và tạo tài khoản cán bộ | Quản trị hệ thống | `TaiKhoanController.Index [GET], Them [POST]` | Thêm mới: Quản trị hệ thống xem danh sách, tạo tài khoản Quản trị / Phòng Đào tạo / Lãnh đạo. |
| 39 | Khóa / mở khóa tài khoản, đặt lại mật khẩu | Quản trị hệ thống | `TaiKhoanController.KhoaMo [POST], DatLaiMatKhau [POST]` | Thêm mới: khóa / mở khóa tài khoản, đặt lại mật khẩu tạm. |
| 40 | Cập nhật khoa, bổ nhiệm Trưởng khoa | Quản trị hệ thống | `KhoaController.Index [GET], Luu [POST]` | Thêm mới: thêm / sửa khoa, bổ nhiệm Trưởng khoa (Khoa.MaTruongKhoa). |
| 41 | Cập nhật lớp hành chính, gán cố vấn học tập | Cán bộ Phòng Đào tạo | `LopHanhChinhController.Index [GET], Luu [POST]` | Thêm mới: thêm / sửa lớp hành chính, gán cố vấn học tập (LopHanhChinh.MaGVCoVan). |

## Rà soát theo yêu cầu của giảng viên hướng dẫn

Yêu cầu: mọi lời gọi có thông điệp trả về; các nhánh nằm trong khung alt; kết quả trả về tới tác nhân; kiểm tra quyền không vẽ thành controller tự gọi chính nó. Các biểu đồ sửa hoặc thêm ở lần rà soát này (trang không có trong bảng thì giữ nguyên):

| Trang | Biểu đồ | Controller / action | Thay đổi |
|---|---|---|---|
| 14 | Xem danh sách lớp học phần | `LopHPController.Index` | Bỏ tự gọi "chỉ lấy lớp có MaGV = Session[MaGV]" → alt [Giảng viên] / [Phòng Đào tạo], mỗi nhánh một truy vấn :LopHP. |
| 18 | Xem danh sách sinh viên trong lớp học phần | `LopHPController.DanhSachSinhVien` | Bỏ tự gọi CoQuyenVoiLop() và tự gọi tính cờ → guard [Giảng viên và lhp.MaGV ≠ MaGV đăng nhập] → 403; cờ CoTheNhapDiem, CoTheSuaDanhSach ghi trên thông điệp trả về View(...). |
| 20 | Cập nhật điểm, số buổi vắng | `LopHPController.CapNhatDiem [POST]` | Bỏ tự gọi kiểm tra GV phụ trách → guard [lhp = null hoặc lhp.MaGV ≠ MaGV đăng nhập]; tự gọi còn lại chỉ kiểm tra ModelState. |
| 22 | Nhập điểm lớp học phần từ Excel | `LopHPController.ImportExcelSinhVien [POST]` | Bỏ tự gọi kiểm tra GV phụ trách → guard [lhp = null hoặc lhp.MaGV ≠ MaGV đăng nhập]; tự gọi còn lại chỉ kiểm tra tệp. |
| 23 | Xuất Excel danh sách / điểm lớp học phần | `LopHPController.XuatExcelSinhVien [GET]` | Bỏ tự gọi CoTheXemLop() → tra :Khoa (KhoaLamTruong) rồi guard [GV không dạy lớp và khoa của môn ≠ maKhoaTruongKhoa] → 403. |
| 25 | Gửi bảng điểm cho Trưởng khoa duyệt | `BangDiemController.ChiTiet [GET], GuiDuyet [POST]` | Bỏ 2 tự gọi CoTheNhapDiem → tra :Khoa, guard [lhp.MaGV ≠ MaGV và khoa của môn ≠ maKhoa] → 403; GuiDuyet: guard [lhp.MaGV ≠ MaGV hoặc bảng điểm ≠ "Đang nhập"]; cờ CoTheGuiDuyet ghi trên View(...). |
| 26 | Duyệt / trả lại bảng điểm | `BangDiemController.ChiTiet [GET], Duyet [POST], TraLai [POST]` | Bỏ 3 tự gọi CoTheXemLop / CoTheDuyet → tra MaKhoaTruongKhoa ở ChiTiet, Duyet, TraLai; guard [khoa của môn ≠ maKhoa hoặc bảng điểm ≠ "Chờ duyệt"]; cờ CoTheDuyet, CoTheTraLai ghi trên View(...). |
| 27 | Công bố bảng điểm | `BangDiemController.ChiTiet [GET], CongBo [POST], CongBoNhieu [POST]` | Bỏ tự gọi tính CoTheCongBo → cờ ghi trên View(...) (bảng điểm "Đã duyệt"). |
| 28 | Mở lại bảng điểm đã công bố | `BangDiemController.ChiTiet [GET], MoLai [POST]` | Bỏ tự gọi CoTheMoLai và tự gọi kiểm tra trạng thái → guard [bảng điểm ≠ "Đã công bố" hoặc lý do dưới 5 / trên 450 ký tự]; cờ CoTheMoLai ghi trên View(...). |
| 32 | Xem kết quả học tập | `CongSinhVienController.KetQua [GET]` | Chỉ sửa ghi chú: nêu đủ 4 điều kiện cảnh báo học vụ (QuyCheHelper). |
| 33 | Theo dõi kết quả học tập lớp cố vấn | `CoVanController.Index [GET], Lop [GET]` | Sửa luồng: alt [không cố vấn lớp nào] / [đúng 1 lớp] Redirect / [nhiều lớp] tác nhân chọn lớp rồi mới gọi Lop(id); kiểm tra cố vấn thành guard [lop.MaGVCoVan ≠ MaGV] → 403; tab lọc nằm trong nhánh hợp lệ. |
| 34 | Xem danh sách sinh viên không đạt / bị cấm thi | `BaoCaoController.KhongDat [GET], XuatKhongDat [GET]` | Bỏ tự gọi "giới hạn phạm vi" → phạm vi theo vai trò ghi trong thông điệp TruyVan(boLoc) tới :ChiTietLopHP. |
| 35 | Đổi mật khẩu (bắt buộc ở lần đăng nhập đầu) | `HeThongController.DoiMatKhau [GET, POST]; bộ lọc YeuCauQuyenAttribute` | Thêm mới. |
| 36 | Xem lịch học theo học kỳ | `CongSinhVienController.LichHoc [GET]` | Thêm mới. |
| 37 | Xem phổ điểm và tỷ lệ đạt | `BaoCaoController.PhoDiem [GET], XuatThongKe [GET]` | Thêm mới. |
| 38 | Xem danh sách và tạo tài khoản cán bộ | `TaiKhoanController.Index [GET], Them [POST]` | Thêm mới. |
| 39 | Khóa / mở khóa tài khoản, đặt lại mật khẩu | `TaiKhoanController.KhoaMo [POST], DatLaiMatKhau [POST]` | Thêm mới. |
| 40 | Cập nhật khoa, bổ nhiệm Trưởng khoa | `KhoaController.Index [GET], Luu [POST]` | Thêm mới. |
| 41 | Cập nhật lớp hành chính, gán cố vấn học tập | `LopHanhChinhController.Index [GET], Luu [POST]` | Thêm mới. |

---

## 01 Đăng nhập

**Controller / action:** `HeThongController.DangNhap [GET, POST]`. **So với bộ cũ:** Cập nhật: thêm nhánh tài khoản bị khóa; tra vai trò Trưởng khoa (:Khoa), cố vấn (:LopHanhChinh), hồ sơ sinh viên (:Sinhvien); chuyển tới trang chủ theo vai trò hoặc buộc đổi mật khẩu lần đầu.

**Mã nguồn:** `HeThongController.DangNhap() [GET]`; `HeThongController.DangNhap(tenDangNhap, matKhau) [POST]`; `HeThongController.HoanTatDangNhap()`; `Helpers/PhanQuyenHelper.TrangChu`; `Helpers/GioiHanDangNhap.cs, MatKhauHelper.cs, NhatKyHelper.cs`

**Đối tượng tham gia:**

| Lifeline | Loại | Tương ứng trong mã nguồn |
|---|---|---|
| Người dùng | tác nhân | – |
| :DangNhapView | boundary – giao diện | Views/HeThong/DangNhap.cshtml |
| :HeThongController | control – điều khiển | Controllers/HeThongController.cs |
| :TaiKhoan | entity – thực thể | Models/Taikhoan.cs – bảng TaiKhoan |
| :GiangVien | entity – thực thể | Models/GiangVien.cs – bảng GiangVien |
| :Khoa | entity – thực thể | Models/Khoa.cs – bảng Khoa |
| :LopHanhChinh | entity – thực thể | Models/LopHanhChinh.cs – bảng LopHanhChinh |
| :Sinhvien | entity – thực thể | Models/Sinhvien.cs – bảng Sinhvien |

**Luồng thông điệp:**

- **1.** Người dùng → :DangNhapView: Truy cập trang đăng nhập
- **2.** :DangNhapView → :HeThongController: DangNhap() [GET]
- **3.** :HeThongController tự gọi: Session.Clear()
- **4.** :HeThongController ⇢ :DangNhapView *(trả về)*: View()
- **5.** :DangNhapView ⇢ Người dùng *(trả về)*: Hiển thị form đăng nhập
- **6.** Người dùng → :DangNhapView: Nhập tên đăng nhập, mật khẩu; nhấn "Đăng nhập"
- **7.** :DangNhapView → :HeThongController: DangNhap(tenDangNhap, matKhau) [POST]
- **8.** :HeThongController tự gọi: Kiểm tra bỏ trống và thời gian bị khóa (SoPhutConKhoa)
- **alt** [bỏ trống hoặc tài khoản đang bị tạm khóa]
  - **9.** :HeThongController ⇢ :DangNhapView *(trả về)*: View() + ErrorMessage
  - **10.** :DangNhapView ⇢ Người dùng *(trả về)*: Hiển thị thông báo lỗi
- **else** [hợp lệ]
  - **11.** :HeThongController → :TaiKhoan: FirstOrDefault(TenDangNhap = tenDangNhap)
  - **12.** :TaiKhoan ⇢ :HeThongController *(trả về)*: tk
  - **13.** :HeThongController tự gọi: Kiểm tra mật khẩu: MatKhauHelper.KiemTra()
  - **alt** [tk = null hoặc sai mật khẩu]
    - **14.** :HeThongController tự gọi: GhiNhanSai(); ghi nhật ký "Đăng nhập thất bại"
    - **15.** :HeThongController ⇢ :DangNhapView *(trả về)*: View() + "Tên đăng nhập hoặc mật khẩu không chính xác"
    - **16.** :DangNhapView ⇢ Người dùng *(trả về)*: Hiển thị thông báo lỗi
  - **else** [tài khoản bị khóa: tk.HoatDong = false]
    - **17.** :HeThongController tự gọi: Ghi nhật ký "Đăng nhập thất bại"
    - **18.** :HeThongController ⇢ :DangNhapView *(trả về)*: View() + "Tài khoản đã bị khóa ..."
    - **19.** :DangNhapView ⇢ Người dùng *(trả về)*: Hiển thị thông báo lỗi
  - **else** [đúng mật khẩu, tài khoản đang hoạt động]
    - **alt** [tk.Quyen = GiangVien]
      - **20.** :HeThongController → :GiangVien: FirstOrDefault(MaTK = tk.Id)
      - **21.** :GiangVien ⇢ :HeThongController *(trả về)*: gv (MaGV, HoTen)
      - **22.** :HeThongController → :Khoa: Any(MaTruongKhoa = gv.MaGV)
      - **23.** :Khoa ⇢ :HeThongController *(trả về)*: LaTruongKhoa
      - **24.** :HeThongController → :LopHanhChinh: Any(MaGVCoVan = gv.MaGV)
      - **25.** :LopHanhChinh ⇢ :HeThongController *(trả về)*: LaCoVan
    - **else** [tk.Quyen = SinhVien]
      - **26.** :HeThongController → :Sinhvien: FirstOrDefault(MaTK = tk.Id)
      - **27.** :Sinhvien ⇢ :HeThongController *(trả về)*: sv (MaSV, HoTen)
    - **else** [Admin / PhongDaoTao / LanhDao]
      - **28.** :HeThongController tự gọi: HoTen = tk.HoTen
    - **alt** [chưa gắn hồ sơ GV / SV hoặc quyền không hợp lệ]
      - **29.** :HeThongController ⇢ :DangNhapView *(trả về)*: View() + ErrorMessage
      - **30.** :DangNhapView ⇢ Người dùng *(trả về)*: Hiển thị thông báo lỗi
    - **else** [hợp lệ]
      - **31.** :HeThongController tự gọi: XoaBoDem(); ghi nhật ký "Đăng nhập"
      - **32.** :HeThongController → :TaiKhoan: [mã băm cũ] nâng cấp MatKhau; LanDangNhapCuoi = Now; SaveChanges()
      - **33.** :TaiKhoan ⇢ :HeThongController *(trả về)*: OK
      - **34.** :HeThongController tự gọi: Hủy session cũ, lưu phiên tạm vào Cache
      - **35.** :HeThongController ⇢ :DangNhapView *(trả về)*: Redirect(HoanTatDangNhap)
      - **36.** :DangNhapView → :HeThongController: HoanTatDangNhap()
      - **37.** :HeThongController tự gọi: Ghi Session[Quyen, MaTK, MaGV / MaSV, HoTen, PhaiDoiMatKhau, LaTruongKhoa, LaCoVan]
      - **alt** [PhaiDoiMatKhau = true]
        - **38.** :HeThongController ⇢ :DangNhapView *(trả về)*: Redirect(DoiMatKhau)
        - **39.** :DangNhapView ⇢ Người dùng *(trả về)*: Hiển thị form đổi mật khẩu (bắt buộc)
      - **else** [không phải đổi mật khẩu]
        - **40.** :HeThongController ⇢ :DangNhapView *(trả về)*: Redirect(TrangChu(Quyen))
        - **41.** :DangNhapView ⇢ Người dùng *(trả về)*: Hiển thị trang chủ theo vai trò

**Ghi chú:**

- Sai mật khẩu 5 lần liên tiếp → tài khoản tạm khóa 5 phút (GioiHanDangNhap). Đăng nhập đúng → hủy session cũ, tạo session mới (chống session fixation) rồi mới ghi thông tin đăng nhập.
- Trang chủ theo vai trò (PhanQuyenHelper.TrangChu): Quản trị → Tài khoản; Phòng Đào tạo, Lãnh đạo → Tổng quan; Giảng viên → Lớp học phần; Sinh viên → Cổng sinh viên.
- Mật khẩu kiểm tra bằng MatKhauHelper.KiemTra (PBKDF2, vẫn nhận mã băm SHA-256 cũ). Mã băm cũ và mật khẩu tạm (băm ít vòng lặp khi cấp tài khoản sinh viên hàng loạt) được nâng cấp lên PBKDF2 chuẩn ngay khi đăng nhập đúng.
- Thông báo "Tài khoản đã bị khóa" (TaiKhoan.HoatDong = false) chỉ hiện khi mật khẩu đúng, để người đoán mật khẩu không biết trạng thái tài khoản.
- Trưởng khoa và Cố vấn học tập không phải quyền riêng: cờ LaTruongKhoa, LaCoVan trong Session chỉ dùng để hiện menu; mỗi thao tác của hai vai trò này vẫn tra lại CSDL.
- Tài khoản có PhaiDoiMatKhau = true (sinh viên mới được cấp tài khoản, mật khẩu vừa được đặt lại) bị bộ lọc YeuCauQuyen chuyển về trang Đổi mật khẩu ở mọi trang khác cho tới khi đổi xong.
- Mọi lần đăng nhập thành công / thất bại được ghi NhatKyHeThong (NhatKyHelper.Ghi).
- Đăng nhập hoàn tất qua 2 request: DangNhap (POST) → Redirect HoanTatDangNhap → Redirect DoiMatKhau hoặc trang chủ.

---

## 02 Xem danh sách sinh viên

**Controller / action:** `SinhVienController.Index, LocSinhVien`. **So với bộ cũ:** Cập nhật: tác nhân Admin → Cán bộ Phòng Đào tạo; nạp lớp hành chính cho form.

**Mã nguồn:** `SinhVienController.Index(khoa, nganh, trangThai)`; `SinhVienController.LocSinhVien(...)`

**Đối tượng tham gia:**

| Lifeline | Loại | Tương ứng trong mã nguồn |
|---|---|---|
| Cán bộ Phòng Đào tạo | tác nhân | – |
| :SinhVienView | boundary – giao diện | Views/SinhVien/Index.cshtml |
| :SinhVienController | control – điều khiển | Controllers/SinhVienController.cs |
| :Sinhvien | entity – thực thể | Models/Sinhvien.cs – bảng Sinhvien |
| :LopHanhChinh | entity – thực thể | Models/LopHanhChinh.cs – bảng LopHanhChinh |

**Luồng thông điệp:**

- **1.** Cán bộ Phòng Đào tạo → :SinhVienView: Chọn menu "Quản lý đào tạo › Sinh viên"
- **2.** :SinhVienView → :SinhVienController: Index(khoa, nganh, trangThai)
- **3.** :SinhVienController → :Sinhvien: Lấy danh sách khóa, ngành (Distinct)
- **4.** :Sinhvien ⇢ :SinhVienController *(trả về)*: DSKhoa, DSNganh
- **5.** :SinhVienController → :LopHanhChinh: OrderBy(MaLop).ToList() – cho form
- **6.** :LopHanhChinh ⇢ :SinhVienController *(trả về)*: DSLopHanhChinh
- **7.** :SinhVienController → :Sinhvien: LocSinhVien(khoa, nganh, trangThai).ToList()
- **8.** :Sinhvien ⇢ :SinhVienController *(trả về)*: dsSinhVien
- **9.** :SinhVienController tự gọi: Thống kê số SV theo trạng thái học tập
- **10.** :SinhVienController ⇢ :SinhVienView *(trả về)*: View(dsSinhVien)
- **11.** :SinhVienView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị danh sách và thống kê sinh viên
- **opt** [chọn điều kiện lọc]
  - **12.** Cán bộ Phòng Đào tạo → :SinhVienView: Chọn khóa / ngành / trạng thái
  - **13.** :SinhVienView → :SinhVienController: Index(khoa, nganh, trangThai)
  - **14.** :SinhVienController → :Sinhvien: LocSinhVien(khoa, nganh, trangThai).ToList()
  - **15.** :Sinhvien ⇢ :SinhVienController *(trả về)*: dsSinhVien đã lọc
  - **16.** :SinhVienController ⇢ :SinhVienView *(trả về)*: View(dsSinhVien)
  - **17.** :SinhVienView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị danh sách đã lọc
- **opt** [nhập từ khóa tìm kiếm]
  - **18.** Cán bộ Phòng Đào tạo → :SinhVienView: Nhập mã SV / họ tên vào ô tìm kiếm
  - **19.** :SinhVienView tự gọi: DataTables lọc các dòng trên trình duyệt
  - **20.** :SinhVienView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị các sinh viên phù hợp

**Ghi chú:**

- Tiền điều kiện: người dùng đã đăng nhập với quyền Phòng Đào tạo. Mọi yêu cầu tới SinhVienController đều qua bộ lọc [YeuCauQuyen(PhongDaoTao)]: chưa đăng nhập → chuyển về trang Đăng nhập; tài khoản còn phải đổi mật khẩu → chuyển tới trang Đổi mật khẩu; quyền khác (Quản trị, Giảng viên, Sinh viên, Lãnh đạo) → HTTP 403.

---

## 03 Thêm sinh viên

**Controller / action:** `SinhVienController.GetNextMaSV [AJAX], LuuThongTin [POST]`. **So với bộ cũ:** Cập nhật: tác nhân → Phòng Đào tạo; kiểm tra lớp hành chính; tạo tài khoản sinh viên (tên đăng nhập = mã SV, bắt buộc đổi mật khẩu) cùng hồ sơ.

**Mã nguồn:** `SinhVienController.GetNextMaSV(khoa) [AJAX]`; `SinhVienController.LuuThongTin(form, fileAnh) – CheDo = Them`; `Helpers/SinhMaHelper.MaSVKeTiep`; `Helpers/TaiKhoanSinhVienHelper.TaoNeuChuaCo`; `Helpers/AnhDaiDienHelper (KiemTra, Luu, XoaAnhCu)`

**Đối tượng tham gia:**

| Lifeline | Loại | Tương ứng trong mã nguồn |
|---|---|---|
| Cán bộ Phòng Đào tạo | tác nhân | – |
| :SinhVienView | boundary – giao diện | Views/SinhVien/Index.cshtml |
| :SinhVienController | control – điều khiển | Controllers/SinhVienController.cs |
| :Sinhvien | entity – thực thể | Models/Sinhvien.cs – bảng Sinhvien |
| :LopHanhChinh | entity – thực thể | Models/LopHanhChinh.cs – bảng LopHanhChinh |
| :TaiKhoan | entity – thực thể | Models/Taikhoan.cs – bảng TaiKhoan |

**Luồng thông điệp:**

- **1.** Cán bộ Phòng Đào tạo → :SinhVienView: Nhấn "Thêm sinh viên"
- **2.** :SinhVienView tự gọi: moFormThem(): mở form trống
- **3.** :SinhVienView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị form thêm sinh viên
- **4.** Cán bộ Phòng Đào tạo → :SinhVienView: Nhập khóa nhập học (VD: K17)
- **5.** :SinhVienView → :SinhVienController: GetNextMaSV(khoa) [AJAX]
- **6.** :SinhVienController → :Sinhvien: MaSVKeTiep(khoa): tìm mã lớn nhất theo tiền tố
- **7.** :Sinhvien ⇢ :SinhVienController *(trả về)*: mã SV dự kiến
- **8.** :SinhVienController ⇢ :SinhVienView *(trả về)*: JSON { code, khoa }
- **9.** :SinhVienView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị mã SV dự kiến
- **10.** Cán bộ Phòng Đào tạo → :SinhVienView: Nhập thông tin, chọn lớp hành chính, ảnh; nhấn "Lưu"
- **11.** :SinhVienView → :SinhVienController: LuuThongTin(form, fileAnh) [POST]
- **12.** :SinhVienController tự gọi: Kiểm tra ModelState, khóa, giới tính, trạng thái
- **13.** :SinhVienController → :LopHanhChinh: [có MaLop] Find(maLop)
- **14.** :LopHanhChinh ⇢ :SinhVienController *(trả về)*: lớp / null
- **15.** :SinhVienController tự gọi: Kiểm tra ảnh: AnhDaiDienHelper.KiemTra()
- **alt** [dữ liệu không hợp lệ hoặc lớp hành chính không tồn tại]
  - **16.** :SinhVienController ⇢ :SinhVienView *(trả về)*: Redirect(Index) + TempData["Error"]
  - **17.** :SinhVienView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị thông báo lỗi
- **else** [hợp lệ]
  - **18.** :SinhVienController → :Sinhvien: MaSVKeTiep(khoa): sinh mã SV ở server
  - **19.** :Sinhvien ⇢ :SinhVienController *(trả về)*: maSV
  - **20.** :SinhVienController → :TaiKhoan: TaoNeuChuaCo(): FirstOrDefault(TenDangNhap = maSV)
  - **21.** :TaiKhoan ⇢ :SinhVienController *(trả về)*: null – chưa có
  - **22.** :SinhVienController → :TaiKhoan: Add(tk: TenDangNhap = maSV, Quyen SinhVien, PhaiDoiMatKhau)
  - **23.** :TaiKhoan ⇢ :SinhVienController *(trả về)*: tk
  - **24.** :SinhVienController tự gọi: [có ảnh] AnhDaiDienHelper.Luu(): lưu ảnh
  - **25.** :SinhVienController → :Sinhvien: Add(sv: maSV, MaLop, TaiKhoan = tk); SaveChanges()
  - **26.** :Sinhvien ⇢ :SinhVienController *(trả về)*: kết quả lưu
  - **alt** [lưu thành công]
    - **27.** :SinhVienController ⇢ :SinhVienView *(trả về)*: Redirect(Index) + "Thêm mới thành công. Mã SV, tài khoản: ..."
    - **28.** :SinhVienView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị thông báo và danh sách mới
  - **else** [lỗi CSDL – trùng mã do thao tác đồng thời]
    - **29.** :SinhVienController tự gọi: Xóa ảnh vừa lưu
    - **30.** :SinhVienController ⇢ :SinhVienView *(trả về)*: Redirect(Index) + TempData["Error"]
    - **31.** :SinhVienView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị thông báo lỗi

**Ghi chú:**

- Tiền điều kiện: người dùng đã đăng nhập với quyền Phòng Đào tạo. Mọi yêu cầu tới SinhVienController đều qua bộ lọc [YeuCauQuyen(PhongDaoTao)]: chưa đăng nhập → chuyển về trang Đăng nhập; tài khoản còn phải đổi mật khẩu → chuyển tới trang Đổi mật khẩu; quyền khác (Quản trị, Giảng viên, Sinh viên, Lãnh đạo) → HTTP 403.
- Mã SV hiển thị trên form chỉ là mã dự kiến; mã thật được sinh lại ở server khi lưu. Sinh viên mới được cấp tài khoản ngay: tên đăng nhập và mật khẩu ban đầu đều là mã SV, buộc đổi mật khẩu ở lần đăng nhập đầu tiên.
- Kiểm tra dữ liệu gồm: ModelState (SinhVienForm), khóa nhập học dạng K17, giới tính, trạng thái học tập, lớp hành chính (nếu chọn) phải tồn tại, ảnh (.jpg/.png/.webp, ≤ 2 MB, đúng nội dung ảnh).
- Trong mã nguồn các bước kiểm tra dừng ngay ở lỗi đầu tiên (return sớm); biểu đồ gom kết quả kiểm tra vào một khối alt.
- TaoNeuChuaCo: nếu đã có tài khoản sinh viên trùng tên đăng nhập nhưng chưa gắn hồ sơ thì gắn lại tài khoản đó; trùng với tài khoản cán bộ thì không cấp tài khoản.
- Mật khẩu ban đầu băm PBKDF2 ít vòng lặp (BamMatKhauTam) để nhập hàng loạt nhanh; được nâng cấp khi sinh viên đăng nhập. Hồ sơ và tài khoản được lưu trong cùng một lần SaveChanges().

---

## 04 Sửa sinh viên

**Controller / action:** `SinhVienController.LuuThongTin [POST]`. **So với bộ cũ:** Cập nhật: tác nhân → Phòng Đào tạo; kiểm tra lớp hành chính; đồng bộ họ tên sang tài khoản.

**Mã nguồn:** `SinhVienController.LuuThongTin(form, fileAnh) – CheDo = Sua`; `Views/SinhVien/Index.cshtml (.btn-sua, data-*)`

**Đối tượng tham gia:**

| Lifeline | Loại | Tương ứng trong mã nguồn |
|---|---|---|
| Cán bộ Phòng Đào tạo | tác nhân | – |
| :SinhVienView | boundary – giao diện | Views/SinhVien/Index.cshtml |
| :SinhVienController | control – điều khiển | Controllers/SinhVienController.cs |
| :Sinhvien | entity – thực thể | Models/Sinhvien.cs – bảng Sinhvien |
| :LopHanhChinh | entity – thực thể | Models/LopHanhChinh.cs – bảng LopHanhChinh |
| :TaiKhoan | entity – thực thể | Models/Taikhoan.cs – bảng TaiKhoan |

**Luồng thông điệp:**

- **1.** Cán bộ Phòng Đào tạo → :SinhVienView: Nhấn nút "Sửa" ở dòng sinh viên
- **2.** :SinhVienView tự gọi: Đọc data-* của dòng, điền form (CheDo = sua)
- **3.** :SinhVienView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị form với thông tin hiện tại
- **4.** Cán bộ Phòng Đào tạo → :SinhVienView: Chỉnh thông tin, lớp hành chính (có thể chọn ảnh mới); nhấn "Lưu"
- **5.** :SinhVienView → :SinhVienController: LuuThongTin(form, fileAnh) [POST]
- **6.** :SinhVienController tự gọi: Kiểm tra ModelState, khóa, giới tính, trạng thái
- **7.** :SinhVienController → :LopHanhChinh: [có MaLop] Find(maLop)
- **8.** :LopHanhChinh ⇢ :SinhVienController *(trả về)*: lớp / null
- **9.** :SinhVienController tự gọi: Kiểm tra ảnh: AnhDaiDienHelper.KiemTra()
- **alt** [dữ liệu không hợp lệ hoặc lớp hành chính không tồn tại]
  - **10.** :SinhVienController ⇢ :SinhVienView *(trả về)*: Redirect(Index) + TempData["Error"]
  - **11.** :SinhVienView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị thông báo lỗi
- **else** [hợp lệ]
  - **12.** :SinhVienController → :Sinhvien: Find(form.MaSV)
  - **13.** :Sinhvien ⇢ :SinhVienController *(trả về)*: sv
  - **alt** [sv = null]
    - **14.** :SinhVienController ⇢ :SinhVienView *(trả về)*: Redirect(Index) + "Không tìm thấy sinh viên cần cập nhật"
    - **15.** :SinhVienView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị thông báo lỗi
  - **else** [tìm thấy]
    - **16.** :SinhVienController tự gọi: Gán thông tin mới, MaLop; [có ảnh] AnhDaiDienHelper.Luu()
    - **17.** :SinhVienController → :TaiKhoan: [có tài khoản] sv.TaiKhoan.HoTen = sv.HoTen
    - **18.** :TaiKhoan ⇢ :SinhVienController *(trả về)*: OK
    - **19.** :SinhVienController → :Sinhvien: SaveChanges()
    - **20.** :Sinhvien ⇢ :SinhVienController *(trả về)*: kết quả lưu
    - **21.** :SinhVienController tự gọi: [đổi ảnh] XoaAnhCu(): xóa ảnh cũ
    - **22.** :SinhVienController ⇢ :SinhVienView *(trả về)*: Redirect(Index) + "Cập nhật thông tin sinh viên thành công"
    - **23.** :SinhVienView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị thông báo và danh sách mới

**Ghi chú:**

- Tiền điều kiện: người dùng đã đăng nhập với quyền Phòng Đào tạo. Mọi yêu cầu tới SinhVienController đều qua bộ lọc [YeuCauQuyen(PhongDaoTao)]: chưa đăng nhập → chuyển về trang Đăng nhập; tài khoản còn phải đổi mật khẩu → chuyển tới trang Đổi mật khẩu; quyền khác (Quản trị, Giảng viên, Sinh viên, Lãnh đạo) → HTTP 403.
- Dữ liệu của dòng được đưa vào form từ thuộc tính data-* (chống XSS), không gọi server khi mở form.
- Trong mã nguồn các bước kiểm tra dừng ngay ở lỗi đầu tiên (return sớm); biểu đồ gom kết quả kiểm tra vào một khối alt.
- Họ tên trên tài khoản đăng nhập được cập nhật theo hồ sơ sinh viên (hiển thị trên thanh tiêu đề).
- Nếu SaveChanges lỗi (DbUpdateException) thì xóa ảnh vừa lưu và báo lỗi – giống nhánh lỗi của "Thêm sinh viên".

---

## 05 Xóa sinh viên

**Controller / action:** `SinhVienController.Xoa [POST]`. **So với bộ cũ:** Cập nhật: tác nhân → Phòng Đào tạo; xóa kèm tài khoản sinh viên.

**Mã nguồn:** `SinhVienController.Xoa(id) [POST]`; `Views/SinhVien/Index.cshtml (.btn-xoa, #formXoa)`

**Đối tượng tham gia:**

| Lifeline | Loại | Tương ứng trong mã nguồn |
|---|---|---|
| Cán bộ Phòng Đào tạo | tác nhân | – |
| :SinhVienView | boundary – giao diện | Views/SinhVien/Index.cshtml |
| :SinhVienController | control – điều khiển | Controllers/SinhVienController.cs |
| :Sinhvien | entity – thực thể | Models/Sinhvien.cs – bảng Sinhvien |
| :ChiTietLopHP | entity – thực thể | Models/ChiTietLopHP.cs – bảng ChiTietLopHP |
| :TaiKhoan | entity – thực thể | Models/Taikhoan.cs – bảng TaiKhoan |

**Luồng thông điệp:**

- **1.** Cán bộ Phòng Đào tạo → :SinhVienView: Nhấn nút "Xóa" ở dòng sinh viên
- **2.** :SinhVienView tự gọi: confirm("Xác nhận xóa sinh viên ...?")
- **3.** :SinhVienView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị hộp thoại xác nhận
- **alt** [chọn "Hủy"]
  - **4.** Cán bộ Phòng Đào tạo → :SinhVienView: Nhấn "Hủy"
  - **5.** :SinhVienView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Đóng hộp thoại, không gửi yêu cầu
- **else** [chọn "OK"]
  - **6.** Cán bộ Phòng Đào tạo → :SinhVienView: Nhấn "OK"
  - **7.** :SinhVienView → :SinhVienController: Xoa(id) [POST]
  - **8.** :SinhVienController → :Sinhvien: Find(id)
  - **9.** :Sinhvien ⇢ :SinhVienController *(trả về)*: sv
  - **10.** :SinhVienController → :ChiTietLopHP: sv.ChiTietLopHPs.Any()
  - **11.** :ChiTietLopHP ⇢ :SinhVienController *(trả về)*: true / false
  - **alt** [sv = null hoặc SV đã tham gia lớp học phần]
    - **12.** :SinhVienController ⇢ :SinhVienView *(trả về)*: Redirect(Index) + TempData["Error"]
    - **13.** :SinhVienView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị "Không thể xóa ..."
  - **else** [được phép xóa]
    - **14.** :SinhVienController → :TaiKhoan: Find(sv.MaTK)
    - **15.** :TaiKhoan ⇢ :SinhVienController *(trả về)*: tk
    - **16.** :SinhVienController → :Sinhvien: Remove(sv)
    - **17.** :Sinhvien ⇢ :SinhVienController *(trả về)*: OK
    - **18.** :SinhVienController → :TaiKhoan: [tk.Quyen = SinhVien] Remove(tk); SaveChanges()
    - **19.** :TaiKhoan ⇢ :SinhVienController *(trả về)*: OK
    - **20.** :SinhVienController tự gọi: XoaAnhCu(): xóa tệp ảnh đại diện
    - **21.** :SinhVienController ⇢ :SinhVienView *(trả về)*: Redirect(Index) + "Xóa sinh viên thành công"
    - **22.** :SinhVienView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị danh sách đã cập nhật

**Ghi chú:**

- Tiền điều kiện: người dùng đã đăng nhập với quyền Phòng Đào tạo. Mọi yêu cầu tới SinhVienController đều qua bộ lọc [YeuCauQuyen(PhongDaoTao)]: chưa đăng nhập → chuyển về trang Đăng nhập; tài khoản còn phải đổi mật khẩu → chuyển tới trang Đổi mật khẩu; quyền khác (Quản trị, Giảng viên, Sinh viên, Lãnh đạo) → HTTP 403.
- Xóa gửi bằng form POST kèm AntiForgeryToken. Xóa sinh viên đồng thời xóa tài khoản đăng nhập của sinh viên đó.
- Nếu SaveChanges lỗi (DbUpdateException – còn dữ liệu liên quan) thì báo "Không thể xóa sinh viên này do còn dữ liệu liên quan", không xóa gì.
- Chỉ xóa tài khoản nếu đó là tài khoản quyền SinhVien.

---

## 06 Xem danh sách môn học

**Controller / action:** `MonHocController.Index`. **So với bộ cũ:** Cập nhật: tác nhân → Phòng Đào tạo; môn học thuộc khoa (nạp danh sách khoa).

**Mã nguồn:** `MonHocController.Index()`

**Đối tượng tham gia:**

| Lifeline | Loại | Tương ứng trong mã nguồn |
|---|---|---|
| Cán bộ Phòng Đào tạo | tác nhân | – |
| :MonHocView | boundary – giao diện | Views/MonHoc/Index.cshtml |
| :MonHocController | control – điều khiển | Controllers/MonHocController.cs |
| :Monhoc | entity – thực thể | Models/Monhoc.cs – bảng Monhoc |
| :Khoa | entity – thực thể | Models/Khoa.cs – bảng Khoa |

**Luồng thông điệp:**

- **1.** Cán bộ Phòng Đào tạo → :MonHocView: Chọn menu "Quản lý đào tạo › Môn học"
- **2.** :MonHocView → :MonHocController: Index()
- **3.** :MonHocController → :Monhoc: MaMHKeTiep(): mã môn dự kiến
- **4.** :Monhoc ⇢ :MonHocController *(trả về)*: NextMaMH
- **5.** :MonHocController → :Khoa: OrderBy(TenKhoa).ToList() – cho form
- **6.** :Khoa ⇢ :MonHocController *(trả về)*: DSKhoa
- **7.** :MonHocController → :Monhoc: OrderBy(MaMH).ToList()
- **8.** :Monhoc ⇢ :MonHocController *(trả về)*: dsMonHoc
- **9.** :MonHocController ⇢ :MonHocView *(trả về)*: View(dsMonHoc)
- **10.** :MonHocView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị danh sách môn học
- **opt** [nhập từ khóa tìm kiếm]
  - **11.** Cán bộ Phòng Đào tạo → :MonHocView: Nhập mã / tên môn vào ô tìm kiếm
  - **12.** :MonHocView tự gọi: DataTables lọc các dòng trên trình duyệt
  - **13.** :MonHocView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị các môn học phù hợp

**Ghi chú:**

- Tiền điều kiện: người dùng đã đăng nhập với quyền Phòng Đào tạo. Mọi yêu cầu tới MonHocController đều qua bộ lọc [YeuCauQuyen(PhongDaoTao)]: chưa đăng nhập → chuyển về trang Đăng nhập; tài khoản còn phải đổi mật khẩu → chuyển tới trang Đổi mật khẩu; quyền khác (Quản trị, Giảng viên, Sinh viên, Lãnh đạo) → HTTP 403.

---

## 07 Thêm môn học

**Controller / action:** `MonHocController.LuuThongTin [POST]`. **So với bộ cũ:** Cập nhật: tác nhân → Phòng Đào tạo; kiểm tra khoa của môn.

**Mã nguồn:** `MonHocController.LuuThongTin(form) – CheDo = Them`; `Models/FormModels.cs – MonHocForm.Validate()`

**Đối tượng tham gia:**

| Lifeline | Loại | Tương ứng trong mã nguồn |
|---|---|---|
| Cán bộ Phòng Đào tạo | tác nhân | – |
| :MonHocView | boundary – giao diện | Views/MonHoc/Index.cshtml |
| :MonHocController | control – điều khiển | Controllers/MonHocController.cs |
| :Monhoc | entity – thực thể | Models/Monhoc.cs – bảng Monhoc |
| :Khoa | entity – thực thể | Models/Khoa.cs – bảng Khoa |

**Luồng thông điệp:**

- **1.** Cán bộ Phòng Đào tạo → :MonHocView: Nhấn "Thêm môn học"
- **2.** :MonHocView tự gọi: Mở form trống, hiển thị mã dự kiến (NextMaMH)
- **3.** :MonHocView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị form thêm môn học
- **4.** Cán bộ Phòng Đào tạo → :MonHocView: Nhập tên môn, số tín chỉ, khoa, tỷ lệ TX1/TX2/Thi; nhấn "Lưu"
- **5.** :MonHocView → :MonHocController: LuuThongTin(form) [POST]
- **6.** :MonHocController tự gọi: Kiểm tra ModelState (TX1 + TX2 + Thi = 100)
- **7.** :MonHocController → :Khoa: [có MaKhoa] Find(maKhoa)
- **8.** :Khoa ⇢ :MonHocController *(trả về)*: khoa / null
- **alt** [dữ liệu không hợp lệ hoặc khoa không tồn tại]
  - **9.** :MonHocController ⇢ :MonHocView *(trả về)*: Redirect(Index) + TempData["Error"]
  - **10.** :MonHocView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị thông báo lỗi
- **else** [hợp lệ]
  - **11.** :MonHocController → :Monhoc: MaMHKeTiep(): sinh mã môn ở server
  - **12.** :Monhoc ⇢ :MonHocController *(trả về)*: maMH
  - **13.** :MonHocController → :Monhoc: Add(monHoc, MaKhoa); SaveChanges()
  - **14.** :Monhoc ⇢ :MonHocController *(trả về)*: kết quả lưu
  - **alt** [lưu thành công]
    - **15.** :MonHocController ⇢ :MonHocView *(trả về)*: Redirect(Index) + "Thêm mới môn học thành công. Mã môn: ..."
    - **16.** :MonHocView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị thông báo và danh sách mới
  - **else** [lỗi CSDL]
    - **17.** :MonHocController ⇢ :MonHocView *(trả về)*: Redirect(Index) + TempData["Error"]
    - **18.** :MonHocView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị thông báo lỗi

**Ghi chú:**

- Tiền điều kiện: người dùng đã đăng nhập với quyền Phòng Đào tạo. Mọi yêu cầu tới MonHocController đều qua bộ lọc [YeuCauQuyen(PhongDaoTao)]: chưa đăng nhập → chuyển về trang Đăng nhập; tài khoản còn phải đổi mật khẩu → chuyển tới trang Đổi mật khẩu; quyền khác (Quản trị, Giảng viên, Sinh viên, Lãnh đạo) → HTTP 403.
- Khoa quản lý môn học quyết định Trưởng khoa nào phân công giảng viên và duyệt bảng điểm các lớp của môn.
- Trong mã nguồn các bước kiểm tra dừng ngay ở lỗi đầu tiên (return sớm); biểu đồ gom kết quả kiểm tra vào một khối alt.

---

## 08 Sửa môn học

**Controller / action:** `MonHocController.LuuThongTin [POST]`. **So với bộ cũ:** Cập nhật: tác nhân → Phòng Đào tạo; kiểm tra khoa; tính lại tổng kết các lớp có bảng điểm "Đang nhập" và ghi lịch sử sửa điểm (loop).

**Mã nguồn:** `MonHocController.LuuThongTin(form) – CheDo = Sua`; `Helpers/DiemHelper.CapNhatTongKet`; `Helpers/NhatKyHelper.GhiSuaDiem`

**Đối tượng tham gia:**

| Lifeline | Loại | Tương ứng trong mã nguồn |
|---|---|---|
| Cán bộ Phòng Đào tạo | tác nhân | – |
| :MonHocView | boundary – giao diện | Views/MonHoc/Index.cshtml |
| :MonHocController | control – điều khiển | Controllers/MonHocController.cs |
| :Monhoc | entity – thực thể | Models/Monhoc.cs – bảng Monhoc |
| :Khoa | entity – thực thể | Models/Khoa.cs – bảng Khoa |
| :ChiTietLopHP | entity – thực thể | Models/ChiTietLopHP.cs – bảng ChiTietLopHP |
| :LichSuSuaDiem | entity – thực thể | Models/LichSuSuaDiem.cs – bảng LichSuSuaDiem |

**Luồng thông điệp:**

- **1.** Cán bộ Phòng Đào tạo → :MonHocView: Nhấn nút "Sửa" ở dòng môn học
- **2.** :MonHocView tự gọi: Điền thông tin môn vào form (CheDo = sua)
- **3.** :MonHocView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị form với thông tin hiện tại
- **4.** Cán bộ Phòng Đào tạo → :MonHocView: Chỉnh tên, số tín chỉ, khoa, tỷ lệ điểm; nhấn "Lưu"
- **5.** :MonHocView → :MonHocController: LuuThongTin(form) [POST]
- **6.** :MonHocController tự gọi: Kiểm tra ModelState (TX1 + TX2 + Thi = 100)
- **7.** :MonHocController → :Khoa: [có MaKhoa] Find(maKhoa)
- **8.** :Khoa ⇢ :MonHocController *(trả về)*: khoa / null
- **alt** [dữ liệu không hợp lệ hoặc khoa không tồn tại]
  - **9.** :MonHocController ⇢ :MonHocView *(trả về)*: Redirect(Index) + TempData["Error"]
  - **10.** :MonHocView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị thông báo lỗi
- **else** [hợp lệ]
  - **11.** :MonHocController → :Monhoc: Find(form.MaMH)
  - **12.** :Monhoc ⇢ :MonHocController *(trả về)*: monHoc
  - **alt** [monHoc = null]
    - **13.** :MonHocController ⇢ :MonHocView *(trả về)*: Redirect(Index) + "Không tìm thấy môn học cần cập nhật"
    - **14.** :MonHocView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị thông báo lỗi
  - **else** [tìm thấy]
    - **15.** :MonHocController tự gọi: Cập nhật tên, số tín chỉ, tỷ lệ điểm, MaKhoa
    - **opt** [tỷ lệ điểm thay đổi]
      - **16.** :MonHocController → :ChiTietLopHP: Điểm các lớp của môn có bảng điểm "Đang nhập"
      - **17.** :ChiTietLopHP ⇢ :MonHocController *(trả về)*: dsDiem
      - **loop** [mỗi ct trong dsDiem]
        - **18.** :MonHocController tự gọi: Tính lại điểm tổng kết: CapNhatTongKet()
        - **19.** :MonHocController → :LichSuSuaDiem: GhiSuaDiem(): Add(tổng kết cũ → mới)
        - **20.** :LichSuSuaDiem ⇢ :MonHocController *(trả về)*: OK
    - **21.** :MonHocController → :Monhoc: SaveChanges()
    - **22.** :Monhoc ⇢ :MonHocController *(trả về)*: kết quả lưu
    - **23.** :MonHocController ⇢ :MonHocView *(trả về)*: Redirect(Index) + "Cập nhật môn học thành công"
    - **24.** :MonHocView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị thông báo và danh sách mới

**Ghi chú:**

- Tiền điều kiện: người dùng đã đăng nhập với quyền Phòng Đào tạo. Mọi yêu cầu tới MonHocController đều qua bộ lọc [YeuCauQuyen(PhongDaoTao)]: chưa đăng nhập → chuyển về trang Đăng nhập; tài khoản còn phải đổi mật khẩu → chuyển tới trang Đổi mật khẩu; quyền khác (Quản trị, Giảng viên, Sinh viên, Lãnh đạo) → HTTP 403.
- Đổi tỷ lệ điểm chỉ tính lại điểm tổng kết các lớp có bảng điểm "Đang nhập"; bảng điểm đã gửi duyệt / đã duyệt / đã công bố giữ nguyên kết quả. Mỗi điểm tổng kết thay đổi được ghi một dòng LichSuSuaDiem.
- Trong mã nguồn các bước kiểm tra dừng ngay ở lỗi đầu tiên (return sớm); biểu đồ gom kết quả kiểm tra vào một khối alt.
- GhiSuaDiem chỉ thêm dòng lịch sử khi điểm tổng kết thực sự thay đổi; các dòng này được lưu cùng lần SaveChanges() với môn học.
- Nếu SaveChanges lỗi (DbUpdateException) thì báo "Không lưu được môn học", dữ liệu không thay đổi.

---

## 09 Xóa môn học

**Controller / action:** `MonHocController.Xoa [POST]`. **So với bộ cũ:** Cập nhật: tác nhân → Phòng Đào tạo.

**Mã nguồn:** `MonHocController.Xoa(id) [POST]`

**Đối tượng tham gia:**

| Lifeline | Loại | Tương ứng trong mã nguồn |
|---|---|---|
| Cán bộ Phòng Đào tạo | tác nhân | – |
| :MonHocView | boundary – giao diện | Views/MonHoc/Index.cshtml |
| :MonHocController | control – điều khiển | Controllers/MonHocController.cs |
| :Monhoc | entity – thực thể | Models/Monhoc.cs – bảng Monhoc |
| :LopHP | entity – thực thể | Models/LopHP.cs – bảng LopHP |

**Luồng thông điệp:**

- **1.** Cán bộ Phòng Đào tạo → :MonHocView: Nhấn nút "Xóa" ở dòng môn học
- **2.** :MonHocView tự gọi: confirm("Xác nhận xóa môn học ...?")
- **3.** :MonHocView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị hộp thoại xác nhận
- **alt** [chọn "Hủy"]
  - **4.** Cán bộ Phòng Đào tạo → :MonHocView: Nhấn "Hủy"
  - **5.** :MonHocView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Đóng hộp thoại, không gửi yêu cầu
- **else** [chọn "OK"]
  - **6.** Cán bộ Phòng Đào tạo → :MonHocView: Nhấn "OK"
  - **7.** :MonHocView → :MonHocController: Xoa(id) [POST]
  - **8.** :MonHocController → :Monhoc: Find(id)
  - **9.** :Monhoc ⇢ :MonHocController *(trả về)*: mh
  - **10.** :MonHocController → :LopHP: mh.LopHPs.Any()
  - **11.** :LopHP ⇢ :MonHocController *(trả về)*: true / false
  - **alt** [mh = null hoặc môn học đã có lớp học phần]
    - **12.** :MonHocController ⇢ :MonHocView *(trả về)*: Redirect(Index) + TempData["Error"]
    - **13.** :MonHocView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị "Không thể xóa ..."
  - **else** [được phép xóa]
    - **14.** :MonHocController → :Monhoc: Remove(mh); SaveChanges()
    - **15.** :Monhoc ⇢ :MonHocController *(trả về)*: OK
    - **16.** :MonHocController ⇢ :MonHocView *(trả về)*: Redirect(Index) + "Xóa môn học thành công"
    - **17.** :MonHocView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị danh sách đã cập nhật

**Ghi chú:**

- Tiền điều kiện: người dùng đã đăng nhập với quyền Phòng Đào tạo. Mọi yêu cầu tới MonHocController đều qua bộ lọc [YeuCauQuyen(PhongDaoTao)]: chưa đăng nhập → chuyển về trang Đăng nhập; tài khoản còn phải đổi mật khẩu → chuyển tới trang Đổi mật khẩu; quyền khác (Quản trị, Giảng viên, Sinh viên, Lãnh đạo) → HTTP 403.
- Nếu SaveChanges lỗi (DbUpdateException – còn dữ liệu liên quan) thì báo "Không thể xóa môn học này do còn dữ liệu liên quan", không xóa gì.

---

## 10 Xem danh sách giảng viên

**Controller / action:** `GiangVienController.Index`. **So với bộ cũ:** Cập nhật: tác nhân → Phòng Đào tạo; giảng viên thuộc khoa (nạp danh sách khoa).

**Mã nguồn:** `GiangVienController.Index(hocHam, hocVi)`

**Đối tượng tham gia:**

| Lifeline | Loại | Tương ứng trong mã nguồn |
|---|---|---|
| Cán bộ Phòng Đào tạo | tác nhân | – |
| :GiangVienView | boundary – giao diện | Views/GiangVien/Index.cshtml |
| :GiangVienController | control – điều khiển | Controllers/GiangVienController.cs |
| :GiangVien | entity – thực thể | Models/GiangVien.cs – bảng GiangVien |
| :Khoa | entity – thực thể | Models/Khoa.cs – bảng Khoa |

**Luồng thông điệp:**

- **1.** Cán bộ Phòng Đào tạo → :GiangVienView: Chọn menu "Quản lý đào tạo › Giảng viên"
- **2.** :GiangVienView → :GiangVienController: Index(hocHam, hocVi)
- **3.** :GiangVienController → :GiangVien: Lấy danh sách học hàm, học vị (Distinct)
- **4.** :GiangVien ⇢ :GiangVienController *(trả về)*: DSHocHam, DSHocVi
- **5.** :GiangVienController → :GiangVien: MaGVKeTiep(): mã GV dự kiến
- **6.** :GiangVien ⇢ :GiangVienController *(trả về)*: NextMaGV
- **7.** :GiangVienController → :Khoa: OrderBy(TenKhoa).ToList() – cho form
- **8.** :Khoa ⇢ :GiangVienController *(trả về)*: DSKhoa
- **9.** :GiangVienController → :GiangVien: Lọc theo học hàm, học vị; OrderBy(MaGV)
- **10.** :GiangVien ⇢ :GiangVienController *(trả về)*: dsGiangVien
- **11.** :GiangVienController ⇢ :GiangVienView *(trả về)*: View(dsGiangVien)
- **12.** :GiangVienView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị danh sách giảng viên
- **opt** [chọn học hàm / học vị để lọc]
  - **13.** Cán bộ Phòng Đào tạo → :GiangVienView: Chọn học hàm / học vị
  - **14.** :GiangVienView → :GiangVienController: Index(hocHam, hocVi)
  - **15.** :GiangVienController → :GiangVien: Lọc theo học hàm, học vị
  - **16.** :GiangVien ⇢ :GiangVienController *(trả về)*: dsGiangVien đã lọc
  - **17.** :GiangVienController ⇢ :GiangVienView *(trả về)*: View(dsGiangVien)
  - **18.** :GiangVienView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị danh sách đã lọc

**Ghi chú:**

- Tiền điều kiện: người dùng đã đăng nhập với quyền Phòng Đào tạo. Mọi yêu cầu tới GiangVienController đều qua bộ lọc [YeuCauQuyen(PhongDaoTao)]: chưa đăng nhập → chuyển về trang Đăng nhập; tài khoản còn phải đổi mật khẩu → chuyển tới trang Đổi mật khẩu; quyền khác (Quản trị, Giảng viên, Sinh viên, Lãnh đạo) → HTTP 403.

---

## 11 Thêm giảng viên

**Controller / action:** `GiangVienController.LuuThongTin [POST]`. **So với bộ cũ:** Cập nhật: tác nhân → Phòng Đào tạo; kiểm tra khoa; tài khoản giảng viên tạo ở trạng thái hoạt động.

**Mã nguồn:** `GiangVienController.LuuThongTin(form, fileAnh) – CheDo = Them`; `Helpers/MatKhauHelper.BamMatKhau (PBKDF2)`

**Đối tượng tham gia:**

| Lifeline | Loại | Tương ứng trong mã nguồn |
|---|---|---|
| Cán bộ Phòng Đào tạo | tác nhân | – |
| :GiangVienView | boundary – giao diện | Views/GiangVien/Index.cshtml |
| :GiangVienController | control – điều khiển | Controllers/GiangVienController.cs |
| :GiangVien | entity – thực thể | Models/GiangVien.cs – bảng GiangVien |
| :Khoa | entity – thực thể | Models/Khoa.cs – bảng Khoa |
| :TaiKhoan | entity – thực thể | Models/Taikhoan.cs – bảng TaiKhoan |

**Luồng thông điệp:**

- **1.** Cán bộ Phòng Đào tạo → :GiangVienView: Nhấn "Thêm giảng viên"
- **2.** :GiangVienView tự gọi: Mở form trống, hiển thị mã GV dự kiến
- **3.** :GiangVienView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị form thêm giảng viên
- **4.** Cán bộ Phòng Đào tạo → :GiangVienView: Nhập thông tin, khoa, mật khẩu ban đầu, chọn ảnh; nhấn "Lưu"
- **5.** :GiangVienView → :GiangVienController: LuuThongTin(form, fileAnh) [POST]
- **6.** :GiangVienController tự gọi: Kiểm tra ModelState, giới tính, ảnh, mật khẩu ban đầu
- **7.** :GiangVienController → :Khoa: [có MaKhoa] Find(maKhoa)
- **8.** :Khoa ⇢ :GiangVienController *(trả về)*: khoa / null
- **alt** [dữ liệu không hợp lệ hoặc khoa không tồn tại]
  - **9.** :GiangVienController ⇢ :GiangVienView *(trả về)*: Redirect(Index) + TempData["Error"]
  - **10.** :GiangVienView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị thông báo lỗi
- **else** [hợp lệ]
  - **11.** :GiangVienController tự gọi: [có ảnh] AnhDaiDienHelper.Luu(); BeginTransaction()
  - **12.** :GiangVienController → :GiangVien: MaGVKeTiep(): sinh mã GV
  - **13.** :GiangVien ⇢ :GiangVienController *(trả về)*: maGV
  - **14.** :GiangVienController → :TaiKhoan: Any(TenDangNhap = maGV)
  - **15.** :TaiKhoan ⇢ :GiangVienController *(trả về)*: true / false
  - **alt** [tên đăng nhập đã tồn tại]
    - **16.** :GiangVienController tự gọi: Rollback(); xóa ảnh vừa lưu
    - **17.** :GiangVienController ⇢ :GiangVienView *(trả về)*: Redirect(Index) + TempData["Error"]
    - **18.** :GiangVienView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị thông báo lỗi
  - **else** [chưa tồn tại]
    - **19.** :GiangVienController → :TaiKhoan: Add(tk: maGV, MatKhau PBKDF2, Quyen GiangVien, HoatDong); SaveChanges()
    - **20.** :TaiKhoan ⇢ :GiangVienController *(trả về)*: tk.Id
    - **21.** :GiangVienController → :GiangVien: Add(gv: MaGV, MaTK = tk.Id, MaKhoa, ...); SaveChanges()
    - **22.** :GiangVien ⇢ :GiangVienController *(trả về)*: OK
    - **23.** :GiangVienController tự gọi: Commit()
    - **24.** :GiangVienController ⇢ :GiangVienView *(trả về)*: Redirect(Index) + "Thêm mới GV thành công. Tên đăng nhập: ..."
    - **25.** :GiangVienView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị thông báo và danh sách mới

**Ghi chú:**

- Tiền điều kiện: người dùng đã đăng nhập với quyền Phòng Đào tạo. Mọi yêu cầu tới GiangVienController đều qua bộ lọc [YeuCauQuyen(PhongDaoTao)]: chưa đăng nhập → chuyển về trang Đăng nhập; tài khoản còn phải đổi mật khẩu → chuyển tới trang Đổi mật khẩu; quyền khác (Quản trị, Giảng viên, Sinh viên, Lãnh đạo) → HTTP 403.
- Tạo tài khoản và hồ sơ giảng viên nằm trong một transaction: lỗi ở bất kỳ bước nào → Rollback(), xóa ảnh vừa lưu, báo lỗi; dữ liệu không thay đổi.
- Trong mã nguồn các bước kiểm tra dừng ngay ở lỗi đầu tiên (return sớm); biểu đồ gom kết quả kiểm tra vào một khối alt.
- Khoa của giảng viên dùng cho phân công giảng dạy: Trưởng khoa chỉ phân công được giảng viên thuộc khoa mình.

---

## 12 Sửa giảng viên

**Controller / action:** `GiangVienController.LuuThongTin [POST]`. **So với bộ cũ:** Cập nhật: tác nhân → Phòng Đào tạo; kiểm tra khoa; chặn chuyển khoa giảng viên đang là Trưởng khoa.

**Mã nguồn:** `GiangVienController.LuuThongTin(form, fileAnh) – CheDo = Sua`

**Đối tượng tham gia:**

| Lifeline | Loại | Tương ứng trong mã nguồn |
|---|---|---|
| Cán bộ Phòng Đào tạo | tác nhân | – |
| :GiangVienView | boundary – giao diện | Views/GiangVien/Index.cshtml |
| :GiangVienController | control – điều khiển | Controllers/GiangVienController.cs |
| :GiangVien | entity – thực thể | Models/GiangVien.cs – bảng GiangVien |
| :Khoa | entity – thực thể | Models/Khoa.cs – bảng Khoa |
| :TaiKhoan | entity – thực thể | Models/Taikhoan.cs – bảng TaiKhoan |

**Luồng thông điệp:**

- **1.** Cán bộ Phòng Đào tạo → :GiangVienView: Nhấn nút "Sửa" ở dòng giảng viên
- **2.** :GiangVienView tự gọi: Điền thông tin GV vào form (CheDo = sua)
- **3.** :GiangVienView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị form với thông tin hiện tại
- **4.** Cán bộ Phòng Đào tạo → :GiangVienView: Chỉnh thông tin, khoa (mật khẩu mới, ảnh mới nếu có); nhấn "Lưu"
- **5.** :GiangVienView → :GiangVienController: LuuThongTin(form, fileAnh) [POST]
- **6.** :GiangVienController tự gọi: Kiểm tra ModelState, giới tính, ảnh
- **7.** :GiangVienController → :Khoa: [có MaKhoa] Find(maKhoa)
- **8.** :Khoa ⇢ :GiangVienController *(trả về)*: khoa / null
- **9.** :GiangVienController → :Khoa: Any(MaTruongKhoa = form.MaGV, MaKhoa ≠ maKhoa)
- **10.** :Khoa ⇢ :GiangVienController *(trả về)*: true / false
- **alt** [dữ liệu không hợp lệ hoặc khoa không tồn tại]
  - **11.** :GiangVienController ⇢ :GiangVienView *(trả về)*: Redirect(Index) + TempData["Error"]
  - **12.** :GiangVienView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị thông báo lỗi
- **else** [GV đang là Trưởng khoa của khoa khác]
  - **13.** :GiangVienController ⇢ :GiangVienView *(trả về)*: Redirect(Index) + "GV ... đang là Trưởng khoa, không thể chuyển khoa"
  - **14.** :GiangVienView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị thông báo lỗi
- **else** [hợp lệ]
  - **15.** :GiangVienController tự gọi: [có ảnh] AnhDaiDienHelper.Luu(); BeginTransaction()
  - **16.** :GiangVienController → :GiangVien: Find(form.MaGV)
  - **17.** :GiangVien ⇢ :GiangVienController *(trả về)*: gv
  - **alt** [gv = null]
    - **18.** :GiangVienController tự gọi: Rollback(); xóa ảnh vừa lưu
    - **19.** :GiangVienController ⇢ :GiangVienView *(trả về)*: Redirect(Index) + "Không tìm thấy giảng viên cần cập nhật"
    - **20.** :GiangVienView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị thông báo lỗi
  - **else** [tìm thấy]
    - **opt** [có nhập mật khẩu mới]
      - **21.** :GiangVienController → :TaiKhoan: Find(gv.MaTK); MatKhau = BamMatKhau(matKhauMoi)
      - **22.** :TaiKhoan ⇢ :GiangVienController *(trả về)*: OK
    - **23.** :GiangVienController → :TaiKhoan: [có tài khoản] HoTen = gv.HoTen
    - **24.** :TaiKhoan ⇢ :GiangVienController *(trả về)*: OK
    - **25.** :GiangVienController → :GiangVien: Cập nhật thông tin gv, MaKhoa; SaveChanges()
    - **26.** :GiangVien ⇢ :GiangVienController *(trả về)*: OK
    - **27.** :GiangVienController tự gọi: Commit(); [đổi ảnh] XoaAnhCu()
    - **28.** :GiangVienController ⇢ :GiangVienView *(trả về)*: Redirect(Index) + "Cập nhật giảng viên thành công"
    - **29.** :GiangVienView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị thông báo và danh sách mới

**Ghi chú:**

- Tiền điều kiện: người dùng đã đăng nhập với quyền Phòng Đào tạo. Mọi yêu cầu tới GiangVienController đều qua bộ lọc [YeuCauQuyen(PhongDaoTao)]: chưa đăng nhập → chuyển về trang Đăng nhập; tài khoản còn phải đổi mật khẩu → chuyển tới trang Đổi mật khẩu; quyền khác (Quản trị, Giảng viên, Sinh viên, Lãnh đạo) → HTTP 403.
- Cập nhật nằm trong một transaction: lỗi → Rollback(), xóa ảnh vừa lưu, báo lỗi.
- Trong mã nguồn các bước kiểm tra dừng ngay ở lỗi đầu tiên (return sớm); biểu đồ gom kết quả kiểm tra vào một khối alt.
- Giảng viên đang là Trưởng khoa không được chuyển sang khoa khác (phải đổi Trưởng khoa ở trang Khoa trước).
- Họ tên trên tài khoản đăng nhập được cập nhật theo hồ sơ giảng viên.

---

## 13 Xóa giảng viên

**Controller / action:** `GiangVienController.Xoa [POST]`. **So với bộ cũ:** Cập nhật: tác nhân → Phòng Đào tạo; chặn xóa giảng viên đang là Trưởng khoa hoặc cố vấn học tập.

**Mã nguồn:** `GiangVienController.Xoa(id) [POST]`

**Đối tượng tham gia:**

| Lifeline | Loại | Tương ứng trong mã nguồn |
|---|---|---|
| Cán bộ Phòng Đào tạo | tác nhân | – |
| :GiangVienView | boundary – giao diện | Views/GiangVien/Index.cshtml |
| :GiangVienController | control – điều khiển | Controllers/GiangVienController.cs |
| :GiangVien | entity – thực thể | Models/GiangVien.cs – bảng GiangVien |
| :LopHP | entity – thực thể | Models/LopHP.cs – bảng LopHP |
| :Khoa | entity – thực thể | Models/Khoa.cs – bảng Khoa |
| :LopHanhChinh | entity – thực thể | Models/LopHanhChinh.cs – bảng LopHanhChinh |
| :TaiKhoan | entity – thực thể | Models/Taikhoan.cs – bảng TaiKhoan |

**Luồng thông điệp:**

- **1.** Cán bộ Phòng Đào tạo → :GiangVienView: Nhấn nút "Xóa" ở dòng giảng viên
- **2.** :GiangVienView tự gọi: confirm("Xác nhận xóa giảng viên ... và tài khoản?")
- **3.** :GiangVienView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị hộp thoại xác nhận
- **alt** [chọn "Hủy"]
  - **4.** Cán bộ Phòng Đào tạo → :GiangVienView: Nhấn "Hủy"
  - **5.** :GiangVienView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Đóng hộp thoại, không gửi yêu cầu
- **else** [chọn "OK"]
  - **6.** Cán bộ Phòng Đào tạo → :GiangVienView: Nhấn "OK"
  - **7.** :GiangVienView → :GiangVienController: Xoa(id) [POST]
  - **8.** :GiangVienController → :GiangVien: Find(id)
  - **9.** :GiangVien ⇢ :GiangVienController *(trả về)*: gv
  - **10.** :GiangVienController → :LopHP: gv.LopHPs.Any()
  - **11.** :LopHP ⇢ :GiangVienController *(trả về)*: true / false
  - **12.** :GiangVienController → :Khoa: Any(MaTruongKhoa = gv.MaGV)
  - **13.** :Khoa ⇢ :GiangVienController *(trả về)*: true / false
  - **14.** :GiangVienController → :LopHanhChinh: Any(MaGVCoVan = gv.MaGV)
  - **15.** :LopHanhChinh ⇢ :GiangVienController *(trả về)*: true / false
  - **alt** [gv = null hoặc GV đang phụ trách lớp học phần]
    - **16.** :GiangVienController ⇢ :GiangVienView *(trả về)*: Redirect(Index) + TempData["Error"]
    - **17.** :GiangVienView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị "Không thể xóa ..."
  - **else** [GV đang là Trưởng khoa hoặc cố vấn học tập]
    - **18.** :GiangVienController ⇢ :GiangVienView *(trả về)*: Redirect(Index) + "... Hãy đổi người phụ trách trước"
    - **19.** :GiangVienView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị thông báo lỗi
  - **else** [được phép xóa]
    - **20.** :GiangVienController → :TaiKhoan: Find(gv.MaTK)
    - **21.** :TaiKhoan ⇢ :GiangVienController *(trả về)*: tk
    - **22.** :GiangVienController → :GiangVien: Remove(gv)
    - **23.** :GiangVien ⇢ :GiangVienController *(trả về)*: OK
    - **24.** :GiangVienController → :TaiKhoan: Remove(tk); SaveChanges()
    - **25.** :TaiKhoan ⇢ :GiangVienController *(trả về)*: OK
    - **26.** :GiangVienController tự gọi: XoaAnhCu(): xóa tệp ảnh đại diện
    - **27.** :GiangVienController ⇢ :GiangVienView *(trả về)*: Redirect(Index) + "Xóa giảng viên thành công"
    - **28.** :GiangVienView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị danh sách đã cập nhật

**Ghi chú:**

- Tiền điều kiện: người dùng đã đăng nhập với quyền Phòng Đào tạo. Mọi yêu cầu tới GiangVienController đều qua bộ lọc [YeuCauQuyen(PhongDaoTao)]: chưa đăng nhập → chuyển về trang Đăng nhập; tài khoản còn phải đổi mật khẩu → chuyển tới trang Đổi mật khẩu; quyền khác (Quản trị, Giảng viên, Sinh viên, Lãnh đạo) → HTTP 403.
- Xóa giảng viên đồng thời xóa tài khoản đăng nhập của giảng viên đó.
- Nếu SaveChanges lỗi (DbUpdateException – còn dữ liệu liên quan) thì báo "Không thể xóa giảng viên này do còn dữ liệu liên quan", không xóa gì.

---

## 14 Xem danh sách lớp học phần

**Controller / action:** `LopHPController.Index`. **So với bộ cũ:** Cập nhật: Admin → Phòng Đào tạo; giảng viên chỉ thấy lớp mình dạy; hiện trạng thái bảng điểm.

**Sửa ở lần rà soát này:** Bỏ tự gọi "chỉ lấy lớp có MaGV = Session[MaGV]" → alt [Giảng viên] / [Phòng Đào tạo], mỗi nhánh một truy vấn :LopHP.

**Mã nguồn:** `LopHPController.Index(namHoc, hocKi, thu)`

**Đối tượng tham gia:**

| Lifeline | Loại | Tương ứng trong mã nguồn |
|---|---|---|
| Phòng Đào tạo / Giảng viên | tác nhân | – |
| :LopHPView | boundary – giao diện | Views/LopHP/Index.cshtml |
| :LopHPController | control – điều khiển | Controllers/LopHPController.cs |
| :LopHP | entity – thực thể | Models/LopHP.cs – bảng LopHP |
| :ChiTietLopHP | entity – thực thể | Models/ChiTietLopHP.cs – bảng ChiTietLopHP |
| :Monhoc | entity – thực thể | Models/Monhoc.cs – bảng Monhoc |
| :GiangVien | entity – thực thể | Models/GiangVien.cs – bảng GiangVien |

**Luồng thông điệp:**

- **1.** Phòng Đào tạo / Giảng viên → :LopHPView: Chọn menu "Lớp học phần"
- **2.** :LopHPView → :LopHPController: Index(namHoc, hocKi, thu)
- **alt** [người dùng là Giảng viên]
  - **3.** :LopHPController → :LopHP: Lớp có MaGV = MaGV đăng nhập (kèm Monhoc); lọc năm học, học kỳ, thứ
  - **4.** :LopHP ⇢ :LopHPController *(trả về)*: dsLop (lớp mình phụ trách)
- **else** [Phòng Đào tạo]
  - **5.** :LopHPController → :LopHP: Mọi lớp (kèm Monhoc, GiangVien); lọc năm học, học kỳ, thứ
  - **6.** :LopHP ⇢ :LopHPController *(trả về)*: dsLop
- **7.** :LopHPController → :ChiTietLopHP: Đếm sĩ số hiện tại của từng lớp
- **8.** :ChiTietLopHP ⇢ :LopHPController *(trả về)*: SiSoHienTai
- **opt** [người dùng là Phòng Đào tạo]
  - **9.** :LopHPController → :Monhoc: Danh sách môn học (cho form tạo lớp)
  - **10.** :Monhoc ⇢ :LopHPController *(trả về)*: DSMonHoc
  - **11.** :LopHPController → :GiangVien: Danh sách giảng viên (cho form tạo lớp)
  - **12.** :GiangVien ⇢ :LopHPController *(trả về)*: DSGiangVien
  - **13.** :LopHPController → :LopHP: MaLHPKeTiep(); đếm lớp quá hạn, bảng điểm còn "Đang nhập"
  - **14.** :LopHP ⇢ :LopHPController *(trả về)*: DefaultMaLHP, SoLopQuaHan
- **15.** :LopHPController ⇢ :LopHPView *(trả về)*: View(dsLop)
- **16.** :LopHPView ⇢ Phòng Đào tạo / Giảng viên *(trả về)*: Hiển thị danh sách lớp và trạng thái bảng điểm
- **opt** [chọn năm học / học kỳ / thứ để lọc]
  - **17.** Phòng Đào tạo / Giảng viên → :LopHPView: Chọn điều kiện lọc
  - **18.** :LopHPView → :LopHPController: Index(namHoc, hocKi, thu)
  - **19.** :LopHPController → :LopHP: Lọc lớp theo điều kiện (trong phạm vi được xem)
  - **20.** :LopHP ⇢ :LopHPController *(trả về)*: dsLop đã lọc
  - **21.** :LopHPController ⇢ :LopHPView *(trả về)*: View(dsLop)
  - **22.** :LopHPView ⇢ Phòng Đào tạo / Giảng viên *(trả về)*: Hiển thị danh sách đã lọc

**Ghi chú:**

- Tiền điều kiện: người dùng đã đăng nhập với quyền Phòng Đào tạo hoặc Giảng viên (bộ lọc [YeuCauQuyen(PhongDaoTao, GiangVien)] trên LopHPController; quyền khác → HTTP 403).
- Phòng Đào tạo thấy mọi lớp; Giảng viên chỉ thấy lớp mình phụ trách. Cột "Bảng điểm" hiển thị trạng thái bảng điểm (Đang nhập / Chờ duyệt / Đã duyệt / Đã công bố) và dẫn tới trang bảng điểm của lớp.
- Cảnh báo "lớp quá hạn nộp điểm" chỉ để Phòng Đào tạo nhắc giảng viên gửi duyệt (nút "Xem các bảng điểm đang nhập"). Không còn nút khóa / mở khóa lớp: lớp được khóa khi bảng điểm được công bố (trang 27) và mở lại qua chức năng mở lại bảng điểm (trang 28).

---

## 15 Tạo lớp học phần

**Controller / action:** `LopHPController.GetNextMaLHP [AJAX], LuuThongTin [POST]`. **So với bộ cũ:** Cập nhật: tác nhân → Phòng Đào tạo; nhập thêm số buổi học.

**Mã nguồn:** `LopHPController.GetNextMaLHP(namHoc, hocKi) [AJAX]`; `LopHPController.LuuThongTin(form) – CheDo = Them`

**Đối tượng tham gia:**

| Lifeline | Loại | Tương ứng trong mã nguồn |
|---|---|---|
| Cán bộ Phòng Đào tạo | tác nhân | – |
| :LopHPView | boundary – giao diện | Views/LopHP/Index.cshtml |
| :LopHPController | control – điều khiển | Controllers/LopHPController.cs |
| :LopHP | entity – thực thể | Models/LopHP.cs – bảng LopHP |
| :Monhoc | entity – thực thể | Models/Monhoc.cs – bảng Monhoc |
| :GiangVien | entity – thực thể | Models/GiangVien.cs – bảng GiangVien |

**Luồng thông điệp:**

- **1.** Cán bộ Phòng Đào tạo → :LopHPView: Nhấn "Tạo lớp học phần"
- **2.** :LopHPView tự gọi: moFormThem(): mở form, chọn năm học, học kỳ
- **3.** :LopHPView → :LopHPController: GetNextMaLHP(namHoc, hocKi) [AJAX]
- **4.** :LopHPController → :LopHP: MaLHPKeTiep(namHoc, hocKi)
- **5.** :LopHP ⇢ :LopHPController *(trả về)*: mã lớp dự kiến
- **6.** :LopHPController ⇢ :LopHPView *(trả về)*: JSON { code }
- **7.** :LopHPView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị form với mã lớp dự kiến
- **8.** Cán bộ Phòng Đào tạo → :LopHPView: Chọn môn, GV, lịch học, sĩ số, số buổi học; nhấn "Lưu"
- **9.** :LopHPView → :LopHPController: LuuThongTin(form) [POST]
- **10.** :LopHPController tự gọi: Kiểm tra ModelState, năm học, học kỳ, thứ, buổi
- **11.** :LopHPController → :Monhoc: Find(form.MaMH)
- **12.** :Monhoc ⇢ :LopHPController *(trả về)*: monHoc
- **13.** :LopHPController → :GiangVien: [có MaGV] Find(form.MaGV)
- **14.** :GiangVien ⇢ :LopHPController *(trả về)*: giangVien
- **15.** :LopHPController → :LopHP: Tìm lớp trùng lịch GV (cùng năm, kỳ, thứ, buổi)
- **16.** :LopHP ⇢ :LopHPController *(trả về)*: lớp trùng / null
- **alt** [dữ liệu không hợp lệ hoặc môn / GV không tồn tại]
  - **17.** :LopHPController ⇢ :LopHPView *(trả về)*: Redirect(Index) + TempData["Error"]
  - **18.** :LopHPView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị thông báo lỗi
- **else** [giảng viên bị trùng lịch]
  - **19.** :LopHPController ⇢ :LopHPView *(trả về)*: Redirect(Index) + "Giảng viên đã có lịch dạy lớp ..."
  - **20.** :LopHPView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị thông báo trùng lịch
- **else** [hợp lệ]
  - **21.** :LopHPController → :LopHP: MaLHPKeTiep(); Add(lhp, TrangThai = "Mở đăng ký"); SaveChanges()
  - **22.** :LopHP ⇢ :LopHPController *(trả về)*: kết quả lưu
  - **alt** [lưu thành công]
    - **23.** :LopHPController ⇢ :LopHPView *(trả về)*: Redirect(Index) + "Tạo lớp học phần ... thành công"
    - **24.** :LopHPView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị thông báo và danh sách mới
  - **else** [lỗi CSDL – trùng mã do thao tác đồng thời]
    - **25.** :LopHPController ⇢ :LopHPView *(trả về)*: Redirect(Index) + TempData["Error"]
    - **26.** :LopHPView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị thông báo lỗi

**Ghi chú:**

- Tiền điều kiện: người dùng đã đăng nhập với quyền Phòng Đào tạo. Action có [YeuCauQuyen(PhongDaoTao)]: chưa đăng nhập → chuyển về trang Đăng nhập; quyền khác (kể cả Giảng viên) → HTTP 403.
- Trong mã nguồn các bước kiểm tra dừng ngay ở lỗi đầu tiên (return sớm); biểu đồ gom kết quả kiểm tra vào một khối alt.
- Kiểm tra trùng lịch giảng viên bỏ qua các lớp đã khóa (bảng điểm đã công bố).
- Lớp mới có TrangThai = "Mở đăng ký", bảng điểm ở trạng thái "Đang nhập". Có thể để trống giảng viên để Trưởng khoa phân công sau (trang 24).

---

## 16 Sửa lớp học phần

**Controller / action:** `LopHPController.LuuThongTin [POST]`. **So với bộ cũ:** Cập nhật: tác nhân → Phòng Đào tạo; "lớp đã khóa" → bảng điểm không còn "Đang nhập"; tính lại tổng kết, ghi lịch sử sửa điểm.

**Mã nguồn:** `LopHPController.LuuThongTin(form) – CheDo = Sua`; `Helpers/BangDiemHelper.ChoPhepSuaLop`; `Helpers/NhatKyHelper.GhiSuaDiem`

**Đối tượng tham gia:**

| Lifeline | Loại | Tương ứng trong mã nguồn |
|---|---|---|
| Cán bộ Phòng Đào tạo | tác nhân | – |
| :LopHPView | boundary – giao diện | Views/LopHP/Index.cshtml |
| :LopHPController | control – điều khiển | Controllers/LopHPController.cs |
| :LopHP | entity – thực thể | Models/LopHP.cs – bảng LopHP |
| :ChiTietLopHP | entity – thực thể | Models/ChiTietLopHP.cs – bảng ChiTietLopHP |
| :Monhoc | entity – thực thể | Models/Monhoc.cs – bảng Monhoc |
| :GiangVien | entity – thực thể | Models/GiangVien.cs – bảng GiangVien |
| :LichSuSuaDiem | entity – thực thể | Models/LichSuSuaDiem.cs – bảng LichSuSuaDiem |

**Luồng thông điệp:**

- **1.** Cán bộ Phòng Đào tạo → :LopHPView: Nhấn nút "Sửa" ở dòng lớp học phần
- **2.** :LopHPView tự gọi: Điền thông tin lớp vào form (CheDo = sua)
- **3.** :LopHPView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị form với thông tin hiện tại
- **4.** Cán bộ Phòng Đào tạo → :LopHPView: Chỉnh môn, GV, lịch học, sĩ số, số buổi học; nhấn "Lưu"
- **5.** :LopHPView → :LopHPController: LuuThongTin(form) [POST]
- **6.** :LopHPController tự gọi: Kiểm tra ModelState, năm học, học kỳ, thứ, buổi
- **7.** :LopHPController → :Monhoc: Find(form.MaMH)
- **8.** :Monhoc ⇢ :LopHPController *(trả về)*: monHoc
- **9.** :LopHPController → :GiangVien: [có MaGV] Find(form.MaGV)
- **10.** :GiangVien ⇢ :LopHPController *(trả về)*: giangVien
- **11.** :LopHPController → :LopHP: Find(form.MaLHP)
- **12.** :LopHP ⇢ :LopHPController *(trả về)*: lhp
- **13.** :LopHPController → :ChiTietLopHP: Đếm số SV hiện có trong lớp
- **14.** :ChiTietLopHP ⇢ :LopHPController *(trả về)*: soSVHienTai
- **15.** :LopHPController → :LopHP: Tìm lớp trùng lịch GV (trừ chính lớp này)
- **16.** :LopHP ⇢ :LopHPController *(trả về)*: lớp trùng / null
- **alt** [dữ liệu không hợp lệ, không tìm thấy lớp / môn / GV]
  - **17.** :LopHPController ⇢ :LopHPView *(trả về)*: Redirect(Index) + TempData["Error"]
  - **18.** :LopHPView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị thông báo lỗi
- **else** [bảng điểm không còn "Đang nhập" hoặc sĩ số tối đa < số SV hiện có]
  - **19.** :LopHPController ⇢ :LopHPView *(trả về)*: Redirect(Index) + TempData["Error"]
  - **20.** :LopHPView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị thông báo lỗi
- **else** [giảng viên bị trùng lịch]
  - **21.** :LopHPController ⇢ :LopHPView *(trả về)*: Redirect(Index) + "Giảng viên đã có lịch dạy lớp ..."
  - **22.** :LopHPView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị thông báo trùng lịch
- **else** [hợp lệ]
  - **23.** :LopHPController tự gọi: Cập nhật thông tin lớp (kèm số buổi học)
  - **opt** [đổi môn học]
    - **24.** :LopHPController → :ChiTietLopHP: Tính lại điểm tổng kết theo tỷ lệ môn mới
    - **25.** :ChiTietLopHP ⇢ :LopHPController *(trả về)*: OK
    - **26.** :LopHPController → :LichSuSuaDiem: GhiSuaDiem(): Add(tổng kết cũ → mới)
    - **27.** :LichSuSuaDiem ⇢ :LopHPController *(trả về)*: OK
  - **28.** :LopHPController → :LopHP: SaveChanges()
  - **29.** :LopHP ⇢ :LopHPController *(trả về)*: kết quả lưu
  - **30.** :LopHPController ⇢ :LopHPView *(trả về)*: Redirect(Index) + "Cập nhật lớp học phần thành công"
  - **31.** :LopHPView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị thông báo và danh sách mới

**Ghi chú:**

- Tiền điều kiện: người dùng đã đăng nhập với quyền Phòng Đào tạo. Action có [YeuCauQuyen(PhongDaoTao)]: chưa đăng nhập → chuyển về trang Đăng nhập; quyền khác (kể cả Giảng viên) → HTTP 403.
- Chỉ thao tác được khi bảng điểm của lớp còn "Đang nhập" (BangDiemHelper.ChoPhepSuaLop); bảng điểm đã gửi duyệt, đã duyệt hoặc đã công bố thì thông tin và danh sách lớp được giữ nguyên.
- Trong mã nguồn các bước kiểm tra dừng ngay ở lỗi đầu tiên (return sớm); biểu đồ gom kết quả kiểm tra vào một khối alt.
- Nút "Sửa" chỉ hiện ở các lớp có bảng điểm "Đang nhập"; server vẫn kiểm tra lại.
- Đổi môn học → tính lại điểm tổng kết theo tỷ lệ của môn mới; mỗi thay đổi ghi một dòng LichSuSuaDiem.

---

## 17 Xóa lớp học phần

**Controller / action:** `LopHPController.Xoa [POST]`. **So với bộ cũ:** Cập nhật: tác nhân → Phòng Đào tạo; "lớp đã khóa" → bảng điểm đã gửi duyệt / công bố.

**Mã nguồn:** `LopHPController.Xoa(id) [POST]`

**Đối tượng tham gia:**

| Lifeline | Loại | Tương ứng trong mã nguồn |
|---|---|---|
| Cán bộ Phòng Đào tạo | tác nhân | – |
| :LopHPView | boundary – giao diện | Views/LopHP/Index.cshtml |
| :LopHPController | control – điều khiển | Controllers/LopHPController.cs |
| :LopHP | entity – thực thể | Models/LopHP.cs – bảng LopHP |
| :ChiTietLopHP | entity – thực thể | Models/ChiTietLopHP.cs – bảng ChiTietLopHP |

**Luồng thông điệp:**

- **1.** Cán bộ Phòng Đào tạo → :LopHPView: Nhấn nút "Xóa" ở dòng lớp học phần
- **2.** :LopHPView tự gọi: confirm("Xác nhận xóa lớp ...?")
- **3.** :LopHPView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị hộp thoại xác nhận
- **alt** [chọn "Hủy"]
  - **4.** Cán bộ Phòng Đào tạo → :LopHPView: Nhấn "Hủy"
  - **5.** :LopHPView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Đóng hộp thoại, không gửi yêu cầu
- **else** [chọn "OK"]
  - **6.** Cán bộ Phòng Đào tạo → :LopHPView: Nhấn "OK"
  - **7.** :LopHPView → :LopHPController: Xoa(id) [POST]
  - **8.** :LopHPController → :LopHP: Find(id)
  - **9.** :LopHP ⇢ :LopHPController *(trả về)*: lhp
  - **10.** :LopHPController → :ChiTietLopHP: lhp.ChiTietLopHPs.Any()
  - **11.** :ChiTietLopHP ⇢ :LopHPController *(trả về)*: true / false
  - **alt** [lhp = null hoặc bảng điểm đã gửi duyệt / công bố]
    - **12.** :LopHPController ⇢ :LopHPView *(trả về)*: Redirect(Index) + TempData["Error"]
    - **13.** :LopHPView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị thông báo lỗi
  - **else** [lớp đã có sinh viên / điểm]
    - **14.** :LopHPController ⇢ :LopHPView *(trả về)*: Redirect(Index) + "Không thể xóa lớp ... vì đã có SV và điểm"
    - **15.** :LopHPView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị thông báo lỗi
  - **else** [được phép xóa]
    - **16.** :LopHPController → :LopHP: Remove(lhp); SaveChanges()
    - **17.** :LopHP ⇢ :LopHPController *(trả về)*: OK
    - **18.** :LopHPController ⇢ :LopHPView *(trả về)*: Redirect(Index) + "Xóa lớp học phần thành công"
    - **19.** :LopHPView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị danh sách đã cập nhật

**Ghi chú:**

- Tiền điều kiện: người dùng đã đăng nhập với quyền Phòng Đào tạo. Action có [YeuCauQuyen(PhongDaoTao)]: chưa đăng nhập → chuyển về trang Đăng nhập; quyền khác (kể cả Giảng viên) → HTTP 403.
- Không xóa được lớp đã có sinh viên / điểm (CSDL đã bỏ ON DELETE CASCADE), hoặc lớp có bảng điểm đã gửi duyệt / công bố.

---

## 18 Xem DS sinh viên trong lớp HP

**Controller / action:** `LopHPController.DanhSachSinhVien`. **So với bộ cũ:** Cập nhật: Admin → Phòng Đào tạo; giảng viên chỉ xem lớp mình dạy; Phòng Đào tạo thêm SV khi bảng điểm "Đang nhập".

**Sửa ở lần rà soát này:** Bỏ tự gọi CoQuyenVoiLop() và tự gọi tính cờ → guard [Giảng viên và lhp.MaGV ≠ MaGV đăng nhập] → 403; cờ CoTheNhapDiem, CoTheSuaDanhSach ghi trên thông điệp trả về View(...).

**Mã nguồn:** `LopHPController.DanhSachSinhVien(id, search)`; `BaseController.CoQuyenVoiLop(lhp)`; `Helpers/PhanQuyenHelper.CoTheNhapDiem`; `Helpers/QuyCheHelper.DanhGia`

**Đối tượng tham gia:**

| Lifeline | Loại | Tương ứng trong mã nguồn |
|---|---|---|
| Phòng Đào tạo / Giảng viên | tác nhân | – |
| :DanhSachSinhVienView | boundary – giao diện | Views/LopHP/DanhSachSinhVien.cshtml |
| :LopHPController | control – điều khiển | Controllers/LopHPController.cs |
| :LopHP | entity – thực thể | Models/LopHP.cs – bảng LopHP |
| :ChiTietLopHP | entity – thực thể | Models/ChiTietLopHP.cs – bảng ChiTietLopHP |
| :Sinhvien | entity – thực thể | Models/Sinhvien.cs – bảng Sinhvien |

**Luồng thông điệp:**

- **1.** Phòng Đào tạo / Giảng viên → :DanhSachSinhVienView: Chọn lớp, nhấn "Danh sách sinh viên"
- **2.** :DanhSachSinhVienView → :LopHPController: DanhSachSinhVien(id, search)
- **3.** :LopHPController → :LopHP: Find(id)
- **4.** :LopHP ⇢ :LopHPController *(trả về)*: lhp
- **alt** [lhp = null]
  - **5.** :LopHPController ⇢ :DanhSachSinhVienView *(trả về)*: HttpNotFound() – 404
  - **6.** :DanhSachSinhVienView ⇢ Phòng Đào tạo / Giảng viên *(trả về)*: Hiển thị trang lỗi
- **else** [Giảng viên và lhp.MaGV ≠ MaGV đăng nhập]
  - **7.** :LopHPController ⇢ :DanhSachSinhVienView *(trả về)*: HTTP 403
  - **8.** :DanhSachSinhVienView ⇢ Phòng Đào tạo / Giảng viên *(trả về)*: Hiển thị "Bạn không có quyền truy cập lớp này"
- **else** [Phòng Đào tạo hoặc GV phụ trách lớp]
  - **9.** :LopHPController → :ChiTietLopHP: Where(MaLHP = id, theo search), Include(Sinhvien)
  - **10.** :ChiTietLopHP ⇢ :LopHPController *(trả về)*: dsSinhVienTrongLop
  - **11.** :LopHPController tự gọi: Tính điểm TB, tỷ lệ đạt (chỉ SV đã có điểm)
  - **opt** [Phòng Đào tạo và bảng điểm "Đang nhập"]
    - **12.** :LopHPController → :Sinhvien: Lấy SV chưa có trong lớp
    - **13.** :Sinhvien ⇢ :LopHPController *(trả về)*: DSSinhVienNgoaiLop
  - **14.** :LopHPController ⇢ :DanhSachSinhVienView *(trả về)*: View(dsSinhVienTrongLop) + cờ CoTheNhapDiem, CoTheSuaDanhSach
  - **15.** :DanhSachSinhVienView tự gọi: QuyCheHelper.DanhGia(): Đạt / Không đạt / Cấm thi / Chưa có điểm
  - **16.** :DanhSachSinhVienView ⇢ Phòng Đào tạo / Giảng viên *(trả về)*: Hiển thị danh sách, điểm, kết quả, trạng thái bảng điểm
  - **opt** [chọn tab lọc kết quả]
    - **17.** Phòng Đào tạo / Giảng viên → :DanhSachSinhVienView: Chọn tab "Không đạt" / "Cấm thi" / ...
    - **18.** :DanhSachSinhVienView tự gọi: DataTables lọc theo kết quả (data-kq)
    - **19.** :DanhSachSinhVienView ⇢ Phòng Đào tạo / Giảng viên *(trả về)*: Hiển thị các sinh viên phù hợp

**Ghi chú:**

- Tiền điều kiện: người dùng đã đăng nhập với quyền Phòng Đào tạo hoặc Giảng viên (bộ lọc [YeuCauQuyen(PhongDaoTao, GiangVien)] trên LopHPController; quyền khác → HTTP 403).
- CoQuyenVoiLop: Phòng Đào tạo xem mọi lớp; Giảng viên chỉ xem lớp mình phụ trách. Điểm TB và tỷ lệ đạt chỉ tính trên SV đã có điểm tổng kết (SV "chưa có điểm" không bị tính là 0).
- Giảng viên phụ trách thấy ô nhập điểm và nút "Kiểm tra & gửi duyệt" (trang 25) khi bảng điểm "Đang nhập"; Phòng Đào tạo thấy nút thêm / xóa sinh viên. Bảng điểm bị trả lại thì hiện lý do trả lại (LyDoTraLai).
- Điều kiện [Giảng viên và lhp.MaGV ≠ MaGV đăng nhập] là BaseController.CoQuyenVoiLop(lhp). Cờ CoTheNhapDiem = GV phụ trách lớp và bảng điểm "Đang nhập"; CoTheSuaDanhSach = Phòng Đào tạo và bảng điểm "Đang nhập". Kiểm tra quyền được ghi thành điều kiện của khối alt / thông điệp trả về, không vẽ thành controller tự gọi.
- Cấm thi khi tỷ lệ buổi vắng vượt mức cho phép theo số buổi học của lớp (QuyCheHelper.BiCamThi).

---

## 19 Thêm SV vào lớp HP

**Controller / action:** `LopHPController.ThemNhieuSinhVien [POST]`. **So với bộ cũ:** Cập nhật: tác nhân → Phòng Đào tạo; "lớp đã khóa" → bảng điểm đã gửi duyệt / công bố.

**Mã nguồn:** `LopHPController.ThemNhieuSinhVien(maLHP, selectedMaSV[]) [POST]`; `LopHPController.TrungLich(maSV, lop)`

**Đối tượng tham gia:**

| Lifeline | Loại | Tương ứng trong mã nguồn |
|---|---|---|
| Cán bộ Phòng Đào tạo | tác nhân | – |
| :DanhSachSinhVienView | boundary – giao diện | Views/LopHP/DanhSachSinhVien.cshtml |
| :LopHPController | control – điều khiển | Controllers/LopHPController.cs |
| :LopHP | entity – thực thể | Models/LopHP.cs – bảng LopHP |
| :ChiTietLopHP | entity – thực thể | Models/ChiTietLopHP.cs – bảng ChiTietLopHP |
| :Sinhvien | entity – thực thể | Models/Sinhvien.cs – bảng Sinhvien |

**Luồng thông điệp:**

- **1.** Cán bộ Phòng Đào tạo → :DanhSachSinhVienView: Nhấn "Thêm sinh viên"
- **2.** :DanhSachSinhVienView tự gọi: Mở hộp thoại danh sách SV ngoài lớp
- **3.** :DanhSachSinhVienView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị danh sách SV chưa có trong lớp
- **4.** Cán bộ Phòng Đào tạo → :DanhSachSinhVienView: Tìm, tích chọn sinh viên; nhấn "Thêm vào lớp"
- **5.** :DanhSachSinhVienView → :LopHPController: ThemNhieuSinhVien(maLHP, selectedMaSV[]) [POST]
- **6.** :LopHPController → :LopHP: Find(maLHP)
- **7.** :LopHP ⇢ :LopHPController *(trả về)*: lop
- **alt** [lop = null]
  - **8.** :LopHPController ⇢ :DanhSachSinhVienView *(trả về)*: HttpNotFound() – 404
  - **9.** :DanhSachSinhVienView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị trang lỗi
- **else** [bảng điểm đã gửi duyệt / công bố hoặc chưa chọn sinh viên]
  - **10.** :LopHPController ⇢ :DanhSachSinhVienView *(trả về)*: Redirect(DanhSachSinhVien) + TempData["Error"]
  - **11.** :DanhSachSinhVienView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị thông báo lỗi
- **else** [hợp lệ]
  - **12.** :LopHPController → :ChiTietLopHP: Lấy mã SV đang có trong lớp
  - **13.** :ChiTietLopHP ⇢ :LopHPController *(trả về)*: maTrongLop
  - **14.** :LopHPController → :Sinhvien: Lọc các mã SV được chọn có tồn tại
  - **15.** :Sinhvien ⇢ :LopHPController *(trả về)*: svTonTai
  - **loop** [mỗi sinh viên trong svTonTai]
    - **16.** :LopHPController → :ChiTietLopHP: TrungLich(maSV, lop)
    - **17.** :ChiTietLopHP ⇢ :LopHPController *(trả về)*: true / false
    - **18.** :LopHPController tự gọi: Bỏ qua nếu đã trong lớp / trùng lịch, ngược lại đưa vào dsThem
  - **alt** [số SV trong lớp + dsThem > SiSoToiDa]
    - **19.** :LopHPController ⇢ :DanhSachSinhVienView *(trả về)*: Redirect + "Vượt sĩ số tối đa ... Chưa thêm sinh viên nào"
    - **20.** :DanhSachSinhVienView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị thông báo lỗi
  - **else** [không vượt sĩ số]
    - **21.** :LopHPController → :ChiTietLopHP: Add(ChiTietLopHP: điểm = null, SoBuoiVang = 0); SaveChanges()
    - **22.** :ChiTietLopHP ⇢ :LopHPController *(trả về)*: OK
    - **23.** :LopHPController ⇢ :DanhSachSinhVienView *(trả về)*: Redirect + "Đã thêm N SV" (+ số SV bỏ qua do trùng lịch)
    - **24.** :DanhSachSinhVienView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị danh sách lớp đã cập nhật

**Ghi chú:**

- Tiền điều kiện: người dùng đã đăng nhập với quyền Phòng Đào tạo. Action có [YeuCauQuyen(PhongDaoTao)]: chưa đăng nhập → chuyển về trang Đăng nhập; quyền khác (kể cả Giảng viên) → HTTP 403.
- Chỉ thao tác được khi bảng điểm của lớp còn "Đang nhập" (BangDiemHelper.ChoPhepSuaLop); bảng điểm đã gửi duyệt, đã duyệt hoặc đã công bố thì thông tin và danh sách lớp được giữ nguyên. SV mới vào lớp có điểm để trống ("chưa có điểm"), số buổi vắng = 0.

---

## 20 Cập nhật điểm, số buổi vắng

**Controller / action:** `LopHPController.CapNhatDiem [POST]`. **So với bộ cũ:** Cập nhật: chỉ giảng viên dạy lớp, khi bảng điểm "Đang nhập"; mỗi lần sửa ghi lịch sử sửa điểm.

**Sửa ở lần rà soát này:** Bỏ tự gọi kiểm tra GV phụ trách → guard [lhp = null hoặc lhp.MaGV ≠ MaGV đăng nhập]; tự gọi còn lại chỉ kiểm tra ModelState.

**Mã nguồn:** `LopHPController.CapNhatDiem(form) [POST]`; `Models/FormModels.cs – CapNhatDiemForm ([Range(0,10)])`; `Helpers/DiemHelper.CapNhatTongKet (làm tròn 1 chữ số)`; `Helpers/NhatKyHelper.GhiSuaDiem`

**Đối tượng tham gia:**

| Lifeline | Loại | Tương ứng trong mã nguồn |
|---|---|---|
| Giảng viên | tác nhân | – |
| :DanhSachSinhVienView | boundary – giao diện | Views/LopHP/DanhSachSinhVien.cshtml |
| :LopHPController | control – điều khiển | Controllers/LopHPController.cs |
| :LopHP | entity – thực thể | Models/LopHP.cs – bảng LopHP |
| :ChiTietLopHP | entity – thực thể | Models/ChiTietLopHP.cs – bảng ChiTietLopHP |
| :Monhoc | entity – thực thể | Models/Monhoc.cs – bảng Monhoc |
| :LichSuSuaDiem | entity – thực thể | Models/LichSuSuaDiem.cs – bảng LichSuSuaDiem |

**Luồng thông điệp:**

- **1.** Giảng viên → :DanhSachSinhVienView: Nhập TX1, TX2, Thi, số buổi vắng; nhấn "Lưu điểm"
- **2.** :DanhSachSinhVienView → :LopHPController: CapNhatDiem(form: maLHP, maSV, điểm, số buổi vắng) [POST]
- **3.** :LopHPController → :LopHP: Find(form.MaLHP)
- **4.** :LopHP ⇢ :LopHPController *(trả về)*: lhp
- **5.** :LopHPController tự gọi: Kiểm tra ModelState: điểm 0–10, số buổi vắng ≥ 0
- **6.** :LopHPController → :ChiTietLopHP: FirstOrDefault(MaLHP, MaSV)
- **7.** :ChiTietLopHP ⇢ :LopHPController *(trả về)*: ct
- **alt** [lhp = null hoặc lhp.MaGV ≠ MaGV đăng nhập]
  - **8.** :LopHPController ⇢ :DanhSachSinhVienView *(trả về)*: HttpNotFound() / HTTP 403
  - **9.** :DanhSachSinhVienView ⇢ Giảng viên *(trả về)*: Hiển thị trang lỗi
- **else** [bảng điểm không "Đang nhập", điểm ngoài 0–10 hoặc SV không thuộc lớp]
  - **10.** :LopHPController ⇢ :DanhSachSinhVienView *(trả về)*: Redirect(DanhSachSinhVien) + TempData["Error"]
  - **11.** :DanhSachSinhVienView ⇢ Giảng viên *(trả về)*: Hiển thị thông báo lỗi
- **else** [hợp lệ]
  - **12.** :LopHPController tự gọi: Giữ giá trị cũ; gán điểm, số buổi vắng (ô trống = chưa có điểm)
  - **13.** :LopHPController → :Monhoc: Lấy tỷ lệ TX1, TX2, Thi của môn
  - **14.** :Monhoc ⇢ :LopHPController *(trả về)*: tỷ lệ điểm
  - **15.** :LopHPController tự gọi: Tính điểm tổng kết: CapNhatTongKet()
  - **16.** :LopHPController → :LichSuSuaDiem: GhiSuaDiem(): Add(cũ → mới, "Nhập điểm trên web")
  - **17.** :LichSuSuaDiem ⇢ :LopHPController *(trả về)*: OK
  - **18.** :LopHPController → :ChiTietLopHP: SaveChanges()
  - **19.** :ChiTietLopHP ⇢ :LopHPController *(trả về)*: OK
  - **20.** :LopHPController ⇢ :DanhSachSinhVienView *(trả về)*: Redirect(DanhSachSinhVien) + "Cập nhật điểm thành công"
  - **21.** :DanhSachSinhVienView ⇢ Giảng viên *(trả về)*: Hiển thị điểm tổng kết, điểm chữ mới

**Ghi chú:**

- Tiền điều kiện: người dùng đã đăng nhập với quyền Giảng viên (bộ lọc [YeuCauQuyen(PhongDaoTao, GiangVien)] trên LopHPController). Trong action còn kiểm tra: chỉ giảng viên phụ trách lớp mới được nhập điểm (Phòng Đào tạo hay giảng viên khác → HTTP 403).
- Điểm tổng kết = TX1×%TX1 + TX2×%TX2 + Thi×%Thi (tỷ lệ theo môn học), làm tròn 1 chữ số; thiếu một đầu điểm → "chưa có điểm".
- Trong mã nguồn các bước kiểm tra dừng ngay ở lỗi đầu tiên (return sớm); biểu đồ gom kết quả kiểm tra vào một khối alt.
- Chỉ nhập được khi bảng điểm "Đang nhập". Bảng điểm đã gửi duyệt / đã duyệt / đã công bố thì phải được Trưởng khoa / Phòng Đào tạo trả lại hoặc mở lại (trang 26, 28) mới sửa được điểm.
- Mỗi lần lưu ghi một dòng LichSuSuaDiem (người sửa, thời gian, giá trị cũ → mới), xem ở mục "Lịch sử sửa điểm".

---

## 21 Xóa SV khỏi lớp HP

**Controller / action:** `LopHPController.XoaSinhVienKhoiLop [POST]`. **So với bộ cũ:** Cập nhật: tác nhân → Phòng Đào tạo; chặn khi bảng điểm đã gửi duyệt / công bố hoặc SV đã có đơn phúc khảo.

**Mã nguồn:** `LopHPController.XoaSinhVienKhoiLop(maLHP, maSV) [POST]`

**Đối tượng tham gia:**

| Lifeline | Loại | Tương ứng trong mã nguồn |
|---|---|---|
| Cán bộ Phòng Đào tạo | tác nhân | – |
| :DanhSachSinhVienView | boundary – giao diện | Views/LopHP/DanhSachSinhVien.cshtml |
| :LopHPController | control – điều khiển | Controllers/LopHPController.cs |
| :LopHP | entity – thực thể | Models/LopHP.cs – bảng LopHP |
| :ChiTietLopHP | entity – thực thể | Models/ChiTietLopHP.cs – bảng ChiTietLopHP |
| :PhucKhao | entity – thực thể | Models/PhucKhao.cs – bảng PhucKhao |

**Luồng thông điệp:**

- **1.** Cán bộ Phòng Đào tạo → :DanhSachSinhVienView: Nhấn nút "Xóa khỏi lớp" ở dòng sinh viên
- **2.** :DanhSachSinhVienView tự gọi: confirm("Xóa sinh viên ... khỏi lớp?")
- **3.** :DanhSachSinhVienView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị hộp thoại xác nhận
- **alt** [chọn "Hủy"]
  - **4.** Cán bộ Phòng Đào tạo → :DanhSachSinhVienView: Nhấn "Hủy"
  - **5.** :DanhSachSinhVienView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Đóng hộp thoại, không gửi yêu cầu
- **else** [chọn "OK"]
  - **6.** Cán bộ Phòng Đào tạo → :DanhSachSinhVienView: Nhấn "OK"
  - **7.** :DanhSachSinhVienView → :LopHPController: XoaSinhVienKhoiLop(maLHP, maSV) [POST]
  - **8.** :LopHPController → :LopHP: Find(maLHP)
  - **9.** :LopHP ⇢ :LopHPController *(trả về)*: lhp
  - **alt** [lhp = null]
    - **10.** :LopHPController ⇢ :DanhSachSinhVienView *(trả về)*: HttpNotFound() – 404
    - **11.** :DanhSachSinhVienView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị trang lỗi
  - **else** [bảng điểm đã gửi duyệt / công bố]
    - **12.** :LopHPController ⇢ :DanhSachSinhVienView *(trả về)*: Redirect + "Bảng điểm lớp đã gửi duyệt / công bố ..."
    - **13.** :DanhSachSinhVienView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị thông báo lỗi
  - **else** [bảng điểm "Đang nhập"]
    - **14.** :LopHPController → :ChiTietLopHP: FirstOrDefault(MaLHP, MaSV)
    - **15.** :ChiTietLopHP ⇢ :LopHPController *(trả về)*: ct
    - **16.** :LopHPController → :PhucKhao: ct.PhucKhaos.Any()
    - **17.** :PhucKhao ⇢ :LopHPController *(trả về)*: true / false
    - **alt** [SV đã có đơn phúc khảo ở lớp này]
      - **18.** :LopHPController ⇢ :DanhSachSinhVienView *(trả về)*: Redirect + "SV ... đã có đơn phúc khảo nên không thể xóa"
      - **19.** :DanhSachSinhVienView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị thông báo lỗi
    - **else** [chưa có đơn phúc khảo]
      - **20.** :LopHPController → :ChiTietLopHP: [ct ≠ null] Remove(ct); SaveChanges()
      - **21.** :ChiTietLopHP ⇢ :LopHPController *(trả về)*: OK
      - **22.** :LopHPController ⇢ :DanhSachSinhVienView *(trả về)*: Redirect(DanhSachSinhVien) + "Đã xóa SV ... khỏi lớp"
      - **23.** :DanhSachSinhVienView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị danh sách lớp đã cập nhật

**Ghi chú:**

- Tiền điều kiện: người dùng đã đăng nhập với quyền Phòng Đào tạo. Action có [YeuCauQuyen(PhongDaoTao)]: chưa đăng nhập → chuyển về trang Đăng nhập; quyền khác (kể cả Giảng viên) → HTTP 403.
- Chỉ thao tác được khi bảng điểm của lớp còn "Đang nhập" (BangDiemHelper.ChoPhepSuaLop); bảng điểm đã gửi duyệt, đã duyệt hoặc đã công bố thì thông tin và danh sách lớp được giữ nguyên. Xóa sinh viên khỏi lớp thì điểm của sinh viên trong lớp đó cũng bị xóa.

---

## 22 Nhập điểm từ Excel

**Controller / action:** `LopHPController.ImportExcelSinhVien [POST]`. **So với bộ cũ:** Cập nhật (đổi tên từ "Nhập SV, điểm từ Excel"): chỉ giảng viên dạy lớp; chỉ cập nhật điểm SV có trong lớp, không thêm SV; ghi lịch sử sửa điểm.

**Sửa ở lần rà soát này:** Bỏ tự gọi kiểm tra GV phụ trách → guard [lhp = null hoặc lhp.MaGV ≠ MaGV đăng nhập]; tự gọi còn lại chỉ kiểm tra tệp.

**Mã nguồn:** `LopHPController.ImportExcelSinhVien(maLHP, fileExcel) [POST]`; `Helpers/ExcelHelper (KiemTraFile, MoSheetDau, DocSoThuc...)`; `Helpers/NhatKyHelper.GhiSuaDiem`

**Đối tượng tham gia:**

| Lifeline | Loại | Tương ứng trong mã nguồn |
|---|---|---|
| Giảng viên | tác nhân | – |
| :DanhSachSinhVienView | boundary – giao diện | Views/LopHP/DanhSachSinhVien.cshtml |
| :LopHPController | control – điều khiển | Controllers/LopHPController.cs |
| :LopHP | entity – thực thể | Models/LopHP.cs – bảng LopHP |
| :ChiTietLopHP | entity – thực thể | Models/ChiTietLopHP.cs – bảng ChiTietLopHP |
| :LichSuSuaDiem | entity – thực thể | Models/LichSuSuaDiem.cs – bảng LichSuSuaDiem |

**Luồng thông điệp:**

- **1.** Giảng viên → :DanhSachSinhVienView: Chọn tệp Excel; nhấn "Nhập Excel"
- **2.** :DanhSachSinhVienView → :LopHPController: ImportExcelSinhVien(maLHP, fileExcel) [POST]
- **3.** :LopHPController → :LopHP: Find(maLHP)
- **4.** :LopHP ⇢ :LopHPController *(trả về)*: lhp
- **5.** :LopHPController tự gọi: ExcelHelper.KiemTraFile(); MoSheetDau()
- **alt** [lhp = null hoặc lhp.MaGV ≠ MaGV đăng nhập]
  - **6.** :LopHPController ⇢ :DanhSachSinhVienView *(trả về)*: HttpNotFound() / HTTP 403
  - **7.** :DanhSachSinhVienView ⇢ Giảng viên *(trả về)*: Hiển thị trang lỗi
- **else** [bảng điểm không "Đang nhập" hoặc tệp không hợp lệ]
  - **8.** :LopHPController ⇢ :DanhSachSinhVienView *(trả về)*: Redirect(DanhSachSinhVien) + TempData["Error"]
  - **9.** :DanhSachSinhVienView ⇢ Giảng viên *(trả về)*: Hiển thị thông báo lỗi
- **else** [hợp lệ]
  - **10.** :LopHPController → :ChiTietLopHP: Lấy chi tiết lớp hiện có (theo MaSV)
  - **11.** :ChiTietLopHP ⇢ :LopHPController *(trả về)*: ctTrongLop
  - **loop** [mỗi dòng dữ liệu trong sheet]
    - **12.** :LopHPController tự gọi: Đọc, kiểm tra điểm 0–10, vắng ≥ 0, mã SV không lặp
    - **alt** [dòng hợp lệ và SV có trong lớp]
      - **13.** :LopHPController tự gọi: Cập nhật các ô có giá trị; tính lại điểm tổng kết
      - **14.** :LopHPController → :LichSuSuaDiem: GhiSuaDiem(): Add(cũ → mới, "Nhập điểm từ Excel")
      - **15.** :LichSuSuaDiem ⇢ :LopHPController *(trả về)*: OK
    - **else** [dòng lỗi hoặc SV không thuộc lớp]
      - **16.** :LopHPController tự gọi: Ghi lỗi dòng vào dsLoi
  - **alt** [có dòng lỗi hoặc tệp không có dữ liệu]
    - **17.** :LopHPController ⇢ :DanhSachSinhVienView *(trả về)*: Redirect + DanhSachLoi (không lưu dòng nào)
    - **18.** :DanhSachSinhVienView ⇢ Giảng viên *(trả về)*: Hiển thị lỗi theo từng dòng
  - **else** [không có lỗi]
    - **19.** :LopHPController → :ChiTietLopHP: BeginTransaction(); SaveChanges(); Commit()
    - **20.** :ChiTietLopHP ⇢ :LopHPController *(trả về)*: OK
    - **21.** :LopHPController ⇢ :DanhSachSinhVienView *(trả về)*: Redirect + "Đã cập nhật điểm cho N sinh viên"
    - **22.** :DanhSachSinhVienView ⇢ Giảng viên *(trả về)*: Hiển thị danh sách lớp đã cập nhật

**Ghi chú:**

- Tiền điều kiện: người dùng đã đăng nhập với quyền Giảng viên (bộ lọc [YeuCauQuyen(PhongDaoTao, GiangVien)] trên LopHPController). Trong action còn kiểm tra: chỉ giảng viên phụ trách lớp mới được nhập điểm (Phòng Đào tạo hay giảng viên khác → HTTP 403).
- Cột tệp: Mã SV | Họ tên | Số buổi vắng | TX1 | TX2 | Thi. Ô trống giữ nguyên điểm cũ. Chỉ cập nhật điểm SV đã có trong lớp (danh sách lớp do Phòng Đào tạo quản lý). Có dòng lỗi thì không lưu dòng nào ("tất cả hoặc không").
- Không còn thêm sinh viên vào lớp qua tệp Excel: mã SV không thuộc lớp được báo là dòng lỗi.
- Các dòng LichSuSuaDiem chỉ được thêm vào DbContext; chúng được ghi xuống CSDL cùng transaction với điểm, nên tệp có lỗi thì cả điểm lẫn lịch sử đều không được lưu.

---

## 23 Xuất Excel DS, điểm lớp

**Controller / action:** `LopHPController.XuatExcelSinhVien [GET]`. **So với bộ cũ:** Cập nhật: Phòng Đào tạo, giảng viên dạy lớp hoặc Trưởng khoa của khoa quản lý môn.

**Sửa ở lần rà soát này:** Bỏ tự gọi CoTheXemLop() → tra :Khoa (KhoaLamTruong) rồi guard [GV không dạy lớp và khoa của môn ≠ maKhoaTruongKhoa] → 403.

**Mã nguồn:** `LopHPController.XuatExcelSinhVien(id) [GET]`; `BaseController.CoTheXemLop → PhanQuyenHelper.CoTheXemLop`; `BaseController.MaKhoaTruongKhoa → PhanQuyenHelper.KhoaLamTruong`; `Helpers/ExcelHelper.TaoFile`

**Đối tượng tham gia:**

| Lifeline | Loại | Tương ứng trong mã nguồn |
|---|---|---|
| Phòng Đào tạo / Giảng viên | tác nhân | – |
| :DanhSachSinhVienView | boundary – giao diện | Views/LopHP/DanhSachSinhVien.cshtml |
| :LopHPController | control – điều khiển | Controllers/LopHPController.cs |
| :LopHP | entity – thực thể | Models/LopHP.cs – bảng LopHP |
| :Khoa | entity – thực thể | Models/Khoa.cs – bảng Khoa |
| :ChiTietLopHP | entity – thực thể | Models/ChiTietLopHP.cs – bảng ChiTietLopHP |

**Luồng thông điệp:**

- **1.** Phòng Đào tạo / Giảng viên → :DanhSachSinhVienView: Nhấn "Xuất Excel"
- **2.** :DanhSachSinhVienView → :LopHPController: XuatExcelSinhVien(id) [GET]
- **3.** :LopHPController → :LopHP: Find(id)
- **4.** :LopHP ⇢ :LopHPController *(trả về)*: lhp
- **alt** [lhp = null]
  - **5.** :LopHPController ⇢ :DanhSachSinhVienView *(trả về)*: HttpNotFound() – 404
  - **6.** :DanhSachSinhVienView ⇢ Phòng Đào tạo / Giảng viên *(trả về)*: Hiển thị trang lỗi
- **else** [tìm thấy]
  - **opt** [người dùng là Giảng viên]
    - **7.** :LopHPController → :Khoa: KhoaLamTruong(MaGV): Where(MaTruongKhoa = MaGV)
    - **8.** :Khoa ⇢ :LopHPController *(trả về)*: maKhoaTruongKhoa / null
  - **alt** [GV không dạy lớp (lhp.MaGV ≠ MaGV) và khoa của môn ≠ maKhoaTruongKhoa]
    - **9.** :LopHPController ⇢ :DanhSachSinhVienView *(trả về)*: HTTP 403
    - **10.** :DanhSachSinhVienView ⇢ Phòng Đào tạo / Giảng viên *(trả về)*: Hiển thị "Bạn không có quyền xuất bảng điểm lớp này"
  - **else** [Phòng Đào tạo, GV dạy lớp hoặc Trưởng khoa của môn]
    - **11.** :LopHPController → :ChiTietLopHP: Lấy SV và điểm: Where(MaLHP = id), Include(Sinhvien)
    - **12.** :ChiTietLopHP ⇢ :LopHPController *(trả về)*: dsSinhVien
    - **13.** :LopHPController tự gọi: ExcelHelper.TaoFile(): tạo tệp .xlsx kèm điểm chữ
    - **14.** :LopHPController ⇢ :DanhSachSinhVienView *(trả về)*: File(DSSV_<MaLHP>_<thời gian>.xlsx)
    - **15.** :DanhSachSinhVienView ⇢ Phòng Đào tạo / Giảng viên *(trả về)*: Trình duyệt tải tệp Excel về máy

**Ghi chú:**

- Tiền điều kiện: người dùng đã đăng nhập với quyền Phòng Đào tạo hoặc Giảng viên (bộ lọc [YeuCauQuyen(PhongDaoTao, GiangVien)] trên LopHPController; quyền khác → HTTP 403).
- CoTheXemLop: Phòng Đào tạo xuất được mọi lớp; Giảng viên xuất lớp mình dạy; Trưởng khoa xuất được các lớp có môn thuộc khoa mình. Tệp xuất có cùng thứ tự cột với tệp nhập điểm → có thể xuất, nhập điểm rồi nhập lại.

---

# PHẦN MỞ RỘNG – CHỨC NĂNG MỚI THEO MÔ HÌNH 6 TÁC NHÂN

Quy trình bảng điểm 2 cấp: Đang nhập → (Giảng viên gửi) Chờ duyệt → (Trưởng khoa duyệt) Đã duyệt → (Phòng Đào tạo công bố) Đã công bố; Trưởng khoa / Phòng Đào tạo có thể trả lại, Phòng Đào tạo có thể mở lại bảng điểm đã công bố.

Quy trình phúc khảo: Sinh viên gửi (Chờ tiếp nhận) → Phòng Đào tạo chuyển giảng viên (Đã chuyển GV) hoặc từ chối → Giảng viên chấm lại (Đã có kết quả).

---

## 24 Phân công giảng viên

**Controller / action:** `TruongKhoaController.PhanCong [GET], LuuPhanCong [POST]`. **So với bộ cũ:** Thêm mới: Trưởng khoa phân công giảng viên cho lớp học phần của khoa (kiểm tra trùng lịch).

**Mã nguồn:** `TruongKhoaController.PhanCong(namHoc, hocKi) [GET]`; `TruongKhoaController.LuuPhanCong(maLHP, maGV) [POST, ActionName("PhanCong")]`; `BaseController.MaKhoaTruongKhoa → PhanQuyenHelper.KhoaLamTruong`

**Đối tượng tham gia:**

| Lifeline | Loại | Tương ứng trong mã nguồn |
|---|---|---|
| Trưởng khoa | tác nhân | – |
| :PhanCongView | boundary – giao diện | Views/TruongKhoa/PhanCong.cshtml |
| :TruongKhoaController | control – điều khiển | Controllers/TruongKhoaController.cs |
| :Khoa | entity – thực thể | Models/Khoa.cs – bảng Khoa |
| :LopHP | entity – thực thể | Models/LopHP.cs – bảng LopHP |
| :GiangVien | entity – thực thể | Models/GiangVien.cs – bảng GiangVien |

**Luồng thông điệp:**

- **1.** Trưởng khoa → :PhanCongView: Chọn menu "Phân công giảng dạy"
- **2.** :PhanCongView → :TruongKhoaController: PhanCong(namHoc, hocKi) [GET]
- **3.** :TruongKhoaController → :Khoa: KhoaCuaToi(): Where(MaTruongKhoa = MaGV)
- **4.** :Khoa ⇢ :TruongKhoaController *(trả về)*: khoa
- **alt** [khoa = null – không phải Trưởng khoa]
  - **5.** :TruongKhoaController ⇢ :PhanCongView *(trả về)*: HTTP 403
  - **6.** :PhanCongView ⇢ Trưởng khoa *(trả về)*: Hiển thị "Bạn không phải Trưởng khoa"
- **else** [là Trưởng khoa]
  - **7.** :TruongKhoaController tự gọi: ChonHocKy(): mặc định học kỳ hiện tại
  - **8.** :TruongKhoaController → :LopHP: Lớp HP của khoa trong học kỳ (Monhoc.MaKhoa)
  - **9.** :LopHP ⇢ :TruongKhoaController *(trả về)*: ds (lớp chưa phân công xếp trước)
  - **10.** :TruongKhoaController → :LopHP: Đếm số lớp mỗi GV dạy trong học kỳ
  - **11.** :LopHP ⇢ :TruongKhoaController *(trả về)*: SoLopTheoGV
  - **12.** :TruongKhoaController → :GiangVien: Giảng viên thuộc khoa: Where(MaKhoa)
  - **13.** :GiangVien ⇢ :TruongKhoaController *(trả về)*: DSGiangVien
  - **14.** :TruongKhoaController ⇢ :PhanCongView *(trả về)*: View(ds)
  - **15.** :PhanCongView ⇢ Trưởng khoa *(trả về)*: Hiển thị lớp HP, GV đang dạy, số lớp mỗi GV
- **16.** Trưởng khoa → :PhanCongView: Chọn giảng viên cho một lớp; nhấn "Lưu"
- **17.** :PhanCongView → :TruongKhoaController: PhanCong(maLHP, maGV) [POST]
- **18.** :TruongKhoaController → :Khoa: KhoaCuaToi()
- **19.** :Khoa ⇢ :TruongKhoaController *(trả về)*: khoa
- **20.** :TruongKhoaController → :LopHP: Find(maLHP)
- **21.** :LopHP ⇢ :TruongKhoaController *(trả về)*: lhp
- **22.** :TruongKhoaController → :GiangVien: Find(maGV)
- **23.** :GiangVien ⇢ :TruongKhoaController *(trả về)*: gv
- **24.** :TruongKhoaController → :LopHP: Tìm lớp trùng lịch của gv (năm học, học kỳ, thứ, buổi)
- **25.** :LopHP ⇢ :TruongKhoaController *(trả về)*: lớp trùng / null
- **alt** [không phải Trưởng khoa hoặc lớp không thuộc khoa]
  - **26.** :TruongKhoaController ⇢ :PhanCongView *(trả về)*: HTTP 403
  - **27.** :PhanCongView ⇢ Trưởng khoa *(trả về)*: Hiển thị trang lỗi 403
- **else** [bảng điểm đã gửi duyệt / công bố]
  - **28.** :TruongKhoaController ⇢ :PhanCongView *(trả về)*: Redirect(PhanCong) + TempData["Error"]
  - **29.** :PhanCongView ⇢ Trưởng khoa *(trả về)*: Hiển thị "Không thể đổi giảng viên"
- **else** [gv = null hoặc không thuộc khoa]
  - **30.** :TruongKhoaController ⇢ :PhanCongView *(trả về)*: Redirect(PhanCong) + TempData["Error"]
  - **31.** :PhanCongView ⇢ Trưởng khoa *(trả về)*: Hiển thị "Hãy chọn giảng viên thuộc khoa"
- **else** [giảng viên bị trùng lịch]
  - **32.** :TruongKhoaController ⇢ :PhanCongView *(trả về)*: Redirect(PhanCong) + "GV đã dạy lớp … vào thứ, buổi này"
  - **33.** :PhanCongView ⇢ Trưởng khoa *(trả về)*: Hiển thị thông báo trùng lịch
- **else** [hợp lệ]
  - **34.** :TruongKhoaController tự gọi: lhp.MaGV = gv.MaGV; GhiNhatKy(PhanCongGiangVien)
  - **35.** :TruongKhoaController → :LopHP: SaveChanges()
  - **36.** :LopHP ⇢ :TruongKhoaController *(trả về)*: OK
  - **37.** :TruongKhoaController ⇢ :PhanCongView *(trả về)*: Redirect(PhanCong) + "Đã phân công … dạy lớp …"
  - **38.** :PhanCongView ⇢ Trưởng khoa *(trả về)*: Hiển thị bảng phân công đã cập nhật

**Ghi chú:**

- Tiền điều kiện: đăng nhập với quyền Giảng viên ([YeuCauQuyen(GiangVien)] trên TruongKhoaController). Trưởng khoa không phải quyền riêng: ở mọi action hệ thống tra lại Khoa.MaTruongKhoa = MaGV (KhoaCuaToi); không phải Trưởng khoa → HTTP 403.
- Chỉ đổi được giảng viên khi bảng điểm của lớp còn "Đang nhập"; giảng viên được chọn phải thuộc khoa; kiểm tra trùng lịch theo năm học, học kỳ, thứ, buổi (với lớp của mọi khoa).
- Chọn lại đúng giảng viên đang dạy → chỉ báo "Lớp … đã do … phụ trách", không lưu. Không tìm thấy lớp → HTTP 404.
- Phân công ghi NhatKyHeThong (PhanCongGiangVien), hiển thị ở mục "Quá trình" của bảng điểm.

---

## 25 Gửi duyệt bảng điểm

**Controller / action:** `BangDiemController.ChiTiet [GET], GuiDuyet [POST]`. **So với bộ cũ:** Thêm mới: giảng viên gửi bảng điểm cho Trưởng khoa duyệt (Đang nhập → Chờ duyệt).

**Sửa ở lần rà soát này:** Bỏ 2 tự gọi CoTheNhapDiem → tra :Khoa, guard [lhp.MaGV ≠ MaGV và khoa của môn ≠ maKhoa] → 403; GuiDuyet: guard [lhp.MaGV ≠ MaGV hoặc bảng điểm ≠ "Đang nhập"]; cờ CoTheGuiDuyet ghi trên View(...).

**Mã nguồn:** `BangDiemController.ChiTiet(id) [GET]`; `BangDiemController.GuiDuyet(id) [POST]`; `BangDiemHelper.DienDiemThiCamThi, BangDiemHelper.KiemTraGuiDuyet`; `PhanQuyenHelper.CoTheXemLop, PhanQuyenHelper.CoTheNhapDiem`

**Đối tượng tham gia:**

| Lifeline | Loại | Tương ứng trong mã nguồn |
|---|---|---|
| Giảng viên | tác nhân | – |
| :ChiTietBangDiemView | boundary – giao diện | Views/BangDiem/ChiTiet.cshtml |
| :BangDiemController | control – điều khiển | Controllers/BangDiemController.cs |
| :Khoa | entity – thực thể | Models/Khoa.cs – bảng Khoa |
| :LopHP | entity – thực thể | Models/LopHP.cs – bảng LopHP |
| :ChiTietLopHP | entity – thực thể | Models/ChiTietLopHP.cs – bảng ChiTietLopHP |
| :LichSuSuaDiem | entity – thực thể | Models/LichSuSuaDiem.cs – bảng LichSuSuaDiem |

**Luồng thông điệp:**

- **1.** Giảng viên → :ChiTietBangDiemView: Mở bảng điểm lớp mình dạy (menu "Bảng điểm" → chọn lớp)
- **2.** :ChiTietBangDiemView → :BangDiemController: ChiTiet(id) [GET]
- **3.** :BangDiemController → :LopHP: Find(id)
- **4.** :LopHP ⇢ :BangDiemController *(trả về)*: lhp
- **5.** :BangDiemController → :Khoa: MaKhoaTruongKhoa: Where(MaTruongKhoa = MaGV)
- **6.** :Khoa ⇢ :BangDiemController *(trả về)*: maKhoa / null
- **alt** [lhp = null]
  - **7.** :BangDiemController ⇢ :ChiTietBangDiemView *(trả về)*: HttpNotFound() – 404
  - **8.** :ChiTietBangDiemView ⇢ Giảng viên *(trả về)*: Hiển thị trang lỗi
- **else** [lhp.MaGV ≠ MaGV đăng nhập và khoa của môn ≠ maKhoa]
  - **9.** :BangDiemController ⇢ :ChiTietBangDiemView *(trả về)*: HTTP 403
  - **10.** :ChiTietBangDiemView ⇢ Giảng viên *(trả về)*: Hiển thị "Bạn không có quyền xem bảng điểm lớp này"
- **else** [GV dạy lớp hoặc Trưởng khoa của môn]
  - **11.** :BangDiemController → :ChiTietLopHP: Điểm của lớp: Where(MaLHP = id)
  - **12.** :ChiTietLopHP ⇢ :BangDiemController *(trả về)*: dsDiem
  - **13.** :BangDiemController tự gọi: BangDiemHelper.ThongKe(): tỷ lệ đạt, phổ điểm, cấm thi
  - **14.** :BangDiemController ⇢ :ChiTietBangDiemView *(trả về)*: View(model) + CoTheGuiDuyet (bảng điểm "Đang nhập")
  - **15.** :ChiTietBangDiemView ⇢ Giảng viên *(trả về)*: Hiển thị bảng điểm, thống kê, nút "Gửi duyệt"
- **16.** Giảng viên → :ChiTietBangDiemView: Nhấn "Gửi duyệt"
- **17.** :ChiTietBangDiemView tự gọi: confirm("Gửi bảng điểm cho Trưởng khoa duyệt? …")
- **18.** :ChiTietBangDiemView ⇢ Giảng viên *(trả về)*: Hiển thị hộp thoại xác nhận
- **alt** [Giảng viên chọn "Hủy"]
  - **19.** Giảng viên → :ChiTietBangDiemView: Nhấn "Hủy"
  - **20.** :ChiTietBangDiemView ⇢ Giảng viên *(trả về)*: Đóng hộp thoại, không gửi yêu cầu
- **else** [Giảng viên chọn "OK"]
  - **21.** Giảng viên → :ChiTietBangDiemView: Nhấn "OK"
  - **22.** :ChiTietBangDiemView → :BangDiemController: GuiDuyet(id) [POST]
  - **23.** :BangDiemController → :LopHP: Find(id)
  - **24.** :LopHP ⇢ :BangDiemController *(trả về)*: lhp
  - **alt** [lhp.MaGV ≠ MaGV đăng nhập hoặc bảng điểm ≠ "Đang nhập"]
    - **25.** :BangDiemController ⇢ :ChiTietBangDiemView *(trả về)*: Redirect(ChiTiet) + TempData["Error"]
    - **26.** :ChiTietBangDiemView ⇢ Giảng viên *(trả về)*: Hiển thị "Chỉ GV dạy lớp mới được gửi duyệt"
  - **else** [được gửi]
    - **27.** :BangDiemController → :ChiTietLopHP: Điểm của lớp: Where(MaLHP = id)
    - **28.** :ChiTietLopHP ⇢ :BangDiemController *(trả về)*: dsDiem
    - **29.** :BangDiemController tự gọi: DienDiemThiCamThi(): SV cấm thi → điểm thi 0
    - **30.** :BangDiemController tự gọi: KiemTraGuiDuyet(lhp, dsDiem)
    - **alt** [lớp chưa có SV hoặc còn SV thiếu điểm]
      - **31.** :BangDiemController ⇢ :ChiTietBangDiemView *(trả về)*: Redirect(ChiTiet) + "Chưa gửi duyệt được: …"
      - **32.** :ChiTietBangDiemView ⇢ Giảng viên *(trả về)*: Hiển thị danh sách SV còn thiếu điểm
    - **else** [đủ điều kiện]
      - **opt** [có SV bị cấm thi]
        - **33.** :BangDiemController → :LichSuSuaDiem: GhiSuaDiem(): "Cấm thi – điểm thi 0"
        - **34.** :LichSuSuaDiem ⇢ :BangDiemController *(trả về)*: OK
      - **35.** :BangDiemController tự gọi: TrangThaiBangDiem = "Chờ duyệt"; NgayGui = Now; GhiNhatKy(GuiDuyet)
      - **36.** :BangDiemController → :LopHP: SaveChanges()
      - **37.** :LopHP ⇢ :BangDiemController *(trả về)*: OK
      - **38.** :BangDiemController ⇢ :ChiTietBangDiemView *(trả về)*: Redirect(ChiTiet) + "Đã gửi bảng điểm cho Trưởng khoa duyệt"
      - **39.** :ChiTietBangDiemView ⇢ Giảng viên *(trả về)*: Hiển thị bảng điểm trạng thái "Chờ duyệt"

**Ghi chú:**

- Tiền điều kiện: đăng nhập với quyền Giảng viên. Action GuiDuyet có [YeuCauQuyen(GiangVien)] và kiểm tra CoTheNhapDiem: chỉ giảng viên dạy lớp, khi bảng điểm đang "Đang nhập".
- Trạng thái bảng điểm: Đang nhập → Chờ duyệt. Sau khi gửi, giảng viên không sửa được điểm cho tới khi bị trả lại.
- Điều kiện gửi (BangDiemHelper.KiemTraGuiDuyet): lớp có sinh viên, mọi sinh viên không bị cấm thi đã đủ điểm TX1, TX2, Thi.
- Sinh viên vắng quá tỷ lệ quy định (QuyCheHelper.BiCamThi) được tự ghi điểm thi 0 và ghi LichSuSuaDiem với lý do "Cấm thi"; nếu không gửi được thì các thay đổi này không được lưu.
- Quyền xem trang bảng điểm (PhanQuyenHelper.CoTheXemLop): Phòng Đào tạo, Lãnh đạo, giảng viên dạy lớp, Trưởng khoa của khoa quản lý môn (khoa làm Trưởng khoa tra lại trong bảng Khoa ở mỗi request). Quyền gửi duyệt (CoTheNhapDiem): giảng viên dạy lớp và bảng điểm "Đang nhập". Cả hai được ghi thành điều kiện của khối alt, không vẽ thành controller tự gọi.
- Mỗi thao tác đổi trạng thái đều ghi một dòng NhatKyHeThong (GhiNhatKy) và được lưu cùng lần SaveChanges() với thao tác chính; các dòng này hiện ở mục "Quá trình" của trang bảng điểm.

---

## 26 Duyệt, trả lại bảng điểm

**Controller / action:** `BangDiemController.ChiTiet [GET], Duyet [POST], TraLai [POST]`. **So với bộ cũ:** Thêm mới: Trưởng khoa duyệt (→ Đã duyệt) hoặc trả lại (→ Đang nhập) bảng điểm.

**Sửa ở lần rà soát này:** Bỏ 3 tự gọi CoTheXemLop / CoTheDuyet → tra MaKhoaTruongKhoa ở ChiTiet, Duyet, TraLai; guard [khoa của môn ≠ maKhoa hoặc bảng điểm ≠ "Chờ duyệt"]; cờ CoTheDuyet, CoTheTraLai ghi trên View(...).

**Mã nguồn:** `BangDiemController.ChiTiet(id) [GET]`; `BangDiemController.Duyet(id) [POST]`; `BangDiemController.TraLai(id, lyDo) [POST]`; `PhanQuyenHelper.CoTheXemLop, PhanQuyenHelper.CoTheDuyet`

**Đối tượng tham gia:**

| Lifeline | Loại | Tương ứng trong mã nguồn |
|---|---|---|
| Trưởng khoa | tác nhân | – |
| :ChiTietBangDiemView | boundary – giao diện | Views/BangDiem/ChiTiet.cshtml |
| :BangDiemController | control – điều khiển | Controllers/BangDiemController.cs |
| :Khoa | entity – thực thể | Models/Khoa.cs – bảng Khoa |
| :LopHP | entity – thực thể | Models/LopHP.cs – bảng LopHP |
| :ChiTietLopHP | entity – thực thể | Models/ChiTietLopHP.cs – bảng ChiTietLopHP |

**Luồng thông điệp:**

- **1.** Trưởng khoa → :ChiTietBangDiemView: Mở bảng điểm chờ duyệt (Tổng quan khoa → chọn lớp)
- **2.** :ChiTietBangDiemView → :BangDiemController: ChiTiet(id) [GET]
- **3.** :BangDiemController → :LopHP: Find(id)
- **4.** :LopHP ⇢ :BangDiemController *(trả về)*: lhp
- **5.** :BangDiemController → :Khoa: MaKhoaTruongKhoa: Where(MaTruongKhoa = MaGV)
- **6.** :Khoa ⇢ :BangDiemController *(trả về)*: maKhoa
- **alt** [khoa của môn ≠ maKhoa và lhp.MaGV ≠ MaGV]
  - **7.** :BangDiemController ⇢ :ChiTietBangDiemView *(trả về)*: HTTP 403
  - **8.** :ChiTietBangDiemView ⇢ Trưởng khoa *(trả về)*: Hiển thị trang lỗi 403
- **else** [được xem]
  - **9.** :BangDiemController → :ChiTietLopHP: Điểm của lớp: Where(MaLHP = id)
  - **10.** :ChiTietLopHP ⇢ :BangDiemController *(trả về)*: dsDiem
  - **11.** :BangDiemController tự gọi: ThongKe(): tỷ lệ đạt, phổ điểm, cấm thi
  - **12.** :BangDiemController ⇢ :ChiTietBangDiemView *(trả về)*: View(model) + CoTheDuyet, CoTheTraLai (khoa của môn = maKhoa, "Chờ duyệt")
  - **13.** :ChiTietBangDiemView ⇢ Trưởng khoa *(trả về)*: Hiển thị bảng điểm, thống kê, nút "Duyệt" / "Trả lại"
- **alt** [Trưởng khoa chọn "Duyệt"]
  - **14.** Trưởng khoa → :ChiTietBangDiemView: Nhấn "Duyệt", xác nhận "OK"
  - **15.** :ChiTietBangDiemView → :BangDiemController: Duyet(id) [POST]
  - **16.** :BangDiemController → :LopHP: Find(id)
  - **17.** :LopHP ⇢ :BangDiemController *(trả về)*: lhp
  - **18.** :BangDiemController → :Khoa: MaKhoaTruongKhoa: Where(MaTruongKhoa = MaGV)
  - **19.** :Khoa ⇢ :BangDiemController *(trả về)*: maKhoa
  - **alt** [khoa của môn ≠ maKhoa hoặc bảng điểm ≠ "Chờ duyệt"]
    - **20.** :BangDiemController ⇢ :ChiTietBangDiemView *(trả về)*: Redirect(ChiTiet) + "Chỉ Trưởng khoa quản lý môn học mới được duyệt…"
    - **21.** :ChiTietBangDiemView ⇢ Trưởng khoa *(trả về)*: Hiển thị thông báo lỗi
  - **else** [được duyệt]
    - **22.** :BangDiemController tự gọi: TrangThaiBangDiem = "Đã duyệt"; NgayDuyet, NguoiDuyet; GhiNhatKy(DuyetBangDiem)
    - **23.** :BangDiemController → :LopHP: SaveChanges()
    - **24.** :LopHP ⇢ :BangDiemController *(trả về)*: OK
    - **25.** :BangDiemController ⇢ :ChiTietBangDiemView *(trả về)*: Redirect(ChiTiet) + "Đã duyệt, chuyển Phòng Đào tạo công bố"
    - **26.** :ChiTietBangDiemView ⇢ Trưởng khoa *(trả về)*: Hiển thị bảng điểm trạng thái "Đã duyệt"
- **else** [Trưởng khoa chọn "Trả lại"]
  - **27.** Trưởng khoa → :ChiTietBangDiemView: Nhấn "Trả lại"
  - **28.** :ChiTietBangDiemView tự gọi: Mở hộp thoại nhập lý do (#modalTraLai)
  - **29.** :ChiTietBangDiemView ⇢ Trưởng khoa *(trả về)*: Hiển thị hộp thoại
  - **30.** Trưởng khoa → :ChiTietBangDiemView: Nhập lý do; nhấn "Trả lại"
  - **31.** :ChiTietBangDiemView → :BangDiemController: TraLai(id, lyDo) [POST]
  - **32.** :BangDiemController → :LopHP: Find(id)
  - **33.** :LopHP ⇢ :BangDiemController *(trả về)*: lhp
  - **34.** :BangDiemController → :Khoa: MaKhoaTruongKhoa: Where(MaTruongKhoa = MaGV)
  - **35.** :Khoa ⇢ :BangDiemController *(trả về)*: maKhoa
  - **alt** [khoa của môn ≠ maKhoa hoặc bảng điểm ≠ "Chờ duyệt"]
    - **36.** :BangDiemController ⇢ :ChiTietBangDiemView *(trả về)*: Redirect(ChiTiet) + "Bạn không thể trả lại bảng điểm ở trạng thái hiện tại"
    - **37.** :ChiTietBangDiemView ⇢ Trưởng khoa *(trả về)*: Hiển thị thông báo lỗi
  - **else** [lý do dưới 5 hoặc trên 450 ký tự]
    - **38.** :BangDiemController ⇢ :ChiTietBangDiemView *(trả về)*: Redirect(ChiTiet) + "Vui lòng ghi lý do trả lại…"
    - **39.** :ChiTietBangDiemView ⇢ Trưởng khoa *(trả về)*: Hiển thị thông báo lỗi
  - **else** [hợp lệ]
    - **40.** :BangDiemController tự gọi: TrangThaiBangDiem = "Đang nhập"; LyDoTraLai = "Trưởng khoa: …"; GhiNhatKy(TraLaiBangDiem)
    - **41.** :BangDiemController → :LopHP: SaveChanges()
    - **42.** :LopHP ⇢ :BangDiemController *(trả về)*: OK
    - **43.** :BangDiemController ⇢ :ChiTietBangDiemView *(trả về)*: Redirect(ChiTiet) + "Đã trả lại bảng điểm cho giảng viên"
    - **44.** :ChiTietBangDiemView ⇢ Trưởng khoa *(trả về)*: Hiển thị bảng điểm "Đang nhập" kèm lý do trả lại

**Ghi chú:**

- Tiền điều kiện: đăng nhập với quyền Giảng viên và là Trưởng khoa của khoa quản lý môn học (PhanQuyenHelper.CoTheDuyet: Khoa.MaTruongKhoa = MaGV, KhoaCuaLop(lhp) = khoa đó, bảng điểm "Chờ duyệt").
- Duyệt: Chờ duyệt → Đã duyệt (chuyển Phòng Đào tạo công bố). Trả lại: → Đang nhập, kèm lý do cho giảng viên.
- Nút "Duyệt" có hộp thoại xác nhận (confirm); chọn "Hủy" thì không gửi yêu cầu. Nút "Trả lại" mở hộp thoại nhập lý do (#modalTraLai), lý do bắt buộc 5–450 ký tự.
- Trả lại lưu LyDoTraLai = "Trưởng khoa: <lý do>"; giảng viên thấy lý do, sửa điểm rồi gửi duyệt lại. Phòng Đào tạo cũng trả lại được bảng điểm "Đã duyệt" qua cùng action TraLai.
- Khoa của môn = lhp.Monhoc.MaKhoa (PhanQuyenHelper.KhoaCuaLop); maKhoa = khoa mà giảng viên đăng nhập làm Trưởng khoa, tra lại trong bảng Khoa ở mỗi request (BaseController.MaKhoaTruongKhoa), không lấy từ Session. Các điều kiện CoTheXemLop / CoTheDuyet được ghi thành điều kiện của khối alt, không vẽ thành controller tự gọi.
- Mỗi thao tác đổi trạng thái đều ghi một dòng NhatKyHeThong (GhiNhatKy) và được lưu cùng lần SaveChanges() với thao tác chính; các dòng này hiện ở mục "Quá trình" của trang bảng điểm.

---

## 27 Công bố bảng điểm

**Controller / action:** `BangDiemController.ChiTiet [GET], CongBo [POST], CongBoNhieu [POST]`. **So với bộ cũ:** Thêm mới: Phòng Đào tạo công bố bảng điểm đã duyệt (→ Đã công bố), thay cho khóa lớp.

**Sửa ở lần rà soát này:** Bỏ tự gọi tính CoTheCongBo → cờ ghi trên View(...) (bảng điểm "Đã duyệt").

**Mã nguồn:** `BangDiemController.ChiTiet(id) [GET]`; `BangDiemController.CongBo(id) [POST]`; `BangDiemController.ThucHienCongBo(lhp)`; `BangDiemController.CongBoNhieu(dsMaLHP) [POST]`

**Đối tượng tham gia:**

| Lifeline | Loại | Tương ứng trong mã nguồn |
|---|---|---|
| Cán bộ Phòng Đào tạo | tác nhân | – |
| :ChiTietBangDiemView | boundary – giao diện | Views/BangDiem/ChiTiet.cshtml |
| :BangDiemController | control – điều khiển | Controllers/BangDiemController.cs |
| :LopHP | entity – thực thể | Models/LopHP.cs – bảng LopHP |
| :ChiTietLopHP | entity – thực thể | Models/ChiTietLopHP.cs – bảng ChiTietLopHP |

**Luồng thông điệp:**

- **1.** Cán bộ Phòng Đào tạo → :ChiTietBangDiemView: Mở bảng điểm "Đã duyệt" (menu "Duyệt & công bố điểm" → chọn lớp)
- **2.** :ChiTietBangDiemView → :BangDiemController: ChiTiet(id) [GET]
- **3.** :BangDiemController → :LopHP: Find(id)
- **4.** :LopHP ⇢ :BangDiemController *(trả về)*: lhp
- **5.** :BangDiemController → :ChiTietLopHP: Điểm của lớp: Where(MaLHP = id)
- **6.** :ChiTietLopHP ⇢ :BangDiemController *(trả về)*: dsDiem
- **7.** :BangDiemController tự gọi: ThongKe(): tỷ lệ đạt, phổ điểm, cấm thi
- **8.** :BangDiemController ⇢ :ChiTietBangDiemView *(trả về)*: View(model) + CoTheCongBo (bảng điểm "Đã duyệt")
- **9.** :ChiTietBangDiemView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị bảng điểm, quá trình duyệt, nút "Công bố"
- **10.** Cán bộ Phòng Đào tạo → :ChiTietBangDiemView: Nhấn "Công bố"
- **11.** :ChiTietBangDiemView tự gọi: confirm("Công bố bảng điểm? Sinh viên sẽ xem được điểm …")
- **12.** :ChiTietBangDiemView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị hộp thoại xác nhận
- **alt** [chọn "Hủy"]
  - **13.** Cán bộ Phòng Đào tạo → :ChiTietBangDiemView: Nhấn "Hủy"
  - **14.** :ChiTietBangDiemView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Đóng hộp thoại, không gửi yêu cầu
- **else** [chọn "OK"]
  - **15.** Cán bộ Phòng Đào tạo → :ChiTietBangDiemView: Nhấn "OK"
  - **16.** :ChiTietBangDiemView → :BangDiemController: CongBo(id) [POST]
  - **17.** :BangDiemController → :LopHP: Find(id)
  - **18.** :LopHP ⇢ :BangDiemController *(trả về)*: lhp
  - **alt** [lhp = null]
    - **19.** :BangDiemController ⇢ :ChiTietBangDiemView *(trả về)*: HttpNotFound() – 404
    - **20.** :ChiTietBangDiemView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị trang lỗi
  - **else** [bảng điểm chưa "Đã duyệt"]
    - **21.** :BangDiemController ⇢ :ChiTietBangDiemView *(trả về)*: Redirect(ChiTiet) + TempData["Error"]
    - **22.** :ChiTietBangDiemView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị "Chỉ công bố được bảng điểm đã duyệt"
  - **else** [đã duyệt]
    - **23.** :BangDiemController tự gọi: ThucHienCongBo(): "Đã công bố", TrangThai = "Đã khóa", NgayCongBo; GhiNhatKy
    - **24.** :BangDiemController → :LopHP: SaveChanges()
    - **25.** :LopHP ⇢ :BangDiemController *(trả về)*: OK
    - **26.** :BangDiemController ⇢ :ChiTietBangDiemView *(trả về)*: Redirect(ChiTiet) + "Đã công bố, sinh viên đã xem được điểm"
    - **27.** :ChiTietBangDiemView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị bảng điểm trạng thái "Đã công bố"

**Ghi chú:**

- Tiền điều kiện: đăng nhập với quyền Phòng Đào tạo (action CongBo có [YeuCauQuyen(PhongDaoTao)]; quyền khác → HTTP 403).
- Công bố: Đã duyệt → Đã công bố; lớp chuyển "Đã khóa" (khóa điểm); sinh viên xem được điểm, bắt đầu tính hạn phúc khảo.
- ThucHienCongBo ghi NgayCongBo, NguoiCongBo, xóa LyDoTraLai và ghi NhatKyHeThong (CongBoBangDiem).
- Công bố nhiều lớp một lần: BangDiemController.CongBoNhieu(dsMaLHP) ở trang danh sách bảng điểm (lọc "Đã duyệt"), gọi ThucHienCongBo cho từng lớp rồi SaveChanges() một lần.
- Phòng Đào tạo cũng có thể trả lại bảng điểm "Đã duyệt" cho giảng viên (action TraLai, luồng như biểu đồ 26).

---

## 28 Mở lại bảng điểm

**Controller / action:** `BangDiemController.ChiTiet [GET], MoLai [POST]`. **So với bộ cũ:** Thêm mới: Phòng Đào tạo mở lại bảng điểm đã công bố (→ Đang nhập) kèm lý do.

**Sửa ở lần rà soát này:** Bỏ tự gọi CoTheMoLai và tự gọi kiểm tra trạng thái → guard [bảng điểm ≠ "Đã công bố" hoặc lý do dưới 5 / trên 450 ký tự]; cờ CoTheMoLai ghi trên View(...).

**Mã nguồn:** `BangDiemController.ChiTiet(id) [GET]`; `BangDiemController.MoLai(id, lyDo) [POST]`

**Đối tượng tham gia:**

| Lifeline | Loại | Tương ứng trong mã nguồn |
|---|---|---|
| Cán bộ Phòng Đào tạo | tác nhân | – |
| :ChiTietBangDiemView | boundary – giao diện | Views/BangDiem/ChiTiet.cshtml |
| :BangDiemController | control – điều khiển | Controllers/BangDiemController.cs |
| :LopHP | entity – thực thể | Models/LopHP.cs – bảng LopHP |
| :ChiTietLopHP | entity – thực thể | Models/ChiTietLopHP.cs – bảng ChiTietLopHP |

**Luồng thông điệp:**

- **1.** Cán bộ Phòng Đào tạo → :ChiTietBangDiemView: Mở bảng điểm lớp đã công bố
- **2.** :ChiTietBangDiemView → :BangDiemController: ChiTiet(id) [GET]
- **3.** :BangDiemController → :LopHP: Find(id)
- **4.** :LopHP ⇢ :BangDiemController *(trả về)*: lhp
- **5.** :BangDiemController → :ChiTietLopHP: Điểm của lớp: Where(MaLHP = id)
- **6.** :ChiTietLopHP ⇢ :BangDiemController *(trả về)*: dsDiem
- **7.** :BangDiemController ⇢ :ChiTietBangDiemView *(trả về)*: View(model) + CoTheMoLai (bảng điểm "Đã công bố")
- **8.** :ChiTietBangDiemView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị bảng điểm và nút "Mở lại"
- **9.** Cán bộ Phòng Đào tạo → :ChiTietBangDiemView: Nhấn "Mở lại"
- **10.** :ChiTietBangDiemView tự gọi: Mở hộp thoại nhập lý do (#modalMoLai)
- **11.** :ChiTietBangDiemView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị hộp thoại
- **12.** Cán bộ Phòng Đào tạo → :ChiTietBangDiemView: Nhập lý do; nhấn "Mở lại"
- **13.** :ChiTietBangDiemView → :BangDiemController: MoLai(id, lyDo) [POST]
- **14.** :BangDiemController → :LopHP: Find(id)
- **15.** :LopHP ⇢ :BangDiemController *(trả về)*: lhp
- **alt** [lhp = null]
  - **16.** :BangDiemController ⇢ :ChiTietBangDiemView *(trả về)*: HttpNotFound() – 404
  - **17.** :ChiTietBangDiemView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị trang lỗi
- **else** [bảng điểm ≠ "Đã công bố" hoặc lý do dưới 5 / trên 450 ký tự]
  - **18.** :BangDiemController ⇢ :ChiTietBangDiemView *(trả về)*: Redirect(ChiTiet) + TempData["Error"]
  - **19.** :ChiTietBangDiemView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị thông báo lỗi
- **else** [hợp lệ]
  - **20.** :BangDiemController tự gọi: TrangThaiBangDiem = "Đang nhập"; TrangThai = "Mở đăng ký"; xóa ngày duyệt, công bố; GhiNhatKy(MoLaiBangDiem)
  - **21.** :BangDiemController → :LopHP: SaveChanges()
  - **22.** :LopHP ⇢ :BangDiemController *(trả về)*: OK
  - **23.** :BangDiemController ⇢ :ChiTietBangDiemView *(trả về)*: Redirect(ChiTiet) + "Đã mở lại, GV sửa xong cần gửi duyệt lại"
  - **24.** :ChiTietBangDiemView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị bảng điểm trạng thái "Đang nhập"

**Ghi chú:**

- Tiền điều kiện: đăng nhập với quyền Phòng Đào tạo (action MoLai có [YeuCauQuyen(PhongDaoTao)]). Chức năng này thay cho nút khóa / mở khóa lớp thủ công của phiên bản trước.
- Mở lại: Đã công bố → Đang nhập; sinh viên tạm không xem được điểm lớp này.
- MoLai đặt LopHP.TrangThai = "Mở đăng ký", xóa NgayDuyet / NguoiDuyet / NgayCongBo / NguoiCongBo, lưu LyDoTraLai = "Phòng Đào tạo mở lại: <lý do>" và ghi NhatKyHeThong (MoLaiBangDiem).
- Giảng viên sửa điểm xong phải gửi duyệt lại từ đầu (biểu đồ 25 → 26 → 27).

---

## 29 Gửi đơn phúc khảo

**Controller / action:** `CongSinhVienController.PhucKhao [GET], GuiPhucKhao [POST]`. **So với bộ cũ:** Thêm mới: sinh viên gửi đơn phúc khảo trong thời hạn.

**Mã nguồn:** `CongSinhVienController.PhucKhao() [GET]`; `CongSinhVienController.GuiPhucKhao(maLHP, lyDo) [POST]`; `QuyCheHelper.ConHanPhucKhao, QuyCheHelper.BiCamThi`

**Đối tượng tham gia:**

| Lifeline | Loại | Tương ứng trong mã nguồn |
|---|---|---|
| Sinh viên | tác nhân | – |
| :PhucKhaoSVView | boundary – giao diện | Views/CongSinhVien/PhucKhao.cshtml |
| :CongSinhVienController | control – điều khiển | Controllers/CongSinhVienController.cs |
| :Sinhvien | entity – thực thể | Models/Sinhvien.cs – bảng Sinhvien |
| :ChiTietLopHP | entity – thực thể | Models/ChiTietLopHP.cs – bảng ChiTietLopHP |
| :PhucKhao | entity – thực thể | Models/PhucKhao.cs – bảng PhucKhao |

**Luồng thông điệp:**

- **1.** Sinh viên → :PhucKhaoSVView: Chọn menu "Phúc khảo"
- **2.** :PhucKhaoSVView → :CongSinhVienController: PhucKhao() [GET]
- **3.** :CongSinhVienController → :Sinhvien: Find(MaSV trong Session)
- **4.** :Sinhvien ⇢ :CongSinhVienController *(trả về)*: sv
- **5.** :CongSinhVienController → :PhucKhao: Đơn đã gửi của SV: Where(MaSV)
- **6.** :PhucKhao ⇢ :CongSinhVienController *(trả về)*: dsDon
- **7.** :CongSinhVienController → :ChiTietLopHP: Học phần đã công bố của SV
- **8.** :ChiTietLopHP ⇢ :CongSinhVienController *(trả về)*: dsDiem
- **9.** :CongSinhVienController tự gọi: Lọc học phần được gửi: còn hạn, không cấm thi, chưa có đơn
- **10.** :CongSinhVienController ⇢ :PhucKhaoSVView *(trả về)*: View(dsDon) + DuocGui
- **11.** :PhucKhaoSVView ⇢ Sinh viên *(trả về)*: Hiển thị đơn đã gửi và form gửi đơn
- **12.** Sinh viên → :PhucKhaoSVView: Chọn học phần, nhập lý do; nhấn "Gửi"
- **13.** :PhucKhaoSVView tự gọi: confirm("Gửi đơn phúc khảo? …")
- **14.** :PhucKhaoSVView ⇢ Sinh viên *(trả về)*: Hiển thị hộp thoại xác nhận
- **alt** [chọn "Hủy"]
  - **15.** Sinh viên → :PhucKhaoSVView: Nhấn "Hủy"
  - **16.** :PhucKhaoSVView ⇢ Sinh viên *(trả về)*: Đóng hộp thoại, không gửi yêu cầu
- **else** [chọn "OK"]
  - **17.** Sinh viên → :PhucKhaoSVView: Nhấn "OK"
  - **18.** :PhucKhaoSVView → :CongSinhVienController: GuiPhucKhao(maLHP, lyDo) [POST]
  - **19.** :CongSinhVienController → :ChiTietLopHP: Find(maLHP, MaSV) kèm LopHP
  - **20.** :ChiTietLopHP ⇢ :CongSinhVienController *(trả về)*: ct, lop
  - **21.** :CongSinhVienController → :PhucKhao: Any(đơn còn hiệu lực của học phần)
  - **22.** :PhucKhao ⇢ :CongSinhVienController *(trả về)*: true / false
  - **alt** [lý do dưới 10 hoặc trên 500 ký tự]
    - **23.** :CongSinhVienController ⇢ :PhucKhaoSVView *(trả về)*: Redirect(PhucKhao) + TempData["Error"]
    - **24.** :PhucKhaoSVView ⇢ Sinh viên *(trả về)*: Hiển thị "Vui lòng nêu lý do phúc khảo"
  - **else** [không học lớp, hết hạn, bị cấm thi hoặc đã gửi đơn]
    - **25.** :CongSinhVienController ⇢ :PhucKhaoSVView *(trả về)*: Redirect(PhucKhao) + TempData["Error"]
    - **26.** :PhucKhaoSVView ⇢ Sinh viên *(trả về)*: Hiển thị lý do không gửi được
  - **else** [hợp lệ]
    - **27.** :CongSinhVienController tự gọi: GhiNhatKy(GuiPhucKhao)
    - **28.** :CongSinhVienController → :PhucKhao: Add(đơn "Chờ tiếp nhận", DiemThiCu); SaveChanges()
    - **29.** :PhucKhao ⇢ :CongSinhVienController *(trả về)*: OK
    - **30.** :CongSinhVienController ⇢ :PhucKhaoSVView *(trả về)*: Redirect(PhucKhao) + "Đã gửi đơn phúc khảo"
    - **31.** :PhucKhaoSVView ⇢ Sinh viên *(trả về)*: Hiển thị đơn mới trạng thái "Chờ tiếp nhận"

**Ghi chú:**

- Tiền điều kiện: đăng nhập với quyền Sinh viên ([YeuCauQuyen(SinhVien)] trên CongSinhVienController; tài khoản phải gắn MaSV). Mã sinh viên lấy từ Session, không nhận từ form, nên SV chỉ gửi được đơn của chính mình.
- Học phần được gửi phúc khảo: bảng điểm "Đã công bố", còn trong hạn QuyCheHelper.SoNgayPhucKhao ngày kể từ NgayCongBo, sinh viên không bị cấm thi và chưa có đơn còn hiệu lực (đơn bị từ chối thì được gửi lại).
- Đơn mới có trạng thái "Chờ tiếp nhận" và lưu điểm thi hiện tại (DiemThiCu); ghi NhatKyHeThong (GuiPhucKhao).
- Không tìm thấy hồ sơ sinh viên của tài khoản → chuyển về HeThong/DangXuat.

---

## 30 Tiếp nhận đơn phúc khảo

**Controller / action:** `PhucKhaoController.Index [GET], ChuyenGV [POST], TuChoi [POST]`. **So với bộ cũ:** Thêm mới: Phòng Đào tạo chuyển đơn phúc khảo cho giảng viên hoặc từ chối.

**Mã nguồn:** `PhucKhaoController.Index(trangThai) [GET]`; `PhucKhaoController.ChuyenGV(id, ghiChu) [POST]`; `PhucKhaoController.TuChoi(id, lyDo) [POST]`

**Đối tượng tham gia:**

| Lifeline | Loại | Tương ứng trong mã nguồn |
|---|---|---|
| Cán bộ Phòng Đào tạo | tác nhân | – |
| :PhucKhaoView | boundary – giao diện | Views/PhucKhao/Index.cshtml |
| :PhucKhaoController | control – điều khiển | Controllers/PhucKhaoController.cs |
| :PhucKhao | entity – thực thể | Models/PhucKhao.cs – bảng PhucKhao |
| :LopHP | entity – thực thể | Models/LopHP.cs – bảng LopHP |

**Luồng thông điệp:**

- **1.** Cán bộ Phòng Đào tạo → :PhucKhaoView: Chọn menu "Phúc khảo"
- **2.** :PhucKhaoView → :PhucKhaoController: Index(trangThai) [GET]
- **3.** :PhucKhaoController → :PhucKhao: Đơn "Chờ tiếp nhận" kèm SV, lớp, môn, điểm
- **4.** :PhucKhao ⇢ :PhucKhaoController *(trả về)*: ds
- **5.** :PhucKhaoController ⇢ :PhucKhaoView *(trả về)*: View(ds)
- **6.** :PhucKhaoView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị danh sách đơn chờ tiếp nhận
- **alt** [chọn "Chuyển GV"]
  - **7.** Cán bộ Phòng Đào tạo → :PhucKhaoView: Nhấn "Chuyển GV", xác nhận "OK"
  - **8.** :PhucKhaoView → :PhucKhaoController: ChuyenGV(id) [POST]
  - **9.** :PhucKhaoController → :PhucKhao: Find(id)
  - **10.** :PhucKhao ⇢ :PhucKhaoController *(trả về)*: pk
  - **11.** :PhucKhaoController → :LopHP: Find(pk.MaLHP)
  - **12.** :LopHP ⇢ :PhucKhaoController *(trả về)*: lhp
  - **alt** [đơn đã được xử lý]
    - **13.** :PhucKhaoController ⇢ :PhucKhaoView *(trả về)*: Redirect(Index) + TempData["Error"]
    - **14.** :PhucKhaoView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị "Đơn … đã được xử lý"
  - **else** [lớp chưa có giảng viên phụ trách]
    - **15.** :PhucKhaoController ⇢ :PhucKhaoView *(trả về)*: Redirect(Index) + TempData["Error"]
    - **16.** :PhucKhaoView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị "Chưa chuyển được đơn"
  - **else** [hợp lệ]
    - **17.** :PhucKhaoController tự gọi: TrangThai = "Đã chuyển GV"; NgayChuyenGV; GhiNhatKy(ChuyenPhucKhao)
    - **18.** :PhucKhaoController → :PhucKhao: SaveChanges()
    - **19.** :PhucKhao ⇢ :PhucKhaoController *(trả về)*: OK
    - **20.** :PhucKhaoController ⇢ :PhucKhaoView *(trả về)*: Redirect(Index) + "Đã chuyển đơn cho giảng viên …"
    - **21.** :PhucKhaoView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị danh sách đã cập nhật
- **else** [chọn "Từ chối"]
  - **22.** Cán bộ Phòng Đào tạo → :PhucKhaoView: Nhấn "Từ chối"
  - **23.** :PhucKhaoView tự gọi: Mở hộp thoại nhập lý do (#modalTuChoi)
  - **24.** :PhucKhaoView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị hộp thoại
  - **25.** Cán bộ Phòng Đào tạo → :PhucKhaoView: Nhập lý do; nhấn "Từ chối"
  - **26.** :PhucKhaoView → :PhucKhaoController: TuChoi(id, lyDo) [POST]
  - **27.** :PhucKhaoController → :PhucKhao: Find(id)
  - **28.** :PhucKhao ⇢ :PhucKhaoController *(trả về)*: pk
  - **alt** [đơn đã có kết quả hoặc lý do không hợp lệ]
    - **29.** :PhucKhaoController ⇢ :PhucKhaoView *(trả về)*: Redirect(Index) + TempData["Error"]
    - **30.** :PhucKhaoView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị thông báo lỗi
  - **else** [hợp lệ]
    - **31.** :PhucKhaoController tự gọi: TrangThai = "Từ chối"; GhiChu = lý do; GhiNhatKy(TuChoiPhucKhao)
    - **32.** :PhucKhaoController → :PhucKhao: SaveChanges()
    - **33.** :PhucKhao ⇢ :PhucKhaoController *(trả về)*: OK
    - **34.** :PhucKhaoController ⇢ :PhucKhaoView *(trả về)*: Redirect(Index) + "Đã từ chối đơn …"
    - **35.** :PhucKhaoView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị danh sách đã cập nhật

**Ghi chú:**

- Tiền điều kiện: đăng nhập với quyền Phòng Đào tạo (ChuyenGV, TuChoi có [YeuCauQuyen(PhongDaoTao)]).
- Chuyển GV: Chờ tiếp nhận → Đã chuyển GV. Từ chối: Chờ tiếp nhận / Đã chuyển GV → Từ chối (bắt buộc lý do).
- Nút "Chuyển GV" có hộp thoại xác nhận; nút "Từ chối" mở hộp thoại nhập lý do (#modalTuChoi), lý do 5–450 ký tự được ghi vào GhiChu để sinh viên đọc.
- Sau khi chuyển, đơn hiện trong danh sách phúc khảo của giảng viên dạy lớp (biểu đồ 31).
- Không tìm thấy đơn → HTTP 404. Mỗi thao tác ghi NhatKyHeThong (ChuyenPhucKhao / TuChoiPhucKhao).

---

## 31 Chấm phúc khảo

**Controller / action:** `PhucKhaoController.Index [GET], ChamLai [POST]`. **So với bộ cũ:** Thêm mới: giảng viên chấm phúc khảo, cập nhật điểm thi và ghi lịch sử sửa điểm.

**Mã nguồn:** `PhucKhaoController.Index() [GET]`; `PhucKhaoController.ChamLai(id, diemThiMoi, ghiChu) [POST]`; `DiemHelper.CapNhatTongKet, NhatKyHelper.GhiSuaDiem`

**Đối tượng tham gia:**

| Lifeline | Loại | Tương ứng trong mã nguồn |
|---|---|---|
| Giảng viên | tác nhân | – |
| :PhucKhaoView | boundary – giao diện | Views/PhucKhao/Index.cshtml |
| :PhucKhaoController | control – điều khiển | Controllers/PhucKhaoController.cs |
| :PhucKhao | entity – thực thể | Models/PhucKhao.cs – bảng PhucKhao |
| :LopHP | entity – thực thể | Models/LopHP.cs – bảng LopHP |
| :ChiTietLopHP | entity – thực thể | Models/ChiTietLopHP.cs – bảng ChiTietLopHP |
| :LichSuSuaDiem | entity – thực thể | Models/LichSuSuaDiem.cs – bảng LichSuSuaDiem |

**Luồng thông điệp:**

- **1.** Giảng viên → :PhucKhaoView: Chọn menu "Phúc khảo"
- **2.** :PhucKhaoView → :PhucKhaoController: Index() [GET]
- **3.** :PhucKhaoController → :PhucKhao: Đơn "Đã chuyển GV" của lớp mình dạy
- **4.** :PhucKhao ⇢ :PhucKhaoController *(trả về)*: ds
- **5.** :PhucKhaoController ⇢ :PhucKhaoView *(trả về)*: View(ds)
- **6.** :PhucKhaoView ⇢ Giảng viên *(trả về)*: Hiển thị đơn cần chấm lại
- **7.** Giảng viên → :PhucKhaoView: Nhấn "Nhập kết quả" ở một đơn
- **8.** :PhucKhaoView tự gọi: Mở hộp thoại (#modalChamLai) kèm điểm thi cũ
- **9.** :PhucKhaoView ⇢ Giảng viên *(trả về)*: Hiển thị hộp thoại
- **10.** Giảng viên → :PhucKhaoView: Nhập điểm thi mới, ghi chú; nhấn "Lưu kết quả", xác nhận "OK"
- **11.** :PhucKhaoView → :PhucKhaoController: ChamLai(id, diemThiMoi, ghiChu) [POST]
- **12.** :PhucKhaoController → :PhucKhao: Find(id)
- **13.** :PhucKhao ⇢ :PhucKhaoController *(trả về)*: pk
- **14.** :PhucKhaoController → :LopHP: Find(pk.MaLHP)
- **15.** :LopHP ⇢ :PhucKhaoController *(trả về)*: lhp
- **alt** [lhp.MaGV ≠ MaGV]
  - **16.** :PhucKhaoController ⇢ :PhucKhaoView *(trả về)*: HTTP 403
  - **17.** :PhucKhaoView ⇢ Giảng viên *(trả về)*: Hiển thị "Bạn không dạy lớp học phần này"
- **else** [đơn không ở "Đã chuyển GV" hoặc điểm ngoài 0–10]
  - **18.** :PhucKhaoController ⇢ :PhucKhaoView *(trả về)*: Redirect(Index) + TempData["Error"]
  - **19.** :PhucKhaoView ⇢ Giảng viên *(trả về)*: Hiển thị thông báo lỗi
- **else** [hợp lệ]
  - **20.** :PhucKhaoController → :ChiTietLopHP: Find(MaLHP, MaSV)
  - **21.** :ChiTietLopHP ⇢ :PhucKhaoController *(trả về)*: ct
  - **22.** :PhucKhaoController tự gọi: ct.DiemThi = điểm mới; DiemHelper.CapNhatTongKet()
  - **23.** :PhucKhaoController → :LichSuSuaDiem: GhiSuaDiem(): "Thi: cũ → mới; Tổng kết: …"
  - **24.** :LichSuSuaDiem ⇢ :PhucKhaoController *(trả về)*: OK
  - **25.** :PhucKhaoController tự gọi: pk: DiemThiCu, DiemThiMoi, "Đã có kết quả"; GhiNhatKy(ChamPhucKhao)
  - **26.** :PhucKhaoController → :PhucKhao: SaveChanges()
  - **27.** :PhucKhao ⇢ :PhucKhaoController *(trả về)*: OK
  - **28.** :PhucKhaoController ⇢ :PhucKhaoView *(trả về)*: Redirect(Index) + "Điểm thi … → …"
  - **29.** :PhucKhaoView ⇢ Giảng viên *(trả về)*: Hiển thị kết quả phúc khảo

**Ghi chú:**

- Tiền điều kiện: đăng nhập với quyền Giảng viên ([YeuCauQuyen(GiangVien)] trên action ChamLai). Giảng viên chỉ thấy và chấm đơn đã được chuyển về lớp mình dạy (LopHP.MaGV = MaGV).
- Đây là trường hợp duy nhất được sửa điểm khi bảng điểm đã công bố; mọi thay đổi đều ghi lịch sử sửa điểm.
- Điểm tổng kết được tính lại theo tỷ lệ của môn (DiemHelper.CapNhatTongKet). Đơn chuyển "Đã có kết quả", lưu DiemThiCu / DiemThiMoi, NgayXuLy, NguoiXuLy; sinh viên xem kết quả ở trang Phúc khảo.
- Điểm nhập chấp nhận dấu phẩy hoặc dấu chấm, phải từ 0 đến 10 (làm tròn 2 chữ số). Không tìm thấy điểm của sinh viên trong lớp → báo lỗi, không lưu.
- LichSuSuaDiem ghi lý do "Phúc khảo (đơn #id)"; NhatKyHeThong ghi ChamPhucKhao.

---

## 32 Xem kết quả học tập

**Controller / action:** `CongSinhVienController.KetQua [GET]`. **So với bộ cũ:** Thêm mới: sinh viên xem kết quả học tập, điểm tích lũy, cảnh báo học vụ.

**Sửa ở lần rà soát này:** Chỉ sửa ghi chú: nêu đủ 4 điều kiện cảnh báo học vụ (QuyCheHelper).

**Mã nguồn:** `CongSinhVienController.KetQua() [GET]`; `HoSoHelper.TaoHoSo`; `KetQuaHocTapHelper.Tinh`

**Đối tượng tham gia:**

| Lifeline | Loại | Tương ứng trong mã nguồn |
|---|---|---|
| Sinh viên | tác nhân | – |
| :HoSoHocTapView | boundary – giao diện | Views/Shared/HoSoHocTap.cshtml |
| :CongSinhVienController | control – điều khiển | Controllers/CongSinhVienController.cs |
| :Sinhvien | entity – thực thể | Models/Sinhvien.cs – bảng Sinhvien |
| :LopHanhChinh | entity – thực thể | Models/LopHanhChinh.cs – bảng LopHanhChinh |
| :ChiTietLopHP | entity – thực thể | Models/ChiTietLopHP.cs – bảng ChiTietLopHP |

**Luồng thông điệp:**

- **1.** Sinh viên → :HoSoHocTapView: Chọn menu "Kết quả học tập"
- **2.** :HoSoHocTapView → :CongSinhVienController: KetQua() [GET]
- **3.** :CongSinhVienController → :Sinhvien: Find(MaSV trong Session)
- **4.** :Sinhvien ⇢ :CongSinhVienController *(trả về)*: sv
- **alt** [sv = null]
  - **5.** :CongSinhVienController ⇢ :HoSoHocTapView *(trả về)*: Redirect(HeThong/DangXuat)
  - **6.** :HoSoHocTapView ⇢ Sinh viên *(trả về)*: Đăng xuất, về trang đăng nhập
- **else** [tìm thấy]
  - **7.** :CongSinhVienController → :LopHanhChinh: Lớp hành chính, khoa, cố vấn của SV
  - **8.** :LopHanhChinh ⇢ :CongSinhVienController *(trả về)*: lop, khoa, coVan
  - **9.** :CongSinhVienController → :ChiTietLopHP: Điểm các học phần "Đã công bố" của SV
  - **10.** :ChiTietLopHP ⇢ :CongSinhVienController *(trả về)*: dsDiem
  - **11.** :CongSinhVienController tự gọi: KetQuaHocTapHelper.Tinh(): TB học kỳ, TB tích lũy, tín chỉ, học phần nợ, cảnh báo
  - **12.** :CongSinhVienController ⇢ :HoSoHocTapView *(trả về)*: View("HoSoHocTap", hoSo)
  - **13.** :HoSoHocTapView ⇢ Sinh viên *(trả về)*: Hiển thị điểm theo học kỳ, điểm TB, học phần nợ, cảnh báo

**Ghi chú:**

- Tiền điều kiện: đăng nhập với quyền Sinh viên ([YeuCauQuyen(SinhVien)]). Chỉ tính các bảng điểm "Đã công bố": bảng điểm đang nhập, chờ duyệt hoặc đã duyệt chưa hiện với sinh viên.
- KetQuaHocTapHelper: học phần học nhiều lần lấy lần có điểm cao nhất; điểm TB tích lũy hệ 4 tính trên mọi học phần đã có kết quả; xếp loại theo QuyCheHelper.XepLoai.
- Cảnh báo học vụ (KetQuaHocTapHelper.XetCanhBao, xét theo từng học kỳ) khi có một trong các điều kiện: số tín chỉ không đạt trong học kỳ vượt 50% số tín chỉ đăng ký; tổng số tín chỉ nợ đọng vượt 24; điểm TB học kỳ hệ 4 dưới 0,8 (học kỳ đầu) hoặc 1,0; điểm TB tích lũy hệ 4 dưới 1,2 / 1,4 / 1,6 / 1,8 với sinh viên năm thứ 1 / 2 / 3 / từ năm thứ 4 (QuyCheHelper).
- Cùng view HoSoHocTap được dùng khi cố vấn học tập xem hồ sơ một sinh viên (biểu đồ 33).

---

## 33 Theo dõi lớp cố vấn

**Controller / action:** `CoVanController.Index [GET], Lop [GET]`. **So với bộ cũ:** Thêm mới: cố vấn học tập theo dõi kết quả sinh viên lớp mình.

**Sửa ở lần rà soát này:** Sửa luồng: alt [không cố vấn lớp nào] / [đúng 1 lớp] Redirect / [nhiều lớp] tác nhân chọn lớp rồi mới gọi Lop(id); kiểm tra cố vấn thành guard [lop.MaGVCoVan ≠ MaGV] → 403; tab lọc nằm trong nhánh hợp lệ.

**Mã nguồn:** `CoVanController.Index() [GET]`; `CoVanController.Lop(id, loc) [GET]`; `HoSoHelper.TaoChiTietLop`; `KetQuaHocTapHelper.TinhNhieu`

**Đối tượng tham gia:**

| Lifeline | Loại | Tương ứng trong mã nguồn |
|---|---|---|
| Cố vấn học tập | tác nhân | – |
| :LopCoVanView | boundary – giao diện | Views/CoVan/Index.cshtml, Views/Shared/ChiTietLop.cshtml |
| :CoVanController | control – điều khiển | Controllers/CoVanController.cs |
| :LopHanhChinh | entity – thực thể | Models/LopHanhChinh.cs – bảng LopHanhChinh |
| :Sinhvien | entity – thực thể | Models/Sinhvien.cs – bảng Sinhvien |
| :ChiTietLopHP | entity – thực thể | Models/ChiTietLopHP.cs – bảng ChiTietLopHP |

**Luồng thông điệp:**

- **1.** Cố vấn học tập → :LopCoVanView: Chọn menu "Lớp cố vấn"
- **2.** :LopCoVanView → :CoVanController: Index() [GET]
- **3.** :CoVanController → :LopHanhChinh: Lớp có MaGVCoVan = MaGV
- **4.** :LopHanhChinh ⇢ :CoVanController *(trả về)*: dsLop
- **alt** [không cố vấn lớp nào]
  - **5.** :CoVanController ⇢ :LopCoVanView *(trả về)*: Redirect(LopHP/Index) + TempData["Error"]
  - **6.** :LopCoVanView ⇢ Cố vấn học tập *(trả về)*: Hiển thị "Bạn chưa được phân công làm cố vấn"
- **else** [cố vấn ít nhất 1 lớp]
  - **alt** [cố vấn đúng 1 lớp]
    - **7.** :CoVanController ⇢ :LopCoVanView *(trả về)*: Redirect(Lop, id của lớp đó)
  - **else** [cố vấn nhiều lớp]
    - **8.** :CoVanController ⇢ :LopCoVanView *(trả về)*: View(dsLop)
    - **9.** :LopCoVanView ⇢ Cố vấn học tập *(trả về)*: Hiển thị danh sách lớp cố vấn
    - **10.** Cố vấn học tập → :LopCoVanView: Chọn một lớp
  - **11.** :LopCoVanView → :CoVanController: Lop(id, loc) [GET]
  - **12.** :CoVanController → :LopHanhChinh: Find(id)
  - **13.** :LopHanhChinh ⇢ :CoVanController *(trả về)*: lop
  - **alt** [lop.MaGVCoVan ≠ MaGV]
    - **14.** :CoVanController ⇢ :LopCoVanView *(trả về)*: HTTP 403
    - **15.** :LopCoVanView ⇢ Cố vấn học tập *(trả về)*: Hiển thị "Bạn không phải cố vấn của lớp này"
  - **else** [đúng cố vấn]
    - **16.** :CoVanController → :Sinhvien: Sinh viên của lớp: Where(MaLop = id)
    - **17.** :Sinhvien ⇢ :CoVanController *(trả về)*: dsSV
    - **18.** :CoVanController → :ChiTietLopHP: Điểm đã công bố của các SV (một truy vấn)
    - **19.** :ChiTietLopHP ⇢ :CoVanController *(trả về)*: dsDiem
    - **20.** :CoVanController tự gọi: TinhNhieu(): TB tích lũy, học phần nợ, cảnh báo
    - **21.** :CoVanController ⇢ :LopCoVanView *(trả về)*: View("ChiTietLop", model)
    - **22.** :LopCoVanView ⇢ Cố vấn học tập *(trả về)*: Hiển thị DS SV, số SV nợ môn, số SV bị cảnh báo
    - **opt** [chọn tab "Có học phần nợ" hoặc "Bị cảnh báo"]
      - **23.** Cố vấn học tập → :LopCoVanView: Chọn tab lọc
      - **24.** :LopCoVanView → :CoVanController: Lop(id, loc = "no" | "canhbao") [GET]
      - **25.** :CoVanController → :LopHanhChinh: Find(id); MaGVCoVan = MaGV như trên
      - **26.** :LopHanhChinh ⇢ :CoVanController *(trả về)*: lop
      - **27.** :CoVanController → :Sinhvien: Sinh viên của lớp
      - **28.** :Sinhvien ⇢ :CoVanController *(trả về)*: dsSV
      - **29.** :CoVanController → :ChiTietLopHP: Điểm đã công bố của các SV
      - **30.** :ChiTietLopHP ⇢ :CoVanController *(trả về)*: dsDiem
      - **31.** :CoVanController tự gọi: TinhNhieu(); chỉ giữ SV theo loc
      - **32.** :CoVanController ⇢ :LopCoVanView *(trả về)*: View("ChiTietLop", danh sách đã lọc)
      - **33.** :LopCoVanView ⇢ Cố vấn học tập *(trả về)*: Hiển thị sinh viên cần theo dõi

**Ghi chú:**

- Tiền điều kiện: đăng nhập với quyền Giảng viên ([YeuCauQuyen(GiangVien)] trên CoVanController) và là cố vấn của lớp hành chính (LopHanhChinh.MaGVCoVan = MaGV), kiểm tra lại ở mọi action; không phải → HTTP 403.
- Index(): cố vấn đúng một lớp → chuyển thẳng tới Lop(id); nhiều lớp → hiển thị danh sách để chọn.
- Bộ lọc loc: "" = tất cả, "no" = có học phần nợ, "canhbao" = bị cảnh báo học vụ. Xuất Excel: CoVan.XuatExcel(id). Xem hồ sơ một sinh viên: CoVan.SinhVien(id) → view HoSoHocTap (như biểu đồ 32).
- Kết quả chỉ tính các bảng điểm "Đã công bố".

---

## 34 DS SV không đạt, cấm thi

**Controller / action:** `BaoCaoController.KhongDat [GET], XuatKhongDat [GET]`. **So với bộ cũ:** Thêm mới: danh sách sinh viên không đạt, cấm thi theo phạm vi của vai trò; xuất Excel.

**Sửa ở lần rà soát này:** Bỏ tự gọi "giới hạn phạm vi" → phạm vi theo vai trò ghi trong thông điệp TruyVan(boLoc) tới :ChiTietLopHP.

**Mã nguồn:** `BaoCaoController.KhongDat(boLoc) [GET]`; `BaoCaoController.XuatKhongDat(boLoc) [GET]`; `BaoCaoController.TruyVan, LayDanhSachKhongDat`; `QuyCheHelper.DanhGia`

**Đối tượng tham gia:**

| Lifeline | Loại | Tương ứng trong mã nguồn |
|---|---|---|
| Phòng Đào tạo / Lãnh đạo / Giảng viên | tác nhân | – |
| :KhongDatView | boundary – giao diện | Views/BaoCao/KhongDat.cshtml |
| :BaoCaoController | control – điều khiển | Controllers/BaoCaoController.cs |
| :Khoa | entity – thực thể | Models/Khoa.cs – bảng Khoa |
| :LopHanhChinh | entity – thực thể | Models/LopHanhChinh.cs – bảng LopHanhChinh |
| :ChiTietLopHP | entity – thực thể | Models/ChiTietLopHP.cs – bảng ChiTietLopHP |

**Luồng thông điệp:**

- **1.** Phòng Đào tạo / Lãnh đạo / Giảng viên → :KhongDatView: Chọn menu "SV không đạt / cấm thi"; chọn bộ lọc
- **2.** :KhongDatView → :BaoCaoController: KhongDat(boLoc) [GET]
- **opt** [người xem là Giảng viên]
  - **3.** :BaoCaoController → :Khoa: MaKhoaTruongKhoa: Where(MaTruongKhoa = MaGV)
  - **4.** :Khoa ⇢ :BaoCaoController *(trả về)*: khoaTK
  - **5.** :BaoCaoController → :LopHanhChinh: LopCoVan(MaGV)
  - **6.** :LopHanhChinh ⇢ :BaoCaoController *(trả về)*: dsLopCoVan
- **7.** :BaoCaoController → :ChiTietLopHP: TruyVan(boLoc): lượt học có vắng / điểm dưới ngưỡng, lọc năm học, kỳ, khoa, môn, lớp; [Giảng viên] chỉ lớp mình dạy, môn của khoaTK, SV lớp cố vấn
- **8.** :ChiTietLopHP ⇢ :BaoCaoController *(trả về)*: dsLuotHoc (kèm LopHP, Monhoc, Sinhvien)
- **9.** :BaoCaoController tự gọi: QuyCheHelper.DanhGia(): giữ lượt Cấm thi / Không đạt
- **10.** :BaoCaoController tự gọi: NapDuLieuBoLoc(): danh sách chọn theo phạm vi
- **11.** :BaoCaoController ⇢ :KhongDatView *(trả về)*: View(ds)
- **12.** :KhongDatView ⇢ Phòng Đào tạo / Lãnh đạo / Giảng viên *(trả về)*: Hiển thị danh sách SV không đạt / cấm thi
- **opt** [nhấn "Xuất Excel"]
  - **13.** Phòng Đào tạo / Lãnh đạo / Giảng viên → :KhongDatView: Nhấn "Xuất Excel"
  - **14.** :KhongDatView → :BaoCaoController: XuatKhongDat(boLoc) [GET]
  - **15.** :BaoCaoController → :ChiTietLopHP: Lấy lại danh sách theo bộ lọc
  - **16.** :ChiTietLopHP ⇢ :BaoCaoController *(trả về)*: ds
  - **17.** :BaoCaoController tự gọi: ExcelHelper.TaoFile()
  - **18.** :BaoCaoController ⇢ :KhongDatView *(trả về)*: File(DanhSachKhongDat_….xlsx)
  - **19.** :KhongDatView ⇢ Phòng Đào tạo / Lãnh đạo / Giảng viên *(trả về)*: Trình duyệt tải tệp Excel về máy

**Ghi chú:**

- Tiền điều kiện: đăng nhập với quyền Phòng Đào tạo, Lãnh đạo hoặc Giảng viên ([YeuCauQuyen(PhongDaoTao, LanhDao, GiangVien)] trên BaoCaoController).
- Phạm vi dữ liệu: Phòng Đào tạo, Lãnh đạo – toàn trường; giảng viên – lớp mình dạy, lớp thuộc khoa mình làm Trưởng khoa và sinh viên các lớp mình cố vấn.
- Bộ lọc BoLocBaoCao: năm học, học kỳ, khoa, môn, lớp học phần, lớp hành chính, loại (không đạt / cấm thi / cả hai), chỉ bảng điểm đã công bố.
- Đánh giá theo QuyCheHelper.DanhGia: cấm thi (vắng quá tỷ lệ quy định), không đạt (tổng kết < 4.0 hoặc điểm thi dưới ngưỡng nếu có cấu hình), đạt.

---

# PHẦN BỔ SUNG – CÁC CA SỬ DỤNG CÒN LẠI CỦA 6 TÁC NHÂN

Đổi mật khẩu bắt buộc (mọi người dùng), lịch học (Sinh viên), phổ điểm và tỷ lệ đạt (Lãnh đạo trường), quản lý tài khoản và bổ nhiệm Trưởng khoa (Quản trị hệ thống), gán cố vấn học tập (Phòng Đào tạo). Trưởng khoa và cố vấn học tập không phải quyền đăng nhập riêng: chúng là giảng viên được ghi vào Khoa.MaTruongKhoa (biểu đồ 40) hoặc LopHanhChinh.MaGVCoVan (biểu đồ 41).

---

## 35 Đổi mật khẩu

**Controller / action:** `HeThongController.DoiMatKhau [GET, POST]; bộ lọc YeuCauQuyenAttribute`. **So với bộ cũ:** Thêm mới: đổi mật khẩu; bộ lọc [YeuCauQuyen] buộc đổi mật khẩu được cấp trước khi dùng chức năng khác.

**Sửa ở lần rà soát này:** Thêm mới.

**Mã nguồn:** `HeThongController.DoiMatKhau() [GET]`; `HeThongController.DoiMatKhau(form) [POST]`; `YeuCauQuyenAttribute.OnAuthorization`; `Models/FormModels.cs – DoiMatKhauForm`; `MatKhauHelper.KiemTra, MatKhauHelper.BamMatKhau`

**Đối tượng tham gia:**

| Lifeline | Loại | Tương ứng trong mã nguồn |
|---|---|---|
| Người dùng | tác nhân | – |
| :DoiMatKhauView | boundary – giao diện | Views/HeThong/DoiMatKhau.cshtml |
| :YeuCauQuyenAttribute | control – điều khiển | Filters/YeuCauQuyenAttribute.cs – bộ lọc phân quyền |
| :HeThongController | control – điều khiển | Controllers/HeThongController.cs |
| :TaiKhoan | entity – thực thể | Models/Taikhoan.cs – bảng TaiKhoan |

**Luồng thông điệp:**

- **1.** Người dùng → :DoiMatKhauView: Đăng nhập bằng mật khẩu được cấp; được chuyển tới trang Đổi mật khẩu (biểu đồ 01)
- **2.** :DoiMatKhauView → :YeuCauQuyenAttribute: DoiMatKhau() [GET]
- **3.** :YeuCauQuyenAttribute → :HeThongController: [đã đăng nhập] DoiMatKhau()
- **4.** :HeThongController ⇢ :YeuCauQuyenAttribute *(trả về)*: View()
- **5.** :YeuCauQuyenAttribute ⇢ :DoiMatKhauView *(trả về)*: View()
- **6.** :DoiMatKhauView ⇢ Người dùng *(trả về)*: Hiển thị form và cảnh báo "Tài khoản đang dùng mật khẩu được cấp…"
- **opt** [chưa đổi mật khẩu mà mở chức năng khác]
  - **7.** Người dùng → :DoiMatKhauView: Chọn menu khác (VD: "Kết quả học tập")
  - **8.** :DoiMatKhauView → :YeuCauQuyenAttribute: CongSinhVien/KetQua() [GET]
  - **9.** :YeuCauQuyenAttribute ⇢ :DoiMatKhauView *(trả về)*: Redirect(HeThong/DoiMatKhau) (AJAX: HTTP 403)
  - **10.** :DoiMatKhauView ⇢ Người dùng *(trả về)*: Vẫn hiển thị form đổi mật khẩu
- **11.** Người dùng → :DoiMatKhauView: Nhập mật khẩu hiện tại, mật khẩu mới, xác nhận; nhấn "Cập nhật mật khẩu"
- **12.** :DoiMatKhauView → :YeuCauQuyenAttribute: DoiMatKhau(form) [POST]
- **13.** :YeuCauQuyenAttribute → :HeThongController: [đã đăng nhập] DoiMatKhau(form)
- **14.** :HeThongController tự gọi: Kiểm tra ModelState: đủ 3 ô, mật khẩu mới 6–100 ký tự, xác nhận khớp
- **15.** :HeThongController → :TaiKhoan: Find(MaTK trong Session)
- **16.** :TaiKhoan ⇢ :HeThongController *(trả về)*: tk
- **17.** :HeThongController tự gọi: MatKhauHelper.KiemTra(MatKhauCu, tk.MatKhau)
- **alt** [dữ liệu không hợp lệ, sai mật khẩu hiện tại hoặc mật khẩu mới trùng mật khẩu cũ]
  - **18.** :HeThongController ⇢ :YeuCauQuyenAttribute *(trả về)*: View() + ErrorMessage
  - **19.** :YeuCauQuyenAttribute ⇢ :DoiMatKhauView *(trả về)*: View() + ErrorMessage
  - **20.** :DoiMatKhauView ⇢ Người dùng *(trả về)*: Hiển thị thông báo lỗi
- **else** [hợp lệ]
  - **21.** :HeThongController tự gọi: GhiNhatKy(DoiMatKhau)
  - **22.** :HeThongController → :TaiKhoan: MatKhau = BamMatKhau(mới); PhaiDoiMatKhau = false; SaveChanges()
  - **23.** :TaiKhoan ⇢ :HeThongController *(trả về)*: OK
  - **24.** :HeThongController tự gọi: Session[PhaiDoiMatKhau] = false
  - **25.** :HeThongController ⇢ :YeuCauQuyenAttribute *(trả về)*: Redirect(TrangChu(quyen)) + "Đổi mật khẩu thành công."
  - **26.** :YeuCauQuyenAttribute ⇢ :DoiMatKhauView *(trả về)*: Redirect(TrangChu(quyen))
  - **27.** :DoiMatKhauView ⇢ Người dùng *(trả về)*: Hiển thị trang chủ theo vai trò và thông báo thành công

**Ghi chú:**

- Tiền điều kiện: đã đăng nhập (mọi quyền). Action DoiMatKhau gắn [YeuCauQuyen] không kèm quyền = chỉ yêu cầu đăng nhập. Khi Session PhaiDoiMatKhau = true, bộ lọc chặn mọi trang khác và chuyển về trang này.
- Mật khẩu mới được băm PBKDF2 (MatKhauHelper.BamMatKhau); đổi xong thì chuyển tới trang chủ theo vai trò.
- Bộ lọc [YeuCauQuyen] chạy trước mọi action có gắn nó, theo thứ tự: chưa đăng nhập (hoặc tài khoản GV / SV chưa gắn hồ sơ) → xóa Session, chuyển về trang Đăng nhập (AJAX: HTTP 401); Session PhaiDoiMatKhau = true và không phải trang Đổi mật khẩu → chuyển tới trang Đổi mật khẩu (AJAX: HTTP 403); sai quyền → HTTP 403. Biểu đồ này vẽ bộ lọc thành lifeline vì đó là nội dung chính của ca sử dụng; các biểu đồ khác ghi bộ lọc là tiền điều kiện.
- PhaiDoiMatKhau = true khi: tài khoản sinh viên mới cấp (mật khẩu ban đầu = mã SV – biểu đồ 03), Quản trị đặt lại mật khẩu (biểu đồ 39) hoặc tạo tài khoản có chọn "bắt buộc đổi mật khẩu" (biểu đồ 38).
- Người dùng cũng tự đổi mật khẩu được bất cứ lúc nào (cùng action, không hiện cảnh báo bắt buộc). Trang bắt buộc có thêm nút "Đăng xuất".
- Trong mã nguồn các bước kiểm tra dừng ngay ở lỗi đầu tiên (return sớm); biểu đồ gom kết quả kiểm tra vào một khối alt. Thông báo lỗi: "Mật khẩu mới phải có từ 6 đến 100 ký tự.", "Xác nhận mật khẩu mới không khớp.", "Mật khẩu cũ không chính xác.", "Mật khẩu mới phải khác mật khẩu hiện tại.". Đổi thành công ghi NhatKyHeThong (DoiMatKhau).

---

## 36 Xem lịch học

**Controller / action:** `CongSinhVienController.LichHoc [GET]`. **So với bộ cũ:** Thêm mới: sinh viên xem lịch học theo học kỳ.

**Sửa ở lần rà soát này:** Thêm mới.

**Mã nguồn:** `CongSinhVienController.LichHoc(namHoc, hocKi) [GET]`; `KetQuaHocTapHelper.LopTrongHocKy`; `HocKyHelper.HocKyHienTai`

**Đối tượng tham gia:**

| Lifeline | Loại | Tương ứng trong mã nguồn |
|---|---|---|
| Sinh viên | tác nhân | – |
| :LichHocView | boundary – giao diện | Views/CongSinhVien/LichHoc.cshtml |
| :CongSinhVienController | control – điều khiển | Controllers/CongSinhVienController.cs |
| :Sinhvien | entity – thực thể | Models/Sinhvien.cs – bảng Sinhvien |
| :ChiTietLopHP | entity – thực thể | Models/ChiTietLopHP.cs – bảng ChiTietLopHP |

**Luồng thông điệp:**

- **1.** Sinh viên → :LichHocView: Chọn menu "Lịch học"
- **2.** :LichHocView → :CongSinhVienController: LichHoc(namHoc, hocKi) [GET]
- **3.** :CongSinhVienController → :Sinhvien: Find(MaSV trong Session)
- **4.** :Sinhvien ⇢ :CongSinhVienController *(trả về)*: sv
- **alt** [sv = null]
  - **5.** :CongSinhVienController ⇢ :LichHocView *(trả về)*: Redirect(HeThong/DangXuat)
  - **6.** :LichHocView ⇢ Sinh viên *(trả về)*: Đăng xuất, về trang đăng nhập
- **else** [tìm thấy]
  - **7.** :CongSinhVienController → :ChiTietLopHP: Các học kỳ SV có lớp: Distinct(LopHP.NamHoc, HocKi)
  - **8.** :ChiTietLopHP ⇢ :CongSinhVienController *(trả về)*: dsHocKy (mới nhất trước)
  - **opt** [chưa chọn học kỳ]
    - **9.** :CongSinhVienController tự gọi: Chọn học kỳ hiện tại; SV không có lớp kỳ này → kỳ mới nhất có lớp
  - **10.** :CongSinhVienController → :ChiTietLopHP: LopTrongHocKy(MaSV, namHoc, hocKi): lớp kèm môn, giảng viên
  - **11.** :ChiTietLopHP ⇢ :CongSinhVienController *(trả về)*: dsLop
  - **12.** :CongSinhVienController tự gọi: Sắp xếp theo thứ, buổi
  - **13.** :CongSinhVienController ⇢ :LichHocView *(trả về)*: View(dsLop) + DSHocKy
  - **14.** :LichHocView ⇢ Sinh viên *(trả về)*: Hiển thị lịch học theo thứ, buổi và các học kỳ để chọn
  - **opt** [chọn học kỳ khác]
    - **15.** Sinh viên → :LichHocView: Chọn học kỳ
    - **16.** :LichHocView → :CongSinhVienController: LichHoc(namHoc, hocKi) [GET]
    - **17.** :CongSinhVienController → :ChiTietLopHP: LopTrongHocKy(MaSV, namHoc, hocKi)
    - **18.** :ChiTietLopHP ⇢ :CongSinhVienController *(trả về)*: dsLop
    - **19.** :CongSinhVienController ⇢ :LichHocView *(trả về)*: View(dsLop)
    - **20.** :LichHocView ⇢ Sinh viên *(trả về)*: Hiển thị lịch học của học kỳ đã chọn

**Ghi chú:**

- Tiền điều kiện: đăng nhập với quyền Sinh viên ([YeuCauQuyen(SinhVien)] trên CongSinhVienController; tài khoản phải gắn MaSV). Mã sinh viên lấy từ Session, không nhận từ yêu cầu, nên sinh viên chỉ xem được lịch của mình.
- Lịch học gồm mọi lớp học phần sinh viên có tên trong học kỳ, không phụ thuộc trạng thái bảng điểm (khác trang Kết quả học tập – biểu đồ 32 – chỉ tính bảng điểm đã công bố).
- Học kỳ mặc định: học kỳ hiện tại (theo ngày); nếu sinh viên không có lớp nào trong học kỳ hiện tại thì lấy học kỳ gần nhất có lớp. Các học kỳ có lớp hiện thành nút chọn, mới nhất trước.
- Không tìm thấy hồ sơ sinh viên của tài khoản → chuyển về HeThong/DangXuat.

---

## 37 Phổ điểm, tỷ lệ đạt

**Controller / action:** `BaoCaoController.PhoDiem [GET], XuatThongKe [GET]`. **So với bộ cũ:** Thêm mới: Lãnh đạo trường xem phổ điểm, tỷ lệ đạt theo môn / giảng viên / lớp; xuất Excel.

**Sửa ở lần rà soát này:** Thêm mới.

**Mã nguồn:** `BaoCaoController.PhoDiem(boLoc) [GET]`; `BaoCaoController.XuatThongKe(boLoc, nhom) [GET]`; `BaoCaoController.TruyVan, TaiLuotHoc, TinhPhoDiem`; `QuyCheHelper.DanhGia, QuyCheHelper.DiemChu`

**Đối tượng tham gia:**

| Lifeline | Loại | Tương ứng trong mã nguồn |
|---|---|---|
| Lãnh đạo trường | tác nhân | – |
| :PhoDiemView | boundary – giao diện | Views/BaoCao/PhoDiem.cshtml |
| :BaoCaoController | control – điều khiển | Controllers/BaoCaoController.cs |
| :ChiTietLopHP | entity – thực thể | Models/ChiTietLopHP.cs – bảng ChiTietLopHP |

**Luồng thông điệp:**

- **1.** Lãnh đạo trường → :PhoDiemView: Chọn menu "Phổ điểm & tỷ lệ đạt"; chọn năm học, học kỳ, khoa, môn…
- **2.** :PhoDiemView → :BaoCaoController: PhoDiem(boLoc) [GET]
- **3.** :BaoCaoController → :ChiTietLopHP: TruyVan(boLoc): lượt học theo bộ lọc, mặc định chỉ bảng điểm "Đã công bố"
- **4.** :ChiTietLopHP ⇢ :BaoCaoController *(trả về)*: dsLuotHoc (kèm LopHP, Monhoc, GiangVien, Sinhvien)
- **5.** :BaoCaoController tự gọi: QuyCheHelper.DanhGia(), DiemChu(); bỏ lượt "Chưa có điểm"
- **6.** :BaoCaoController tự gọi: TinhPhoDiem(): phổ điểm chữ, số đạt / không đạt / cấm thi; nhóm theo môn, GV, lớp
- **7.** :BaoCaoController tự gọi: NapDuLieuBoLoc(): danh sách chọn cho bộ lọc
- **8.** :BaoCaoController ⇢ :PhoDiemView *(trả về)*: View(model)
- **9.** :PhoDiemView ⇢ Lãnh đạo trường *(trả về)*: Hiển thị phổ điểm, tỷ lệ đạt, bảng Theo môn học / Theo giảng viên / Theo lớp học phần
- **opt** [nhấn "Xuất Excel" ở một bảng]
  - **10.** Lãnh đạo trường → :PhoDiemView: Chọn tab bảng; nhấn "Xuất Excel"
  - **11.** :PhoDiemView → :BaoCaoController: XuatThongKe(boLoc, nhom = "mon" | "gv" | "lop") [GET]
  - **12.** :BaoCaoController → :ChiTietLopHP: TruyVan(boLoc): lấy lại lượt học
  - **13.** :ChiTietLopHP ⇢ :BaoCaoController *(trả về)*: dsLuotHoc
  - **14.** :BaoCaoController tự gọi: TinhPhoDiem(); chọn bảng theo nhom; ExcelHelper.TaoFile()
  - **15.** :BaoCaoController ⇢ :PhoDiemView *(trả về)*: File(ThongKeKetQua_<nhom>.xlsx)
  - **16.** :PhoDiemView ⇢ Lãnh đạo trường *(trả về)*: Trình duyệt tải tệp Excel về máy

**Ghi chú:**

- Tiền điều kiện: đăng nhập với quyền Lãnh đạo trường ([YeuCauQuyen(PhongDaoTao, LanhDao, GiangVien)] trên BaoCaoController; quyền khác → HTTP 403). Lãnh đạo trường chỉ xem số liệu, không có thao tác sửa dữ liệu.
- Phòng Đào tạo dùng cùng chức năng với phạm vi toàn trường; giảng viên chỉ thấy số liệu các lớp mình dạy, môn của khoa mình làm Trưởng khoa và sinh viên lớp mình cố vấn (TruyVan – như biểu đồ 34).
- Bộ lọc BoLocBaoCao: năm học, học kỳ, khoa, môn, lớp học phần, lớp hành chính; PhamVi mặc định "congbo" = chỉ bảng điểm đã công bố, "tatca" = mọi trạng thái bảng điểm.
- Phổ điểm theo điểm chữ; tỷ lệ đạt và điểm trung bình chỉ tính lượt học đã có kết quả (bỏ "Chưa có điểm"), cấm thi được đếm riêng (QuyCheHelper.DanhGia).

---

## 38 Tạo tài khoản cán bộ

**Controller / action:** `TaiKhoanController.Index [GET], Them [POST]`. **So với bộ cũ:** Thêm mới: Quản trị hệ thống xem danh sách, tạo tài khoản Quản trị / Phòng Đào tạo / Lãnh đạo.

**Sửa ở lần rà soát này:** Thêm mới.

**Mã nguồn:** `TaiKhoanController.Index(quyen, trangThai, tuKhoa) [GET]`; `TaiKhoanController.Them(form) [POST]`; `Models/TacNhanViewModels.cs – TaiKhoanForm`; `MatKhauHelper.BamMatKhau (PBKDF2)`

**Đối tượng tham gia:**

| Lifeline | Loại | Tương ứng trong mã nguồn |
|---|---|---|
| Quản trị hệ thống | tác nhân | – |
| :TaiKhoanView | boundary – giao diện | Views/TaiKhoan/Index.cshtml |
| :TaiKhoanController | control – điều khiển | Controllers/TaiKhoanController.cs |
| :TaiKhoan | entity – thực thể | Models/Taikhoan.cs – bảng TaiKhoan |

**Luồng thông điệp:**

- **1.** Quản trị hệ thống → :TaiKhoanView: Chọn menu "Tài khoản"
- **2.** :TaiKhoanView → :TaiKhoanController: Index(quyen, trangThai, tuKhoa) [GET]
- **3.** :TaiKhoanController → :TaiKhoan: Lọc theo quyền (mặc định: tài khoản cán bộ), trạng thái, từ khóa
- **4.** :TaiKhoan ⇢ :TaiKhoanController *(trả về)*: ds (kèm mã GV / SV được gắn)
- **5.** :TaiKhoanController → :TaiKhoan: Đếm theo quyền, số tài khoản bị khóa
- **6.** :TaiKhoan ⇢ :TaiKhoanController *(trả về)*: ThongKe, SoTaiKhoanKhoa
- **7.** :TaiKhoanController ⇢ :TaiKhoanView *(trả về)*: View(ds)
- **8.** :TaiKhoanView ⇢ Quản trị hệ thống *(trả về)*: Hiển thị danh sách tài khoản và thống kê theo quyền
- **9.** Quản trị hệ thống → :TaiKhoanView: Nhấn "Tạo tài khoản"
- **10.** :TaiKhoanView tự gọi: Mở hộp thoại #modalThem
- **11.** :TaiKhoanView ⇢ Quản trị hệ thống *(trả về)*: Hiển thị form "Tạo tài khoản cán bộ"
- **12.** Quản trị hệ thống → :TaiKhoanView: Nhập tên đăng nhập, họ tên, chọn quyền, mật khẩu ban đầu; nhấn "Tạo tài khoản"
- **13.** :TaiKhoanView → :TaiKhoanController: Them(form) [POST]
- **14.** :TaiKhoanController → :TaiKhoan: Any(TenDangNhap = form.TenDangNhap)
- **15.** :TaiKhoan ⇢ :TaiKhoanController *(trả về)*: true / false
- **alt** [dữ liệu không hợp lệ]
  - **16.** :TaiKhoanController ⇢ :TaiKhoanView *(trả về)*: Redirect(Index) + TempData["Error"]
  - **17.** :TaiKhoanView ⇢ Quản trị hệ thống *(trả về)*: Hiển thị thông báo lỗi
- **else** [quyền là Giảng viên hoặc Sinh viên]
  - **18.** :TaiKhoanController ⇢ :TaiKhoanView *(trả về)*: Redirect(Index) + "Tài khoản giảng viên/sinh viên được tạo cùng hồ sơ…"
  - **19.** :TaiKhoanView ⇢ Quản trị hệ thống *(trả về)*: Hiển thị thông báo lỗi
- **else** [tên đăng nhập đã tồn tại]
  - **20.** :TaiKhoanController ⇢ :TaiKhoanView *(trả về)*: Redirect(Index) + "Tên đăng nhập … đã tồn tại"
  - **21.** :TaiKhoanView ⇢ Quản trị hệ thống *(trả về)*: Hiển thị thông báo lỗi
- **else** [hợp lệ]
  - **22.** :TaiKhoanController tự gọi: GhiNhatKy(TaoTaiKhoan)
  - **23.** :TaiKhoanController → :TaiKhoan: Add(tk: MatKhau PBKDF2, Quyen, HoatDong = true, PhaiDoiMatKhau); SaveChanges()
  - **24.** :TaiKhoan ⇢ :TaiKhoanController *(trả về)*: OK
  - **25.** :TaiKhoanController ⇢ :TaiKhoanView *(trả về)*: Redirect(Index, quyen) + "Đã tạo tài khoản … (quyền)"
  - **26.** :TaiKhoanView ⇢ Quản trị hệ thống *(trả về)*: Hiển thị danh sách có tài khoản mới

**Ghi chú:**

- Tiền điều kiện: người dùng đã đăng nhập với quyền Quản trị hệ thống. Mọi yêu cầu tới TaiKhoanController đều qua bộ lọc [YeuCauQuyen(Admin)]: chưa đăng nhập → chuyển về trang Đăng nhập; tài khoản còn phải đổi mật khẩu → chuyển tới trang Đổi mật khẩu (biểu đồ 35); quyền khác → HTTP 403.
- Chỉ tạo trực tiếp tài khoản Quản trị hệ thống, Phòng Đào tạo, Lãnh đạo trường; tài khoản giảng viên, sinh viên được tạo cùng hồ sơ.
- Trong mã nguồn các bước kiểm tra dừng ngay ở lỗi đầu tiên (return sớm); biểu đồ gom kết quả kiểm tra vào một khối alt. Ràng buộc TaiKhoanForm: tên đăng nhập 3–50 ký tự (chữ không dấu, số, . _ -), họ tên tối đa 100 ký tự, mật khẩu ban đầu 6–100 ký tự.
- Tài khoản giảng viên được tạo cùng hồ sơ giảng viên (biểu đồ 11); tài khoản sinh viên được tạo cùng hồ sơ sinh viên (biểu đồ 03) hoặc hàng loạt bằng nút tạo tài khoản cho sinh viên chưa có (TaoTaiKhoanSinhVien: tên đăng nhập = mật khẩu ban đầu = mã SV, bắt buộc đổi mật khẩu).
- Ô "bắt buộc đổi mật khẩu" mặc định được chọn → người dùng phải đổi mật khẩu ở lần đăng nhập đầu (biểu đồ 35). Tạo tài khoản ghi NhatKyHeThong (TaoTaiKhoan).
- Theo mô hình 6 tác nhân, Quản trị hệ thống chỉ quản lý tài khoản, khoa (biểu đồ 40) và nhật ký; hồ sơ sinh viên, giảng viên, môn học, lớp do Phòng Đào tạo quản lý (biểu đồ 02–21).

---

## 39 Khóa tài khoản, đặt lại mật khẩu

**Controller / action:** `TaiKhoanController.KhoaMo [POST], DatLaiMatKhau [POST]`. **So với bộ cũ:** Thêm mới: khóa / mở khóa tài khoản, đặt lại mật khẩu tạm.

**Sửa ở lần rà soát này:** Thêm mới.

**Mã nguồn:** `TaiKhoanController.KhoaMo(id, quyen) [POST]`; `TaiKhoanController.DatLaiMatKhau(id, quyen) [POST]`; `TaiKhoanController.SinhMatKhauTam`

**Đối tượng tham gia:**

| Lifeline | Loại | Tương ứng trong mã nguồn |
|---|---|---|
| Quản trị hệ thống | tác nhân | – |
| :TaiKhoanView | boundary – giao diện | Views/TaiKhoan/Index.cshtml |
| :TaiKhoanController | control – điều khiển | Controllers/TaiKhoanController.cs |
| :TaiKhoan | entity – thực thể | Models/Taikhoan.cs – bảng TaiKhoan |

**Luồng thông điệp:**

- **alt** [chọn khóa / mở khóa tài khoản]
  - **1.** Quản trị hệ thống → :TaiKhoanView: Nhấn "Khóa" / "Mở khóa" ở dòng tài khoản
  - **2.** :TaiKhoanView tự gọi: confirm("Khóa tài khoản …? Người dùng sẽ không đăng nhập được.")
  - **3.** :TaiKhoanView ⇢ Quản trị hệ thống *(trả về)*: Hiển thị hộp thoại xác nhận
  - **4.** Quản trị hệ thống → :TaiKhoanView: Nhấn "OK"
  - **5.** :TaiKhoanView → :TaiKhoanController: KhoaMo(id, quyen) [POST]
  - **6.** :TaiKhoanController → :TaiKhoan: Find(id)
  - **7.** :TaiKhoan ⇢ :TaiKhoanController *(trả về)*: tk
  - **8.** :TaiKhoanController → :TaiKhoan: [tk là Quản trị đang hoạt động] Count(Quản trị đang hoạt động)
  - **9.** :TaiKhoan ⇢ :TaiKhoanController *(trả về)*: soQuanTri
  - **alt** [tk = null]
    - **10.** :TaiKhoanController ⇢ :TaiKhoanView *(trả về)*: HttpNotFound() – 404
    - **11.** :TaiKhoanView ⇢ Quản trị hệ thống *(trả về)*: Hiển thị trang lỗi
  - **else** [tk là tài khoản đang đăng nhập]
    - **12.** :TaiKhoanController ⇢ :TaiKhoanView *(trả về)*: Redirect(Index) + "Không thể tự khóa tài khoản đang đăng nhập"
    - **13.** :TaiKhoanView ⇢ Quản trị hệ thống *(trả về)*: Hiển thị thông báo lỗi
  - **else** [khóa tài khoản Quản trị cuối cùng (soQuanTri ≤ 1)]
    - **14.** :TaiKhoanController ⇢ :TaiKhoanView *(trả về)*: Redirect(Index) + "Phải còn ít nhất một tài khoản quản trị đang hoạt động"
    - **15.** :TaiKhoanView ⇢ Quản trị hệ thống *(trả về)*: Hiển thị thông báo lỗi
  - **else** [hợp lệ]
    - **16.** :TaiKhoanController tự gọi: HoatDong = !HoatDong; GhiNhatKy(KhoaTaiKhoan / MoKhoaTaiKhoan)
    - **17.** :TaiKhoanController → :TaiKhoan: SaveChanges()
    - **18.** :TaiKhoan ⇢ :TaiKhoanController *(trả về)*: OK
    - **19.** :TaiKhoanController ⇢ :TaiKhoanView *(trả về)*: Redirect(Index) + "Đã khóa / Đã mở khóa tài khoản …"
    - **20.** :TaiKhoanView ⇢ Quản trị hệ thống *(trả về)*: Hiển thị trạng thái mới của tài khoản
- **else** [chọn đặt lại mật khẩu]
  - **21.** Quản trị hệ thống → :TaiKhoanView: Nhấn "Đặt lại mật khẩu" ở dòng tài khoản
  - **22.** :TaiKhoanView tự gọi: confirm("Đặt lại mật khẩu cho …? Hệ thống sẽ sinh một mật khẩu tạm.")
  - **23.** :TaiKhoanView ⇢ Quản trị hệ thống *(trả về)*: Hiển thị hộp thoại xác nhận
  - **24.** Quản trị hệ thống → :TaiKhoanView: Nhấn "OK"
  - **25.** :TaiKhoanView → :TaiKhoanController: DatLaiMatKhau(id, quyen) [POST]
  - **26.** :TaiKhoanController → :TaiKhoan: Find(id)
  - **27.** :TaiKhoan ⇢ :TaiKhoanController *(trả về)*: tk
  - **alt** [tk = null]
    - **28.** :TaiKhoanController ⇢ :TaiKhoanView *(trả về)*: HttpNotFound() – 404
    - **29.** :TaiKhoanView ⇢ Quản trị hệ thống *(trả về)*: Hiển thị trang lỗi
  - **else** [tìm thấy]
    - **30.** :TaiKhoanController tự gọi: SinhMatKhauTam(10); GhiNhatKy(DatLaiMatKhau)
    - **31.** :TaiKhoanController → :TaiKhoan: MatKhau = BamMatKhau(mật khẩu tạm); PhaiDoiMatKhau = true; SaveChanges()
    - **32.** :TaiKhoan ⇢ :TaiKhoanController *(trả về)*: OK
    - **33.** :TaiKhoanController ⇢ :TaiKhoanView *(trả về)*: Redirect(Index) + TempData["MatKhauTam"]
    - **34.** :TaiKhoanView ⇢ Quản trị hệ thống *(trả về)*: Hiển thị mật khẩu tạm (một lần) và nút "Sao chép"

**Ghi chú:**

- Tiền điều kiện: người dùng đã đăng nhập với quyền Quản trị hệ thống. Mọi yêu cầu tới TaiKhoanController đều qua bộ lọc [YeuCauQuyen(Admin)]: chưa đăng nhập → chuyển về trang Đăng nhập; tài khoản còn phải đổi mật khẩu → chuyển tới trang Đổi mật khẩu (biểu đồ 35); quyền khác → HTTP 403.
- Khóa: HoatDong = false, người dùng không đăng nhập được (biểu đồ 01). Đặt lại mật khẩu: sinh mật khẩu tạm, bắt buộc đổi ở lần đăng nhập sau (biểu đồ 35).
- Mỗi nút có hộp thoại xác nhận (data-confirm); chọn "Hủy" thì không gửi yêu cầu.
- Không thể tự khóa tài khoản đang đăng nhập; phải còn ít nhất một tài khoản Quản trị đang hoạt động (chỉ đếm khi khóa một tài khoản Quản trị đang hoạt động).
- Mật khẩu tạm gồm 10 ký tự ngẫu nhiên, chỉ hiển thị một lần trong khung riêng (không tự ẩn) để Quản trị sao chép gửi người dùng.
- Mỗi thao tác ghi NhatKyHeThong (KhoaTaiKhoan / MoKhoaTaiKhoan / DatLaiMatKhau). Trong mã nguồn các bước kiểm tra dừng ngay ở lỗi đầu tiên (return sớm); biểu đồ gom kết quả kiểm tra vào một khối alt.

---

## 40 Cập nhật khoa, bổ nhiệm Trưởng khoa

**Controller / action:** `KhoaController.Index [GET], Luu [POST]`. **So với bộ cũ:** Thêm mới: thêm / sửa khoa, bổ nhiệm Trưởng khoa (Khoa.MaTruongKhoa).

**Sửa ở lần rà soát này:** Thêm mới.

**Mã nguồn:** `KhoaController.Index() [GET]`; `KhoaController.Luu(form) [POST] – CheDo = Them / Sua`; `Models/TacNhanViewModels.cs – KhoaForm`

**Đối tượng tham gia:**

| Lifeline | Loại | Tương ứng trong mã nguồn |
|---|---|---|
| Quản trị hệ thống | tác nhân | – |
| :KhoaView | boundary – giao diện | Views/Khoa/Index.cshtml |
| :KhoaController | control – điều khiển | Controllers/KhoaController.cs |
| :Khoa | entity – thực thể | Models/Khoa.cs – bảng Khoa |
| :GiangVien | entity – thực thể | Models/GiangVien.cs – bảng GiangVien |

**Luồng thông điệp:**

- **1.** Quản trị hệ thống → :KhoaView: Chọn menu "Khoa"
- **2.** :KhoaView → :KhoaController: Index() [GET]
- **3.** :KhoaController → :Khoa: Khoa kèm Trưởng khoa, số giảng viên, môn học, lớp hành chính
- **4.** :Khoa ⇢ :KhoaController *(trả về)*: ds
- **5.** :KhoaController → :GiangVien: Danh sách giảng viên (để chọn Trưởng khoa)
- **6.** :GiangVien ⇢ :KhoaController *(trả về)*: DSGiangVien
- **7.** :KhoaController ⇢ :KhoaView *(trả về)*: View(ds)
- **8.** :KhoaView ⇢ Quản trị hệ thống *(trả về)*: Hiển thị danh sách khoa và Trưởng khoa
- **9.** Quản trị hệ thống → :KhoaView: Nhấn "Thêm khoa" hoặc "Sửa / bổ nhiệm Trưởng khoa"
- **10.** :KhoaView tự gọi: Mở hộp thoại #modalKhoa; lọc giảng viên theo khoa đang sửa
- **11.** :KhoaView ⇢ Quản trị hệ thống *(trả về)*: Hiển thị form khoa
- **12.** Quản trị hệ thống → :KhoaView: Nhập mã, tên khoa; chọn Trưởng khoa (có thể để trống); nhấn "Lưu"
- **13.** :KhoaView → :KhoaController: Luu(form) [POST]
- **14.** :KhoaController → :Khoa: Find(form.MaKhoa)
- **15.** :Khoa ⇢ :KhoaController *(trả về)*: khoa / null
- **16.** :KhoaController → :GiangVien: [có chọn Trưởng khoa] Find(maTruongKhoa)
- **17.** :GiangVien ⇢ :KhoaController *(trả về)*: gv / null
- **18.** :KhoaController → :Khoa: [có chọn] Any(MaTruongKhoa = maTruongKhoa, khoa khác)
- **19.** :Khoa ⇢ :KhoaController *(trả về)*: true / false
- **alt** [dữ liệu không hợp lệ hoặc thêm mới trùng mã khoa]
  - **20.** :KhoaController ⇢ :KhoaView *(trả về)*: Redirect(Index) + TempData["Error"]
  - **21.** :KhoaView ⇢ Quản trị hệ thống *(trả về)*: Hiển thị thông báo lỗi
- **else** [sửa nhưng không tìm thấy khoa]
  - **22.** :KhoaController ⇢ :KhoaView *(trả về)*: HttpNotFound() – 404
  - **23.** :KhoaView ⇢ Quản trị hệ thống *(trả về)*: Hiển thị trang lỗi
- **else** [gv = null, gv không thuộc khoa này hoặc đang là Trưởng khoa khoa khác]
  - **24.** :KhoaController ⇢ :KhoaView *(trả về)*: Redirect(Index) + "Trưởng khoa phải là giảng viên thuộc khoa này…"
  - **25.** :KhoaView ⇢ Quản trị hệ thống *(trả về)*: Hiển thị thông báo lỗi
- **else** [hợp lệ]
  - **26.** :KhoaController tự gọi: Gán TenKhoa, MaTruongKhoa; GhiNhatKy(CapNhatKhoa)
  - **27.** :KhoaController → :Khoa: [thêm mới] Add(khoa); SaveChanges()
  - **28.** :Khoa ⇢ :KhoaController *(trả về)*: OK
  - **29.** :KhoaController ⇢ :KhoaView *(trả về)*: Redirect(Index) + "Đã thêm / Đã cập nhật khoa …"
  - **30.** :KhoaView ⇢ Quản trị hệ thống *(trả về)*: Hiển thị danh sách khoa với Trưởng khoa mới

**Ghi chú:**

- Tiền điều kiện: người dùng đã đăng nhập với quyền Quản trị hệ thống. Mọi yêu cầu tới KhoaController đều qua bộ lọc [YeuCauQuyen(Admin)]: chưa đăng nhập → chuyển về trang Đăng nhập; tài khoản còn phải đổi mật khẩu → chuyển tới trang Đổi mật khẩu (biểu đồ 35); quyền khác → HTTP 403.
- Trưởng khoa không phải quyền riêng: bổ nhiệm = ghi Khoa.MaTruongKhoa = mã giảng viên của khoa.
- Trong mã nguồn các bước kiểm tra dừng ngay ở lỗi đầu tiên (return sớm); biểu đồ gom kết quả kiểm tra vào một khối alt.
- Trưởng khoa phải là giảng viên thuộc khoa (GiangVien.MaKhoa) và mỗi giảng viên chỉ làm Trưởng khoa một khoa; để trống = chưa bổ nhiệm. Đổi khoa của giảng viên đang là Trưởng khoa bị chặn ở biểu đồ 12.
- Giảng viên được bổ nhiệm có menu "Tổng quan khoa", "Phân công giảng dạy" từ lần đăng nhập sau (Session LaTruongKhoa – biểu đồ 01); quyền phân công giảng viên và duyệt bảng điểm (biểu đồ 24, 26) được kiểm tra lại trong bảng Khoa ở mỗi thao tác.
- Lưu khoa ghi NhatKyHeThong (CapNhatKhoa). Xóa khoa (KhoaController.Xoa) không vẽ trong biểu đồ này.

---

## 41 Cập nhật lớp hành chính, gán cố vấn

**Controller / action:** `LopHanhChinhController.Index [GET], Luu [POST]`. **So với bộ cũ:** Thêm mới: thêm / sửa lớp hành chính, gán cố vấn học tập (LopHanhChinh.MaGVCoVan).

**Sửa ở lần rà soát này:** Thêm mới.

**Mã nguồn:** `LopHanhChinhController.Index(maKhoa, khoaHoc) [GET]`; `LopHanhChinhController.Luu(form) [POST] – CheDo = Them / Sua`; `Models/TacNhanViewModels.cs – LopHanhChinhForm`

**Đối tượng tham gia:**

| Lifeline | Loại | Tương ứng trong mã nguồn |
|---|---|---|
| Cán bộ Phòng Đào tạo | tác nhân | – |
| :LopHanhChinhView | boundary – giao diện | Views/LopHanhChinh/Index.cshtml |
| :LopHanhChinhController | control – điều khiển | Controllers/LopHanhChinhController.cs |
| :LopHanhChinh | entity – thực thể | Models/LopHanhChinh.cs – bảng LopHanhChinh |
| :Khoa | entity – thực thể | Models/Khoa.cs – bảng Khoa |
| :GiangVien | entity – thực thể | Models/GiangVien.cs – bảng GiangVien |

**Luồng thông điệp:**

- **1.** Cán bộ Phòng Đào tạo → :LopHanhChinhView: Chọn menu "Lớp hành chính"
- **2.** :LopHanhChinhView → :LopHanhChinhController: Index(maKhoa, khoaHoc) [GET]
- **3.** :LopHanhChinhController → :LopHanhChinh: Lọc theo khoa, khóa học; kèm cố vấn, sĩ số
- **4.** :LopHanhChinh ⇢ :LopHanhChinhController *(trả về)*: ds
- **5.** :LopHanhChinhController → :Khoa: Danh sách khoa (bộ lọc, form)
- **6.** :Khoa ⇢ :LopHanhChinhController *(trả về)*: DSKhoa
- **7.** :LopHanhChinhController → :GiangVien: Danh sách giảng viên (để chọn cố vấn)
- **8.** :GiangVien ⇢ :LopHanhChinhController *(trả về)*: DSGiangVien
- **9.** :LopHanhChinhController ⇢ :LopHanhChinhView *(trả về)*: View(ds)
- **10.** :LopHanhChinhView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị danh sách lớp hành chính và cố vấn
- **11.** Cán bộ Phòng Đào tạo → :LopHanhChinhView: Nhấn "Thêm lớp" hoặc "Sửa / đổi cố vấn"
- **12.** :LopHanhChinhView tự gọi: Mở hộp thoại #modalLop
- **13.** :LopHanhChinhView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị form lớp hành chính
- **14.** Cán bộ Phòng Đào tạo → :LopHanhChinhView: Nhập mã, tên lớp, khoa, khóa, ngành; chọn cố vấn (có thể để trống); nhấn "Lưu"
- **15.** :LopHanhChinhView → :LopHanhChinhController: Luu(form) [POST]
- **16.** :LopHanhChinhController → :LopHanhChinh: Find(maLop)
- **17.** :LopHanhChinh ⇢ :LopHanhChinhController *(trả về)*: lop / null
- **18.** :LopHanhChinhController → :Khoa: Find(form.MaKhoa)
- **19.** :Khoa ⇢ :LopHanhChinhController *(trả về)*: khoa / null
- **20.** :LopHanhChinhController → :GiangVien: [có chọn cố vấn] Find(maCoVan)
- **21.** :GiangVien ⇢ :LopHanhChinhController *(trả về)*: gv / null
- **alt** [dữ liệu không hợp lệ, thêm mới trùng mã lớp hoặc khoa không hợp lệ]
  - **22.** :LopHanhChinhController ⇢ :LopHanhChinhView *(trả về)*: Redirect(Index) + TempData["Error"]
  - **23.** :LopHanhChinhView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị thông báo lỗi
- **else** [sửa nhưng không tìm thấy lớp]
  - **24.** :LopHanhChinhController ⇢ :LopHanhChinhView *(trả về)*: HttpNotFound() – 404
  - **25.** :LopHanhChinhView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị trang lỗi
- **else** [không tìm thấy giảng viên cố vấn]
  - **26.** :LopHanhChinhController ⇢ :LopHanhChinhView *(trả về)*: Redirect(Index) + "Không tìm thấy giảng viên …"
  - **27.** :LopHanhChinhView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị thông báo lỗi
- **else** [hợp lệ]
  - **28.** :LopHanhChinhController tự gọi: Gán TenLop, MaKhoa, KhoaHoc, NganhHoc, MaGVCoVan; GhiNhatKy(CapNhatLopHanhChinh)
  - **29.** :LopHanhChinhController → :LopHanhChinh: [thêm mới] Add(lop); SaveChanges()
  - **30.** :LopHanhChinh ⇢ :LopHanhChinhController *(trả về)*: OK
  - **31.** :LopHanhChinhController ⇢ :LopHanhChinhView *(trả về)*: Redirect(Index) + "Đã thêm / Đã cập nhật lớp …"
  - **32.** :LopHanhChinhView ⇢ Cán bộ Phòng Đào tạo *(trả về)*: Hiển thị danh sách lớp với cố vấn mới

**Ghi chú:**

- Tiền điều kiện: đăng nhập với quyền Phòng Đào tạo. LopHanhChinhController có [YeuCauQuyen(PhongDaoTao, LanhDao)] (Lãnh đạo trường chỉ xem danh sách); action Luu gắn thêm [YeuCauQuyen(PhongDaoTao)]: quyền khác → HTTP 403.
- Cố vấn học tập không phải quyền riêng: gán = ghi LopHanhChinh.MaGVCoVan = mã giảng viên.
- Trong mã nguồn các bước kiểm tra dừng ngay ở lỗi đầu tiên (return sớm); biểu đồ gom kết quả kiểm tra vào một khối alt.
- Giảng viên được gán có menu "Lớp cố vấn" (biểu đồ 33) từ lần đăng nhập sau (Session LaCoVan – biểu đồ 01); quyền xem lớp được kiểm tra lại (LopHanhChinh.MaGVCoVan = MaGV) ở mỗi thao tác. Để trống = chưa phân công.
- Giảng viên đang là cố vấn không xóa được (biểu đồ 13). Lưu lớp ghi NhatKyHeThong (CapNhatLopHanhChinh).
- Xếp lớp tự động cho sinh viên chưa có lớp (XepLopTuDong) và xóa lớp (Xoa) không vẽ trong biểu đồ này.
