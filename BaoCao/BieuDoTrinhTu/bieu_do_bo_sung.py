# -*- coding: utf-8 -*-
"""
Biểu đồ trình tự bổ sung (trang 35–41): các ca sử dụng còn thiếu để tác nhân nào của mô hình 6 tác nhân cũng có biểu đồ –
đổi mật khẩu bắt buộc, lịch học của sinh viên, báo cáo phổ điểm cho Lãnh đạo trường, quản lý tài khoản và bổ nhiệm
Trưởng khoa của Quản trị hệ thống, gán cố vấn học tập của Phòng Đào tạo.

Đối chiếu với mã nguồn nhánh feature/tac-nhan của DATN_QLSV_SOVIA (commit 02e2734):
Controllers/HeThongController.cs (DoiMatKhau), Filters/YeuCauQuyenAttribute.cs, CongSinhVienController.cs (LichHoc),
BaoCaoController.cs (PhoDiem, XuatThongKe), TaiKhoanController.cs, KhoaController.cs, LopHanhChinhController.cs;
Models/TacNhanViewModels.cs, Models/FormModels.cs (DoiMatKhauForm). Được sinh_bieu_do.py gọi qua them_bieu_do_bo_sung(D).
"""
from sequence_engine import Diagram
from bieu_do_6_tac_nhan import L, PDT, SINH_VIEN, E_SV, E_CT, E_KHOA, E_LHC, E_GV, CSV_C

NGUOI_DUNG = 'Người dùng'
QUAN_TRI = 'Quản trị hệ thống'
LANH_DAO = 'Lãnh đạo trường'

E_TK = L('TK', 'entity', ':TaiKhoan', 'Models/Taikhoan.cs – bảng TaiKhoan')

Q_ADMIN = ('Tiền điều kiện: người dùng đã đăng nhập với quyền Quản trị hệ thống. Mọi yêu cầu tới {ctl} đều qua bộ lọc '
           '[YeuCauQuyen(Admin)]: chưa đăng nhập → chuyển về trang Đăng nhập; tài khoản còn phải đổi mật khẩu → chuyển tới '
           'trang Đổi mật khẩu (biểu đồ 35); quyền khác → HTTP 403.')
GOM_ALT = 'Trong mã nguồn các bước kiểm tra dừng ngay ở lỗi đầu tiên (return sớm); biểu đồ gom kết quả kiểm tra vào một khối alt.'


def them_bieu_do_bo_sung(D):
    # =================================================================
    # 35. ĐỔI MẬT KHẨU (BẮT BUỘC Ở LẦN ĐĂNG NHẬP ĐẦU)
    # =================================================================
    d = Diagram('35 Đổi mật khẩu', 'Đổi mật khẩu (bắt buộc ở lần đăng nhập đầu)',
                [L('A', 'actor', NGUOI_DUNG),
                 L('V', 'boundary', ':DoiMatKhauView', 'Views/HeThong/DoiMatKhau.cshtml'),
                 L('F', 'control', ':YeuCauQuyenAttribute', 'Filters/YeuCauQuyenAttribute.cs – bộ lọc phân quyền'),
                 L('C', 'control', ':HeThongController', 'Controllers/HeThongController.cs'),
                 E_TK],
                code=['HeThongController.DoiMatKhau() [GET]', 'HeThongController.DoiMatKhau(form) [POST]',
                      'YeuCauQuyenAttribute.OnAuthorization', 'Models/FormModels.cs – DoiMatKhauForm',
                      'MatKhauHelper.KiemTra, MatKhauHelper.BamMatKhau'],
                note='Tiền điều kiện: đã đăng nhập (mọi quyền). Action DoiMatKhau gắn [YeuCauQuyen] không kèm quyền = chỉ yêu cầu '
                     'đăng nhập. Khi Session PhaiDoiMatKhau = true, bộ lọc chặn mọi trang khác và chuyển về trang này.\n'
                     'Mật khẩu mới được băm PBKDF2 (MatKhauHelper.BamMatKhau); đổi xong thì chuyển tới trang chủ theo vai trò.',
                ghichu=['Bộ lọc [YeuCauQuyen] chạy trước mọi action có gắn nó, theo thứ tự: chưa đăng nhập (hoặc tài khoản GV / SV '
                        'chưa gắn hồ sơ) → xóa Session, chuyển về trang Đăng nhập (AJAX: HTTP 401); Session PhaiDoiMatKhau = true '
                        'và không phải trang Đổi mật khẩu → chuyển tới trang Đổi mật khẩu (AJAX: HTTP 403); sai quyền → HTTP 403. '
                        'Biểu đồ này vẽ bộ lọc thành lifeline vì đó là nội dung chính của ca sử dụng; các biểu đồ khác ghi bộ lọc '
                        'là tiền điều kiện.',
                        'PhaiDoiMatKhau = true khi: tài khoản sinh viên mới cấp (mật khẩu ban đầu = mã SV – biểu đồ 03), Quản trị '
                        'đặt lại mật khẩu (biểu đồ 39) hoặc tạo tài khoản có chọn "bắt buộc đổi mật khẩu" (biểu đồ 38).',
                        'Người dùng cũng tự đổi mật khẩu được bất cứ lúc nào (cùng action, không hiện cảnh báo bắt buộc). Trang '
                        'bắt buộc có thêm nút "Đăng xuất".',
                        GOM_ALT + ' Thông báo lỗi: "Mật khẩu mới phải có từ 6 đến 100 ký tự.", "Xác nhận mật khẩu mới không khớp.", '
                        '"Mật khẩu cũ không chính xác.", "Mật khẩu mới phải khác mật khẩu hiện tại.". Đổi thành công ghi '
                        'NhatKyHeThong (DoiMatKhau).'])
    d.msg('A', 'V', 'Đăng nhập bằng mật khẩu được cấp; được chuyển tới trang Đổi mật khẩu (biểu đồ 01)')
    d.msg('V', 'F', 'DoiMatKhau() [GET]')
    d.msg('F', 'C', '[đã đăng nhập] DoiMatKhau()')
    d.ret('C', 'F', 'View()')
    d.ret('F', 'V', 'View()')
    d.ret('V', 'A', 'Hiển thị form và cảnh báo "Tài khoản đang dùng mật khẩu được cấp…"')
    d.opt('[chưa đổi mật khẩu mà mở chức năng khác]')
    d.msg('A', 'V', 'Chọn menu khác (VD: "Kết quả học tập")')
    d.msg('V', 'F', 'CongSinhVien/KetQua() [GET]')
    d.ret('F', 'V', 'Redirect(HeThong/DoiMatKhau) (AJAX: HTTP 403)')
    d.ret('V', 'A', 'Vẫn hiển thị form đổi mật khẩu')
    d.end()
    d.msg('A', 'V', 'Nhập mật khẩu hiện tại, mật khẩu mới, xác nhận; nhấn "Cập nhật mật khẩu"')
    d.msg('V', 'F', 'DoiMatKhau(form) [POST]')
    d.msg('F', 'C', '[đã đăng nhập] DoiMatKhau(form)')
    d.self_('C', 'Kiểm tra ModelState: đủ 3 ô, mật khẩu mới 6–100 ký tự, xác nhận khớp')
    d.msg('C', 'TK', 'Find(MaTK trong Session)')
    d.ret('TK', 'C', 'tk')
    d.self_('C', 'MatKhauHelper.KiemTra(MatKhauCu, tk.MatKhau)')
    d.alt('[dữ liệu không hợp lệ, sai mật khẩu hiện tại hoặc mật khẩu mới trùng mật khẩu cũ]')
    d.ret('C', 'F', 'View() + ErrorMessage')
    d.ret('F', 'V', 'View() + ErrorMessage')
    d.ret('V', 'A', 'Hiển thị thông báo lỗi')
    d.els('[hợp lệ]')
    d.self_('C', 'GhiNhatKy(DoiMatKhau)')
    d.msg('C', 'TK', 'MatKhau = BamMatKhau(mới); PhaiDoiMatKhau = false; SaveChanges()')
    d.ret('TK', 'C', 'OK')
    d.self_('C', 'Session[PhaiDoiMatKhau] = false')
    d.ret('C', 'F', 'Redirect(TrangChu(quyen)) + "Đổi mật khẩu thành công."')
    d.ret('F', 'V', 'Redirect(TrangChu(quyen))')
    d.ret('V', 'A', 'Hiển thị trang chủ theo vai trò và thông báo thành công')
    d.end()
    D.append(d)

    # =================================================================
    # 36. XEM LỊCH HỌC (SINH VIÊN)
    # =================================================================
    d = Diagram('36 Xem lịch học', 'Xem lịch học theo học kỳ',
                [L('A', 'actor', SINH_VIEN),
                 L('V', 'boundary', ':LichHocView', 'Views/CongSinhVien/LichHoc.cshtml'),
                 CSV_C, E_SV, E_CT],
                code=['CongSinhVienController.LichHoc(namHoc, hocKi) [GET]', 'KetQuaHocTapHelper.LopTrongHocKy',
                      'HocKyHelper.HocKyHienTai'],
                note='Tiền điều kiện: đăng nhập với quyền Sinh viên ([YeuCauQuyen(SinhVien)] trên CongSinhVienController; tài khoản '
                     'phải gắn MaSV). Mã sinh viên lấy từ Session, không nhận từ yêu cầu, nên sinh viên chỉ xem được lịch của mình.',
                ghichu=['Lịch học gồm mọi lớp học phần sinh viên có tên trong học kỳ, không phụ thuộc trạng thái bảng điểm '
                        '(khác trang Kết quả học tập – biểu đồ 32 – chỉ tính bảng điểm đã công bố).',
                        'Học kỳ mặc định: học kỳ hiện tại (theo ngày); nếu sinh viên không có lớp nào trong học kỳ hiện tại thì lấy '
                        'học kỳ gần nhất có lớp. Các học kỳ có lớp hiện thành nút chọn, mới nhất trước.',
                        'Không tìm thấy hồ sơ sinh viên của tài khoản → chuyển về HeThong/DangXuat.'])
    d.msg('A', 'V', 'Chọn menu "Lịch học"')
    d.msg('V', 'C', 'LichHoc(namHoc, hocKi) [GET]')
    d.msg('C', 'SV', 'Find(MaSV trong Session)')
    d.ret('SV', 'C', 'sv')
    d.alt('[sv = null]')
    d.ret('C', 'V', 'Redirect(HeThong/DangXuat)')
    d.ret('V', 'A', 'Đăng xuất, về trang đăng nhập')
    d.els('[tìm thấy]')
    d.msg('C', 'CT', 'Các học kỳ SV có lớp: Distinct(LopHP.NamHoc, HocKi)')
    d.ret('CT', 'C', 'dsHocKy (mới nhất trước)')
    d.opt('[chưa chọn học kỳ]')
    d.self_('C', 'Chọn học kỳ hiện tại; SV không có lớp kỳ này → kỳ mới nhất có lớp')
    d.end()
    d.msg('C', 'CT', 'LopTrongHocKy(MaSV, namHoc, hocKi): lớp kèm môn, giảng viên')
    d.ret('CT', 'C', 'dsLop')
    d.self_('C', 'Sắp xếp theo thứ, buổi')
    d.ret('C', 'V', 'View(dsLop) + DSHocKy')
    d.ret('V', 'A', 'Hiển thị lịch học theo thứ, buổi và các học kỳ để chọn')
    d.opt('[chọn học kỳ khác]')
    d.msg('A', 'V', 'Chọn học kỳ')
    d.msg('V', 'C', 'LichHoc(namHoc, hocKi) [GET]')
    d.msg('C', 'CT', 'LopTrongHocKy(MaSV, namHoc, hocKi)')
    d.ret('CT', 'C', 'dsLop')
    d.ret('C', 'V', 'View(dsLop)')
    d.ret('V', 'A', 'Hiển thị lịch học của học kỳ đã chọn')
    d.end()
    d.end()
    D.append(d)

    # =================================================================
    # 37. XEM PHỔ ĐIỂM, TỶ LỆ ĐẠT (LÃNH ĐẠO TRƯỜNG)
    # =================================================================
    d = Diagram('37 Phổ điểm, tỷ lệ đạt', 'Xem phổ điểm và tỷ lệ đạt',
                [L('A', 'actor', LANH_DAO),
                 L('V', 'boundary', ':PhoDiemView', 'Views/BaoCao/PhoDiem.cshtml'),
                 L('C', 'control', ':BaoCaoController', 'Controllers/BaoCaoController.cs'),
                 E_CT],
                code=['BaoCaoController.PhoDiem(boLoc) [GET]', 'BaoCaoController.XuatThongKe(boLoc, nhom) [GET]',
                      'BaoCaoController.TruyVan, TaiLuotHoc, TinhPhoDiem', 'QuyCheHelper.DanhGia, QuyCheHelper.DiemChu'],
                note='Tiền điều kiện: đăng nhập với quyền Lãnh đạo trường ([YeuCauQuyen(PhongDaoTao, LanhDao, GiangVien)] trên '
                     'BaoCaoController; quyền khác → HTTP 403). Lãnh đạo trường chỉ xem số liệu, không có thao tác sửa dữ liệu.',
                ghichu=['Phòng Đào tạo dùng cùng chức năng với phạm vi toàn trường; giảng viên chỉ thấy số liệu các lớp mình dạy, '
                        'môn của khoa mình làm Trưởng khoa và sinh viên lớp mình cố vấn (TruyVan – như biểu đồ 34).',
                        'Bộ lọc BoLocBaoCao: năm học, học kỳ, khoa, môn, lớp học phần, lớp hành chính; PhamVi mặc định "congbo" = '
                        'chỉ bảng điểm đã công bố, "tatca" = mọi trạng thái bảng điểm.',
                        'Phổ điểm theo điểm chữ; tỷ lệ đạt và điểm trung bình chỉ tính lượt học đã có kết quả (bỏ "Chưa có điểm"), '
                        'cấm thi được đếm riêng (QuyCheHelper.DanhGia).'])
    d.msg('A', 'V', 'Chọn menu "Phổ điểm & tỷ lệ đạt"; chọn năm học, học kỳ, khoa, môn…')
    d.msg('V', 'C', 'PhoDiem(boLoc) [GET]')
    d.msg('C', 'CT', 'TruyVan(boLoc): lượt học theo bộ lọc, mặc định chỉ bảng điểm "Đã công bố"')
    d.ret('CT', 'C', 'dsLuotHoc (kèm LopHP, Monhoc, GiangVien, Sinhvien)')
    d.self_('C', 'QuyCheHelper.DanhGia(), DiemChu(); bỏ lượt "Chưa có điểm"')
    d.self_('C', 'TinhPhoDiem(): phổ điểm chữ, số đạt / không đạt / cấm thi; nhóm theo môn, GV, lớp')
    d.self_('C', 'NapDuLieuBoLoc(): danh sách chọn cho bộ lọc')
    d.ret('C', 'V', 'View(model)')
    d.ret('V', 'A', 'Hiển thị phổ điểm, tỷ lệ đạt, bảng Theo môn học / Theo giảng viên / Theo lớp học phần')
    d.opt('[nhấn "Xuất Excel" ở một bảng]')
    d.msg('A', 'V', 'Chọn tab bảng; nhấn "Xuất Excel"')
    d.msg('V', 'C', 'XuatThongKe(boLoc, nhom = "mon" | "gv" | "lop") [GET]')
    d.msg('C', 'CT', 'TruyVan(boLoc): lấy lại lượt học')
    d.ret('CT', 'C', 'dsLuotHoc')
    d.self_('C', 'TinhPhoDiem(); chọn bảng theo nhom; ExcelHelper.TaoFile()')
    d.ret('C', 'V', 'File(ThongKeKetQua_<nhom>.xlsx)')
    d.ret('V', 'A', 'Trình duyệt tải tệp Excel về máy')
    d.end()
    D.append(d)

    # =================================================================
    # 38. TẠO TÀI KHOẢN CÁN BỘ (QUẢN TRỊ HỆ THỐNG)
    # =================================================================
    TK_V = L('V', 'boundary', ':TaiKhoanView', 'Views/TaiKhoan/Index.cshtml')
    TK_C = L('C', 'control', ':TaiKhoanController', 'Controllers/TaiKhoanController.cs')
    d = Diagram('38 Tạo tài khoản cán bộ', 'Xem danh sách và tạo tài khoản cán bộ',
                [L('A', 'actor', QUAN_TRI), TK_V, TK_C, E_TK],
                code=['TaiKhoanController.Index(quyen, trangThai, tuKhoa) [GET]', 'TaiKhoanController.Them(form) [POST]',
                      'Models/TacNhanViewModels.cs – TaiKhoanForm', 'MatKhauHelper.BamMatKhau (PBKDF2)'],
                note=Q_ADMIN.format(ctl='TaiKhoanController') + '\nChỉ tạo trực tiếp tài khoản Quản trị hệ thống, Phòng Đào tạo, '
                     'Lãnh đạo trường; tài khoản giảng viên, sinh viên được tạo cùng hồ sơ.',
                ghichu=[GOM_ALT + ' Ràng buộc TaiKhoanForm: tên đăng nhập 3–50 ký tự (chữ không dấu, số, . _ -), họ tên tối đa 100 '
                        'ký tự, mật khẩu ban đầu 6–100 ký tự.',
                        'Tài khoản giảng viên được tạo cùng hồ sơ giảng viên (biểu đồ 11); tài khoản sinh viên được tạo cùng hồ sơ '
                        'sinh viên (biểu đồ 03) hoặc hàng loạt bằng nút tạo tài khoản cho sinh viên chưa có '
                        '(TaoTaiKhoanSinhVien: tên đăng nhập = mật khẩu ban đầu = mã SV, bắt buộc đổi mật khẩu).',
                        'Ô "bắt buộc đổi mật khẩu" mặc định được chọn → người dùng phải đổi mật khẩu ở lần đăng nhập đầu '
                        '(biểu đồ 35). Tạo tài khoản ghi NhatKyHeThong (TaoTaiKhoan).',
                        'Theo mô hình 6 tác nhân, Quản trị hệ thống chỉ quản lý tài khoản, khoa (biểu đồ 40) và nhật ký; hồ sơ sinh '
                        'viên, giảng viên, môn học, lớp do Phòng Đào tạo quản lý (biểu đồ 02–21).'])
    d.msg('A', 'V', 'Chọn menu "Tài khoản"')
    d.msg('V', 'C', 'Index(quyen, trangThai, tuKhoa) [GET]')
    d.msg('C', 'TK', 'Lọc theo quyền (mặc định: tài khoản cán bộ), trạng thái, từ khóa')
    d.ret('TK', 'C', 'ds (kèm mã GV / SV được gắn)')
    d.msg('C', 'TK', 'Đếm theo quyền, số tài khoản bị khóa')
    d.ret('TK', 'C', 'ThongKe, SoTaiKhoanKhoa')
    d.ret('C', 'V', 'View(ds)')
    d.ret('V', 'A', 'Hiển thị danh sách tài khoản và thống kê theo quyền')
    d.msg('A', 'V', 'Nhấn "Tạo tài khoản"')
    d.self_('V', 'Mở hộp thoại #modalThem')
    d.ret('V', 'A', 'Hiển thị form "Tạo tài khoản cán bộ"')
    d.msg('A', 'V', 'Nhập tên đăng nhập, họ tên, chọn quyền, mật khẩu ban đầu; nhấn "Tạo tài khoản"')
    d.msg('V', 'C', 'Them(form) [POST]')
    d.msg('C', 'TK', 'Any(TenDangNhap = form.TenDangNhap)')
    d.ret('TK', 'C', 'true / false')
    d.alt('[dữ liệu không hợp lệ]')
    d.ret('C', 'V', 'Redirect(Index) + TempData["Error"]')
    d.ret('V', 'A', 'Hiển thị thông báo lỗi')
    d.els('[quyền là Giảng viên hoặc Sinh viên]')
    d.ret('C', 'V', 'Redirect(Index) + "Tài khoản giảng viên/sinh viên được tạo cùng hồ sơ…"')
    d.ret('V', 'A', 'Hiển thị thông báo lỗi')
    d.els('[tên đăng nhập đã tồn tại]')
    d.ret('C', 'V', 'Redirect(Index) + "Tên đăng nhập … đã tồn tại"')
    d.ret('V', 'A', 'Hiển thị thông báo lỗi')
    d.els('[hợp lệ]')
    d.self_('C', 'GhiNhatKy(TaoTaiKhoan)')
    d.msg('C', 'TK', 'Add(tk: MatKhau PBKDF2, Quyen, HoatDong = true, PhaiDoiMatKhau); SaveChanges()')
    d.ret('TK', 'C', 'OK')
    d.ret('C', 'V', 'Redirect(Index, quyen) + "Đã tạo tài khoản … (quyền)"')
    d.ret('V', 'A', 'Hiển thị danh sách có tài khoản mới')
    d.end()
    D.append(d)

    # =================================================================
    # 39. KHÓA / MỞ KHÓA, ĐẶT LẠI MẬT KHẨU (QUẢN TRỊ HỆ THỐNG)
    # =================================================================
    d = Diagram('39 Khóa tài khoản, đặt lại mật khẩu', 'Khóa / mở khóa tài khoản, đặt lại mật khẩu',
                [L('A', 'actor', QUAN_TRI), TK_V, TK_C, E_TK],
                code=['TaiKhoanController.KhoaMo(id, quyen) [POST]', 'TaiKhoanController.DatLaiMatKhau(id, quyen) [POST]',
                      'TaiKhoanController.SinhMatKhauTam'],
                note=Q_ADMIN.format(ctl='TaiKhoanController') + '\nKhóa: HoatDong = false, người dùng không đăng nhập được '
                     '(biểu đồ 01). Đặt lại mật khẩu: sinh mật khẩu tạm, bắt buộc đổi ở lần đăng nhập sau (biểu đồ 35).',
                ghichu=['Mỗi nút có hộp thoại xác nhận (data-confirm); chọn "Hủy" thì không gửi yêu cầu.',
                        'Không thể tự khóa tài khoản đang đăng nhập; phải còn ít nhất một tài khoản Quản trị đang hoạt động '
                        '(chỉ đếm khi khóa một tài khoản Quản trị đang hoạt động).',
                        'Mật khẩu tạm gồm 10 ký tự ngẫu nhiên, chỉ hiển thị một lần trong khung riêng (không tự ẩn) để Quản trị '
                        'sao chép gửi người dùng.',
                        'Mỗi thao tác ghi NhatKyHeThong (KhoaTaiKhoan / MoKhoaTaiKhoan / DatLaiMatKhau). ' + GOM_ALT])
    d.alt('[chọn khóa / mở khóa tài khoản]')
    d.msg('A', 'V', 'Nhấn "Khóa" / "Mở khóa" ở dòng tài khoản')
    d.self_('V', 'confirm("Khóa tài khoản …? Người dùng sẽ không đăng nhập được.")')
    d.ret('V', 'A', 'Hiển thị hộp thoại xác nhận')
    d.msg('A', 'V', 'Nhấn "OK"')
    d.msg('V', 'C', 'KhoaMo(id, quyen) [POST]')
    d.msg('C', 'TK', 'Find(id)')
    d.ret('TK', 'C', 'tk')
    d.msg('C', 'TK', '[tk là Quản trị đang hoạt động] Count(Quản trị đang hoạt động)')
    d.ret('TK', 'C', 'soQuanTri')
    d.alt('[tk = null]')
    d.ret('C', 'V', 'HttpNotFound() – 404')
    d.ret('V', 'A', 'Hiển thị trang lỗi')
    d.els('[tk là tài khoản đang đăng nhập]')
    d.ret('C', 'V', 'Redirect(Index) + "Không thể tự khóa tài khoản đang đăng nhập"')
    d.ret('V', 'A', 'Hiển thị thông báo lỗi')
    d.els('[khóa tài khoản Quản trị cuối cùng (soQuanTri ≤ 1)]')
    d.ret('C', 'V', 'Redirect(Index) + "Phải còn ít nhất một tài khoản quản trị đang hoạt động"')
    d.ret('V', 'A', 'Hiển thị thông báo lỗi')
    d.els('[hợp lệ]')
    d.self_('C', 'HoatDong = !HoatDong; GhiNhatKy(KhoaTaiKhoan / MoKhoaTaiKhoan)')
    d.msg('C', 'TK', 'SaveChanges()')
    d.ret('TK', 'C', 'OK')
    d.ret('C', 'V', 'Redirect(Index) + "Đã khóa / Đã mở khóa tài khoản …"')
    d.ret('V', 'A', 'Hiển thị trạng thái mới của tài khoản')
    d.end()
    d.els('[chọn đặt lại mật khẩu]')
    d.msg('A', 'V', 'Nhấn "Đặt lại mật khẩu" ở dòng tài khoản')
    d.self_('V', 'confirm("Đặt lại mật khẩu cho …? Hệ thống sẽ sinh một mật khẩu tạm.")')
    d.ret('V', 'A', 'Hiển thị hộp thoại xác nhận')
    d.msg('A', 'V', 'Nhấn "OK"')
    d.msg('V', 'C', 'DatLaiMatKhau(id, quyen) [POST]')
    d.msg('C', 'TK', 'Find(id)')
    d.ret('TK', 'C', 'tk')
    d.alt('[tk = null]')
    d.ret('C', 'V', 'HttpNotFound() – 404')
    d.ret('V', 'A', 'Hiển thị trang lỗi')
    d.els('[tìm thấy]')
    d.self_('C', 'SinhMatKhauTam(10); GhiNhatKy(DatLaiMatKhau)')
    d.msg('C', 'TK', 'MatKhau = BamMatKhau(mật khẩu tạm); PhaiDoiMatKhau = true; SaveChanges()')
    d.ret('TK', 'C', 'OK')
    d.ret('C', 'V', 'Redirect(Index) + TempData["MatKhauTam"]')
    d.ret('V', 'A', 'Hiển thị mật khẩu tạm (một lần) và nút "Sao chép"')
    d.end()
    d.end()
    D.append(d)

    # =================================================================
    # 40. CẬP NHẬT KHOA, BỔ NHIỆM TRƯỞNG KHOA (QUẢN TRỊ HỆ THỐNG)
    # =================================================================
    d = Diagram('40 Cập nhật khoa, bổ nhiệm Trưởng khoa', 'Cập nhật khoa, bổ nhiệm Trưởng khoa',
                [L('A', 'actor', QUAN_TRI),
                 L('V', 'boundary', ':KhoaView', 'Views/Khoa/Index.cshtml'),
                 L('C', 'control', ':KhoaController', 'Controllers/KhoaController.cs'),
                 E_KHOA, E_GV],
                code=['KhoaController.Index() [GET]', 'KhoaController.Luu(form) [POST] – CheDo = Them / Sua',
                      'Models/TacNhanViewModels.cs – KhoaForm'],
                note=Q_ADMIN.format(ctl='KhoaController') + '\nTrưởng khoa không phải quyền riêng: bổ nhiệm = ghi '
                     'Khoa.MaTruongKhoa = mã giảng viên của khoa.',
                ghichu=[GOM_ALT,
                        'Trưởng khoa phải là giảng viên thuộc khoa (GiangVien.MaKhoa) và mỗi giảng viên chỉ làm Trưởng khoa một '
                        'khoa; để trống = chưa bổ nhiệm. Đổi khoa của giảng viên đang là Trưởng khoa bị chặn ở biểu đồ 12.',
                        'Giảng viên được bổ nhiệm có menu "Tổng quan khoa", "Phân công giảng dạy" từ lần đăng nhập sau (Session '
                        'LaTruongKhoa – biểu đồ 01); quyền phân công giảng viên và duyệt bảng điểm (biểu đồ 24, 26) được kiểm tra '
                        'lại trong bảng Khoa ở mỗi thao tác.',
                        'Lưu khoa ghi NhatKyHeThong (CapNhatKhoa). Xóa khoa (KhoaController.Xoa) không vẽ trong biểu đồ này.'])
    d.msg('A', 'V', 'Chọn menu "Khoa"')
    d.msg('V', 'C', 'Index() [GET]')
    d.msg('C', 'K', 'Khoa kèm Trưởng khoa, số giảng viên, môn học, lớp hành chính')
    d.ret('K', 'C', 'ds')
    d.msg('C', 'GV', 'Danh sách giảng viên (để chọn Trưởng khoa)')
    d.ret('GV', 'C', 'DSGiangVien')
    d.ret('C', 'V', 'View(ds)')
    d.ret('V', 'A', 'Hiển thị danh sách khoa và Trưởng khoa')
    d.msg('A', 'V', 'Nhấn "Thêm khoa" hoặc "Sửa / bổ nhiệm Trưởng khoa"')
    d.self_('V', 'Mở hộp thoại #modalKhoa; lọc giảng viên theo khoa đang sửa')
    d.ret('V', 'A', 'Hiển thị form khoa')
    d.msg('A', 'V', 'Nhập mã, tên khoa; chọn Trưởng khoa (có thể để trống); nhấn "Lưu"')
    d.msg('V', 'C', 'Luu(form) [POST]')
    d.msg('C', 'K', 'Find(form.MaKhoa)')
    d.ret('K', 'C', 'khoa / null')
    d.msg('C', 'GV', '[có chọn Trưởng khoa] Find(maTruongKhoa)')
    d.ret('GV', 'C', 'gv / null')
    d.msg('C', 'K', '[có chọn] Any(MaTruongKhoa = maTruongKhoa, khoa khác)')
    d.ret('K', 'C', 'true / false')
    d.alt('[dữ liệu không hợp lệ hoặc thêm mới trùng mã khoa]')
    d.ret('C', 'V', 'Redirect(Index) + TempData["Error"]')
    d.ret('V', 'A', 'Hiển thị thông báo lỗi')
    d.els('[sửa nhưng không tìm thấy khoa]')
    d.ret('C', 'V', 'HttpNotFound() – 404')
    d.ret('V', 'A', 'Hiển thị trang lỗi')
    d.els('[gv = null, gv không thuộc khoa này hoặc đang là Trưởng khoa khoa khác]')
    d.ret('C', 'V', 'Redirect(Index) + "Trưởng khoa phải là giảng viên thuộc khoa này…"')
    d.ret('V', 'A', 'Hiển thị thông báo lỗi')
    d.els('[hợp lệ]')
    d.self_('C', 'Gán TenKhoa, MaTruongKhoa; GhiNhatKy(CapNhatKhoa)')
    d.msg('C', 'K', '[thêm mới] Add(khoa); SaveChanges()')
    d.ret('K', 'C', 'OK')
    d.ret('C', 'V', 'Redirect(Index) + "Đã thêm / Đã cập nhật khoa …"')
    d.ret('V', 'A', 'Hiển thị danh sách khoa với Trưởng khoa mới')
    d.end()
    D.append(d)

    # =================================================================
    # 41. CẬP NHẬT LỚP HÀNH CHÍNH, GÁN CỐ VẤN HỌC TẬP (PHÒNG ĐÀO TẠO)
    # =================================================================
    d = Diagram('41 Cập nhật lớp hành chính, gán cố vấn', 'Cập nhật lớp hành chính, gán cố vấn học tập',
                [L('A', 'actor', PDT),
                 L('V', 'boundary', ':LopHanhChinhView', 'Views/LopHanhChinh/Index.cshtml'),
                 L('C', 'control', ':LopHanhChinhController', 'Controllers/LopHanhChinhController.cs'),
                 E_LHC, E_KHOA, E_GV],
                code=['LopHanhChinhController.Index(maKhoa, khoaHoc) [GET]',
                      'LopHanhChinhController.Luu(form) [POST] – CheDo = Them / Sua',
                      'Models/TacNhanViewModels.cs – LopHanhChinhForm'],
                note='Tiền điều kiện: đăng nhập với quyền Phòng Đào tạo. LopHanhChinhController có [YeuCauQuyen(PhongDaoTao, '
                     'LanhDao)] (Lãnh đạo trường chỉ xem danh sách); action Luu gắn thêm [YeuCauQuyen(PhongDaoTao)]: quyền khác '
                     '→ HTTP 403.\nCố vấn học tập không phải quyền riêng: gán = ghi LopHanhChinh.MaGVCoVan = mã giảng viên.',
                ghichu=[GOM_ALT,
                        'Giảng viên được gán có menu "Lớp cố vấn" (biểu đồ 33) từ lần đăng nhập sau (Session LaCoVan – biểu đồ 01); '
                        'quyền xem lớp được kiểm tra lại (LopHanhChinh.MaGVCoVan = MaGV) ở mỗi thao tác. Để trống = chưa phân công.',
                        'Giảng viên đang là cố vấn không xóa được (biểu đồ 13). Lưu lớp ghi NhatKyHeThong (CapNhatLopHanhChinh).',
                        'Xếp lớp tự động cho sinh viên chưa có lớp (XepLopTuDong) và xóa lớp (Xoa) không vẽ trong biểu đồ này.'])
    d.msg('A', 'V', 'Chọn menu "Lớp hành chính"')
    d.msg('V', 'C', 'Index(maKhoa, khoaHoc) [GET]')
    d.msg('C', 'LHC', 'Lọc theo khoa, khóa học; kèm cố vấn, sĩ số')
    d.ret('LHC', 'C', 'ds')
    d.msg('C', 'K', 'Danh sách khoa (bộ lọc, form)')
    d.ret('K', 'C', 'DSKhoa')
    d.msg('C', 'GV', 'Danh sách giảng viên (để chọn cố vấn)')
    d.ret('GV', 'C', 'DSGiangVien')
    d.ret('C', 'V', 'View(ds)')
    d.ret('V', 'A', 'Hiển thị danh sách lớp hành chính và cố vấn')
    d.msg('A', 'V', 'Nhấn "Thêm lớp" hoặc "Sửa / đổi cố vấn"')
    d.self_('V', 'Mở hộp thoại #modalLop')
    d.ret('V', 'A', 'Hiển thị form lớp hành chính')
    d.msg('A', 'V', 'Nhập mã, tên lớp, khoa, khóa, ngành; chọn cố vấn (có thể để trống); nhấn "Lưu"')
    d.msg('V', 'C', 'Luu(form) [POST]')
    d.msg('C', 'LHC', 'Find(maLop)')
    d.ret('LHC', 'C', 'lop / null')
    d.msg('C', 'K', 'Find(form.MaKhoa)')
    d.ret('K', 'C', 'khoa / null')
    d.msg('C', 'GV', '[có chọn cố vấn] Find(maCoVan)')
    d.ret('GV', 'C', 'gv / null')
    d.alt('[dữ liệu không hợp lệ, thêm mới trùng mã lớp hoặc khoa không hợp lệ]')
    d.ret('C', 'V', 'Redirect(Index) + TempData["Error"]')
    d.ret('V', 'A', 'Hiển thị thông báo lỗi')
    d.els('[sửa nhưng không tìm thấy lớp]')
    d.ret('C', 'V', 'HttpNotFound() – 404')
    d.ret('V', 'A', 'Hiển thị trang lỗi')
    d.els('[không tìm thấy giảng viên cố vấn]')
    d.ret('C', 'V', 'Redirect(Index) + "Không tìm thấy giảng viên …"')
    d.ret('V', 'A', 'Hiển thị thông báo lỗi')
    d.els('[hợp lệ]')
    d.self_('C', 'Gán TenLop, MaKhoa, KhoaHoc, NganhHoc, MaGVCoVan; GhiNhatKy(CapNhatLopHanhChinh)')
    d.msg('C', 'LHC', '[thêm mới] Add(lop); SaveChanges()')
    d.ret('LHC', 'C', 'OK')
    d.ret('C', 'V', 'Redirect(Index) + "Đã thêm / Đã cập nhật lớp …"')
    d.ret('V', 'A', 'Hiển thị danh sách lớp với cố vấn mới')
    d.end()
    D.append(d)
