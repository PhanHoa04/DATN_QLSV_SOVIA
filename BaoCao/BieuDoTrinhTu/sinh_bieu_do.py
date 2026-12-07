# -*- coding: utf-8 -*-
"""
Sinh lại toàn bộ biểu đồ trình tự SOVIA.
Chạy:  python sinh_bieu_do.py
Kết quả: BieuDoTrinhTu_SOVIA.drawio (mỗi biểu đồ một trang) và PHAN_TICH_BIEU_DO_TRINH_TU.md.

Luồng trong từng biểu đồ được đối chiếu với mã nguồn nhánh feature/tac-nhan (commit 02e2734 – mô hình 6 tác nhân)
trong DATN_QLSV_SOVIA/DATN_StudentMangement-master (Controllers/*, Views/*, Helpers/*, Filters/*).
Trang 01–23 (23 biểu đồ của báo cáo §3.2) ở file này; trang 24–34 (chức năng mới) ở bieu_do_6_tac_nhan.py;
trang 35–41 (các ca sử dụng còn lại, để tác nhân nào cũng có biểu đồ) ở bieu_do_bo_sung.py.
Bảng CAP_NHAT / SUA_LAN_NAY cuối file mô tả thay đổi của từng trang (in vào file phân tích .md).
Khi mã nguồn thay đổi, sửa các bước tương ứng rồi chạy lại.
"""
import os
from sequence_engine import Diagram, build_file, build_markdown, STEREO
from bieu_do_6_tac_nhan import them_bieu_do, PDT, GIANG_VIEN, E_KHOA, E_LS, E_PK, E_LHC
from bieu_do_bo_sung import them_bieu_do_bo_sung

OUT_DIR = os.path.dirname(os.path.abspath(__file__))

PDT_GV = 'Phòng Đào tạo / Giảng viên'

Q_PDT = ('Tiền điều kiện: người dùng đã đăng nhập với quyền Phòng Đào tạo. Mọi yêu cầu tới {ctl} đều qua bộ lọc '
         '[YeuCauQuyen(PhongDaoTao)]: chưa đăng nhập → chuyển về trang Đăng nhập; tài khoản còn phải đổi mật khẩu → '
         'chuyển tới trang Đổi mật khẩu; quyền khác (Quản trị, Giảng viên, Sinh viên, Lãnh đạo) → HTTP 403.')
Q_PDT_GV = ('Tiền điều kiện: người dùng đã đăng nhập với quyền Phòng Đào tạo hoặc Giảng viên (bộ lọc '
            '[YeuCauQuyen(PhongDaoTao, GiangVien)] trên LopHPController; quyền khác → HTTP 403).')
NOTE_LHP_PDT = ('Tiền điều kiện: người dùng đã đăng nhập với quyền Phòng Đào tạo. Action có [YeuCauQuyen(PhongDaoTao)]: '
                'chưa đăng nhập → chuyển về trang Đăng nhập; quyền khác (kể cả Giảng viên) → HTTP 403.')
NOTE_LHP_GV = ('Tiền điều kiện: người dùng đã đăng nhập với quyền Giảng viên (bộ lọc [YeuCauQuyen(PhongDaoTao, GiangVien)] '
               'trên LopHPController). Trong action còn kiểm tra: chỉ giảng viên phụ trách lớp mới được nhập điểm '
               '(Phòng Đào tạo hay giảng viên khác → HTTP 403).')
GOM_ALT = 'Trong mã nguồn các bước kiểm tra dừng ngay ở lỗi đầu tiên (return sớm); biểu đồ gom kết quả kiểm tra vào một khối alt.'


def L(key, kind, label, desc=''):
    return (key, kind, label, desc)


D = []

# =====================================================================
# 1. ĐĂNG NHẬP
# =====================================================================
d = Diagram('01 Đăng nhập', 'Đăng nhập',
            [L('A', 'actor', 'Người dùng'),
             L('V', 'boundary', ':DangNhapView', 'Views/HeThong/DangNhap.cshtml'),
             L('C', 'control', ':HeThongController', 'Controllers/HeThongController.cs'),
             L('TK', 'entity', ':TaiKhoan', 'Models/Taikhoan.cs – bảng TaiKhoan'),
             L('GV', 'entity', ':GiangVien', 'Models/GiangVien.cs – bảng GiangVien'),
             E_KHOA, E_LHC,
             L('SV', 'entity', ':Sinhvien', 'Models/Sinhvien.cs – bảng Sinhvien')],
            code=['HeThongController.DangNhap() [GET]', 'HeThongController.DangNhap(tenDangNhap, matKhau) [POST]',
                  'HeThongController.HoanTatDangNhap()', 'Helpers/PhanQuyenHelper.TrangChu',
                  'Helpers/GioiHanDangNhap.cs, MatKhauHelper.cs, NhatKyHelper.cs'],
            note='Sai mật khẩu 5 lần liên tiếp → tài khoản tạm khóa 5 phút (GioiHanDangNhap). Đăng nhập đúng → hủy session cũ, '
                 'tạo session mới (chống session fixation) rồi mới ghi thông tin đăng nhập.\n'
                 'Trang chủ theo vai trò (PhanQuyenHelper.TrangChu): Quản trị → Tài khoản; Phòng Đào tạo, Lãnh đạo → Tổng quan; '
                 'Giảng viên → Lớp học phần; Sinh viên → Cổng sinh viên.',
            ghichu=['Mật khẩu kiểm tra bằng MatKhauHelper.KiemTra (PBKDF2, vẫn nhận mã băm SHA-256 cũ). Mã băm cũ và mật khẩu tạm '
                    '(băm ít vòng lặp khi cấp tài khoản sinh viên hàng loạt) được nâng cấp lên PBKDF2 chuẩn ngay khi đăng nhập đúng.',
                    'Thông báo "Tài khoản đã bị khóa" (TaiKhoan.HoatDong = false) chỉ hiện khi mật khẩu đúng, để người đoán mật khẩu '
                    'không biết trạng thái tài khoản.',
                    'Trưởng khoa và Cố vấn học tập không phải quyền riêng: cờ LaTruongKhoa, LaCoVan trong Session chỉ dùng để hiện menu; '
                    'mỗi thao tác của hai vai trò này vẫn tra lại CSDL.',
                    'Tài khoản có PhaiDoiMatKhau = true (sinh viên mới được cấp tài khoản, mật khẩu vừa được đặt lại) bị bộ lọc '
                    'YeuCauQuyen chuyển về trang Đổi mật khẩu ở mọi trang khác cho tới khi đổi xong.',
                    'Mọi lần đăng nhập thành công / thất bại được ghi NhatKyHeThong (NhatKyHelper.Ghi).',
                    'Đăng nhập hoàn tất qua 2 request: DangNhap (POST) → Redirect HoanTatDangNhap → Redirect DoiMatKhau hoặc trang chủ.'])
d.msg('A', 'V', 'Truy cập trang đăng nhập')
d.msg('V', 'C', 'DangNhap() [GET]')
d.self_('C', 'Session.Clear()')
d.ret('C', 'V', 'View()')
d.ret('V', 'A', 'Hiển thị form đăng nhập')
d.msg('A', 'V', 'Nhập tên đăng nhập, mật khẩu; nhấn "Đăng nhập"')
d.msg('V', 'C', 'DangNhap(tenDangNhap, matKhau) [POST]')
d.self_('C', 'Kiểm tra bỏ trống và thời gian bị khóa (SoPhutConKhoa)')
d.alt('[bỏ trống hoặc tài khoản đang bị tạm khóa]')
d.ret('C', 'V', 'View() + ErrorMessage')
d.ret('V', 'A', 'Hiển thị thông báo lỗi')
d.els('[hợp lệ]')
d.msg('C', 'TK', 'FirstOrDefault(TenDangNhap = tenDangNhap)')
d.ret('TK', 'C', 'tk')
d.self_('C', 'Kiểm tra mật khẩu: MatKhauHelper.KiemTra()')
d.alt('[tk = null hoặc sai mật khẩu]')
d.self_('C', 'GhiNhanSai(); ghi nhật ký "Đăng nhập thất bại"')
d.ret('C', 'V', 'View() + "Tên đăng nhập hoặc mật khẩu không chính xác"')
d.ret('V', 'A', 'Hiển thị thông báo lỗi')
d.els('[tài khoản bị khóa: tk.HoatDong = false]')
d.self_('C', 'Ghi nhật ký "Đăng nhập thất bại"')
d.ret('C', 'V', 'View() + "Tài khoản đã bị khóa ..."')
d.ret('V', 'A', 'Hiển thị thông báo lỗi')
d.els('[đúng mật khẩu, tài khoản đang hoạt động]')
d.alt('[tk.Quyen = GiangVien]')
d.msg('C', 'GV', 'FirstOrDefault(MaTK = tk.Id)')
d.ret('GV', 'C', 'gv (MaGV, HoTen)')
d.msg('C', 'K', 'Any(MaTruongKhoa = gv.MaGV)')
d.ret('K', 'C', 'LaTruongKhoa')
d.msg('C', 'LHC', 'Any(MaGVCoVan = gv.MaGV)')
d.ret('LHC', 'C', 'LaCoVan')
d.els('[tk.Quyen = SinhVien]')
d.msg('C', 'SV', 'FirstOrDefault(MaTK = tk.Id)')
d.ret('SV', 'C', 'sv (MaSV, HoTen)')
d.els('[Admin / PhongDaoTao / LanhDao]')
d.self_('C', 'HoTen = tk.HoTen')
d.end()
d.alt('[chưa gắn hồ sơ GV / SV hoặc quyền không hợp lệ]')
d.ret('C', 'V', 'View() + ErrorMessage')
d.ret('V', 'A', 'Hiển thị thông báo lỗi')
d.els('[hợp lệ]')
d.self_('C', 'XoaBoDem(); ghi nhật ký "Đăng nhập"')
d.msg('C', 'TK', '[mã băm cũ] nâng cấp MatKhau; LanDangNhapCuoi = Now; SaveChanges()')
d.ret('TK', 'C', 'OK')
d.self_('C', 'Hủy session cũ, lưu phiên tạm vào Cache')
d.ret('C', 'V', 'Redirect(HoanTatDangNhap)')
d.msg('V', 'C', 'HoanTatDangNhap()')
d.self_('C', 'Ghi Session[Quyen, MaTK, MaGV / MaSV, HoTen, PhaiDoiMatKhau, LaTruongKhoa, LaCoVan]')
d.alt('[PhaiDoiMatKhau = true]')
d.ret('C', 'V', 'Redirect(DoiMatKhau)')
d.ret('V', 'A', 'Hiển thị form đổi mật khẩu (bắt buộc)')
d.els('[không phải đổi mật khẩu]')
d.ret('C', 'V', 'Redirect(TrangChu(Quyen))')
d.ret('V', 'A', 'Hiển thị trang chủ theo vai trò')
d.end()
d.end()
d.end()
d.end()
D.append(d)

# =====================================================================
# 2–5. QUẢN LÝ SINH VIÊN
# =====================================================================
SV_V = L('V', 'boundary', ':SinhVienView', 'Views/SinhVien/Index.cshtml')
SV_C = L('C', 'control', ':SinhVienController', 'Controllers/SinhVienController.cs')
E_SV = L('SV', 'entity', ':Sinhvien', 'Models/Sinhvien.cs – bảng Sinhvien')
E_TK = L('TK', 'entity', ':TaiKhoan', 'Models/Taikhoan.cs – bảng TaiKhoan')
E_CT = L('CT', 'entity', ':ChiTietLopHP', 'Models/ChiTietLopHP.cs – bảng ChiTietLopHP')
NOTE_SV = Q_PDT.format(ctl='SinhVienController')

d = Diagram('02 Xem danh sách sinh viên', 'Xem danh sách sinh viên',
            [L('A', 'actor', PDT), SV_V, SV_C, E_SV, E_LHC],
            code=['SinhVienController.Index(khoa, nganh, trangThai)', 'SinhVienController.LocSinhVien(...)'],
            note=NOTE_SV)
d.msg('A', 'V', 'Chọn menu "Quản lý đào tạo › Sinh viên"')
d.msg('V', 'C', 'Index(khoa, nganh, trangThai)')
d.msg('C', 'SV', 'Lấy danh sách khóa, ngành (Distinct)')
d.ret('SV', 'C', 'DSKhoa, DSNganh')
d.msg('C', 'LHC', 'OrderBy(MaLop).ToList() – cho form')
d.ret('LHC', 'C', 'DSLopHanhChinh')
d.msg('C', 'SV', 'LocSinhVien(khoa, nganh, trangThai).ToList()')
d.ret('SV', 'C', 'dsSinhVien')
d.self_('C', 'Thống kê số SV theo trạng thái học tập')
d.ret('C', 'V', 'View(dsSinhVien)')
d.ret('V', 'A', 'Hiển thị danh sách và thống kê sinh viên')
d.opt('[chọn điều kiện lọc]')
d.msg('A', 'V', 'Chọn khóa / ngành / trạng thái')
d.msg('V', 'C', 'Index(khoa, nganh, trangThai)')
d.msg('C', 'SV', 'LocSinhVien(khoa, nganh, trangThai).ToList()')
d.ret('SV', 'C', 'dsSinhVien đã lọc')
d.ret('C', 'V', 'View(dsSinhVien)')
d.ret('V', 'A', 'Hiển thị danh sách đã lọc')
d.end()
d.opt('[nhập từ khóa tìm kiếm]')
d.msg('A', 'V', 'Nhập mã SV / họ tên vào ô tìm kiếm')
d.self_('V', 'DataTables lọc các dòng trên trình duyệt')
d.ret('V', 'A', 'Hiển thị các sinh viên phù hợp')
d.end()
D.append(d)

d = Diagram('03 Thêm sinh viên', 'Thêm sinh viên',
            [L('A', 'actor', PDT), SV_V, SV_C, E_SV, E_LHC, E_TK],
            code=['SinhVienController.GetNextMaSV(khoa) [AJAX]', 'SinhVienController.LuuThongTin(form, fileAnh) – CheDo = Them',
                  'Helpers/SinhMaHelper.MaSVKeTiep', 'Helpers/TaiKhoanSinhVienHelper.TaoNeuChuaCo',
                  'Helpers/AnhDaiDienHelper (KiemTra, Luu, XoaAnhCu)'],
            note=NOTE_SV + '\nMã SV hiển thị trên form chỉ là mã dự kiến; mã thật được sinh lại ở server khi lưu. Sinh viên mới '
                           'được cấp tài khoản ngay: tên đăng nhập và mật khẩu ban đầu đều là mã SV, buộc đổi mật khẩu ở lần '
                           'đăng nhập đầu tiên.',
            ghichu=['Kiểm tra dữ liệu gồm: ModelState (SinhVienForm), khóa nhập học dạng K17, giới tính, trạng thái học tập, '
                    'lớp hành chính (nếu chọn) phải tồn tại, ảnh (.jpg/.png/.webp, ≤ 2 MB, đúng nội dung ảnh).',
                    GOM_ALT,
                    'TaoNeuChuaCo: nếu đã có tài khoản sinh viên trùng tên đăng nhập nhưng chưa gắn hồ sơ thì gắn lại tài khoản đó; '
                    'trùng với tài khoản cán bộ thì không cấp tài khoản.',
                    'Mật khẩu ban đầu băm PBKDF2 ít vòng lặp (BamMatKhauTam) để nhập hàng loạt nhanh; được nâng cấp khi sinh viên '
                    'đăng nhập. Hồ sơ và tài khoản được lưu trong cùng một lần SaveChanges().'])
d.msg('A', 'V', 'Nhấn "Thêm sinh viên"')
d.self_('V', 'moFormThem(): mở form trống')
d.ret('V', 'A', 'Hiển thị form thêm sinh viên')
d.msg('A', 'V', 'Nhập khóa nhập học (VD: K17)')
d.msg('V', 'C', 'GetNextMaSV(khoa) [AJAX]')
d.msg('C', 'SV', 'MaSVKeTiep(khoa): tìm mã lớn nhất theo tiền tố')
d.ret('SV', 'C', 'mã SV dự kiến')
d.ret('C', 'V', 'JSON { code, khoa }')
d.ret('V', 'A', 'Hiển thị mã SV dự kiến')
d.msg('A', 'V', 'Nhập thông tin, chọn lớp hành chính, ảnh; nhấn "Lưu"')
d.msg('V', 'C', 'LuuThongTin(form, fileAnh) [POST]')
d.self_('C', 'Kiểm tra ModelState, khóa, giới tính, trạng thái')
d.msg('C', 'LHC', '[có MaLop] Find(maLop)')
d.ret('LHC', 'C', 'lớp / null')
d.self_('C', 'Kiểm tra ảnh: AnhDaiDienHelper.KiemTra()')
d.alt('[dữ liệu không hợp lệ hoặc lớp hành chính không tồn tại]')
d.ret('C', 'V', 'Redirect(Index) + TempData["Error"]')
d.ret('V', 'A', 'Hiển thị thông báo lỗi')
d.els('[hợp lệ]')
d.msg('C', 'SV', 'MaSVKeTiep(khoa): sinh mã SV ở server')
d.ret('SV', 'C', 'maSV')
d.msg('C', 'TK', 'TaoNeuChuaCo(): FirstOrDefault(TenDangNhap = maSV)')
d.ret('TK', 'C', 'null – chưa có')
d.msg('C', 'TK', 'Add(tk: TenDangNhap = maSV, Quyen SinhVien, PhaiDoiMatKhau)')
d.ret('TK', 'C', 'tk')
d.self_('C', '[có ảnh] AnhDaiDienHelper.Luu(): lưu ảnh')
d.msg('C', 'SV', 'Add(sv: maSV, MaLop, TaiKhoan = tk); SaveChanges()')
d.ret('SV', 'C', 'kết quả lưu')
d.alt('[lưu thành công]')
d.ret('C', 'V', 'Redirect(Index) + "Thêm mới thành công. Mã SV, tài khoản: ..."')
d.ret('V', 'A', 'Hiển thị thông báo và danh sách mới')
d.els('[lỗi CSDL – trùng mã do thao tác đồng thời]')
d.self_('C', 'Xóa ảnh vừa lưu')
d.ret('C', 'V', 'Redirect(Index) + TempData["Error"]')
d.ret('V', 'A', 'Hiển thị thông báo lỗi')
d.end()
d.end()
D.append(d)

d = Diagram('04 Sửa sinh viên', 'Sửa thông tin sinh viên',
            [L('A', 'actor', PDT), SV_V, SV_C, E_SV, E_LHC, E_TK],
            code=['SinhVienController.LuuThongTin(form, fileAnh) – CheDo = Sua', 'Views/SinhVien/Index.cshtml (.btn-sua, data-*)'],
            note=NOTE_SV,
            ghichu=['Dữ liệu của dòng được đưa vào form từ thuộc tính data-* (chống XSS), không gọi server khi mở form.',
                    GOM_ALT,
                    'Họ tên trên tài khoản đăng nhập được cập nhật theo hồ sơ sinh viên (hiển thị trên thanh tiêu đề).',
                    'Nếu SaveChanges lỗi (DbUpdateException) thì xóa ảnh vừa lưu và báo lỗi – giống nhánh lỗi của "Thêm sinh viên".'])
d.msg('A', 'V', 'Nhấn nút "Sửa" ở dòng sinh viên')
d.self_('V', 'Đọc data-* của dòng, điền form (CheDo = sua)')
d.ret('V', 'A', 'Hiển thị form với thông tin hiện tại')
d.msg('A', 'V', 'Chỉnh thông tin, lớp hành chính (có thể chọn ảnh mới); nhấn "Lưu"')
d.msg('V', 'C', 'LuuThongTin(form, fileAnh) [POST]')
d.self_('C', 'Kiểm tra ModelState, khóa, giới tính, trạng thái')
d.msg('C', 'LHC', '[có MaLop] Find(maLop)')
d.ret('LHC', 'C', 'lớp / null')
d.self_('C', 'Kiểm tra ảnh: AnhDaiDienHelper.KiemTra()')
d.alt('[dữ liệu không hợp lệ hoặc lớp hành chính không tồn tại]')
d.ret('C', 'V', 'Redirect(Index) + TempData["Error"]')
d.ret('V', 'A', 'Hiển thị thông báo lỗi')
d.els('[hợp lệ]')
d.msg('C', 'SV', 'Find(form.MaSV)')
d.ret('SV', 'C', 'sv')
d.alt('[sv = null]')
d.ret('C', 'V', 'Redirect(Index) + "Không tìm thấy sinh viên cần cập nhật"')
d.ret('V', 'A', 'Hiển thị thông báo lỗi')
d.els('[tìm thấy]')
d.self_('C', 'Gán thông tin mới, MaLop; [có ảnh] AnhDaiDienHelper.Luu()')
d.msg('C', 'TK', '[có tài khoản] sv.TaiKhoan.HoTen = sv.HoTen')
d.ret('TK', 'C', 'OK')
d.msg('C', 'SV', 'SaveChanges()')
d.ret('SV', 'C', 'kết quả lưu')
d.self_('C', '[đổi ảnh] XoaAnhCu(): xóa ảnh cũ')
d.ret('C', 'V', 'Redirect(Index) + "Cập nhật thông tin sinh viên thành công"')
d.ret('V', 'A', 'Hiển thị thông báo và danh sách mới')
d.end()
d.end()
D.append(d)

d = Diagram('05 Xóa sinh viên', 'Xóa sinh viên',
            [L('A', 'actor', PDT), SV_V, SV_C, E_SV, E_CT, E_TK],
            code=['SinhVienController.Xoa(id) [POST]', 'Views/SinhVien/Index.cshtml (.btn-xoa, #formXoa)'],
            note=NOTE_SV + '\nXóa gửi bằng form POST kèm AntiForgeryToken. Xóa sinh viên đồng thời xóa tài khoản đăng nhập '
                           'của sinh viên đó.',
            ghichu=['Nếu SaveChanges lỗi (DbUpdateException – còn dữ liệu liên quan) thì báo "Không thể xóa sinh viên này do còn '
                    'dữ liệu liên quan", không xóa gì.',
                    'Chỉ xóa tài khoản nếu đó là tài khoản quyền SinhVien.'])
d.msg('A', 'V', 'Nhấn nút "Xóa" ở dòng sinh viên')
d.self_('V', 'confirm("Xác nhận xóa sinh viên ...?")')
d.ret('V', 'A', 'Hiển thị hộp thoại xác nhận')
d.alt('[chọn "Hủy"]')
d.msg('A', 'V', 'Nhấn "Hủy"')
d.ret('V', 'A', 'Đóng hộp thoại, không gửi yêu cầu')
d.els('[chọn "OK"]')
d.msg('A', 'V', 'Nhấn "OK"')
d.msg('V', 'C', 'Xoa(id) [POST]')
d.msg('C', 'SV', 'Find(id)')
d.ret('SV', 'C', 'sv')
d.msg('C', 'CT', 'sv.ChiTietLopHPs.Any()')
d.ret('CT', 'C', 'true / false')
d.alt('[sv = null hoặc SV đã tham gia lớp học phần]')
d.ret('C', 'V', 'Redirect(Index) + TempData["Error"]')
d.ret('V', 'A', 'Hiển thị "Không thể xóa ..."')
d.els('[được phép xóa]')
d.msg('C', 'TK', 'Find(sv.MaTK)')
d.ret('TK', 'C', 'tk')
d.msg('C', 'SV', 'Remove(sv)')
d.ret('SV', 'C', 'OK')
d.msg('C', 'TK', '[tk.Quyen = SinhVien] Remove(tk); SaveChanges()')
d.ret('TK', 'C', 'OK')
d.self_('C', 'XoaAnhCu(): xóa tệp ảnh đại diện')
d.ret('C', 'V', 'Redirect(Index) + "Xóa sinh viên thành công"')
d.ret('V', 'A', 'Hiển thị danh sách đã cập nhật')
d.end()
d.end()
D.append(d)

# =====================================================================
# 6–9. QUẢN LÝ MÔN HỌC
# =====================================================================
MH_LL = [L('A', 'actor', PDT),
         L('V', 'boundary', ':MonHocView', 'Views/MonHoc/Index.cshtml'),
         L('C', 'control', ':MonHocController', 'Controllers/MonHocController.cs'),
         L('MH', 'entity', ':Monhoc', 'Models/Monhoc.cs – bảng Monhoc')]
NOTE_MH = Q_PDT.format(ctl='MonHocController')

d = Diagram('06 Xem danh sách môn học', 'Xem danh sách môn học', MH_LL + [E_KHOA],
            code=['MonHocController.Index()'], note=NOTE_MH)
d.msg('A', 'V', 'Chọn menu "Quản lý đào tạo › Môn học"')
d.msg('V', 'C', 'Index()')
d.msg('C', 'MH', 'MaMHKeTiep(): mã môn dự kiến')
d.ret('MH', 'C', 'NextMaMH')
d.msg('C', 'K', 'OrderBy(TenKhoa).ToList() – cho form')
d.ret('K', 'C', 'DSKhoa')
d.msg('C', 'MH', 'OrderBy(MaMH).ToList()')
d.ret('MH', 'C', 'dsMonHoc')
d.ret('C', 'V', 'View(dsMonHoc)')
d.ret('V', 'A', 'Hiển thị danh sách môn học')
d.opt('[nhập từ khóa tìm kiếm]')
d.msg('A', 'V', 'Nhập mã / tên môn vào ô tìm kiếm')
d.self_('V', 'DataTables lọc các dòng trên trình duyệt')
d.ret('V', 'A', 'Hiển thị các môn học phù hợp')
d.end()
D.append(d)

d = Diagram('07 Thêm môn học', 'Thêm môn học', MH_LL + [E_KHOA],
            code=['MonHocController.LuuThongTin(form) – CheDo = Them', 'Models/FormModels.cs – MonHocForm.Validate()'],
            note=NOTE_MH + '\nKhoa quản lý môn học quyết định Trưởng khoa nào phân công giảng viên và duyệt bảng điểm '
                           'các lớp của môn.',
            ghichu=[GOM_ALT])
d.msg('A', 'V', 'Nhấn "Thêm môn học"')
d.self_('V', 'Mở form trống, hiển thị mã dự kiến (NextMaMH)')
d.ret('V', 'A', 'Hiển thị form thêm môn học')
d.msg('A', 'V', 'Nhập tên môn, số tín chỉ, khoa, tỷ lệ TX1/TX2/Thi; nhấn "Lưu"')
d.msg('V', 'C', 'LuuThongTin(form) [POST]')
d.self_('C', 'Kiểm tra ModelState (TX1 + TX2 + Thi = 100)')
d.msg('C', 'K', '[có MaKhoa] Find(maKhoa)')
d.ret('K', 'C', 'khoa / null')
d.alt('[dữ liệu không hợp lệ hoặc khoa không tồn tại]')
d.ret('C', 'V', 'Redirect(Index) + TempData["Error"]')
d.ret('V', 'A', 'Hiển thị thông báo lỗi')
d.els('[hợp lệ]')
d.msg('C', 'MH', 'MaMHKeTiep(): sinh mã môn ở server')
d.ret('MH', 'C', 'maMH')
d.msg('C', 'MH', 'Add(monHoc, MaKhoa); SaveChanges()')
d.ret('MH', 'C', 'kết quả lưu')
d.alt('[lưu thành công]')
d.ret('C', 'V', 'Redirect(Index) + "Thêm mới môn học thành công. Mã môn: ..."')
d.ret('V', 'A', 'Hiển thị thông báo và danh sách mới')
d.els('[lỗi CSDL]')
d.ret('C', 'V', 'Redirect(Index) + TempData["Error"]')
d.ret('V', 'A', 'Hiển thị thông báo lỗi')
d.end()
d.end()
D.append(d)

d = Diagram('08 Sửa môn học', 'Sửa môn học', MH_LL + [E_KHOA, E_CT, E_LS],
            code=['MonHocController.LuuThongTin(form) – CheDo = Sua', 'Helpers/DiemHelper.CapNhatTongKet',
                  'Helpers/NhatKyHelper.GhiSuaDiem'],
            note=NOTE_MH + '\nĐổi tỷ lệ điểm chỉ tính lại điểm tổng kết các lớp có bảng điểm "Đang nhập"; bảng điểm đã gửi '
                           'duyệt / đã duyệt / đã công bố giữ nguyên kết quả. Mỗi điểm tổng kết thay đổi được ghi một dòng '
                           'LichSuSuaDiem.',
            ghichu=[GOM_ALT,
                    'GhiSuaDiem chỉ thêm dòng lịch sử khi điểm tổng kết thực sự thay đổi; các dòng này được lưu cùng lần '
                    'SaveChanges() với môn học.',
                    'Nếu SaveChanges lỗi (DbUpdateException) thì báo "Không lưu được môn học", dữ liệu không thay đổi.'])
d.msg('A', 'V', 'Nhấn nút "Sửa" ở dòng môn học')
d.self_('V', 'Điền thông tin môn vào form (CheDo = sua)')
d.ret('V', 'A', 'Hiển thị form với thông tin hiện tại')
d.msg('A', 'V', 'Chỉnh tên, số tín chỉ, khoa, tỷ lệ điểm; nhấn "Lưu"')
d.msg('V', 'C', 'LuuThongTin(form) [POST]')
d.self_('C', 'Kiểm tra ModelState (TX1 + TX2 + Thi = 100)')
d.msg('C', 'K', '[có MaKhoa] Find(maKhoa)')
d.ret('K', 'C', 'khoa / null')
d.alt('[dữ liệu không hợp lệ hoặc khoa không tồn tại]')
d.ret('C', 'V', 'Redirect(Index) + TempData["Error"]')
d.ret('V', 'A', 'Hiển thị thông báo lỗi')
d.els('[hợp lệ]')
d.msg('C', 'MH', 'Find(form.MaMH)')
d.ret('MH', 'C', 'monHoc')
d.alt('[monHoc = null]')
d.ret('C', 'V', 'Redirect(Index) + "Không tìm thấy môn học cần cập nhật"')
d.ret('V', 'A', 'Hiển thị thông báo lỗi')
d.els('[tìm thấy]')
d.self_('C', 'Cập nhật tên, số tín chỉ, tỷ lệ điểm, MaKhoa')
d.opt('[tỷ lệ điểm thay đổi]')
d.msg('C', 'CT', 'Điểm các lớp của môn có bảng điểm "Đang nhập"')
d.ret('CT', 'C', 'dsDiem')
d.loop('[mỗi ct trong dsDiem]')
d.self_('C', 'Tính lại điểm tổng kết: CapNhatTongKet()')
d.msg('C', 'LS', 'GhiSuaDiem(): Add(tổng kết cũ → mới)')
d.ret('LS', 'C', 'OK')
d.end()
d.end()
d.msg('C', 'MH', 'SaveChanges()')
d.ret('MH', 'C', 'kết quả lưu')
d.ret('C', 'V', 'Redirect(Index) + "Cập nhật môn học thành công"')
d.ret('V', 'A', 'Hiển thị thông báo và danh sách mới')
d.end()
d.end()
D.append(d)

d = Diagram('09 Xóa môn học', 'Xóa môn học',
            MH_LL + [L('LHP', 'entity', ':LopHP', 'Models/LopHP.cs – bảng LopHP')],
            code=['MonHocController.Xoa(id) [POST]'], note=NOTE_MH,
            ghichu=['Nếu SaveChanges lỗi (DbUpdateException – còn dữ liệu liên quan) thì báo "Không thể xóa môn học này do còn '
                    'dữ liệu liên quan", không xóa gì.'])
d.msg('A', 'V', 'Nhấn nút "Xóa" ở dòng môn học')
d.self_('V', 'confirm("Xác nhận xóa môn học ...?")')
d.ret('V', 'A', 'Hiển thị hộp thoại xác nhận')
d.alt('[chọn "Hủy"]')
d.msg('A', 'V', 'Nhấn "Hủy"')
d.ret('V', 'A', 'Đóng hộp thoại, không gửi yêu cầu')
d.els('[chọn "OK"]')
d.msg('A', 'V', 'Nhấn "OK"')
d.msg('V', 'C', 'Xoa(id) [POST]')
d.msg('C', 'MH', 'Find(id)')
d.ret('MH', 'C', 'mh')
d.msg('C', 'LHP', 'mh.LopHPs.Any()')
d.ret('LHP', 'C', 'true / false')
d.alt('[mh = null hoặc môn học đã có lớp học phần]')
d.ret('C', 'V', 'Redirect(Index) + TempData["Error"]')
d.ret('V', 'A', 'Hiển thị "Không thể xóa ..."')
d.els('[được phép xóa]')
d.msg('C', 'MH', 'Remove(mh); SaveChanges()')
d.ret('MH', 'C', 'OK')
d.ret('C', 'V', 'Redirect(Index) + "Xóa môn học thành công"')
d.ret('V', 'A', 'Hiển thị danh sách đã cập nhật')
d.end()
d.end()
D.append(d)

# =====================================================================
# 10–13. QUẢN LÝ GIẢNG VIÊN
# =====================================================================
GV_LL = [L('A', 'actor', PDT),
         L('V', 'boundary', ':GiangVienView', 'Views/GiangVien/Index.cshtml'),
         L('C', 'control', ':GiangVienController', 'Controllers/GiangVienController.cs'),
         L('GV', 'entity', ':GiangVien', 'Models/GiangVien.cs – bảng GiangVien')]
NOTE_GV = Q_PDT.format(ctl='GiangVienController')

d = Diagram('10 Xem danh sách giảng viên', 'Xem danh sách giảng viên', GV_LL + [E_KHOA],
            code=['GiangVienController.Index(hocHam, hocVi)'], note=NOTE_GV)
d.msg('A', 'V', 'Chọn menu "Quản lý đào tạo › Giảng viên"')
d.msg('V', 'C', 'Index(hocHam, hocVi)')
d.msg('C', 'GV', 'Lấy danh sách học hàm, học vị (Distinct)')
d.ret('GV', 'C', 'DSHocHam, DSHocVi')
d.msg('C', 'GV', 'MaGVKeTiep(): mã GV dự kiến')
d.ret('GV', 'C', 'NextMaGV')
d.msg('C', 'K', 'OrderBy(TenKhoa).ToList() – cho form')
d.ret('K', 'C', 'DSKhoa')
d.msg('C', 'GV', 'Lọc theo học hàm, học vị; OrderBy(MaGV)')
d.ret('GV', 'C', 'dsGiangVien')
d.ret('C', 'V', 'View(dsGiangVien)')
d.ret('V', 'A', 'Hiển thị danh sách giảng viên')
d.opt('[chọn học hàm / học vị để lọc]')
d.msg('A', 'V', 'Chọn học hàm / học vị')
d.msg('V', 'C', 'Index(hocHam, hocVi)')
d.msg('C', 'GV', 'Lọc theo học hàm, học vị')
d.ret('GV', 'C', 'dsGiangVien đã lọc')
d.ret('C', 'V', 'View(dsGiangVien)')
d.ret('V', 'A', 'Hiển thị danh sách đã lọc')
d.end()
D.append(d)

d = Diagram('11 Thêm giảng viên', 'Thêm giảng viên', GV_LL + [E_KHOA, E_TK],
            code=['GiangVienController.LuuThongTin(form, fileAnh) – CheDo = Them', 'Helpers/MatKhauHelper.BamMatKhau (PBKDF2)'],
            note=NOTE_GV + '\nTạo tài khoản và hồ sơ giảng viên nằm trong một transaction: lỗi ở bất kỳ bước nào → '
                           'Rollback(), xóa ảnh vừa lưu, báo lỗi; dữ liệu không thay đổi.',
            ghichu=[GOM_ALT,
                    'Khoa của giảng viên dùng cho phân công giảng dạy: Trưởng khoa chỉ phân công được giảng viên thuộc khoa mình.'])
d.msg('A', 'V', 'Nhấn "Thêm giảng viên"')
d.self_('V', 'Mở form trống, hiển thị mã GV dự kiến')
d.ret('V', 'A', 'Hiển thị form thêm giảng viên')
d.msg('A', 'V', 'Nhập thông tin, khoa, mật khẩu ban đầu, chọn ảnh; nhấn "Lưu"')
d.msg('V', 'C', 'LuuThongTin(form, fileAnh) [POST]')
d.self_('C', 'Kiểm tra ModelState, giới tính, ảnh, mật khẩu ban đầu')
d.msg('C', 'K', '[có MaKhoa] Find(maKhoa)')
d.ret('K', 'C', 'khoa / null')
d.alt('[dữ liệu không hợp lệ hoặc khoa không tồn tại]')
d.ret('C', 'V', 'Redirect(Index) + TempData["Error"]')
d.ret('V', 'A', 'Hiển thị thông báo lỗi')
d.els('[hợp lệ]')
d.self_('C', '[có ảnh] AnhDaiDienHelper.Luu(); BeginTransaction()')
d.msg('C', 'GV', 'MaGVKeTiep(): sinh mã GV')
d.ret('GV', 'C', 'maGV')
d.msg('C', 'TK', 'Any(TenDangNhap = maGV)')
d.ret('TK', 'C', 'true / false')
d.alt('[tên đăng nhập đã tồn tại]')
d.self_('C', 'Rollback(); xóa ảnh vừa lưu')
d.ret('C', 'V', 'Redirect(Index) + TempData["Error"]')
d.ret('V', 'A', 'Hiển thị thông báo lỗi')
d.els('[chưa tồn tại]')
d.msg('C', 'TK', 'Add(tk: maGV, MatKhau PBKDF2, Quyen GiangVien, HoatDong); SaveChanges()')
d.ret('TK', 'C', 'tk.Id')
d.msg('C', 'GV', 'Add(gv: MaGV, MaTK = tk.Id, MaKhoa, ...); SaveChanges()')
d.ret('GV', 'C', 'OK')
d.self_('C', 'Commit()')
d.ret('C', 'V', 'Redirect(Index) + "Thêm mới GV thành công. Tên đăng nhập: ..."')
d.ret('V', 'A', 'Hiển thị thông báo và danh sách mới')
d.end()
d.end()
D.append(d)

d = Diagram('12 Sửa giảng viên', 'Sửa thông tin giảng viên', GV_LL + [E_KHOA, E_TK],
            code=['GiangVienController.LuuThongTin(form, fileAnh) – CheDo = Sua'],
            note=NOTE_GV + '\nCập nhật nằm trong một transaction: lỗi → Rollback(), xóa ảnh vừa lưu, báo lỗi.',
            ghichu=[GOM_ALT,
                    'Giảng viên đang là Trưởng khoa không được chuyển sang khoa khác (phải đổi Trưởng khoa ở trang Khoa trước).',
                    'Họ tên trên tài khoản đăng nhập được cập nhật theo hồ sơ giảng viên.'])
d.msg('A', 'V', 'Nhấn nút "Sửa" ở dòng giảng viên')
d.self_('V', 'Điền thông tin GV vào form (CheDo = sua)')
d.ret('V', 'A', 'Hiển thị form với thông tin hiện tại')
d.msg('A', 'V', 'Chỉnh thông tin, khoa (mật khẩu mới, ảnh mới nếu có); nhấn "Lưu"')
d.msg('V', 'C', 'LuuThongTin(form, fileAnh) [POST]')
d.self_('C', 'Kiểm tra ModelState, giới tính, ảnh')
d.msg('C', 'K', '[có MaKhoa] Find(maKhoa)')
d.ret('K', 'C', 'khoa / null')
d.msg('C', 'K', 'Any(MaTruongKhoa = form.MaGV, MaKhoa ≠ maKhoa)')
d.ret('K', 'C', 'true / false')
d.alt('[dữ liệu không hợp lệ hoặc khoa không tồn tại]')
d.ret('C', 'V', 'Redirect(Index) + TempData["Error"]')
d.ret('V', 'A', 'Hiển thị thông báo lỗi')
d.els('[GV đang là Trưởng khoa của khoa khác]')
d.ret('C', 'V', 'Redirect(Index) + "GV ... đang là Trưởng khoa, không thể chuyển khoa"')
d.ret('V', 'A', 'Hiển thị thông báo lỗi')
d.els('[hợp lệ]')
d.self_('C', '[có ảnh] AnhDaiDienHelper.Luu(); BeginTransaction()')
d.msg('C', 'GV', 'Find(form.MaGV)')
d.ret('GV', 'C', 'gv')
d.alt('[gv = null]')
d.self_('C', 'Rollback(); xóa ảnh vừa lưu')
d.ret('C', 'V', 'Redirect(Index) + "Không tìm thấy giảng viên cần cập nhật"')
d.ret('V', 'A', 'Hiển thị thông báo lỗi')
d.els('[tìm thấy]')
d.opt('[có nhập mật khẩu mới]')
d.msg('C', 'TK', 'Find(gv.MaTK); MatKhau = BamMatKhau(matKhauMoi)')
d.ret('TK', 'C', 'OK')
d.end()
d.msg('C', 'TK', '[có tài khoản] HoTen = gv.HoTen')
d.ret('TK', 'C', 'OK')
d.msg('C', 'GV', 'Cập nhật thông tin gv, MaKhoa; SaveChanges()')
d.ret('GV', 'C', 'OK')
d.self_('C', 'Commit(); [đổi ảnh] XoaAnhCu()')
d.ret('C', 'V', 'Redirect(Index) + "Cập nhật giảng viên thành công"')
d.ret('V', 'A', 'Hiển thị thông báo và danh sách mới')
d.end()
d.end()
D.append(d)

d = Diagram('13 Xóa giảng viên', 'Xóa giảng viên',
            GV_LL + [L('LHP', 'entity', ':LopHP', 'Models/LopHP.cs – bảng LopHP'), E_KHOA, E_LHC, E_TK],
            code=['GiangVienController.Xoa(id) [POST]'],
            note=NOTE_GV + '\nXóa giảng viên đồng thời xóa tài khoản đăng nhập của giảng viên đó.',
            ghichu=['Nếu SaveChanges lỗi (DbUpdateException – còn dữ liệu liên quan) thì báo "Không thể xóa giảng viên này do '
                    'còn dữ liệu liên quan", không xóa gì.'])
d.msg('A', 'V', 'Nhấn nút "Xóa" ở dòng giảng viên')
d.self_('V', 'confirm("Xác nhận xóa giảng viên ... và tài khoản?")')
d.ret('V', 'A', 'Hiển thị hộp thoại xác nhận')
d.alt('[chọn "Hủy"]')
d.msg('A', 'V', 'Nhấn "Hủy"')
d.ret('V', 'A', 'Đóng hộp thoại, không gửi yêu cầu')
d.els('[chọn "OK"]')
d.msg('A', 'V', 'Nhấn "OK"')
d.msg('V', 'C', 'Xoa(id) [POST]')
d.msg('C', 'GV', 'Find(id)')
d.ret('GV', 'C', 'gv')
d.msg('C', 'LHP', 'gv.LopHPs.Any()')
d.ret('LHP', 'C', 'true / false')
d.msg('C', 'K', 'Any(MaTruongKhoa = gv.MaGV)')
d.ret('K', 'C', 'true / false')
d.msg('C', 'LHC', 'Any(MaGVCoVan = gv.MaGV)')
d.ret('LHC', 'C', 'true / false')
d.alt('[gv = null hoặc GV đang phụ trách lớp học phần]')
d.ret('C', 'V', 'Redirect(Index) + TempData["Error"]')
d.ret('V', 'A', 'Hiển thị "Không thể xóa ..."')
d.els('[GV đang là Trưởng khoa hoặc cố vấn học tập]')
d.ret('C', 'V', 'Redirect(Index) + "... Hãy đổi người phụ trách trước"')
d.ret('V', 'A', 'Hiển thị thông báo lỗi')
d.els('[được phép xóa]')
d.msg('C', 'TK', 'Find(gv.MaTK)')
d.ret('TK', 'C', 'tk')
d.msg('C', 'GV', 'Remove(gv)')
d.ret('GV', 'C', 'OK')
d.msg('C', 'TK', 'Remove(tk); SaveChanges()')
d.ret('TK', 'C', 'OK')
d.self_('C', 'XoaAnhCu(): xóa tệp ảnh đại diện')
d.ret('C', 'V', 'Redirect(Index) + "Xóa giảng viên thành công"')
d.ret('V', 'A', 'Hiển thị danh sách đã cập nhật')
d.end()
d.end()
D.append(d)

# =====================================================================
# 14–17. QUẢN LÝ LỚP HỌC PHẦN
# =====================================================================
LHP_V = L('V', 'boundary', ':LopHPView', 'Views/LopHP/Index.cshtml')
LHP_C = L('C', 'control', ':LopHPController', 'Controllers/LopHPController.cs')
E_LHP = L('LHP', 'entity', ':LopHP', 'Models/LopHP.cs – bảng LopHP')
E_MH = L('MH', 'entity', ':Monhoc', 'Models/Monhoc.cs – bảng Monhoc')
E_GV = L('GV', 'entity', ':GiangVien', 'Models/GiangVien.cs – bảng GiangVien')
CHI_DANG_NHAP = ('Chỉ thao tác được khi bảng điểm của lớp còn "Đang nhập" (BangDiemHelper.ChoPhepSuaLop); bảng điểm đã gửi '
                 'duyệt, đã duyệt hoặc đã công bố thì thông tin và danh sách lớp được giữ nguyên.')

d = Diagram('14 Xem danh sách lớp học phần', 'Xem danh sách lớp học phần',
            [L('A', 'actor', PDT_GV), LHP_V, LHP_C, E_LHP, E_CT, E_MH, E_GV],
            code=['LopHPController.Index(namHoc, hocKi, thu)'],
            note=Q_PDT_GV + '\nPhòng Đào tạo thấy mọi lớp; Giảng viên chỉ thấy lớp mình phụ trách. Cột "Bảng điểm" hiển thị '
                            'trạng thái bảng điểm (Đang nhập / Chờ duyệt / Đã duyệt / Đã công bố) và dẫn tới trang bảng điểm của lớp.',
            ghichu=['Cảnh báo "lớp quá hạn nộp điểm" chỉ để Phòng Đào tạo nhắc giảng viên gửi duyệt (nút "Xem các bảng điểm '
                    'đang nhập"). Không còn nút khóa / mở khóa lớp: lớp được khóa khi bảng điểm được công bố (trang 27) và '
                    'mở lại qua chức năng mở lại bảng điểm (trang 28).'])
d.msg('A', 'V', 'Chọn menu "Lớp học phần"')
d.msg('V', 'C', 'Index(namHoc, hocKi, thu)')
d.alt('[người dùng là Giảng viên]')
d.msg('C', 'LHP', 'Lớp có MaGV = MaGV đăng nhập (kèm Monhoc); lọc năm học, học kỳ, thứ')
d.ret('LHP', 'C', 'dsLop (lớp mình phụ trách)')
d.els('[Phòng Đào tạo]')
d.msg('C', 'LHP', 'Mọi lớp (kèm Monhoc, GiangVien); lọc năm học, học kỳ, thứ')
d.ret('LHP', 'C', 'dsLop')
d.end()
d.msg('C', 'CT', 'Đếm sĩ số hiện tại của từng lớp')
d.ret('CT', 'C', 'SiSoHienTai')
d.opt('[người dùng là Phòng Đào tạo]')
d.msg('C', 'MH', 'Danh sách môn học (cho form tạo lớp)')
d.ret('MH', 'C', 'DSMonHoc')
d.msg('C', 'GV', 'Danh sách giảng viên (cho form tạo lớp)')
d.ret('GV', 'C', 'DSGiangVien')
d.msg('C', 'LHP', 'MaLHPKeTiep(); đếm lớp quá hạn, bảng điểm còn "Đang nhập"')
d.ret('LHP', 'C', 'DefaultMaLHP, SoLopQuaHan')
d.end()
d.ret('C', 'V', 'View(dsLop)')
d.ret('V', 'A', 'Hiển thị danh sách lớp và trạng thái bảng điểm')
d.opt('[chọn năm học / học kỳ / thứ để lọc]')
d.msg('A', 'V', 'Chọn điều kiện lọc')
d.msg('V', 'C', 'Index(namHoc, hocKi, thu)')
d.msg('C', 'LHP', 'Lọc lớp theo điều kiện (trong phạm vi được xem)')
d.ret('LHP', 'C', 'dsLop đã lọc')
d.ret('C', 'V', 'View(dsLop)')
d.ret('V', 'A', 'Hiển thị danh sách đã lọc')
d.end()
D.append(d)

d = Diagram('15 Tạo lớp học phần', 'Tạo lớp học phần',
            [L('A', 'actor', PDT), LHP_V, LHP_C, E_LHP, E_MH, E_GV],
            code=['LopHPController.GetNextMaLHP(namHoc, hocKi) [AJAX]', 'LopHPController.LuuThongTin(form) – CheDo = Them'],
            note=NOTE_LHP_PDT,
            ghichu=[GOM_ALT,
                    'Kiểm tra trùng lịch giảng viên bỏ qua các lớp đã khóa (bảng điểm đã công bố).',
                    'Lớp mới có TrangThai = "Mở đăng ký", bảng điểm ở trạng thái "Đang nhập". Có thể để trống giảng viên để '
                    'Trưởng khoa phân công sau (trang 24).'])
d.msg('A', 'V', 'Nhấn "Tạo lớp học phần"')
d.self_('V', 'moFormThem(): mở form, chọn năm học, học kỳ')
d.msg('V', 'C', 'GetNextMaLHP(namHoc, hocKi) [AJAX]')
d.msg('C', 'LHP', 'MaLHPKeTiep(namHoc, hocKi)')
d.ret('LHP', 'C', 'mã lớp dự kiến')
d.ret('C', 'V', 'JSON { code }')
d.ret('V', 'A', 'Hiển thị form với mã lớp dự kiến')
d.msg('A', 'V', 'Chọn môn, GV, lịch học, sĩ số, số buổi học; nhấn "Lưu"')
d.msg('V', 'C', 'LuuThongTin(form) [POST]')
d.self_('C', 'Kiểm tra ModelState, năm học, học kỳ, thứ, buổi')
d.msg('C', 'MH', 'Find(form.MaMH)')
d.ret('MH', 'C', 'monHoc')
d.msg('C', 'GV', '[có MaGV] Find(form.MaGV)')
d.ret('GV', 'C', 'giangVien')
d.msg('C', 'LHP', 'Tìm lớp trùng lịch GV (cùng năm, kỳ, thứ, buổi)')
d.ret('LHP', 'C', 'lớp trùng / null')
d.alt('[dữ liệu không hợp lệ hoặc môn / GV không tồn tại]')
d.ret('C', 'V', 'Redirect(Index) + TempData["Error"]')
d.ret('V', 'A', 'Hiển thị thông báo lỗi')
d.els('[giảng viên bị trùng lịch]')
d.ret('C', 'V', 'Redirect(Index) + "Giảng viên đã có lịch dạy lớp ..."')
d.ret('V', 'A', 'Hiển thị thông báo trùng lịch')
d.els('[hợp lệ]')
d.msg('C', 'LHP', 'MaLHPKeTiep(); Add(lhp, TrangThai = "Mở đăng ký"); SaveChanges()')
d.ret('LHP', 'C', 'kết quả lưu')
d.alt('[lưu thành công]')
d.ret('C', 'V', 'Redirect(Index) + "Tạo lớp học phần ... thành công"')
d.ret('V', 'A', 'Hiển thị thông báo và danh sách mới')
d.els('[lỗi CSDL – trùng mã do thao tác đồng thời]')
d.ret('C', 'V', 'Redirect(Index) + TempData["Error"]')
d.ret('V', 'A', 'Hiển thị thông báo lỗi')
d.end()
d.end()
D.append(d)

d = Diagram('16 Sửa lớp học phần', 'Sửa lớp học phần',
            [L('A', 'actor', PDT), LHP_V, LHP_C, E_LHP, E_CT, E_MH, E_GV, E_LS],
            code=['LopHPController.LuuThongTin(form) – CheDo = Sua', 'Helpers/BangDiemHelper.ChoPhepSuaLop',
                  'Helpers/NhatKyHelper.GhiSuaDiem'],
            note=NOTE_LHP_PDT + '\n' + CHI_DANG_NHAP,
            ghichu=[GOM_ALT,
                    'Nút "Sửa" chỉ hiện ở các lớp có bảng điểm "Đang nhập"; server vẫn kiểm tra lại.',
                    'Đổi môn học → tính lại điểm tổng kết theo tỷ lệ của môn mới; mỗi thay đổi ghi một dòng LichSuSuaDiem.'])
d.msg('A', 'V', 'Nhấn nút "Sửa" ở dòng lớp học phần')
d.self_('V', 'Điền thông tin lớp vào form (CheDo = sua)')
d.ret('V', 'A', 'Hiển thị form với thông tin hiện tại')
d.msg('A', 'V', 'Chỉnh môn, GV, lịch học, sĩ số, số buổi học; nhấn "Lưu"')
d.msg('V', 'C', 'LuuThongTin(form) [POST]')
d.self_('C', 'Kiểm tra ModelState, năm học, học kỳ, thứ, buổi')
d.msg('C', 'MH', 'Find(form.MaMH)')
d.ret('MH', 'C', 'monHoc')
d.msg('C', 'GV', '[có MaGV] Find(form.MaGV)')
d.ret('GV', 'C', 'giangVien')
d.msg('C', 'LHP', 'Find(form.MaLHP)')
d.ret('LHP', 'C', 'lhp')
d.msg('C', 'CT', 'Đếm số SV hiện có trong lớp')
d.ret('CT', 'C', 'soSVHienTai')
d.msg('C', 'LHP', 'Tìm lớp trùng lịch GV (trừ chính lớp này)')
d.ret('LHP', 'C', 'lớp trùng / null')
d.alt('[dữ liệu không hợp lệ, không tìm thấy lớp / môn / GV]')
d.ret('C', 'V', 'Redirect(Index) + TempData["Error"]')
d.ret('V', 'A', 'Hiển thị thông báo lỗi')
d.els('[bảng điểm không còn "Đang nhập" hoặc sĩ số tối đa < số SV hiện có]')
d.ret('C', 'V', 'Redirect(Index) + TempData["Error"]')
d.ret('V', 'A', 'Hiển thị thông báo lỗi')
d.els('[giảng viên bị trùng lịch]')
d.ret('C', 'V', 'Redirect(Index) + "Giảng viên đã có lịch dạy lớp ..."')
d.ret('V', 'A', 'Hiển thị thông báo trùng lịch')
d.els('[hợp lệ]')
d.self_('C', 'Cập nhật thông tin lớp (kèm số buổi học)')
d.opt('[đổi môn học]')
d.msg('C', 'CT', 'Tính lại điểm tổng kết theo tỷ lệ môn mới')
d.ret('CT', 'C', 'OK')
d.msg('C', 'LS', 'GhiSuaDiem(): Add(tổng kết cũ → mới)')
d.ret('LS', 'C', 'OK')
d.end()
d.msg('C', 'LHP', 'SaveChanges()')
d.ret('LHP', 'C', 'kết quả lưu')
d.ret('C', 'V', 'Redirect(Index) + "Cập nhật lớp học phần thành công"')
d.ret('V', 'A', 'Hiển thị thông báo và danh sách mới')
d.end()
D.append(d)

d = Diagram('17 Xóa lớp học phần', 'Xóa lớp học phần',
            [L('A', 'actor', PDT), LHP_V, LHP_C, E_LHP, E_CT],
            code=['LopHPController.Xoa(id) [POST]'],
            note=NOTE_LHP_PDT + '\nKhông xóa được lớp đã có sinh viên / điểm (CSDL đã bỏ ON DELETE CASCADE), hoặc lớp có bảng '
                                'điểm đã gửi duyệt / công bố.')
d.msg('A', 'V', 'Nhấn nút "Xóa" ở dòng lớp học phần')
d.self_('V', 'confirm("Xác nhận xóa lớp ...?")')
d.ret('V', 'A', 'Hiển thị hộp thoại xác nhận')
d.alt('[chọn "Hủy"]')
d.msg('A', 'V', 'Nhấn "Hủy"')
d.ret('V', 'A', 'Đóng hộp thoại, không gửi yêu cầu')
d.els('[chọn "OK"]')
d.msg('A', 'V', 'Nhấn "OK"')
d.msg('V', 'C', 'Xoa(id) [POST]')
d.msg('C', 'LHP', 'Find(id)')
d.ret('LHP', 'C', 'lhp')
d.msg('C', 'CT', 'lhp.ChiTietLopHPs.Any()')
d.ret('CT', 'C', 'true / false')
d.alt('[lhp = null hoặc bảng điểm đã gửi duyệt / công bố]')
d.ret('C', 'V', 'Redirect(Index) + TempData["Error"]')
d.ret('V', 'A', 'Hiển thị thông báo lỗi')
d.els('[lớp đã có sinh viên / điểm]')
d.ret('C', 'V', 'Redirect(Index) + "Không thể xóa lớp ... vì đã có SV và điểm"')
d.ret('V', 'A', 'Hiển thị thông báo lỗi')
d.els('[được phép xóa]')
d.msg('C', 'LHP', 'Remove(lhp); SaveChanges()')
d.ret('LHP', 'C', 'OK')
d.ret('C', 'V', 'Redirect(Index) + "Xóa lớp học phần thành công"')
d.ret('V', 'A', 'Hiển thị danh sách đã cập nhật')
d.end()
d.end()
D.append(d)

# =====================================================================
# 18–23. QUẢN LÝ SINH VIÊN VÀ ĐIỂM TRONG LỚP HỌC PHẦN
# =====================================================================
DS_V = L('V', 'boundary', ':DanhSachSinhVienView', 'Views/LopHP/DanhSachSinhVien.cshtml')

d = Diagram('18 Xem DS sinh viên trong lớp HP', 'Xem danh sách sinh viên trong lớp học phần',
            [L('A', 'actor', PDT_GV), DS_V, LHP_C, E_LHP, E_CT, E_SV],
            code=['LopHPController.DanhSachSinhVien(id, search)', 'BaseController.CoQuyenVoiLop(lhp)',
                  'Helpers/PhanQuyenHelper.CoTheNhapDiem', 'Helpers/QuyCheHelper.DanhGia'],
            note=Q_PDT_GV + '\nCoQuyenVoiLop: Phòng Đào tạo xem mọi lớp; Giảng viên chỉ xem lớp mình phụ trách. Điểm TB và tỷ lệ '
                            'đạt chỉ tính trên SV đã có điểm tổng kết (SV "chưa có điểm" không bị tính là 0).',
            ghichu=['Giảng viên phụ trách thấy ô nhập điểm và nút "Kiểm tra & gửi duyệt" (trang 25) khi bảng điểm "Đang nhập"; '
                    'Phòng Đào tạo thấy nút thêm / xóa sinh viên. Bảng điểm bị trả lại thì hiện lý do trả lại (LyDoTraLai).',
                    'Điều kiện [Giảng viên và lhp.MaGV ≠ MaGV đăng nhập] là BaseController.CoQuyenVoiLop(lhp). Cờ '
                    'CoTheNhapDiem = GV phụ trách lớp và bảng điểm "Đang nhập"; CoTheSuaDanhSach = Phòng Đào tạo và bảng điểm '
                    '"Đang nhập". Kiểm tra quyền được ghi thành điều kiện của khối alt / thông điệp trả về, không vẽ thành '
                    'controller tự gọi.',
                    'Cấm thi khi tỷ lệ buổi vắng vượt mức cho phép theo số buổi học của lớp (QuyCheHelper.BiCamThi).'])
d.msg('A', 'V', 'Chọn lớp, nhấn "Danh sách sinh viên"')
d.msg('V', 'C', 'DanhSachSinhVien(id, search)')
d.msg('C', 'LHP', 'Find(id)')
d.ret('LHP', 'C', 'lhp')
d.alt('[lhp = null]')
d.ret('C', 'V', 'HttpNotFound() – 404')
d.ret('V', 'A', 'Hiển thị trang lỗi')
d.els('[Giảng viên và lhp.MaGV ≠ MaGV đăng nhập]')
d.ret('C', 'V', 'HTTP 403')
d.ret('V', 'A', 'Hiển thị "Bạn không có quyền truy cập lớp này"')
d.els('[Phòng Đào tạo hoặc GV phụ trách lớp]')
d.msg('C', 'CT', 'Where(MaLHP = id, theo search), Include(Sinhvien)')
d.ret('CT', 'C', 'dsSinhVienTrongLop')
d.self_('C', 'Tính điểm TB, tỷ lệ đạt (chỉ SV đã có điểm)')
d.opt('[Phòng Đào tạo và bảng điểm "Đang nhập"]')
d.msg('C', 'SV', 'Lấy SV chưa có trong lớp')
d.ret('SV', 'C', 'DSSinhVienNgoaiLop')
d.end()
d.ret('C', 'V', 'View(dsSinhVienTrongLop) + cờ CoTheNhapDiem, CoTheSuaDanhSach')
d.self_('V', 'QuyCheHelper.DanhGia(): Đạt / Không đạt / Cấm thi / Chưa có điểm')
d.ret('V', 'A', 'Hiển thị danh sách, điểm, kết quả, trạng thái bảng điểm')
d.opt('[chọn tab lọc kết quả]')
d.msg('A', 'V', 'Chọn tab "Không đạt" / "Cấm thi" / ...')
d.self_('V', 'DataTables lọc theo kết quả (data-kq)')
d.ret('V', 'A', 'Hiển thị các sinh viên phù hợp')
d.end()
d.end()
D.append(d)

d = Diagram('19 Thêm SV vào lớp HP', 'Thêm sinh viên vào lớp học phần',
            [L('A', 'actor', PDT), DS_V, LHP_C, E_LHP, E_CT, E_SV],
            code=['LopHPController.ThemNhieuSinhVien(maLHP, selectedMaSV[]) [POST]', 'LopHPController.TrungLich(maSV, lop)'],
            note=NOTE_LHP_PDT + '\n' + CHI_DANG_NHAP + ' SV mới vào lớp có điểm để trống ("chưa có điểm"), số buổi vắng = 0.')
d.msg('A', 'V', 'Nhấn "Thêm sinh viên"')
d.self_('V', 'Mở hộp thoại danh sách SV ngoài lớp')
d.ret('V', 'A', 'Hiển thị danh sách SV chưa có trong lớp')
d.msg('A', 'V', 'Tìm, tích chọn sinh viên; nhấn "Thêm vào lớp"')
d.msg('V', 'C', 'ThemNhieuSinhVien(maLHP, selectedMaSV[]) [POST]')
d.msg('C', 'LHP', 'Find(maLHP)')
d.ret('LHP', 'C', 'lop')
d.alt('[lop = null]')
d.ret('C', 'V', 'HttpNotFound() – 404')
d.ret('V', 'A', 'Hiển thị trang lỗi')
d.els('[bảng điểm đã gửi duyệt / công bố hoặc chưa chọn sinh viên]')
d.ret('C', 'V', 'Redirect(DanhSachSinhVien) + TempData["Error"]')
d.ret('V', 'A', 'Hiển thị thông báo lỗi')
d.els('[hợp lệ]')
d.msg('C', 'CT', 'Lấy mã SV đang có trong lớp')
d.ret('CT', 'C', 'maTrongLop')
d.msg('C', 'SV', 'Lọc các mã SV được chọn có tồn tại')
d.ret('SV', 'C', 'svTonTai')
d.loop('[mỗi sinh viên trong svTonTai]')
d.msg('C', 'CT', 'TrungLich(maSV, lop)')
d.ret('CT', 'C', 'true / false')
d.self_('C', 'Bỏ qua nếu đã trong lớp / trùng lịch, ngược lại đưa vào dsThem')
d.end()
d.alt('[số SV trong lớp + dsThem > SiSoToiDa]')
d.ret('C', 'V', 'Redirect + "Vượt sĩ số tối đa ... Chưa thêm sinh viên nào"')
d.ret('V', 'A', 'Hiển thị thông báo lỗi')
d.els('[không vượt sĩ số]')
d.msg('C', 'CT', 'Add(ChiTietLopHP: điểm = null, SoBuoiVang = 0); SaveChanges()')
d.ret('CT', 'C', 'OK')
d.ret('C', 'V', 'Redirect + "Đã thêm N SV" (+ số SV bỏ qua do trùng lịch)')
d.ret('V', 'A', 'Hiển thị danh sách lớp đã cập nhật')
d.end()
d.end()
D.append(d)

d = Diagram('20 Cập nhật điểm, số buổi vắng', 'Cập nhật điểm, số buổi vắng',
            [L('A', 'actor', GIANG_VIEN), DS_V, LHP_C, E_LHP, E_CT, E_MH, E_LS],
            code=['LopHPController.CapNhatDiem(form) [POST]', 'Models/FormModels.cs – CapNhatDiemForm ([Range(0,10)])',
                  'Helpers/DiemHelper.CapNhatTongKet (làm tròn 1 chữ số)', 'Helpers/NhatKyHelper.GhiSuaDiem'],
            note=NOTE_LHP_GV + '\nĐiểm tổng kết = TX1×%TX1 + TX2×%TX2 + Thi×%Thi (tỷ lệ theo môn học), làm tròn 1 chữ số; '
                               'thiếu một đầu điểm → "chưa có điểm".',
            ghichu=[GOM_ALT,
                    'Chỉ nhập được khi bảng điểm "Đang nhập". Bảng điểm đã gửi duyệt / đã duyệt / đã công bố thì phải được '
                    'Trưởng khoa / Phòng Đào tạo trả lại hoặc mở lại (trang 26, 28) mới sửa được điểm.',
                    'Mỗi lần lưu ghi một dòng LichSuSuaDiem (người sửa, thời gian, giá trị cũ → mới), xem ở mục "Lịch sử sửa điểm".'])
d.msg('A', 'V', 'Nhập TX1, TX2, Thi, số buổi vắng; nhấn "Lưu điểm"')
d.msg('V', 'C', 'CapNhatDiem(form: maLHP, maSV, điểm, số buổi vắng) [POST]')
d.msg('C', 'LHP', 'Find(form.MaLHP)')
d.ret('LHP', 'C', 'lhp')
d.self_('C', 'Kiểm tra ModelState: điểm 0–10, số buổi vắng ≥ 0')
d.msg('C', 'CT', 'FirstOrDefault(MaLHP, MaSV)')
d.ret('CT', 'C', 'ct')
d.alt('[lhp = null hoặc lhp.MaGV ≠ MaGV đăng nhập]')
d.ret('C', 'V', 'HttpNotFound() / HTTP 403')
d.ret('V', 'A', 'Hiển thị trang lỗi')
d.els('[bảng điểm không "Đang nhập", điểm ngoài 0–10 hoặc SV không thuộc lớp]')
d.ret('C', 'V', 'Redirect(DanhSachSinhVien) + TempData["Error"]')
d.ret('V', 'A', 'Hiển thị thông báo lỗi')
d.els('[hợp lệ]')
d.self_('C', 'Giữ giá trị cũ; gán điểm, số buổi vắng (ô trống = chưa có điểm)')
d.msg('C', 'MH', 'Lấy tỷ lệ TX1, TX2, Thi của môn')
d.ret('MH', 'C', 'tỷ lệ điểm')
d.self_('C', 'Tính điểm tổng kết: CapNhatTongKet()')
d.msg('C', 'LS', 'GhiSuaDiem(): Add(cũ → mới, "Nhập điểm trên web")')
d.ret('LS', 'C', 'OK')
d.msg('C', 'CT', 'SaveChanges()')
d.ret('CT', 'C', 'OK')
d.ret('C', 'V', 'Redirect(DanhSachSinhVien) + "Cập nhật điểm thành công"')
d.ret('V', 'A', 'Hiển thị điểm tổng kết, điểm chữ mới')
d.end()
D.append(d)

d = Diagram('21 Xóa SV khỏi lớp HP', 'Xóa sinh viên khỏi lớp học phần',
            [L('A', 'actor', PDT), DS_V, LHP_C, E_LHP, E_CT, E_PK],
            code=['LopHPController.XoaSinhVienKhoiLop(maLHP, maSV) [POST]'],
            note=NOTE_LHP_PDT + '\n' + CHI_DANG_NHAP + ' Xóa sinh viên khỏi lớp thì điểm của sinh viên trong lớp đó cũng bị xóa.')
d.msg('A', 'V', 'Nhấn nút "Xóa khỏi lớp" ở dòng sinh viên')
d.self_('V', 'confirm("Xóa sinh viên ... khỏi lớp?")')
d.ret('V', 'A', 'Hiển thị hộp thoại xác nhận')
d.alt('[chọn "Hủy"]')
d.msg('A', 'V', 'Nhấn "Hủy"')
d.ret('V', 'A', 'Đóng hộp thoại, không gửi yêu cầu')
d.els('[chọn "OK"]')
d.msg('A', 'V', 'Nhấn "OK"')
d.msg('V', 'C', 'XoaSinhVienKhoiLop(maLHP, maSV) [POST]')
d.msg('C', 'LHP', 'Find(maLHP)')
d.ret('LHP', 'C', 'lhp')
d.alt('[lhp = null]')
d.ret('C', 'V', 'HttpNotFound() – 404')
d.ret('V', 'A', 'Hiển thị trang lỗi')
d.els('[bảng điểm đã gửi duyệt / công bố]')
d.ret('C', 'V', 'Redirect + "Bảng điểm lớp đã gửi duyệt / công bố ..."')
d.ret('V', 'A', 'Hiển thị thông báo lỗi')
d.els('[bảng điểm "Đang nhập"]')
d.msg('C', 'CT', 'FirstOrDefault(MaLHP, MaSV)')
d.ret('CT', 'C', 'ct')
d.msg('C', 'PK', 'ct.PhucKhaos.Any()')
d.ret('PK', 'C', 'true / false')
d.alt('[SV đã có đơn phúc khảo ở lớp này]')
d.ret('C', 'V', 'Redirect + "SV ... đã có đơn phúc khảo nên không thể xóa"')
d.ret('V', 'A', 'Hiển thị thông báo lỗi')
d.els('[chưa có đơn phúc khảo]')
d.msg('C', 'CT', '[ct ≠ null] Remove(ct); SaveChanges()')
d.ret('CT', 'C', 'OK')
d.ret('C', 'V', 'Redirect(DanhSachSinhVien) + "Đã xóa SV ... khỏi lớp"')
d.ret('V', 'A', 'Hiển thị danh sách lớp đã cập nhật')
d.end()
d.end()
d.end()
D.append(d)

d = Diagram('22 Nhập điểm từ Excel', 'Nhập điểm lớp học phần từ Excel',
            [L('A', 'actor', GIANG_VIEN), DS_V, LHP_C, E_LHP, E_CT, E_LS],
            code=['LopHPController.ImportExcelSinhVien(maLHP, fileExcel) [POST]',
                  'Helpers/ExcelHelper (KiemTraFile, MoSheetDau, DocSoThuc...)', 'Helpers/NhatKyHelper.GhiSuaDiem'],
            note=NOTE_LHP_GV + '\nCột tệp: Mã SV | Họ tên | Số buổi vắng | TX1 | TX2 | Thi. Ô trống giữ nguyên điểm cũ. Chỉ cập '
                               'nhật điểm SV đã có trong lớp (danh sách lớp do Phòng Đào tạo quản lý). Có dòng lỗi thì không '
                               'lưu dòng nào ("tất cả hoặc không").',
            ghichu=['Không còn thêm sinh viên vào lớp qua tệp Excel: mã SV không thuộc lớp được báo là dòng lỗi.',
                    'Các dòng LichSuSuaDiem chỉ được thêm vào DbContext; chúng được ghi xuống CSDL cùng transaction với điểm, '
                    'nên tệp có lỗi thì cả điểm lẫn lịch sử đều không được lưu.'])
d.msg('A', 'V', 'Chọn tệp Excel; nhấn "Nhập Excel"')
d.msg('V', 'C', 'ImportExcelSinhVien(maLHP, fileExcel) [POST]')
d.msg('C', 'LHP', 'Find(maLHP)')
d.ret('LHP', 'C', 'lhp')
d.self_('C', 'ExcelHelper.KiemTraFile(); MoSheetDau()')
d.alt('[lhp = null hoặc lhp.MaGV ≠ MaGV đăng nhập]')
d.ret('C', 'V', 'HttpNotFound() / HTTP 403')
d.ret('V', 'A', 'Hiển thị trang lỗi')
d.els('[bảng điểm không "Đang nhập" hoặc tệp không hợp lệ]')
d.ret('C', 'V', 'Redirect(DanhSachSinhVien) + TempData["Error"]')
d.ret('V', 'A', 'Hiển thị thông báo lỗi')
d.els('[hợp lệ]')
d.msg('C', 'CT', 'Lấy chi tiết lớp hiện có (theo MaSV)')
d.ret('CT', 'C', 'ctTrongLop')
d.loop('[mỗi dòng dữ liệu trong sheet]')
d.self_('C', 'Đọc, kiểm tra điểm 0–10, vắng ≥ 0, mã SV không lặp')
d.alt('[dòng hợp lệ và SV có trong lớp]')
d.self_('C', 'Cập nhật các ô có giá trị; tính lại điểm tổng kết')
d.msg('C', 'LS', 'GhiSuaDiem(): Add(cũ → mới, "Nhập điểm từ Excel")')
d.ret('LS', 'C', 'OK')
d.els('[dòng lỗi hoặc SV không thuộc lớp]')
d.self_('C', 'Ghi lỗi dòng vào dsLoi')
d.end()
d.end()
d.alt('[có dòng lỗi hoặc tệp không có dữ liệu]')
d.ret('C', 'V', 'Redirect + DanhSachLoi (không lưu dòng nào)')
d.ret('V', 'A', 'Hiển thị lỗi theo từng dòng')
d.els('[không có lỗi]')
d.msg('C', 'CT', 'BeginTransaction(); SaveChanges(); Commit()')
d.ret('CT', 'C', 'OK')
d.ret('C', 'V', 'Redirect + "Đã cập nhật điểm cho N sinh viên"')
d.ret('V', 'A', 'Hiển thị danh sách lớp đã cập nhật')
d.end()
d.end()
D.append(d)

d = Diagram('23 Xuất Excel DS, điểm lớp', 'Xuất Excel danh sách / điểm lớp học phần',
            [L('A', 'actor', PDT_GV), DS_V, LHP_C, E_LHP, E_KHOA, E_CT],
            code=['LopHPController.XuatExcelSinhVien(id) [GET]', 'BaseController.CoTheXemLop → PhanQuyenHelper.CoTheXemLop',
                  'BaseController.MaKhoaTruongKhoa → PhanQuyenHelper.KhoaLamTruong', 'Helpers/ExcelHelper.TaoFile'],
            note=Q_PDT_GV + '\nCoTheXemLop: Phòng Đào tạo xuất được mọi lớp; Giảng viên xuất lớp mình dạy; Trưởng khoa xuất '
                            'được các lớp có môn thuộc khoa mình. Tệp xuất có cùng thứ tự cột với tệp nhập điểm → có thể xuất, '
                            'nhập điểm rồi nhập lại.')
d.msg('A', 'V', 'Nhấn "Xuất Excel"')
d.msg('V', 'C', 'XuatExcelSinhVien(id) [GET]')
d.msg('C', 'LHP', 'Find(id)')
d.ret('LHP', 'C', 'lhp')
d.alt('[lhp = null]')
d.ret('C', 'V', 'HttpNotFound() – 404')
d.ret('V', 'A', 'Hiển thị trang lỗi')
d.els('[tìm thấy]')
d.opt('[người dùng là Giảng viên]')
d.msg('C', 'K', 'KhoaLamTruong(MaGV): Where(MaTruongKhoa = MaGV)')
d.ret('K', 'C', 'maKhoaTruongKhoa / null')
d.end()
d.alt('[GV không dạy lớp (lhp.MaGV ≠ MaGV) và khoa của môn ≠ maKhoaTruongKhoa]')
d.ret('C', 'V', 'HTTP 403')
d.ret('V', 'A', 'Hiển thị "Bạn không có quyền xuất bảng điểm lớp này"')
d.els('[Phòng Đào tạo, GV dạy lớp hoặc Trưởng khoa của môn]')
d.msg('C', 'CT', 'Lấy SV và điểm: Where(MaLHP = id), Include(Sinhvien)')
d.ret('CT', 'C', 'dsSinhVien')
d.self_('C', 'ExcelHelper.TaoFile(): tạo tệp .xlsx kèm điểm chữ')
d.ret('C', 'V', 'File(DSSV_<MaLHP>_<thời gian>.xlsx)')
d.ret('V', 'A', 'Trình duyệt tải tệp Excel về máy')
d.end()
d.end()
D.append(d)


# =====================================================================
# 24–34. CHỨC NĂNG MỚI THEO MÔ HÌNH 6 TÁC NHÂN (xem bieu_do_6_tac_nhan.py)
# =====================================================================
PHAN2 = len(D)
them_bieu_do(D)

# =====================================================================
# 35–41. CÁC CA SỬ DỤNG CÒN LẠI CỦA 6 TÁC NHÂN (xem bieu_do_bo_sung.py)
# =====================================================================
PHAN3 = len(D)
them_bieu_do_bo_sung(D)

# Trang không vẽ ô "Tiền điều kiện" dưới biểu đồ (người dùng đã xóa ô này trên bản vẽ ở trang 02, 03 – 07/12/2026);
# nội dung chuyển sang mục Ghi chú của file phân tích, thứ tự giữ nguyên.
KHONG_VE_O_GHI_CHU = {'02', '03'}
for _dg in D:
    if _dg.page[:2] in KHONG_VE_O_GHI_CHU and _dg.note:
        _dg.ghichu = _dg.note.split('\n') + _dg.ghichu
        _dg.note = None


# =====================================================================
# BẢNG THAY ĐỔI (in vào file phân tích)
# =====================================================================
# Trang → (controller / action, thay đổi so với bộ 23 biểu đồ cũ của báo cáo – bản vẽ cho quyền Admin)
CAP_NHAT = {
    '01': ('HeThongController.DangNhap [GET, POST]',
           'Cập nhật: thêm nhánh tài khoản bị khóa; tra vai trò Trưởng khoa (:Khoa), cố vấn (:LopHanhChinh), hồ sơ sinh viên '
           '(:Sinhvien); chuyển tới trang chủ theo vai trò hoặc buộc đổi mật khẩu lần đầu.'),
    '02': ('SinhVienController.Index, LocSinhVien', 'Cập nhật: tác nhân Admin → Cán bộ Phòng Đào tạo; nạp lớp hành chính cho form.'),
    '03': ('SinhVienController.GetNextMaSV [AJAX], LuuThongTin [POST]',
           'Cập nhật: tác nhân → Phòng Đào tạo; kiểm tra lớp hành chính; tạo tài khoản sinh viên (tên đăng nhập = mã SV, '
           'bắt buộc đổi mật khẩu) cùng hồ sơ.'),
    '04': ('SinhVienController.LuuThongTin [POST]',
           'Cập nhật: tác nhân → Phòng Đào tạo; kiểm tra lớp hành chính; đồng bộ họ tên sang tài khoản.'),
    '05': ('SinhVienController.Xoa [POST]', 'Cập nhật: tác nhân → Phòng Đào tạo; xóa kèm tài khoản sinh viên.'),
    '06': ('MonHocController.Index', 'Cập nhật: tác nhân → Phòng Đào tạo; môn học thuộc khoa (nạp danh sách khoa).'),
    '07': ('MonHocController.LuuThongTin [POST]', 'Cập nhật: tác nhân → Phòng Đào tạo; kiểm tra khoa của môn.'),
    '08': ('MonHocController.LuuThongTin [POST]',
           'Cập nhật: tác nhân → Phòng Đào tạo; kiểm tra khoa; tính lại tổng kết các lớp có bảng điểm "Đang nhập" và ghi '
           'lịch sử sửa điểm (loop).'),
    '09': ('MonHocController.Xoa [POST]', 'Cập nhật: tác nhân → Phòng Đào tạo.'),
    '10': ('GiangVienController.Index', 'Cập nhật: tác nhân → Phòng Đào tạo; giảng viên thuộc khoa (nạp danh sách khoa).'),
    '11': ('GiangVienController.LuuThongTin [POST]',
           'Cập nhật: tác nhân → Phòng Đào tạo; kiểm tra khoa; tài khoản giảng viên tạo ở trạng thái hoạt động.'),
    '12': ('GiangVienController.LuuThongTin [POST]',
           'Cập nhật: tác nhân → Phòng Đào tạo; kiểm tra khoa; chặn chuyển khoa giảng viên đang là Trưởng khoa.'),
    '13': ('GiangVienController.Xoa [POST]',
           'Cập nhật: tác nhân → Phòng Đào tạo; chặn xóa giảng viên đang là Trưởng khoa hoặc cố vấn học tập.'),
    '14': ('LopHPController.Index', 'Cập nhật: Admin → Phòng Đào tạo; giảng viên chỉ thấy lớp mình dạy; hiện trạng thái bảng điểm.'),
    '15': ('LopHPController.GetNextMaLHP [AJAX], LuuThongTin [POST]', 'Cập nhật: tác nhân → Phòng Đào tạo; nhập thêm số buổi học.'),
    '16': ('LopHPController.LuuThongTin [POST]',
           'Cập nhật: tác nhân → Phòng Đào tạo; "lớp đã khóa" → bảng điểm không còn "Đang nhập"; tính lại tổng kết, ghi '
           'lịch sử sửa điểm.'),
    '17': ('LopHPController.Xoa [POST]',
           'Cập nhật: tác nhân → Phòng Đào tạo; "lớp đã khóa" → bảng điểm đã gửi duyệt / công bố.'),
    '18': ('LopHPController.DanhSachSinhVien',
           'Cập nhật: Admin → Phòng Đào tạo; giảng viên chỉ xem lớp mình dạy; Phòng Đào tạo thêm SV khi bảng điểm "Đang nhập".'),
    '19': ('LopHPController.ThemNhieuSinhVien [POST]',
           'Cập nhật: tác nhân → Phòng Đào tạo; "lớp đã khóa" → bảng điểm đã gửi duyệt / công bố.'),
    '20': ('LopHPController.CapNhatDiem [POST]',
           'Cập nhật: chỉ giảng viên dạy lớp, khi bảng điểm "Đang nhập"; mỗi lần sửa ghi lịch sử sửa điểm.'),
    '21': ('LopHPController.XoaSinhVienKhoiLop [POST]',
           'Cập nhật: tác nhân → Phòng Đào tạo; chặn khi bảng điểm đã gửi duyệt / công bố hoặc SV đã có đơn phúc khảo.'),
    '22': ('LopHPController.ImportExcelSinhVien [POST]',
           'Cập nhật (đổi tên từ "Nhập SV, điểm từ Excel"): chỉ giảng viên dạy lớp; chỉ cập nhật điểm SV có trong lớp, '
           'không thêm SV; ghi lịch sử sửa điểm.'),
    '23': ('LopHPController.XuatExcelSinhVien [GET]',
           'Cập nhật: Phòng Đào tạo, giảng viên dạy lớp hoặc Trưởng khoa của khoa quản lý môn.'),
    '24': ('TruongKhoaController.PhanCong [GET], LuuPhanCong [POST]',
           'Thêm mới: Trưởng khoa phân công giảng viên cho lớp học phần của khoa (kiểm tra trùng lịch).'),
    '25': ('BangDiemController.ChiTiet [GET], GuiDuyet [POST]',
           'Thêm mới: giảng viên gửi bảng điểm cho Trưởng khoa duyệt (Đang nhập → Chờ duyệt).'),
    '26': ('BangDiemController.ChiTiet [GET], Duyet [POST], TraLai [POST]',
           'Thêm mới: Trưởng khoa duyệt (→ Đã duyệt) hoặc trả lại (→ Đang nhập) bảng điểm.'),
    '27': ('BangDiemController.ChiTiet [GET], CongBo [POST], CongBoNhieu [POST]',
           'Thêm mới: Phòng Đào tạo công bố bảng điểm đã duyệt (→ Đã công bố), thay cho khóa lớp.'),
    '28': ('BangDiemController.ChiTiet [GET], MoLai [POST]',
           'Thêm mới: Phòng Đào tạo mở lại bảng điểm đã công bố (→ Đang nhập) kèm lý do.'),
    '29': ('CongSinhVienController.PhucKhao [GET], GuiPhucKhao [POST]', 'Thêm mới: sinh viên gửi đơn phúc khảo trong thời hạn.'),
    '30': ('PhucKhaoController.Index [GET], ChuyenGV [POST], TuChoi [POST]',
           'Thêm mới: Phòng Đào tạo chuyển đơn phúc khảo cho giảng viên hoặc từ chối.'),
    '31': ('PhucKhaoController.Index [GET], ChamLai [POST]',
           'Thêm mới: giảng viên chấm phúc khảo, cập nhật điểm thi và ghi lịch sử sửa điểm.'),
    '32': ('CongSinhVienController.KetQua [GET]', 'Thêm mới: sinh viên xem kết quả học tập, điểm tích lũy, cảnh báo học vụ.'),
    '33': ('CoVanController.Index [GET], Lop [GET]', 'Thêm mới: cố vấn học tập theo dõi kết quả sinh viên lớp mình.'),
    '34': ('BaoCaoController.KhongDat [GET], XuatKhongDat [GET]',
           'Thêm mới: danh sách sinh viên không đạt, cấm thi theo phạm vi của vai trò; xuất Excel.'),
    '35': ('HeThongController.DoiMatKhau [GET, POST]; bộ lọc YeuCauQuyenAttribute',
           'Thêm mới: đổi mật khẩu; bộ lọc [YeuCauQuyen] buộc đổi mật khẩu được cấp trước khi dùng chức năng khác.'),
    '36': ('CongSinhVienController.LichHoc [GET]', 'Thêm mới: sinh viên xem lịch học theo học kỳ.'),
    '37': ('BaoCaoController.PhoDiem [GET], XuatThongKe [GET]',
           'Thêm mới: Lãnh đạo trường xem phổ điểm, tỷ lệ đạt theo môn / giảng viên / lớp; xuất Excel.'),
    '38': ('TaiKhoanController.Index [GET], Them [POST]',
           'Thêm mới: Quản trị hệ thống xem danh sách, tạo tài khoản Quản trị / Phòng Đào tạo / Lãnh đạo.'),
    '39': ('TaiKhoanController.KhoaMo [POST], DatLaiMatKhau [POST]',
           'Thêm mới: khóa / mở khóa tài khoản, đặt lại mật khẩu tạm.'),
    '40': ('KhoaController.Index [GET], Luu [POST]', 'Thêm mới: thêm / sửa khoa, bổ nhiệm Trưởng khoa (Khoa.MaTruongKhoa).'),
    '41': ('LopHanhChinhController.Index [GET], Luu [POST]',
           'Thêm mới: thêm / sửa lớp hành chính, gán cố vấn học tập (LopHanhChinh.MaGVCoVan).'),
}

# Thay đổi ở lần rà soát theo yêu cầu của giảng viên hướng dẫn (trang không có ở đây thì không đổi ở lần này)
SUA_LAN_NAY = {
    '14': 'Bỏ tự gọi "chỉ lấy lớp có MaGV = Session[MaGV]" → alt [Giảng viên] / [Phòng Đào tạo], mỗi nhánh một truy vấn :LopHP.',
    '18': 'Bỏ tự gọi CoQuyenVoiLop() và tự gọi tính cờ → guard [Giảng viên và lhp.MaGV ≠ MaGV đăng nhập] → 403; '
          'cờ CoTheNhapDiem, CoTheSuaDanhSach ghi trên thông điệp trả về View(...).',
    '20': 'Bỏ tự gọi kiểm tra GV phụ trách → guard [lhp = null hoặc lhp.MaGV ≠ MaGV đăng nhập]; tự gọi còn lại chỉ kiểm tra ModelState.',
    '22': 'Bỏ tự gọi kiểm tra GV phụ trách → guard [lhp = null hoặc lhp.MaGV ≠ MaGV đăng nhập]; tự gọi còn lại chỉ kiểm tra tệp.',
    '23': 'Bỏ tự gọi CoTheXemLop() → tra :Khoa (KhoaLamTruong) rồi guard [GV không dạy lớp và khoa của môn ≠ '
          'maKhoaTruongKhoa] → 403.',
    '25': 'Bỏ 2 tự gọi CoTheNhapDiem → tra :Khoa, guard [lhp.MaGV ≠ MaGV và khoa của môn ≠ maKhoa] → 403; GuiDuyet: guard '
          '[lhp.MaGV ≠ MaGV hoặc bảng điểm ≠ "Đang nhập"]; cờ CoTheGuiDuyet ghi trên View(...).',
    '26': 'Bỏ 3 tự gọi CoTheXemLop / CoTheDuyet → tra MaKhoaTruongKhoa ở ChiTiet, Duyet, TraLai; guard [khoa của môn ≠ maKhoa '
          'hoặc bảng điểm ≠ "Chờ duyệt"]; cờ CoTheDuyet, CoTheTraLai ghi trên View(...).',
    '27': 'Bỏ tự gọi tính CoTheCongBo → cờ ghi trên View(...) (bảng điểm "Đã duyệt").',
    '28': 'Bỏ tự gọi CoTheMoLai và tự gọi kiểm tra trạng thái → guard [bảng điểm ≠ "Đã công bố" hoặc lý do dưới 5 / trên 450 ký tự]; '
          'cờ CoTheMoLai ghi trên View(...).',
    '32': 'Chỉ sửa ghi chú: nêu đủ 4 điều kiện cảnh báo học vụ (QuyCheHelper).',
    '33': 'Sửa luồng: alt [không cố vấn lớp nào] / [đúng 1 lớp] Redirect / [nhiều lớp] tác nhân chọn lớp rồi mới gọi Lop(id); '
          'kiểm tra cố vấn thành guard [lop.MaGVCoVan ≠ MaGV] → 403; tab lọc nằm trong nhánh hợp lệ.',
    '34': 'Bỏ tự gọi "giới hạn phạm vi" → phạm vi theo vai trò ghi trong thông điệp TruyVan(boLoc) tới :ChiTietLopHP.',
    '35': 'Thêm mới.', '36': 'Thêm mới.', '37': 'Thêm mới.', '38': 'Thêm mới.', '39': 'Thêm mới.', '40': 'Thêm mới.',
    '41': 'Thêm mới.',
}

THU_TU_TAC_NHAN = ['Người dùng', 'Quản trị hệ thống', 'Cán bộ Phòng Đào tạo', 'Giảng viên', 'Trưởng khoa',
                   'Cố vấn học tập', 'Sinh viên', 'Lãnh đạo trường']


def rut_gon(ds):
    """[2, 3, 4, 7] → '02–04, 07'."""
    nhom, kq = [], []
    for n in ds:
        if nhom and n == nhom[-1] + 1:
            nhom.append(n)
        else:
            if nhom:
                kq.append(nhom)
            nhom = [n]
    if nhom:
        kq.append(nhom)
    return ', '.join('%02d' % g[0] if len(g) == 1 else '%02d–%02d' % (g[0], g[-1]) for g in kq)


def trang_theo_tac_nhan():
    """Tác nhân → danh sách trang; 'Phòng Đào tạo / Giảng viên' được tính cho cả hai tác nhân."""
    kq = {}
    for dg in D:
        for ten in dg.lls[0][2].split(' / '):
            ten = {'Phòng Đào tạo': 'Cán bộ Phòng Đào tạo', 'Lãnh đạo': 'Lãnh đạo trường'}.get(ten, ten)
            kq.setdefault(ten, []).append(int(dg.page[:2]))
    return kq


def kiem_tra_tra_ve():
    """Trang có lời gọi a→b nhiều hơn thông điệp trả về b→a (vi phạm 'mọi lời gọi có thông điệp trả về')."""
    loi = []
    for dg in D:
        goi, tra = {}, {}
        for st in dg.steps:
            if st['t'] == 'msg':
                goi[(st['a'], st['b'])] = goi.get((st['a'], st['b']), 0) + 1
            elif st['t'] == 'ret':
                tra[(st['b'], st['a'])] = tra.get((st['b'], st['a']), 0) + 1
        loi += ['%s: %s→%s' % (dg.page[:2], a, b) for (a, b), n in goi.items() if tra.get((a, b), 0) < n]
    return loi


# =====================================================================
def write_markdown(path):
    lines = []
    lines.append('# PHÂN TÍCH LẠI CÁC BIỂU ĐỒ TRÌNH TỰ – SOVIA\n')
    lines.append('File vẽ: `BieuDoTrinhTu_SOVIA.drawio` (mở bằng draw.io, mỗi biểu đồ một trang). '
                 'File này mô tả chi tiết từng luồng, đánh số giống hệt số thứ tự thông điệp trên biểu đồ.\n')
    lines.append('Tất cả biểu đồ vẽ theo mã nguồn nhánh `feature/tac-nhan` (commit 02e2734) – mô hình 6 tác nhân. '
                 'Trang 01–%02d là 23 biểu đồ của báo cáo §3.2, đã cập nhật theo mô hình 6 tác nhân; '
                 'trang %02d–%02d là các chức năng mới; trang %02d–%02d bổ sung các ca sử dụng còn lại để tác nhân nào '
                 'cũng có biểu đồ.\n' % (PHAN2, PHAN2 + 1, PHAN3, PHAN3 + 1, len(D)))
    lines.append('## Tác nhân\n')
    lines.append('- **Quản trị hệ thống** (quyền `Admin`): tài khoản, khoa, nhật ký – không còn quản lý danh mục đào tạo.')
    lines.append('- **Cán bộ Phòng Đào tạo** (`PhongDaoTao`): sinh viên, giảng viên, môn học, lớp học phần, danh sách lớp; '
                 'công bố / mở lại bảng điểm; tiếp nhận phúc khảo.')
    lines.append('- **Giảng viên** (`GiangVien`): nhập điểm lớp mình phụ trách, gửi bảng điểm duyệt, chấm phúc khảo.')
    lines.append('- **Trưởng khoa**, **Cố vấn học tập**: là Giảng viên được gán thêm vai trò qua dữ liệu '
                 '(`Khoa.MaTruongKhoa`, `LopHanhChinh.MaGVCoVan`); hệ thống tra lại CSDL ở mỗi thao tác.')
    lines.append('- **Sinh viên** (`SinhVien`): xem kết quả, lịch học, gửi phúc khảo. '
                 '**Lãnh đạo trường** (`LanhDao`): xem bảng điểm và báo cáo.\n')
    lines.append('**Biểu đồ theo tác nhân** (tác nhân ghi chung như "Phòng Đào tạo / Giảng viên" được tính cho cả hai):\n')
    lines.append('| Tác nhân | Trang |')
    lines.append('|---|---|')
    theo_tn = trang_theo_tac_nhan()
    for ten in THU_TU_TAC_NHAN + sorted(set(theo_tn) - set(THU_TU_TAC_NHAN)):
        lines.append('| %s | %s |' % (ten, rut_gon(theo_tn[ten]) if ten in theo_tn else '**chưa có**'))
    lines.append('')
    lines.append('## Quy ước vẽ\n')
    lines.append('- Lifeline theo mô hình **Boundary – Control – Entity**, tên trùng với mã nguồn: '
                 'giao diện `:XxxView` = view Razor tương ứng, điều khiển = controller thật (`:HeThongController`, '
                 '`:SinhVienController`, …), thực thể = lớp Entity Framework (`:Sinhvien`, `:TaiKhoan`, `:LopHP`, …).')
    lines.append('- **Mũi tên nét liền, đầu đặc** = thông điệp gọi. **Mũi tên nét đứt, đầu mở** = thông điệp trả về. '
                 'Mọi lời gọi tới controller / thực thể đều có thông điệp trả về; kết quả cuối cùng luôn quay về tác nhân.')
    lines.append('- **Thanh kích hoạt** bắt đầu khi đối tượng nhận lời gọi và kết thúc khi đối tượng trả về.')
    lines.append('- **alt** = các nhánh rẽ (luồng lỗi / luồng đúng), **opt** = bước tùy chọn, **loop** = lặp. '
                 'Thông điệp có điều kiện ngắn ghi dạng `[điều kiện] thông điệp`.')
    lines.append('- Phân quyền theo vai trò do bộ lọc `[YeuCauQuyen]` xử lý **trước** khi vào action, nên được ghi là tiền '
                 'điều kiện trong ô ghi chú dưới mỗi biểu đồ (riêng biểu đồ 35 vẽ bộ lọc thành lifeline '
                 '`:YeuCauQuyenAttribute` vì chính bộ lọc là nội dung của ca sử dụng).')
    lines.append('- Kiểm tra quyền theo dữ liệu (giảng viên chỉ thao tác lớp mình dạy – `CoQuyenVoiLop`, `CoTheNhapDiem`; '
                 'Trưởng khoa của khoa quản lý môn – `CoTheXemLop`, `CoTheDuyet`; cố vấn của lớp hành chính) **không vẽ '
                 'thành controller tự gọi**: controller đọc dữ liệu cần xét từ thực thể (`:LopHP`, `:Khoa` – '
                 '`MaKhoaTruongKhoa`, `:LopHanhChinh`) rồi rẽ nhánh bằng khối alt có điều kiện ghi trên dữ liệu đó, ví dụ '
                 '`[lhp.MaGV ≠ MaGV đăng nhập]` → HTTP 403. Cờ hiển thị nút (`CoTheGuiDuyet`, `CoTheDuyet`, `CoTheCongBo`, '
                 '`CoTheMoLai`, …) ghi trên thông điệp trả về `View(...)`.')
    lines.append('- Controller tự gọi chỉ dùng cho xử lý nội bộ không phải kiểm tra quyền: kiểm tra dữ liệu nhập '
                 '(`ModelState`), tính toán (tổng kết, thống kê), gán giá trị và ghi nhật ký `GhiNhatKy(...)` (dòng '
                 '`NhatKyHeThong` được lưu cùng lần `SaveChanges()` với thao tác chính).')
    lines.append('- `Redirect(Index) + TempData["Error"]` nghĩa là controller chuyển hướng về trang danh sách kèm thông báo; '
                 'trang danh sách được nạp lại và hiển thị thông báo cho người dùng.\n')
    lines.append('## Những lỗi của bộ biểu đồ cũ đã được sửa\n')
    lines.append('1. Lời gọi tới thực thể (`findTaiKhoan()`, `findSV()`, `createSinhVien()`, …) không có thông điệp trả về → nay mọi lời gọi đều có trả về.')
    lines.append('2. Kết quả không quay về tác nhân (luồng dừng ở giao diện tự gọi `hienThi...()`) → nay giao diện luôn trả kết quả cho tác nhân.')
    lines.append('3. Không có luồng lỗi → nay có khối alt cho: sai mật khẩu / tạm khóa, dữ liệu không hợp lệ, không tìm thấy, '
                 'đã có dữ liệu liên quan, trùng lịch, bảng điểm đã gửi duyệt / công bố, vượt sĩ số, không có quyền với lớp, '
                 'hủy xác nhận xóa.')
    lines.append('4. Tên lớp không khớp mã nguồn (`DangNhapController`, `DangNhapUI`, …) → nay dùng đúng tên controller, view, entity.')
    lines.append('5. `kiemTraQuyen()` vẽ như controller tự gọi → nay phân quyền theo vai trò là bộ lọc `[YeuCauQuyen]` '
                 '(tiền điều kiện); kiểm tra quyền theo dữ liệu là điều kiện của khối alt, xét trên dữ liệu vừa đọc từ thực '
                 'thể – không còn controller tự gọi để kiểm tra quyền.')
    lines.append('6. Luồng cũ theo mã nguồn cũ (xóa bằng GET, mã do client gửi, …) → nay theo mã nguồn đã sửa '
                 '(xóa bằng POST + xác nhận, mã sinh ở server, transaction, kiểm tra sĩ số, …).')
    lines.append('7. Theo mô hình 6 tác nhân: danh mục đào tạo do Cán bộ Phòng Đào tạo quản lý (không còn Admin); đăng nhập '
                 'chuyển tới trang chủ theo vai trò và buộc đổi mật khẩu lần đầu; chỉ giảng viên phụ trách lớp được nhập điểm, '
                 'mỗi lần sửa điểm ghi lịch sử; khóa / mở khóa lớp được thay bằng quy trình bảng điểm (trang 25–28); '
                 'nhập Excel chỉ cập nhật điểm, không thêm sinh viên vào lớp.\n')
    lines.append('## Danh sách biểu đồ\n')
    lines.append('Cột "So với bộ cũ" so với 23 biểu đồ cũ của báo cáo (vẽ cho quyền Admin): **Cập nhật** = biểu đồ cũ vẽ '
                 'lại theo mô hình 6 tác nhân, **Thêm mới** = chức năng chưa có biểu đồ.\n')
    lines.append('| Trang | Biểu đồ | Tác nhân | Controller / action | So với bộ cũ |')
    lines.append('|---|---|---|---|---|')
    for dg in D:
        ctl, tt = CAP_NHAT.get(dg.page[:2], ('–', '–'))
        lines.append('| %s | %s | %s | `%s` | %s |' % (dg.page[:2], dg.title, dg.lls[0][2], ctl, tt))
    lines.append('')
    lines.append('## Rà soát theo yêu cầu của giảng viên hướng dẫn\n')
    lines.append('Yêu cầu: mọi lời gọi có thông điệp trả về; các nhánh nằm trong khung alt; kết quả trả về tới tác nhân; '
                 'kiểm tra quyền không vẽ thành controller tự gọi chính nó. Các biểu đồ sửa hoặc thêm ở lần rà soát này '
                 '(trang không có trong bảng thì giữ nguyên):\n')
    lines.append('| Trang | Biểu đồ | Controller / action | Thay đổi |')
    lines.append('|---|---|---|---|')
    for dg in D:
        k = dg.page[:2]
        if k in SUA_LAN_NAY:
            lines.append('| %s | %s | `%s` | %s |' % (k, dg.title, CAP_NHAT.get(k, ('–',))[0], SUA_LAN_NAY[k]))
    lines.append('')
    for i, dg in enumerate(D):
        if i == PHAN2:
            lines.append('---\n')
            lines.append('# PHẦN MỞ RỘNG – CHỨC NĂNG MỚI THEO MÔ HÌNH 6 TÁC NHÂN\n')
            lines.append('Quy trình bảng điểm 2 cấp: Đang nhập → (Giảng viên gửi) Chờ duyệt → (Trưởng khoa duyệt) Đã duyệt '
                         '→ (Phòng Đào tạo công bố) Đã công bố; Trưởng khoa / Phòng Đào tạo có thể trả lại, '
                         'Phòng Đào tạo có thể mở lại bảng điểm đã công bố.\n')
            lines.append('Quy trình phúc khảo: Sinh viên gửi (Chờ tiếp nhận) → Phòng Đào tạo chuyển giảng viên '
                         '(Đã chuyển GV) hoặc từ chối → Giảng viên chấm lại (Đã có kết quả).\n')
        if i == PHAN3:
            lines.append('---\n')
            lines.append('# PHẦN BỔ SUNG – CÁC CA SỬ DỤNG CÒN LẠI CỦA 6 TÁC NHÂN\n')
            lines.append('Đổi mật khẩu bắt buộc (mọi người dùng), lịch học (Sinh viên), phổ điểm và tỷ lệ đạt (Lãnh đạo '
                         'trường), quản lý tài khoản và bổ nhiệm Trưởng khoa (Quản trị hệ thống), gán cố vấn học tập (Phòng '
                         'Đào tạo). Trưởng khoa và cố vấn học tập không phải quyền đăng nhập riêng: chúng là giảng viên được '
                         'ghi vào Khoa.MaTruongKhoa (biểu đồ 40) hoặc LopHanhChinh.MaGVCoVan (biểu đồ 41).\n')
        lines.append('---\n')
        lines.append('## %s\n' % dg.page)
        k = dg.page[:2]
        if k in CAP_NHAT:
            lines.append('**Controller / action:** `%s`. **So với bộ cũ:** %s\n' % CAP_NHAT[k])
        if k in SUA_LAN_NAY:
            lines.append('**Sửa ở lần rà soát này:** %s\n' % SUA_LAN_NAY[k])
        if dg.code:
            lines.append('**Mã nguồn:** ' + '; '.join('`%s`' % c for c in dg.code) + '\n')
        lines.append('**Đối tượng tham gia:**\n')
        lines.append('| Lifeline | Loại | Tương ứng trong mã nguồn |')
        lines.append('|---|---|---|')
        for key, kind_, label, desc in dg.lls:
            lines.append('| %s | %s | %s |' % (label, STEREO[kind_], desc or '–'))
        lines.append('')
        lines.append('**Luồng thông điệp:**\n')
        lines.append(build_markdown(dg))
        lines.append('')
        notes = []
        if dg.note:
            notes.extend(dg.note.split('\n'))
        notes.extend(dg.ghichu)
        if notes:
            lines.append('**Ghi chú:**\n')
            for nt in notes:
                lines.append('- ' + nt)
            lines.append('')
    with open(path, 'w', encoding='utf-8') as f:
        f.write('\n'.join(lines))


if __name__ == '__main__':
    out = os.path.join(OUT_DIR, 'BieuDoTrinhTu_SOVIA.drawio')
    with open(out, 'w', encoding='utf-8') as f:
        f.write(build_file(D))
    write_markdown(os.path.join(OUT_DIR, 'PHAN_TICH_BIEU_DO_TRINH_TU.md'))
    print('Đã sinh %d biểu đồ → %s' % (len(D), out))
    from sequence_engine import WARNINGS
    for w in WARNINGS:
        print('CẢNH BÁO', w)
    thieu_mo_ta = [dg.page[:2] for dg in D if dg.page[:2] not in CAP_NHAT]
    if thieu_mo_ta:
        print('Trang chưa có mô tả trong CAP_NHAT:', ', '.join(thieu_mo_ta))
    thieu_tra_ve = kiem_tra_tra_ve()
    print('Lời gọi thiếu thông điệp trả về:', len(thieu_tra_ve), ('(' + '; '.join(thieu_tra_ve) + ')') if thieu_tra_ve else '')
    print('Số cảnh báo:', len(WARNINGS))
