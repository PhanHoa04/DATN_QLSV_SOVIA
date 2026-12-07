# -*- coding: utf-8 -*-
"""
Trang mẫu theo mức RÚT GỌN (để duyệt trước khi vẽ lại cả 34 trang).
Quy ước rút gọn:
  - 4–5 đối tượng: Tác nhân, :XxxUI, :XxxController, 1–2 thực thể;
  - tên thông điệp kiểu tên hàm ngắn như bản tự vẽ (hienThiFormThemSV(), luuThongTinSV(), createSinhVien() ...);
  - mỗi lời gọi tới thực thể có mũi tên trả về nét đứt; kết quả cuối cùng trả về tác nhân;
  - một khối alt cho luồng lỗi chính; không vẽ luồng phụ (AJAX gợi ý mã, lưu/xóa ảnh, lỗi đồng thời), không khung ghi chú.
Chạy:  python mau_rut_gon.py   → MauRutGon.drawio + anh_mau/<trang>.png
Không đụng tới BieuDoTrinhTu_SOVIA.drawio và thư mục anh/.
"""
import os
import sys

from sequence_engine import Diagram, build_file, WARNINGS

THU_MUC = os.path.dirname(os.path.abspath(__file__))
FILE_MAU = os.path.join(THU_MUC, 'MauRutGon.drawio')
THU_MUC_ANH_MAU = os.path.join(THU_MUC, 'anh_mau')

D = []

d = Diagram('Them sinh vien (rut gon)', 'Thêm sinh viên',
            [('A', 'actor', 'Cán bộ Phòng Đào tạo', ''),
             ('V', 'boundary', ':SinhVienUI', ''),
             ('C', 'control', ':SinhVienController', ''),
             ('SV', 'entity', ':SinhVien', ''),
             ('TK', 'entity', ':TaiKhoan', '')])
d.msg('A', 'V', 'Chọn Thêm sinh viên')
d.self_('V', 'hienThiFormThemSV()')
d.ret('V', 'A', 'Form thêm sinh viên')
d.msg('A', 'V', 'Nhập thông tin, chọn ảnh và nhấn Lưu')
d.msg('V', 'C', 'luuThongTinSV()')
d.self_('C', 'kiemTraHopLe()')
d.alt('[dữ liệu không hợp lệ]')
d.ret('C', 'V', 'traVeThongBaoLoi')
d.ret('V', 'A', 'Hiển thị thông báo lỗi')
d.els('[hợp lệ]')
d.self_('C', 'generateMaSV()')
d.msg('C', 'TK', 'createTaiKhoan()')
d.ret('TK', 'C', 'taiKhoan')
d.msg('C', 'SV', 'createSinhVien()')
d.ret('SV', 'C', 'ketQuaLuu')
d.ret('C', 'V', 'traVeKetQua')
d.ret('V', 'A', 'Hiển thị thông báo và danh sách sinh viên')
d.end()
D.append(d)

if __name__ == '__main__':
    for x in D:
        x.validate()
    with open(FILE_MAU, 'w', encoding='utf-8') as f:
        f.write(build_file(D))
    print('Đã sinh', FILE_MAU, '– cảnh báo:', len(WARNINGS))
    for w in WARNINGS:
        print('CẢNH BÁO', w)
    if '--khong-anh' not in sys.argv:
        import xuat_anh
        xuat_anh.FILE_DRAWIO = FILE_MAU
        xuat_anh.THU_MUC_ANH = THU_MUC_ANH_MAU
        sys.argv = sys.argv[:1]
        xuat_anh.main()
