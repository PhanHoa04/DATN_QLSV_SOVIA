# -*- coding: utf-8 -*-
"""
Sinh biểu đồ thực thể liên kết (ERD) của CSDL SOVIA ra ERD_SOVIA.drawio và xuất ảnh anh/erd-sovia.png.
Chạy:  python sinh_erd.py          (sinh .drawio rồi xuất ảnh)
       python sinh_erd.py --khong-anh

Lược đồ lấy theo QuanLiSinhVien_SOVIA.sql + QuanLiSinhVien_SOVIA_v2_TacNhan.sql (nhánh feature/tac-nhan).
Ký hiệu chân quạ: một bảng ở đầu "một" (ERzeroToOne / ERmandOne), bảng tham chiếu ở đầu "nhiều".
"""
import html
import os
import sys

THU_MUC = os.path.dirname(os.path.abspath(__file__))
FILE_ERD = os.path.join(THU_MUC, 'ERD_SOVIA.drawio')

W, HDR, RH = 260, 30, 20           # rộng bảng, cao tiêu đề, cao một dòng
COT = [40, 440, 840, 1240]         # x của 4 cột
GAP = 120                          # khoảng cách dọc giữa các hàng bảng

# (khóa, tên bảng, cột, hàng, [ (đánh dấu, tên cột, kiểu) ], nhóm màu)
BANG = [
    ('TK', 'TaiKhoan', 0, 0, [
        ('PK', 'Id', 'int'), ('', 'TenDangNhap', 'nvarchar(50)'), ('', 'MatKhau', 'nvarchar(256)'),
        ('', 'Quyen', 'nvarchar(20)'), ('', 'HoTen', 'nvarchar(100)'), ('', 'HoatDong', 'bit'),
        ('', 'PhaiDoiMatKhau', 'bit'), ('', 'LanDangNhapCuoi', 'datetime')], 'chinh'),
    ('GV', 'GiangVien', 1, 0, [
        ('PK', 'MaGV', 'varchar(50)'), ('', 'HoTen', 'nvarchar(100)'), ('', 'GioiTinh', 'nvarchar(10)'),
        ('', 'NgaySinh', 'date'), ('', 'SoDT', 'nvarchar(15)'), ('', 'Email', 'nvarchar(100)'),
        ('', 'HocHam', 'nvarchar(50)'), ('', 'HocVi', 'nvarchar(50)'), ('', 'ChuyenNganh', 'nvarchar(100)'),
        ('', 'AnhDaiDien', 'nvarchar(max)'), ('FK', 'MaTK', 'int'), ('FK', 'MaKhoa', 'varchar(20)')], 'chinh'),
    ('K', 'Khoa', 2, 0, [
        ('PK', 'MaKhoa', 'varchar(20)'), ('', 'TenKhoa', 'nvarchar(100)'), ('FK', 'MaTruongKhoa', 'varchar(50)')], 'moi'),
    ('MH', 'Monhoc', 3, 0, [
        ('PK', 'MaMH', 'varchar(50)'), ('', 'TenMH', 'nvarchar(100)'), ('', 'SoTinChi', 'int'),
        ('', 'TyLeTX1', 'int'), ('', 'TyLeTX2', 'int'), ('', 'TyLeThi', 'int'), ('FK', 'MaKhoa', 'varchar(20)')], 'chinh'),
    ('SV', 'Sinhvien', 0, 1, [
        ('PK', 'MaSV', 'varchar(50)'), ('', 'HoTen', 'nvarchar(100)'), ('', 'GioiTinh', 'nvarchar(10)'),
        ('', 'NgaySinh', 'date'), ('', 'SoDT', 'nvarchar(15)'), ('', 'Email', 'nvarchar(100)'),
        ('', 'KhoaNhapHoc', 'nvarchar(20)'), ('', 'NganhHoc', 'nvarchar(100)'), ('', 'TrangThaiHocTap', 'nvarchar(50)'),
        ('', 'AnhDaiDien', 'nvarchar(max)'), ('FK', 'MaLop', 'varchar(20)'), ('FK', 'MaTK', 'int')], 'chinh'),
    ('LHC', 'LopHanhChinh', 1, 1, [
        ('PK', 'MaLop', 'varchar(20)'), ('', 'TenLop', 'nvarchar(100)'), ('FK', 'MaKhoa', 'varchar(20)'),
        ('', 'KhoaHoc', 'nvarchar(20)'), ('', 'NganhHoc', 'nvarchar(100)'), ('FK', 'MaGVCoVan', 'varchar(50)')], 'moi'),
    ('LHP', 'LopHP', 2, 1, [
        ('PK', 'MaLHP', 'varchar(50)'), ('FK', 'MaMH', 'varchar(50)'), ('FK', 'MaGV', 'varchar(50)'),
        ('', 'Thu', 'nvarchar(20)'), ('', 'Buoi', 'nvarchar(20)'), ('', 'SiSoToiDa', 'int'),
        ('', 'NamHoc', 'nvarchar(20)'), ('', 'HocKi', 'nvarchar(20)'), ('', 'TrangThai', 'nvarchar(50)'),
        ('', 'TrangThaiBangDiem', 'nvarchar(30)'), ('', 'SoBuoiHoc', 'int'), ('', 'NgayGui', 'datetime'),
        ('', 'NgayDuyet', 'datetime'), ('', 'NguoiDuyet', 'nvarchar(50)'), ('', 'NgayCongBo', 'datetime'),
        ('', 'NguoiCongBo', 'nvarchar(50)'), ('', 'LyDoTraLai', 'nvarchar(500)')], 'chinh'),
    ('NK', 'NhatKyHeThong', 3, 1, [
        ('PK', 'Id', 'int'), ('', 'ThoiGian', 'datetime'), ('', 'TenDangNhap', 'nvarchar(50)'),
        ('', 'HanhDong', 'nvarchar(100)'), ('', 'DoiTuong', 'nvarchar(100)'), ('', 'ChiTiet', 'nvarchar(1000)'),
        ('', 'DiaChiIP', 'varchar(45)')], 'nhatky'),
    ('PK', 'PhucKhao', 0, 2, [
        ('PK', 'Id', 'int'), ('FK', 'MaLHP', 'varchar(50)'), ('FK', 'MaSV', 'varchar(50)'),
        ('', 'LyDo', 'nvarchar(500)'), ('', 'TrangThai', 'nvarchar(30)'), ('', 'NgayGui', 'datetime'),
        ('', 'NgayChuyenGV', 'datetime'), ('', 'NgayXuLy', 'datetime'), ('', 'NguoiXuLy', 'nvarchar(50)'),
        ('', 'DiemThiCu', 'float'), ('', 'DiemThiMoi', 'float'), ('', 'GhiChu', 'nvarchar(500)')], 'moi'),
    ('CT', 'ChiTietLopHP', 1, 2, [
        ('PK, FK', 'MaLHP', 'varchar(50)'), ('PK, FK', 'MaSV', 'varchar(50)'), ('', 'DiemTX1', 'float'),
        ('', 'DiemTX2', 'float'), ('', 'DiemThi', 'float'), ('', 'DiemTongKet', 'float'), ('', 'SoBuoiVang', 'int')], 'chinh'),
    ('LS', 'LichSuSuaDiem', 2, 2, [
        ('PK', 'Id', 'int'), ('', 'MaLHP', 'varchar(50)'), ('', 'MaSV', 'varchar(50)'), ('', 'ThoiGian', 'datetime'),
        ('', 'NguoiSua', 'nvarchar(50)'), ('', 'NoiDung', 'nvarchar(1000)'), ('', 'LyDo', 'nvarchar(200)')], 'nhatky'),
]

MAU = {'chinh': ('#dae8fc', '#6c8ebf'), 'moi': ('#d5e8d4', '#82b366'), 'nhatky': ('#f5f5f5', '#666666')}


def bo_cuc():
    cao_hang = {}
    for _, _, c, r, cot, _ in BANG:
        cao_hang[r] = max(cao_hang.get(r, 0), HDR + RH * len(cot))
    y_hang, y = {}, 40
    for r in sorted(cao_hang):
        y_hang[r] = y
        y += cao_hang[r] + GAP
    hop = {}
    for k, _, c, r, cot, _ in BANG:
        hop[k] = (COT[c], y_hang[r], W, HDR + RH * len(cot))
    return hop


def main(xuat_anh_png=True):
    hop = bo_cuc()
    o = []
    nid = [10]

    def moi_id():
        nid[0] += 1
        return 'e%d' % nid[0]

    for k, ten, _, _, cot, nhom in BANG:
        x, y, w, h = hop[k]
        nen, vien = MAU[nhom]
        o.append('<mxCell id="%s" value="%s" style="swimlane;fontStyle=1;childLayout=stackLayout;horizontal=1;'
                 'startSize=%d;horizontalStack=0;resizeParent=1;resizeParentMax=0;collapsible=0;marginBottom=0;'
                 'fillColor=%s;strokeColor=%s;fontSize=13;html=1;" vertex="1" parent="1">'
                 '<mxGeometry x="%d" y="%d" width="%d" height="%d" as="geometry"/></mxCell>'
                 % (k, ten, HDR, nen, vien, x, y, w, h))
        for i, (dau, ten_cot, kieu) in enumerate(cot):
            kieu_chu = ('font-weight:bold;text-decoration:underline;' if 'PK' in dau
                        else 'font-style:italic;' if dau == 'FK' else '')
            nhan = ('<span style="display:inline-block;width:46px;color:#555">%s</span>'
                    '<span style="%s">%s</span>: <span style="color:#444">%s</span>'
                    % (dau, kieu_chu, ten_cot, kieu))
            o.append('<mxCell id="%s" value="%s" style="text;strokeColor=none;fillColor=none;align=left;'
                     'verticalAlign=middle;spacingLeft=6;fontSize=11;html=1;" vertex="1" parent="%s">'
                     '<mxGeometry y="%d" width="%d" height="%d" as="geometry"/></mxCell>'
                     % (moi_id(), html.escape(nhan, quote=True), k, HDR + RH * i, W, RH))

    def canh(nguon, dich, dau_nguon, dau_dich, ra, vao, diem=(), nhan='', lech=0):
        """ra / vao: (x, y) tương đối trên cạnh bảng; diem: các điểm gấp tuyệt đối."""
        style = ('edgeStyle=orthogonalEdgeStyle;rounded=0;html=1;jumpStyle=arc;jumpSize=10;strokeWidth=1.3;'
                 'startArrow=%s;endArrow=%s;startFill=0;endFill=0;startSize=12;endSize=12;'
                 'exitX=%g;exitY=%g;exitDx=0;exitDy=0;entryX=%g;entryY=%g;entryDx=0;entryDy=0;'
                 'fontSize=11;labelBackgroundColor=#ffffff;'
                 % (dau_nguon, dau_dich, ra[0], ra[1], vao[0], vao[1]))
        pts = ''.join('<mxPoint x="%d" y="%d"/>' % p for p in diem)
        o.append('<mxCell id="%s" value="%s" style="%s" edge="1" parent="1" source="%s" target="%s">'
                 '<mxGeometry relative="1" as="geometry">%s%s</mxGeometry></mxCell>'
                 % (moi_id(), html.escape(nhan, quote=True), style, nguon, dich,
                    '<Array as="points">%s</Array>' % pts if pts else '',
                    '<mxPoint y="%d" as="offset"/>' % lech if lech else ''))

    def yy(k, y_tuyet_doi):           # y tuyệt đối -> tỷ lệ trên cạnh bên của bảng k
        _, y, _, h = hop[k]
        return round((y_tuyet_doi - y) / h, 4)

    def xx(k, x_tuyet_doi):
        x, _, w, _ = hop[k]
        return round((x_tuyet_doi - x) / w, 4)

    def day(k):
        _, y, _, h = hop[k]
        return y + h

    def dinh(k):
        return hop[k][1]

    Z1, ZN, M1 = 'ERzeroToOne', 'ERzeroToMany', 'ERmandOne'
    x0, x1, x2, x3 = COT
    # hàng 0
    canh('TK', 'GV', Z1, Z1, (1, yy('TK', 110)), (0, yy('GV', 110)))                    # tài khoản giảng viên
    canh('K', 'GV', Z1, ZN, (0, yy('K', 70)), (1, yy('GV', 70)))                         # GiangVien.MaKhoa
    canh('GV', 'K', Z1, Z1, (1, yy('GV', 116)), (0, yy('K', 116)), nhan='Trưởng khoa', lech=-13)  # Khoa.MaTruongKhoa
    canh('K', 'MH', Z1, ZN, (1, yy('K', 90)), (0, yy('MH', 90)))                         # Monhoc.MaKhoa
    # hàng 0 -> hàng 1
    canh('TK', 'SV', Z1, Z1, (0.5, 1), (0.5, 0))                                         # tài khoản sinh viên
    canh('GV', 'LHC', Z1, ZN, (xx('GV', x1 + 60), 1), (xx('LHC', x1 + 60), 0), nhan='Cố vấn')
    g1 = (day('GV') + dinh('LHC')) // 2
    canh('K', 'LHC', Z1, ZN, (xx('K', x2 + 80), 1), (xx('LHC', x1 + 220), 0),           # LopHanhChinh.MaKhoa
         diem=[(x2 + 80, g1 - 14), (x1 + 220, g1 - 14)])
    canh('GV', 'LHP', Z1, ZN, (xx('GV', x1 + 170), 1), (xx('LHP', x2 + 40), 0),         # LopHP.MaGV
         diem=[(x1 + 170, g1 + 14), (x2 + 40, g1 + 14)])
    canh('MH', 'LHP', M1, ZN, (xx('MH', x3 + 60), 1), (xx('LHP', x2 + 200), 0),         # LopHP.MaMH
         diem=[(x3 + 60, g1), (x2 + 200, g1)])
    # hàng 1
    canh('LHC', 'SV', Z1, ZN, (0, yy('LHC', dinh('LHC') + 60)), (1, yy('SV', dinh('LHC') + 60)))  # Sinhvien.MaLop
    # hàng 1 -> hàng 2
    g2 = (day('LHP') + dinh('CT')) // 2
    canh('LHP', 'CT', M1, ZN, (xx('LHP', x2 + 60), 1), (xx('CT', x1 + 190), 0),
         diem=[(x2 + 60, g2), (x1 + 190, g2)])
    y_sv = day('SV') - 40
    canh('SV', 'CT', M1, ZN, (1, yy('SV', y_sv)), (xx('CT', x1 + 60), 0), diem=[(x1 + 60, y_sv)])
    # hàng 2
    canh('CT', 'PK', M1, ZN, (0, yy('CT', dinh('CT') + 50)), (1, yy('PK', dinh('CT') + 50)))  # PhucKhao -> ChiTietLopHP

    xml = ('<mxfile host="sinh_erd.py"><diagram id="erd" name="ERD SOVIA"><mxGraphModel dx="1600" dy="1200" '
           'grid="1" gridSize="10" guides="1" tooltips="1" connect="1" arrows="1" fold="1" page="0" pageScale="1" '
           'math="0" shadow="0"><root><mxCell id="0"/><mxCell id="1" parent="0"/>%s</root></mxGraphModel>'
           '</diagram></mxfile>' % ''.join(o))
    open(FILE_ERD, 'w', encoding='utf-8').write(xml)
    print('Đã ghi', FILE_ERD, '–', len(BANG), 'bảng')

    if xuat_anh_png:
        import xuat_anh
        xuat_anh.FILE_DRAWIO = FILE_ERD
        sys.argv = sys.argv[:1]
        xuat_anh.main()


if __name__ == '__main__':
    main('--khong-anh' not in sys.argv)
