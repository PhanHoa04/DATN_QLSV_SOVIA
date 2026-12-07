# -*- coding: utf-8 -*-
"""
Biểu đồ trình tự cho các chức năng mới của mô hình 6 tác nhân (trang 24–34).

Đối chiếu với mã nguồn nhánh feature/tac-nhan của DATN_QLSV_SOVIA (commit 02e2734):
Controllers/TruongKhoaController.cs, BangDiemController.cs, PhucKhaoController.cs, CongSinhVienController.cs,
CoVanController.cs, BaoCaoController.cs; Helpers/BangDiemHelper.cs, PhanQuyenHelper.cs, QuyCheHelper.cs,
KetQuaHocTapHelper.cs, HoSoHelper.cs. Được sinh_bieu_do.py gọi qua them_bieu_do(D).
"""
from sequence_engine import Diagram


def L(key, kind, label, desc=''):
    return (key, kind, label, desc)


TRUONG_KHOA = 'Trưởng khoa'
GIANG_VIEN = 'Giảng viên'
PDT = 'Cán bộ Phòng Đào tạo'
SINH_VIEN = 'Sinh viên'
CO_VAN = 'Cố vấn học tập'

E_LHP = L('LHP', 'entity', ':LopHP', 'Models/LopHP.cs – bảng LopHP')
E_CT = L('CT', 'entity', ':ChiTietLopHP', 'Models/ChiTietLopHP.cs – bảng ChiTietLopHP')
E_GV = L('GV', 'entity', ':GiangVien', 'Models/GiangVien.cs – bảng GiangVien')
E_SV = L('SV', 'entity', ':Sinhvien', 'Models/Sinhvien.cs – bảng Sinhvien')
E_KHOA = L('K', 'entity', ':Khoa', 'Models/Khoa.cs – bảng Khoa')
E_LS = L('LS', 'entity', ':LichSuSuaDiem', 'Models/LichSuSuaDiem.cs – bảng LichSuSuaDiem')
E_PK = L('PK', 'entity', ':PhucKhao', 'Models/PhucKhao.cs – bảng PhucKhao')
E_LHC = L('LHC', 'entity', ':LopHanhChinh', 'Models/LopHanhChinh.cs – bảng LopHanhChinh')

BD_V = L('V', 'boundary', ':ChiTietBangDiemView', 'Views/BangDiem/ChiTiet.cshtml')
BD_C = L('C', 'control', ':BangDiemController', 'Controllers/BangDiemController.cs')
PK_V = L('V', 'boundary', ':PhucKhaoView', 'Views/PhucKhao/Index.cshtml')
PK_C = L('C', 'control', ':PhucKhaoController', 'Controllers/PhucKhaoController.cs')
CSV_C = L('C', 'control', ':CongSinhVienController', 'Controllers/CongSinhVienController.cs')

NHAT_KY = ('Mỗi thao tác đổi trạng thái đều ghi một dòng NhatKyHeThong (GhiNhatKy) và được lưu cùng lần '
           'SaveChanges() với thao tác chính; các dòng này hiện ở mục "Quá trình" của trang bảng điểm.')


def them_bieu_do(D):
    # =================================================================
    # 24. PHÂN CÔNG GIẢNG VIÊN (TRƯỞNG KHOA)
    # =================================================================
    d = Diagram('24 Phân công giảng viên', 'Phân công giảng viên dạy lớp học phần',
                [L('A', 'actor', TRUONG_KHOA),
                 L('V', 'boundary', ':PhanCongView', 'Views/TruongKhoa/PhanCong.cshtml'),
                 L('C', 'control', ':TruongKhoaController', 'Controllers/TruongKhoaController.cs'),
                 E_KHOA, E_LHP, E_GV],
                code=['TruongKhoaController.PhanCong(namHoc, hocKi) [GET]',
                      'TruongKhoaController.LuuPhanCong(maLHP, maGV) [POST, ActionName("PhanCong")]',
                      'BaseController.MaKhoaTruongKhoa → PhanQuyenHelper.KhoaLamTruong'],
                note='Tiền điều kiện: đăng nhập với quyền Giảng viên ([YeuCauQuyen(GiangVien)] trên TruongKhoaController). '
                     'Trưởng khoa không phải quyền riêng: ở mọi action hệ thống tra lại Khoa.MaTruongKhoa = MaGV '
                     '(KhoaCuaToi); không phải Trưởng khoa → HTTP 403.',
                ghichu=['Chỉ đổi được giảng viên khi bảng điểm của lớp còn "Đang nhập"; giảng viên được chọn phải thuộc khoa; '
                        'kiểm tra trùng lịch theo năm học, học kỳ, thứ, buổi (với lớp của mọi khoa).',
                        'Chọn lại đúng giảng viên đang dạy → chỉ báo "Lớp … đã do … phụ trách", không lưu. '
                        'Không tìm thấy lớp → HTTP 404.',
                        'Phân công ghi NhatKyHeThong (PhanCongGiangVien), hiển thị ở mục "Quá trình" của bảng điểm.'])
    d.msg('A', 'V', 'Chọn menu "Phân công giảng dạy"')
    d.msg('V', 'C', 'PhanCong(namHoc, hocKi) [GET]')
    d.msg('C', 'K', 'KhoaCuaToi(): Where(MaTruongKhoa = MaGV)')
    d.ret('K', 'C', 'khoa')
    d.alt('[khoa = null – không phải Trưởng khoa]')
    d.ret('C', 'V', 'HTTP 403')
    d.ret('V', 'A', 'Hiển thị "Bạn không phải Trưởng khoa"')
    d.els('[là Trưởng khoa]')
    d.self_('C', 'ChonHocKy(): mặc định học kỳ hiện tại')
    d.msg('C', 'LHP', 'Lớp HP của khoa trong học kỳ (Monhoc.MaKhoa)')
    d.ret('LHP', 'C', 'ds (lớp chưa phân công xếp trước)')
    d.msg('C', 'LHP', 'Đếm số lớp mỗi GV dạy trong học kỳ')
    d.ret('LHP', 'C', 'SoLopTheoGV')
    d.msg('C', 'GV', 'Giảng viên thuộc khoa: Where(MaKhoa)')
    d.ret('GV', 'C', 'DSGiangVien')
    d.ret('C', 'V', 'View(ds)')
    d.ret('V', 'A', 'Hiển thị lớp HP, GV đang dạy, số lớp mỗi GV')
    d.end()
    d.msg('A', 'V', 'Chọn giảng viên cho một lớp; nhấn "Lưu"')
    d.msg('V', 'C', 'PhanCong(maLHP, maGV) [POST]')
    d.msg('C', 'K', 'KhoaCuaToi()')
    d.ret('K', 'C', 'khoa')
    d.msg('C', 'LHP', 'Find(maLHP)')
    d.ret('LHP', 'C', 'lhp')
    d.msg('C', 'GV', 'Find(maGV)')
    d.ret('GV', 'C', 'gv')
    d.msg('C', 'LHP', 'Tìm lớp trùng lịch của gv (năm học, học kỳ, thứ, buổi)')
    d.ret('LHP', 'C', 'lớp trùng / null')
    d.alt('[không phải Trưởng khoa hoặc lớp không thuộc khoa]')
    d.ret('C', 'V', 'HTTP 403')
    d.ret('V', 'A', 'Hiển thị trang lỗi 403')
    d.els('[bảng điểm đã gửi duyệt / công bố]')
    d.ret('C', 'V', 'Redirect(PhanCong) + TempData["Error"]')
    d.ret('V', 'A', 'Hiển thị "Không thể đổi giảng viên"')
    d.els('[gv = null hoặc không thuộc khoa]')
    d.ret('C', 'V', 'Redirect(PhanCong) + TempData["Error"]')
    d.ret('V', 'A', 'Hiển thị "Hãy chọn giảng viên thuộc khoa"')
    d.els('[giảng viên bị trùng lịch]')
    d.ret('C', 'V', 'Redirect(PhanCong) + "GV đã dạy lớp … vào thứ, buổi này"')
    d.ret('V', 'A', 'Hiển thị thông báo trùng lịch')
    d.els('[hợp lệ]')
    d.self_('C', 'lhp.MaGV = gv.MaGV; GhiNhatKy(PhanCongGiangVien)')
    d.msg('C', 'LHP', 'SaveChanges()')
    d.ret('LHP', 'C', 'OK')
    d.ret('C', 'V', 'Redirect(PhanCong) + "Đã phân công … dạy lớp …"')
    d.ret('V', 'A', 'Hiển thị bảng phân công đã cập nhật')
    d.end()
    D.append(d)

    # =================================================================
    # 25. GỬI BẢNG ĐIỂM CHO TRƯỞNG KHOA DUYỆT (GIẢNG VIÊN)
    # =================================================================
    d = Diagram('25 Gửi duyệt bảng điểm', 'Gửi bảng điểm cho Trưởng khoa duyệt',
                [L('A', 'actor', GIANG_VIEN), BD_V, BD_C, E_KHOA, E_LHP, E_CT, E_LS],
                code=['BangDiemController.ChiTiet(id) [GET]', 'BangDiemController.GuiDuyet(id) [POST]',
                      'BangDiemHelper.DienDiemThiCamThi, BangDiemHelper.KiemTraGuiDuyet',
                      'PhanQuyenHelper.CoTheXemLop, PhanQuyenHelper.CoTheNhapDiem'],
                note='Tiền điều kiện: đăng nhập với quyền Giảng viên. Action GuiDuyet có [YeuCauQuyen(GiangVien)] và kiểm tra '
                     'CoTheNhapDiem: chỉ giảng viên dạy lớp, khi bảng điểm đang "Đang nhập".\n'
                     'Trạng thái bảng điểm: Đang nhập → Chờ duyệt. Sau khi gửi, giảng viên không sửa được điểm cho tới khi bị trả lại.',
                ghichu=['Điều kiện gửi (BangDiemHelper.KiemTraGuiDuyet): lớp có sinh viên, mọi sinh viên không bị cấm thi '
                        'đã đủ điểm TX1, TX2, Thi.',
                        'Sinh viên vắng quá tỷ lệ quy định (QuyCheHelper.BiCamThi) được tự ghi điểm thi 0 và ghi '
                        'LichSuSuaDiem với lý do "Cấm thi"; nếu không gửi được thì các thay đổi này không được lưu.',
                        'Quyền xem trang bảng điểm (PhanQuyenHelper.CoTheXemLop): Phòng Đào tạo, Lãnh đạo, giảng viên dạy lớp, '
                        'Trưởng khoa của khoa quản lý môn (khoa làm Trưởng khoa tra lại trong bảng Khoa ở mỗi request). Quyền '
                        'gửi duyệt (CoTheNhapDiem): giảng viên dạy lớp và bảng điểm "Đang nhập". Cả hai được ghi thành điều '
                        'kiện của khối alt, không vẽ thành controller tự gọi.',
                        NHAT_KY])
    d.msg('A', 'V', 'Mở bảng điểm lớp mình dạy (menu "Bảng điểm" → chọn lớp)')
    d.msg('V', 'C', 'ChiTiet(id) [GET]')
    d.msg('C', 'LHP', 'Find(id)')
    d.ret('LHP', 'C', 'lhp')
    d.msg('C', 'K', 'MaKhoaTruongKhoa: Where(MaTruongKhoa = MaGV)')
    d.ret('K', 'C', 'maKhoa / null')
    d.alt('[lhp = null]')
    d.ret('C', 'V', 'HttpNotFound() – 404')
    d.ret('V', 'A', 'Hiển thị trang lỗi')
    d.els('[lhp.MaGV ≠ MaGV đăng nhập và khoa của môn ≠ maKhoa]')
    d.ret('C', 'V', 'HTTP 403')
    d.ret('V', 'A', 'Hiển thị "Bạn không có quyền xem bảng điểm lớp này"')
    d.els('[GV dạy lớp hoặc Trưởng khoa của môn]')
    d.msg('C', 'CT', 'Điểm của lớp: Where(MaLHP = id)')
    d.ret('CT', 'C', 'dsDiem')
    d.self_('C', 'BangDiemHelper.ThongKe(): tỷ lệ đạt, phổ điểm, cấm thi')
    d.ret('C', 'V', 'View(model) + CoTheGuiDuyet (bảng điểm "Đang nhập")')
    d.ret('V', 'A', 'Hiển thị bảng điểm, thống kê, nút "Gửi duyệt"')
    d.end()
    d.msg('A', 'V', 'Nhấn "Gửi duyệt"')
    d.self_('V', 'confirm("Gửi bảng điểm cho Trưởng khoa duyệt? …")')
    d.ret('V', 'A', 'Hiển thị hộp thoại xác nhận')
    d.alt('[Giảng viên chọn "Hủy"]')
    d.msg('A', 'V', 'Nhấn "Hủy"')
    d.ret('V', 'A', 'Đóng hộp thoại, không gửi yêu cầu')
    d.els('[Giảng viên chọn "OK"]')
    d.msg('A', 'V', 'Nhấn "OK"')
    d.msg('V', 'C', 'GuiDuyet(id) [POST]')
    d.msg('C', 'LHP', 'Find(id)')
    d.ret('LHP', 'C', 'lhp')
    d.alt('[lhp.MaGV ≠ MaGV đăng nhập hoặc bảng điểm ≠ "Đang nhập"]')
    d.ret('C', 'V', 'Redirect(ChiTiet) + TempData["Error"]')
    d.ret('V', 'A', 'Hiển thị "Chỉ GV dạy lớp mới được gửi duyệt"')
    d.els('[được gửi]')
    d.msg('C', 'CT', 'Điểm của lớp: Where(MaLHP = id)')
    d.ret('CT', 'C', 'dsDiem')
    d.self_('C', 'DienDiemThiCamThi(): SV cấm thi → điểm thi 0')
    d.self_('C', 'KiemTraGuiDuyet(lhp, dsDiem)')
    d.alt('[lớp chưa có SV hoặc còn SV thiếu điểm]')
    d.ret('C', 'V', 'Redirect(ChiTiet) + "Chưa gửi duyệt được: …"')
    d.ret('V', 'A', 'Hiển thị danh sách SV còn thiếu điểm')
    d.els('[đủ điều kiện]')
    d.opt('[có SV bị cấm thi]')
    d.msg('C', 'LS', 'GhiSuaDiem(): "Cấm thi – điểm thi 0"')
    d.ret('LS', 'C', 'OK')
    d.end()
    d.self_('C', 'TrangThaiBangDiem = "Chờ duyệt"; NgayGui = Now; GhiNhatKy(GuiDuyet)')
    d.msg('C', 'LHP', 'SaveChanges()')
    d.ret('LHP', 'C', 'OK')
    d.ret('C', 'V', 'Redirect(ChiTiet) + "Đã gửi bảng điểm cho Trưởng khoa duyệt"')
    d.ret('V', 'A', 'Hiển thị bảng điểm trạng thái "Chờ duyệt"')
    d.end()
    d.end()
    d.end()
    D.append(d)

    # =================================================================
    # 26. DUYỆT / TRẢ LẠI BẢNG ĐIỂM (TRƯỞNG KHOA)
    # =================================================================
    d = Diagram('26 Duyệt, trả lại bảng điểm', 'Duyệt / trả lại bảng điểm',
                [L('A', 'actor', TRUONG_KHOA), BD_V, BD_C, E_KHOA, E_LHP, E_CT],
                code=['BangDiemController.ChiTiet(id) [GET]', 'BangDiemController.Duyet(id) [POST]',
                      'BangDiemController.TraLai(id, lyDo) [POST]', 'PhanQuyenHelper.CoTheXemLop, PhanQuyenHelper.CoTheDuyet'],
                note='Tiền điều kiện: đăng nhập với quyền Giảng viên và là Trưởng khoa của khoa quản lý môn học '
                     '(PhanQuyenHelper.CoTheDuyet: Khoa.MaTruongKhoa = MaGV, KhoaCuaLop(lhp) = khoa đó, bảng điểm "Chờ duyệt").\n'
                     'Duyệt: Chờ duyệt → Đã duyệt (chuyển Phòng Đào tạo công bố). Trả lại: → Đang nhập, kèm lý do cho giảng viên.',
                ghichu=['Nút "Duyệt" có hộp thoại xác nhận (confirm); chọn "Hủy" thì không gửi yêu cầu. '
                        'Nút "Trả lại" mở hộp thoại nhập lý do (#modalTraLai), lý do bắt buộc 5–450 ký tự.',
                        'Trả lại lưu LyDoTraLai = "Trưởng khoa: <lý do>"; giảng viên thấy lý do, sửa điểm rồi gửi duyệt lại. '
                        'Phòng Đào tạo cũng trả lại được bảng điểm "Đã duyệt" qua cùng action TraLai.',
                        'Khoa của môn = lhp.Monhoc.MaKhoa (PhanQuyenHelper.KhoaCuaLop); maKhoa = khoa mà giảng viên đăng nhập '
                        'làm Trưởng khoa, tra lại trong bảng Khoa ở mỗi request (BaseController.MaKhoaTruongKhoa), không lấy từ '
                        'Session. Các điều kiện CoTheXemLop / CoTheDuyet được ghi thành điều kiện của khối alt, không vẽ thành '
                        'controller tự gọi.',
                        NHAT_KY])
    d.msg('A', 'V', 'Mở bảng điểm chờ duyệt (Tổng quan khoa → chọn lớp)')
    d.msg('V', 'C', 'ChiTiet(id) [GET]')
    d.msg('C', 'LHP', 'Find(id)')
    d.ret('LHP', 'C', 'lhp')
    d.msg('C', 'K', 'MaKhoaTruongKhoa: Where(MaTruongKhoa = MaGV)')
    d.ret('K', 'C', 'maKhoa')
    d.alt('[khoa của môn ≠ maKhoa và lhp.MaGV ≠ MaGV]')
    d.ret('C', 'V', 'HTTP 403')
    d.ret('V', 'A', 'Hiển thị trang lỗi 403')
    d.els('[được xem]')
    d.msg('C', 'CT', 'Điểm của lớp: Where(MaLHP = id)')
    d.ret('CT', 'C', 'dsDiem')
    d.self_('C', 'ThongKe(): tỷ lệ đạt, phổ điểm, cấm thi')
    d.ret('C', 'V', 'View(model) + CoTheDuyet, CoTheTraLai (khoa của môn = maKhoa, "Chờ duyệt")')
    d.ret('V', 'A', 'Hiển thị bảng điểm, thống kê, nút "Duyệt" / "Trả lại"')
    d.end()
    d.alt('[Trưởng khoa chọn "Duyệt"]')
    d.msg('A', 'V', 'Nhấn "Duyệt", xác nhận "OK"')
    d.msg('V', 'C', 'Duyet(id) [POST]')
    d.msg('C', 'LHP', 'Find(id)')
    d.ret('LHP', 'C', 'lhp')
    d.msg('C', 'K', 'MaKhoaTruongKhoa: Where(MaTruongKhoa = MaGV)')
    d.ret('K', 'C', 'maKhoa')
    d.alt('[khoa của môn ≠ maKhoa hoặc bảng điểm ≠ "Chờ duyệt"]')
    d.ret('C', 'V', 'Redirect(ChiTiet) + "Chỉ Trưởng khoa quản lý môn học mới được duyệt…"')
    d.ret('V', 'A', 'Hiển thị thông báo lỗi')
    d.els('[được duyệt]')
    d.self_('C', 'TrangThaiBangDiem = "Đã duyệt"; NgayDuyet, NguoiDuyet; GhiNhatKy(DuyetBangDiem)')
    d.msg('C', 'LHP', 'SaveChanges()')
    d.ret('LHP', 'C', 'OK')
    d.ret('C', 'V', 'Redirect(ChiTiet) + "Đã duyệt, chuyển Phòng Đào tạo công bố"')
    d.ret('V', 'A', 'Hiển thị bảng điểm trạng thái "Đã duyệt"')
    d.end()
    d.els('[Trưởng khoa chọn "Trả lại"]')
    d.msg('A', 'V', 'Nhấn "Trả lại"')
    d.self_('V', 'Mở hộp thoại nhập lý do (#modalTraLai)')
    d.ret('V', 'A', 'Hiển thị hộp thoại')
    d.msg('A', 'V', 'Nhập lý do; nhấn "Trả lại"')
    d.msg('V', 'C', 'TraLai(id, lyDo) [POST]')
    d.msg('C', 'LHP', 'Find(id)')
    d.ret('LHP', 'C', 'lhp')
    d.msg('C', 'K', 'MaKhoaTruongKhoa: Where(MaTruongKhoa = MaGV)')
    d.ret('K', 'C', 'maKhoa')
    d.alt('[khoa của môn ≠ maKhoa hoặc bảng điểm ≠ "Chờ duyệt"]')
    d.ret('C', 'V', 'Redirect(ChiTiet) + "Bạn không thể trả lại bảng điểm ở trạng thái hiện tại"')
    d.ret('V', 'A', 'Hiển thị thông báo lỗi')
    d.els('[lý do dưới 5 hoặc trên 450 ký tự]')
    d.ret('C', 'V', 'Redirect(ChiTiet) + "Vui lòng ghi lý do trả lại…"')
    d.ret('V', 'A', 'Hiển thị thông báo lỗi')
    d.els('[hợp lệ]')
    d.self_('C', 'TrangThaiBangDiem = "Đang nhập"; LyDoTraLai = "Trưởng khoa: …"; GhiNhatKy(TraLaiBangDiem)')
    d.msg('C', 'LHP', 'SaveChanges()')
    d.ret('LHP', 'C', 'OK')
    d.ret('C', 'V', 'Redirect(ChiTiet) + "Đã trả lại bảng điểm cho giảng viên"')
    d.ret('V', 'A', 'Hiển thị bảng điểm "Đang nhập" kèm lý do trả lại')
    d.end()
    d.end()
    D.append(d)

    # =================================================================
    # 27. CÔNG BỐ BẢNG ĐIỂM (PHÒNG ĐÀO TẠO)
    # =================================================================
    d = Diagram('27 Công bố bảng điểm', 'Công bố bảng điểm',
                [L('A', 'actor', PDT), BD_V, BD_C, E_LHP, E_CT],
                code=['BangDiemController.ChiTiet(id) [GET]', 'BangDiemController.CongBo(id) [POST]',
                      'BangDiemController.ThucHienCongBo(lhp)', 'BangDiemController.CongBoNhieu(dsMaLHP) [POST]'],
                note='Tiền điều kiện: đăng nhập với quyền Phòng Đào tạo (action CongBo có [YeuCauQuyen(PhongDaoTao)]; quyền khác → HTTP 403).\n'
                     'Công bố: Đã duyệt → Đã công bố; lớp chuyển "Đã khóa" (khóa điểm); sinh viên xem được điểm, bắt đầu tính hạn phúc khảo.',
                ghichu=['ThucHienCongBo ghi NgayCongBo, NguoiCongBo, xóa LyDoTraLai và ghi NhatKyHeThong (CongBoBangDiem).',
                        'Công bố nhiều lớp một lần: BangDiemController.CongBoNhieu(dsMaLHP) ở trang danh sách bảng điểm '
                        '(lọc "Đã duyệt"), gọi ThucHienCongBo cho từng lớp rồi SaveChanges() một lần.',
                        'Phòng Đào tạo cũng có thể trả lại bảng điểm "Đã duyệt" cho giảng viên (action TraLai, luồng như biểu đồ 26).'])
    d.msg('A', 'V', 'Mở bảng điểm "Đã duyệt" (menu "Duyệt & công bố điểm" → chọn lớp)')
    d.msg('V', 'C', 'ChiTiet(id) [GET]')
    d.msg('C', 'LHP', 'Find(id)')
    d.ret('LHP', 'C', 'lhp')
    d.msg('C', 'CT', 'Điểm của lớp: Where(MaLHP = id)')
    d.ret('CT', 'C', 'dsDiem')
    d.self_('C', 'ThongKe(): tỷ lệ đạt, phổ điểm, cấm thi')
    d.ret('C', 'V', 'View(model) + CoTheCongBo (bảng điểm "Đã duyệt")')
    d.ret('V', 'A', 'Hiển thị bảng điểm, quá trình duyệt, nút "Công bố"')
    d.msg('A', 'V', 'Nhấn "Công bố"')
    d.self_('V', 'confirm("Công bố bảng điểm? Sinh viên sẽ xem được điểm …")')
    d.ret('V', 'A', 'Hiển thị hộp thoại xác nhận')
    d.alt('[chọn "Hủy"]')
    d.msg('A', 'V', 'Nhấn "Hủy"')
    d.ret('V', 'A', 'Đóng hộp thoại, không gửi yêu cầu')
    d.els('[chọn "OK"]')
    d.msg('A', 'V', 'Nhấn "OK"')
    d.msg('V', 'C', 'CongBo(id) [POST]')
    d.msg('C', 'LHP', 'Find(id)')
    d.ret('LHP', 'C', 'lhp')
    d.alt('[lhp = null]')
    d.ret('C', 'V', 'HttpNotFound() – 404')
    d.ret('V', 'A', 'Hiển thị trang lỗi')
    d.els('[bảng điểm chưa "Đã duyệt"]')
    d.ret('C', 'V', 'Redirect(ChiTiet) + TempData["Error"]')
    d.ret('V', 'A', 'Hiển thị "Chỉ công bố được bảng điểm đã duyệt"')
    d.els('[đã duyệt]')
    d.self_('C', 'ThucHienCongBo(): "Đã công bố", TrangThai = "Đã khóa", NgayCongBo; GhiNhatKy')
    d.msg('C', 'LHP', 'SaveChanges()')
    d.ret('LHP', 'C', 'OK')
    d.ret('C', 'V', 'Redirect(ChiTiet) + "Đã công bố, sinh viên đã xem được điểm"')
    d.ret('V', 'A', 'Hiển thị bảng điểm trạng thái "Đã công bố"')
    d.end()
    d.end()
    D.append(d)

    # =================================================================
    # 28. MỞ LẠI BẢNG ĐIỂM ĐÃ CÔNG BỐ (PHÒNG ĐÀO TẠO)
    # =================================================================
    d = Diagram('28 Mở lại bảng điểm', 'Mở lại bảng điểm đã công bố',
                [L('A', 'actor', PDT), BD_V, BD_C, E_LHP, E_CT],
                code=['BangDiemController.ChiTiet(id) [GET]', 'BangDiemController.MoLai(id, lyDo) [POST]'],
                note='Tiền điều kiện: đăng nhập với quyền Phòng Đào tạo (action MoLai có [YeuCauQuyen(PhongDaoTao)]). '
                     'Chức năng này thay cho nút khóa / mở khóa lớp thủ công của phiên bản trước.\n'
                     'Mở lại: Đã công bố → Đang nhập; sinh viên tạm không xem được điểm lớp này.',
                ghichu=['MoLai đặt LopHP.TrangThai = "Mở đăng ký", xóa NgayDuyet / NguoiDuyet / NgayCongBo / NguoiCongBo, '
                        'lưu LyDoTraLai = "Phòng Đào tạo mở lại: <lý do>" và ghi NhatKyHeThong (MoLaiBangDiem).',
                        'Giảng viên sửa điểm xong phải gửi duyệt lại từ đầu (biểu đồ 25 → 26 → 27).'])
    d.msg('A', 'V', 'Mở bảng điểm lớp đã công bố')
    d.msg('V', 'C', 'ChiTiet(id) [GET]')
    d.msg('C', 'LHP', 'Find(id)')
    d.ret('LHP', 'C', 'lhp')
    d.msg('C', 'CT', 'Điểm của lớp: Where(MaLHP = id)')
    d.ret('CT', 'C', 'dsDiem')
    d.ret('C', 'V', 'View(model) + CoTheMoLai (bảng điểm "Đã công bố")')
    d.ret('V', 'A', 'Hiển thị bảng điểm và nút "Mở lại"')
    d.msg('A', 'V', 'Nhấn "Mở lại"')
    d.self_('V', 'Mở hộp thoại nhập lý do (#modalMoLai)')
    d.ret('V', 'A', 'Hiển thị hộp thoại')
    d.msg('A', 'V', 'Nhập lý do; nhấn "Mở lại"')
    d.msg('V', 'C', 'MoLai(id, lyDo) [POST]')
    d.msg('C', 'LHP', 'Find(id)')
    d.ret('LHP', 'C', 'lhp')
    d.alt('[lhp = null]')
    d.ret('C', 'V', 'HttpNotFound() – 404')
    d.ret('V', 'A', 'Hiển thị trang lỗi')
    d.els('[bảng điểm ≠ "Đã công bố" hoặc lý do dưới 5 / trên 450 ký tự]')
    d.ret('C', 'V', 'Redirect(ChiTiet) + TempData["Error"]')
    d.ret('V', 'A', 'Hiển thị thông báo lỗi')
    d.els('[hợp lệ]')
    d.self_('C', 'TrangThaiBangDiem = "Đang nhập"; TrangThai = "Mở đăng ký"; xóa ngày duyệt, công bố; GhiNhatKy(MoLaiBangDiem)')
    d.msg('C', 'LHP', 'SaveChanges()')
    d.ret('LHP', 'C', 'OK')
    d.ret('C', 'V', 'Redirect(ChiTiet) + "Đã mở lại, GV sửa xong cần gửi duyệt lại"')
    d.ret('V', 'A', 'Hiển thị bảng điểm trạng thái "Đang nhập"')
    d.end()
    D.append(d)

    # =================================================================
    # 29. GỬI ĐƠN PHÚC KHẢO (SINH VIÊN)
    # =================================================================
    d = Diagram('29 Gửi đơn phúc khảo', 'Gửi đơn phúc khảo',
                [L('A', 'actor', SINH_VIEN),
                 L('V', 'boundary', ':PhucKhaoSVView', 'Views/CongSinhVien/PhucKhao.cshtml'),
                 CSV_C, E_SV, E_CT, E_PK],
                code=['CongSinhVienController.PhucKhao() [GET]', 'CongSinhVienController.GuiPhucKhao(maLHP, lyDo) [POST]',
                      'QuyCheHelper.ConHanPhucKhao, QuyCheHelper.BiCamThi'],
                note='Tiền điều kiện: đăng nhập với quyền Sinh viên ([YeuCauQuyen(SinhVien)] trên CongSinhVienController; '
                     'tài khoản phải gắn MaSV). Mã sinh viên lấy từ Session, không nhận từ form, nên SV chỉ gửi được đơn của chính mình.',
                ghichu=['Học phần được gửi phúc khảo: bảng điểm "Đã công bố", còn trong hạn QuyCheHelper.SoNgayPhucKhao ngày '
                        'kể từ NgayCongBo, sinh viên không bị cấm thi và chưa có đơn còn hiệu lực (đơn bị từ chối thì được gửi lại).',
                        'Đơn mới có trạng thái "Chờ tiếp nhận" và lưu điểm thi hiện tại (DiemThiCu); ghi NhatKyHeThong (GuiPhucKhao).',
                        'Không tìm thấy hồ sơ sinh viên của tài khoản → chuyển về HeThong/DangXuat.'])
    d.msg('A', 'V', 'Chọn menu "Phúc khảo"')
    d.msg('V', 'C', 'PhucKhao() [GET]')
    d.msg('C', 'SV', 'Find(MaSV trong Session)')
    d.ret('SV', 'C', 'sv')
    d.msg('C', 'PK', 'Đơn đã gửi của SV: Where(MaSV)')
    d.ret('PK', 'C', 'dsDon')
    d.msg('C', 'CT', 'Học phần đã công bố của SV')
    d.ret('CT', 'C', 'dsDiem')
    d.self_('C', 'Lọc học phần được gửi: còn hạn, không cấm thi, chưa có đơn')
    d.ret('C', 'V', 'View(dsDon) + DuocGui')
    d.ret('V', 'A', 'Hiển thị đơn đã gửi và form gửi đơn')
    d.msg('A', 'V', 'Chọn học phần, nhập lý do; nhấn "Gửi"')
    d.self_('V', 'confirm("Gửi đơn phúc khảo? …")')
    d.ret('V', 'A', 'Hiển thị hộp thoại xác nhận')
    d.alt('[chọn "Hủy"]')
    d.msg('A', 'V', 'Nhấn "Hủy"')
    d.ret('V', 'A', 'Đóng hộp thoại, không gửi yêu cầu')
    d.els('[chọn "OK"]')
    d.msg('A', 'V', 'Nhấn "OK"')
    d.msg('V', 'C', 'GuiPhucKhao(maLHP, lyDo) [POST]')
    d.msg('C', 'CT', 'Find(maLHP, MaSV) kèm LopHP')
    d.ret('CT', 'C', 'ct, lop')
    d.msg('C', 'PK', 'Any(đơn còn hiệu lực của học phần)')
    d.ret('PK', 'C', 'true / false')
    d.alt('[lý do dưới 10 hoặc trên 500 ký tự]')
    d.ret('C', 'V', 'Redirect(PhucKhao) + TempData["Error"]')
    d.ret('V', 'A', 'Hiển thị "Vui lòng nêu lý do phúc khảo"')
    d.els('[không học lớp, hết hạn, bị cấm thi hoặc đã gửi đơn]')
    d.ret('C', 'V', 'Redirect(PhucKhao) + TempData["Error"]')
    d.ret('V', 'A', 'Hiển thị lý do không gửi được')
    d.els('[hợp lệ]')
    d.self_('C', 'GhiNhatKy(GuiPhucKhao)')
    d.msg('C', 'PK', 'Add(đơn "Chờ tiếp nhận", DiemThiCu); SaveChanges()')
    d.ret('PK', 'C', 'OK')
    d.ret('C', 'V', 'Redirect(PhucKhao) + "Đã gửi đơn phúc khảo"')
    d.ret('V', 'A', 'Hiển thị đơn mới trạng thái "Chờ tiếp nhận"')
    d.end()
    d.end()
    D.append(d)

    # =================================================================
    # 30. TIẾP NHẬN ĐƠN PHÚC KHẢO (PHÒNG ĐÀO TẠO)
    # =================================================================
    d = Diagram('30 Tiếp nhận đơn phúc khảo', 'Tiếp nhận đơn phúc khảo (chuyển giảng viên / từ chối)',
                [L('A', 'actor', PDT), PK_V, PK_C, E_PK, E_LHP],
                code=['PhucKhaoController.Index(trangThai) [GET]', 'PhucKhaoController.ChuyenGV(id, ghiChu) [POST]',
                      'PhucKhaoController.TuChoi(id, lyDo) [POST]'],
                note='Tiền điều kiện: đăng nhập với quyền Phòng Đào tạo (ChuyenGV, TuChoi có [YeuCauQuyen(PhongDaoTao)]).\n'
                     'Chuyển GV: Chờ tiếp nhận → Đã chuyển GV. Từ chối: Chờ tiếp nhận / Đã chuyển GV → Từ chối (bắt buộc lý do).',
                ghichu=['Nút "Chuyển GV" có hộp thoại xác nhận; nút "Từ chối" mở hộp thoại nhập lý do (#modalTuChoi), '
                        'lý do 5–450 ký tự được ghi vào GhiChu để sinh viên đọc.',
                        'Sau khi chuyển, đơn hiện trong danh sách phúc khảo của giảng viên dạy lớp (biểu đồ 31).',
                        'Không tìm thấy đơn → HTTP 404. Mỗi thao tác ghi NhatKyHeThong (ChuyenPhucKhao / TuChoiPhucKhao).'])
    d.msg('A', 'V', 'Chọn menu "Phúc khảo"')
    d.msg('V', 'C', 'Index(trangThai) [GET]')
    d.msg('C', 'PK', 'Đơn "Chờ tiếp nhận" kèm SV, lớp, môn, điểm')
    d.ret('PK', 'C', 'ds')
    d.ret('C', 'V', 'View(ds)')
    d.ret('V', 'A', 'Hiển thị danh sách đơn chờ tiếp nhận')
    d.alt('[chọn "Chuyển GV"]')
    d.msg('A', 'V', 'Nhấn "Chuyển GV", xác nhận "OK"')
    d.msg('V', 'C', 'ChuyenGV(id) [POST]')
    d.msg('C', 'PK', 'Find(id)')
    d.ret('PK', 'C', 'pk')
    d.msg('C', 'LHP', 'Find(pk.MaLHP)')
    d.ret('LHP', 'C', 'lhp')
    d.alt('[đơn đã được xử lý]')
    d.ret('C', 'V', 'Redirect(Index) + TempData["Error"]')
    d.ret('V', 'A', 'Hiển thị "Đơn … đã được xử lý"')
    d.els('[lớp chưa có giảng viên phụ trách]')
    d.ret('C', 'V', 'Redirect(Index) + TempData["Error"]')
    d.ret('V', 'A', 'Hiển thị "Chưa chuyển được đơn"')
    d.els('[hợp lệ]')
    d.self_('C', 'TrangThai = "Đã chuyển GV"; NgayChuyenGV; GhiNhatKy(ChuyenPhucKhao)')
    d.msg('C', 'PK', 'SaveChanges()')
    d.ret('PK', 'C', 'OK')
    d.ret('C', 'V', 'Redirect(Index) + "Đã chuyển đơn cho giảng viên …"')
    d.ret('V', 'A', 'Hiển thị danh sách đã cập nhật')
    d.end()
    d.els('[chọn "Từ chối"]')
    d.msg('A', 'V', 'Nhấn "Từ chối"')
    d.self_('V', 'Mở hộp thoại nhập lý do (#modalTuChoi)')
    d.ret('V', 'A', 'Hiển thị hộp thoại')
    d.msg('A', 'V', 'Nhập lý do; nhấn "Từ chối"')
    d.msg('V', 'C', 'TuChoi(id, lyDo) [POST]')
    d.msg('C', 'PK', 'Find(id)')
    d.ret('PK', 'C', 'pk')
    d.alt('[đơn đã có kết quả hoặc lý do không hợp lệ]')
    d.ret('C', 'V', 'Redirect(Index) + TempData["Error"]')
    d.ret('V', 'A', 'Hiển thị thông báo lỗi')
    d.els('[hợp lệ]')
    d.self_('C', 'TrangThai = "Từ chối"; GhiChu = lý do; GhiNhatKy(TuChoiPhucKhao)')
    d.msg('C', 'PK', 'SaveChanges()')
    d.ret('PK', 'C', 'OK')
    d.ret('C', 'V', 'Redirect(Index) + "Đã từ chối đơn …"')
    d.ret('V', 'A', 'Hiển thị danh sách đã cập nhật')
    d.end()
    d.end()
    D.append(d)

    # =================================================================
    # 31. CHẤM PHÚC KHẢO (GIẢNG VIÊN)
    # =================================================================
    d = Diagram('31 Chấm phúc khảo', 'Chấm lại bài thi phúc khảo',
                [L('A', 'actor', GIANG_VIEN), PK_V, PK_C, E_PK, E_LHP, E_CT, E_LS],
                code=['PhucKhaoController.Index() [GET]', 'PhucKhaoController.ChamLai(id, diemThiMoi, ghiChu) [POST]',
                      'DiemHelper.CapNhatTongKet, NhatKyHelper.GhiSuaDiem'],
                note='Tiền điều kiện: đăng nhập với quyền Giảng viên ([YeuCauQuyen(GiangVien)] trên action ChamLai). '
                     'Giảng viên chỉ thấy và chấm đơn đã được chuyển về lớp mình dạy (LopHP.MaGV = MaGV).\n'
                     'Đây là trường hợp duy nhất được sửa điểm khi bảng điểm đã công bố; mọi thay đổi đều ghi lịch sử sửa điểm.',
                ghichu=['Điểm tổng kết được tính lại theo tỷ lệ của môn (DiemHelper.CapNhatTongKet). Đơn chuyển "Đã có kết quả", '
                        'lưu DiemThiCu / DiemThiMoi, NgayXuLy, NguoiXuLy; sinh viên xem kết quả ở trang Phúc khảo.',
                        'Điểm nhập chấp nhận dấu phẩy hoặc dấu chấm, phải từ 0 đến 10 (làm tròn 2 chữ số). '
                        'Không tìm thấy điểm của sinh viên trong lớp → báo lỗi, không lưu.',
                        'LichSuSuaDiem ghi lý do "Phúc khảo (đơn #id)"; NhatKyHeThong ghi ChamPhucKhao.'])
    d.msg('A', 'V', 'Chọn menu "Phúc khảo"')
    d.msg('V', 'C', 'Index() [GET]')
    d.msg('C', 'PK', 'Đơn "Đã chuyển GV" của lớp mình dạy')
    d.ret('PK', 'C', 'ds')
    d.ret('C', 'V', 'View(ds)')
    d.ret('V', 'A', 'Hiển thị đơn cần chấm lại')
    d.msg('A', 'V', 'Nhấn "Nhập kết quả" ở một đơn')
    d.self_('V', 'Mở hộp thoại (#modalChamLai) kèm điểm thi cũ')
    d.ret('V', 'A', 'Hiển thị hộp thoại')
    d.msg('A', 'V', 'Nhập điểm thi mới, ghi chú; nhấn "Lưu kết quả", xác nhận "OK"')
    d.msg('V', 'C', 'ChamLai(id, diemThiMoi, ghiChu) [POST]')
    d.msg('C', 'PK', 'Find(id)')
    d.ret('PK', 'C', 'pk')
    d.msg('C', 'LHP', 'Find(pk.MaLHP)')
    d.ret('LHP', 'C', 'lhp')
    d.alt('[lhp.MaGV ≠ MaGV]')
    d.ret('C', 'V', 'HTTP 403')
    d.ret('V', 'A', 'Hiển thị "Bạn không dạy lớp học phần này"')
    d.els('[đơn không ở "Đã chuyển GV" hoặc điểm ngoài 0–10]')
    d.ret('C', 'V', 'Redirect(Index) + TempData["Error"]')
    d.ret('V', 'A', 'Hiển thị thông báo lỗi')
    d.els('[hợp lệ]')
    d.msg('C', 'CT', 'Find(MaLHP, MaSV)')
    d.ret('CT', 'C', 'ct')
    d.self_('C', 'ct.DiemThi = điểm mới; DiemHelper.CapNhatTongKet()')
    d.msg('C', 'LS', 'GhiSuaDiem(): "Thi: cũ → mới; Tổng kết: …"')
    d.ret('LS', 'C', 'OK')
    d.self_('C', 'pk: DiemThiCu, DiemThiMoi, "Đã có kết quả"; GhiNhatKy(ChamPhucKhao)')
    d.msg('C', 'PK', 'SaveChanges()')
    d.ret('PK', 'C', 'OK')
    d.ret('C', 'V', 'Redirect(Index) + "Điểm thi … → …"')
    d.ret('V', 'A', 'Hiển thị kết quả phúc khảo')
    d.end()
    D.append(d)

    # =================================================================
    # 32. XEM KẾT QUẢ HỌC TẬP (SINH VIÊN)
    # =================================================================
    d = Diagram('32 Xem kết quả học tập', 'Xem kết quả học tập',
                [L('A', 'actor', SINH_VIEN),
                 L('V', 'boundary', ':HoSoHocTapView', 'Views/Shared/HoSoHocTap.cshtml'),
                 CSV_C, E_SV, E_LHC, E_CT],
                code=['CongSinhVienController.KetQua() [GET]', 'HoSoHelper.TaoHoSo', 'KetQuaHocTapHelper.Tinh'],
                note='Tiền điều kiện: đăng nhập với quyền Sinh viên ([YeuCauQuyen(SinhVien)]). Chỉ tính các bảng điểm '
                     '"Đã công bố": bảng điểm đang nhập, chờ duyệt hoặc đã duyệt chưa hiện với sinh viên.',
                ghichu=['KetQuaHocTapHelper: học phần học nhiều lần lấy lần có điểm cao nhất; điểm TB tích lũy hệ 4 tính trên '
                        'mọi học phần đã có kết quả; xếp loại theo QuyCheHelper.XepLoai.',
                        'Cảnh báo học vụ (KetQuaHocTapHelper.XetCanhBao, xét theo từng học kỳ) khi có một trong các điều '
                        'kiện: số tín chỉ không đạt trong học kỳ vượt 50% số tín chỉ đăng ký; tổng số tín chỉ nợ đọng vượt 24; '
                        'điểm TB học kỳ hệ 4 dưới 0,8 (học kỳ đầu) hoặc 1,0; điểm TB tích lũy hệ 4 dưới 1,2 / 1,4 / 1,6 / 1,8 '
                        'với sinh viên năm thứ 1 / 2 / 3 / từ năm thứ 4 (QuyCheHelper).',
                        'Cùng view HoSoHocTap được dùng khi cố vấn học tập xem hồ sơ một sinh viên (biểu đồ 33).'])
    d.msg('A', 'V', 'Chọn menu "Kết quả học tập"')
    d.msg('V', 'C', 'KetQua() [GET]')
    d.msg('C', 'SV', 'Find(MaSV trong Session)')
    d.ret('SV', 'C', 'sv')
    d.alt('[sv = null]')
    d.ret('C', 'V', 'Redirect(HeThong/DangXuat)')
    d.ret('V', 'A', 'Đăng xuất, về trang đăng nhập')
    d.els('[tìm thấy]')
    d.msg('C', 'LHC', 'Lớp hành chính, khoa, cố vấn của SV')
    d.ret('LHC', 'C', 'lop, khoa, coVan')
    d.msg('C', 'CT', 'Điểm các học phần "Đã công bố" của SV')
    d.ret('CT', 'C', 'dsDiem')
    d.self_('C', 'KetQuaHocTapHelper.Tinh(): TB học kỳ, TB tích lũy, tín chỉ, học phần nợ, cảnh báo')
    d.ret('C', 'V', 'View("HoSoHocTap", hoSo)')
    d.ret('V', 'A', 'Hiển thị điểm theo học kỳ, điểm TB, học phần nợ, cảnh báo')
    d.end()
    D.append(d)

    # =================================================================
    # 33. THEO DÕI KẾT QUẢ HỌC TẬP LỚP CỐ VẤN (CỐ VẤN HỌC TẬP)
    # =================================================================
    d = Diagram('33 Theo dõi lớp cố vấn', 'Theo dõi kết quả học tập lớp cố vấn',
                [L('A', 'actor', CO_VAN),
                 L('V', 'boundary', ':LopCoVanView', 'Views/CoVan/Index.cshtml, Views/Shared/ChiTietLop.cshtml'),
                 L('C', 'control', ':CoVanController', 'Controllers/CoVanController.cs'),
                 E_LHC, E_SV, E_CT],
                code=['CoVanController.Index() [GET]', 'CoVanController.Lop(id, loc) [GET]',
                      'HoSoHelper.TaoChiTietLop', 'KetQuaHocTapHelper.TinhNhieu'],
                note='Tiền điều kiện: đăng nhập với quyền Giảng viên ([YeuCauQuyen(GiangVien)] trên CoVanController) và là cố vấn '
                     'của lớp hành chính (LopHanhChinh.MaGVCoVan = MaGV), kiểm tra lại ở mọi action; không phải → HTTP 403.',
                ghichu=['Index(): cố vấn đúng một lớp → chuyển thẳng tới Lop(id); nhiều lớp → hiển thị danh sách để chọn.',
                        'Bộ lọc loc: "" = tất cả, "no" = có học phần nợ, "canhbao" = bị cảnh báo học vụ. '
                        'Xuất Excel: CoVan.XuatExcel(id). Xem hồ sơ một sinh viên: CoVan.SinhVien(id) → view HoSoHocTap (như biểu đồ 32).',
                        'Kết quả chỉ tính các bảng điểm "Đã công bố".'])
    d.msg('A', 'V', 'Chọn menu "Lớp cố vấn"')
    d.msg('V', 'C', 'Index() [GET]')
    d.msg('C', 'LHC', 'Lớp có MaGVCoVan = MaGV')
    d.ret('LHC', 'C', 'dsLop')
    d.alt('[không cố vấn lớp nào]')
    d.ret('C', 'V', 'Redirect(LopHP/Index) + TempData["Error"]')
    d.ret('V', 'A', 'Hiển thị "Bạn chưa được phân công làm cố vấn"')
    d.els('[cố vấn ít nhất 1 lớp]')
    d.alt('[cố vấn đúng 1 lớp]')
    d.ret('C', 'V', 'Redirect(Lop, id của lớp đó)')
    d.els('[cố vấn nhiều lớp]')
    d.ret('C', 'V', 'View(dsLop)')
    d.ret('V', 'A', 'Hiển thị danh sách lớp cố vấn')
    d.msg('A', 'V', 'Chọn một lớp')
    d.end()
    d.msg('V', 'C', 'Lop(id, loc) [GET]')
    d.msg('C', 'LHC', 'Find(id)')
    d.ret('LHC', 'C', 'lop')
    d.alt('[lop.MaGVCoVan ≠ MaGV]')
    d.ret('C', 'V', 'HTTP 403')
    d.ret('V', 'A', 'Hiển thị "Bạn không phải cố vấn của lớp này"')
    d.els('[đúng cố vấn]')
    d.msg('C', 'SV', 'Sinh viên của lớp: Where(MaLop = id)')
    d.ret('SV', 'C', 'dsSV')
    d.msg('C', 'CT', 'Điểm đã công bố của các SV (một truy vấn)')
    d.ret('CT', 'C', 'dsDiem')
    d.self_('C', 'TinhNhieu(): TB tích lũy, học phần nợ, cảnh báo')
    d.ret('C', 'V', 'View("ChiTietLop", model)')
    d.ret('V', 'A', 'Hiển thị DS SV, số SV nợ môn, số SV bị cảnh báo')
    d.opt('[chọn tab "Có học phần nợ" hoặc "Bị cảnh báo"]')
    d.msg('A', 'V', 'Chọn tab lọc')
    d.msg('V', 'C', 'Lop(id, loc = "no" | "canhbao") [GET]')
    d.msg('C', 'LHC', 'Find(id); MaGVCoVan = MaGV như trên')
    d.ret('LHC', 'C', 'lop')
    d.msg('C', 'SV', 'Sinh viên của lớp')
    d.ret('SV', 'C', 'dsSV')
    d.msg('C', 'CT', 'Điểm đã công bố của các SV')
    d.ret('CT', 'C', 'dsDiem')
    d.self_('C', 'TinhNhieu(); chỉ giữ SV theo loc')
    d.ret('C', 'V', 'View("ChiTietLop", danh sách đã lọc)')
    d.ret('V', 'A', 'Hiển thị sinh viên cần theo dõi')
    d.end()
    d.end()
    d.end()
    D.append(d)

    # =================================================================
    # 34. DANH SÁCH SINH VIÊN KHÔNG ĐẠT / CẤM THI
    # =================================================================
    d = Diagram('34 DS SV không đạt, cấm thi', 'Xem danh sách sinh viên không đạt / bị cấm thi',
                [L('A', 'actor', 'Phòng Đào tạo / Lãnh đạo / Giảng viên'),
                 L('V', 'boundary', ':KhongDatView', 'Views/BaoCao/KhongDat.cshtml'),
                 L('C', 'control', ':BaoCaoController', 'Controllers/BaoCaoController.cs'),
                 E_KHOA, E_LHC, E_CT],
                code=['BaoCaoController.KhongDat(boLoc) [GET]', 'BaoCaoController.XuatKhongDat(boLoc) [GET]',
                      'BaoCaoController.TruyVan, LayDanhSachKhongDat', 'QuyCheHelper.DanhGia'],
                note='Tiền điều kiện: đăng nhập với quyền Phòng Đào tạo, Lãnh đạo hoặc Giảng viên '
                     '([YeuCauQuyen(PhongDaoTao, LanhDao, GiangVien)] trên BaoCaoController).',
                ghichu=['Phạm vi dữ liệu: Phòng Đào tạo, Lãnh đạo – toàn trường; giảng viên – lớp mình dạy, lớp thuộc khoa '
                        'mình làm Trưởng khoa và sinh viên các lớp mình cố vấn.',
                        'Bộ lọc BoLocBaoCao: năm học, học kỳ, khoa, môn, lớp học phần, lớp hành chính, loại '
                        '(không đạt / cấm thi / cả hai), chỉ bảng điểm đã công bố.',
                        'Đánh giá theo QuyCheHelper.DanhGia: cấm thi (vắng quá tỷ lệ quy định), không đạt (tổng kết < 4.0 '
                        'hoặc điểm thi dưới ngưỡng nếu có cấu hình), đạt.'])
    d.msg('A', 'V', 'Chọn menu "SV không đạt / cấm thi"; chọn bộ lọc')
    d.msg('V', 'C', 'KhongDat(boLoc) [GET]')
    d.opt('[người xem là Giảng viên]')
    d.msg('C', 'K', 'MaKhoaTruongKhoa: Where(MaTruongKhoa = MaGV)')
    d.ret('K', 'C', 'khoaTK')
    d.msg('C', 'LHC', 'LopCoVan(MaGV)')
    d.ret('LHC', 'C', 'dsLopCoVan')
    d.end()
    d.msg('C', 'CT', 'TruyVan(boLoc): lượt học có vắng / điểm dưới ngưỡng, lọc năm học, kỳ, khoa, môn, lớp; '
                     '[Giảng viên] chỉ lớp mình dạy, môn của khoaTK, SV lớp cố vấn')
    d.ret('CT', 'C', 'dsLuotHoc (kèm LopHP, Monhoc, Sinhvien)')
    d.self_('C', 'QuyCheHelper.DanhGia(): giữ lượt Cấm thi / Không đạt')
    d.self_('C', 'NapDuLieuBoLoc(): danh sách chọn theo phạm vi')
    d.ret('C', 'V', 'View(ds)')
    d.ret('V', 'A', 'Hiển thị danh sách SV không đạt / cấm thi')
    d.opt('[nhấn "Xuất Excel"]')
    d.msg('A', 'V', 'Nhấn "Xuất Excel"')
    d.msg('V', 'C', 'XuatKhongDat(boLoc) [GET]')
    d.msg('C', 'CT', 'Lấy lại danh sách theo bộ lọc')
    d.ret('CT', 'C', 'ds')
    d.self_('C', 'ExcelHelper.TaoFile()')
    d.ret('C', 'V', 'File(DanhSachKhongDat_….xlsx)')
    d.ret('V', 'A', 'Trình duyệt tải tệp Excel về máy')
    d.end()
    D.append(d)
