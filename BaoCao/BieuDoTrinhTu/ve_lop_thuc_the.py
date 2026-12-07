# -*- coding: utf-8 -*-
"""
Biểu đồ xác định lớp thực thể cho 6 UC đầu ở §3.2 (UC01–UC06, Hình 3.2, 3.7, 3.12, 3.17, 3.22, 3.29), sinh thẳng từ các biểu đồ trình tự rút gọn (ve_rut_gon.py).
Quy tắc map: một thông điệp gửi tới đối tượng nào thì là phương thức của lớp đó
  (tự gọi cũng tính; thông điệp của tác nhân là thao tác người dùng, không thành phương thức).
Thuộc tính của lớp thực thể lấy theo CSDL (QuanLiSinhVien_SOVIA.sql + _v2_TacNhan.sql, nhánh feature/tac-nhan);
lớp giao diện: các ô nhập, nút, bảng tác nhân thao tác (THUOC_TINH_UI); lớp điều khiển: #db và các đối tượng nhận về từ thực thể.
Kiểu vẽ theo bản tự vẽ ban đầu: hộp nền vàng nhạt, «boundary» / «control» / «entity», bội số 1 – 1, 1 – *;
tác nhân vẽ hình người (theo góp ý của cô giáo, giống biểu đồ trình tự).

Chạy:  python ve_lop_thuc_the.py            → LopThucThe_SOVIA.drawio + anh_lop/<NN-ten>.png
       python ve_lop_thuc_the.py --khong-anh
       python ve_lop_thuc_the.py 2           (chỉ xuất ảnh trang 2)
"""
import html
import os
import re
import sys
from collections import OrderedDict

import ve_rut_gon as v

THU_MUC = os.path.dirname(os.path.abspath(__file__))
FILE_LOP = os.path.join(THU_MUC, 'LopThucThe_SOVIA.drawio')
THU_MUC_ANH = os.path.join(THU_MUC, 'anh_lop')

# (tên trang, UC, các trang trình tự)
UC = [
    ('01 Lop thuc the - Dang nhap', 'Đăng nhập', [1]),
    ('02 Lop thuc the - Quan li sinh vien', 'Quản lí sinh viên', [2, 3, 4, 5]),
    ('03 Lop thuc the - Quan li mon hoc', 'Quản lí môn học', [6, 7, 8, 9]),
    ('04 Lop thuc the - Quan li giang vien', 'Quản lí giảng viên', [10, 11, 12, 13]),
    ('05 Lop thuc the - Quan li lop hoc phan', 'Quản lí lớp học phần', [14, 15, 16, 17]),
    ('06 Lop thuc the - Quan li SV trong lop HP', 'Quản lí sinh viên trong lớp học phần', [18, 19, 20, 21, 22, 23]),
]

THUOC_TINH = {
    'TaiKhoan': 'id tenDangNhap matKhau quyen hoTen hoatDong phaiDoiMatKhau lanDangNhapCuoi',
    'Khoa': 'maKhoa tenKhoa maTruongKhoa',
    'GiangVien': 'maGV hoTen gioiTinh ngaySinh soDT email hocHam hocVi chuyenNganh anhDaiDien maTK maKhoa',
    'LopHanhChinh': 'maLop tenLop maKhoa khoaHoc nganhHoc maGVCoVan',
    'SinhVien': 'maSV hoTen gioiTinh ngaySinh soDT email khoaNhapHoc nganhHoc trangThaiHocTap anhDaiDien maLop maTK',
    'MonHoc': 'maMH tenMH soTinChi tyLeTX1 tyLeTX2 tyLeThi maKhoa',
    'LopHP': ('maLHP maMH maGV thu buoi siSoToiDa namHoc hocKi trangThai trangThaiBangDiem soBuoiHoc '
              'ngayGui ngayDuyet nguoiDuyet ngayCongBo nguoiCongBo lyDoTraLai'),
    'ChiTietLopHP': 'maLHP maSV diemTX1 diemTX2 diemThi diemTongKet soBuoiVang',
    'PhucKhao': 'id maLHP maSV lyDo trangThai ngayGui ngayChuyenGV ngayXuLy nguoiXuLy diemThiCu diemThiMoi ghiChu',
    'LichSuSuaDiem': 'id maLHP maSV thoiGian nguoiSua noiDung lyDo',
}

# Thuộc tính lớp giao diện: các ô nhập, nút, bảng mà tác nhân thao tác trong biểu đồ trình tự (tên theo view thật).
# Tiền tố: tbl bảng, cbo ô chọn, txt ô nhập, dtp ô ngày, file chọn tệp, chk ô đánh dấu, btn nút.
THUOC_TINH_UI = {
    'DangNhapUI': 'txtTenDangNhap txtMatKhau btnDangNhap',
    'SinhVienUI': ('tblSinhVien cboLocKhoa cboLocNganh cboLocTrangThai txtHoTen cboGioiTinh dtpNgaySinh txtSoDT txtEmail '
                   'txtKhoaNhapHoc txtNganhHoc cboTrangThaiHocTap cboLopHanhChinh fileAnh btnThem btnSua btnXoa btnLuu'),
    'MonHocUI': 'tblMonHoc txtTimKiem txtTenMH txtSoTinChi cboKhoa txtTyLeTX1 txtTyLeTX2 txtTyLeThi btnThem btnSua btnXoa btnLuu',
    'GiangVienUI': ('tblGiangVien cboLocHocHam cboLocHocVi txtHoTen cboGioiTinh dtpNgaySinh txtSoDT txtEmail cboHocHam cboHocVi '
                    'txtChuyenNganh cboKhoa txtMatKhau fileAnh btnThem btnSua btnXoa btnLuu'),
    'LopHPUI': ('tblLopHP cboMonHoc cboGiangVien cboNamHoc cboHocKi cboThu cboBuoi txtSiSoToiDa txtSoBuoiHoc '
                'btnTaoLop btnSua btnXoa btnLuu'),
    'SVLopHPUI': ('tblDiemLop chkChonSV txtDiemTX1 txtDiemTX2 txtDiemThi txtSoBuoiVang fileExcel btnThemSV btnThemVaoLop '
                  'btnLuu btnXoa btnNhapExcel btnXuatExcel'),
}

TEN_TAC_NHAN = {'Phòng Đào tạo': 'Cán bộ Phòng Đào tạo', 'Lãnh đạo': 'Lãnh đạo trường'}

NEN, VIEN = '#FFF8DC', '#9A9685'
LH, PAD, HDR = 13.6, 4, 36          # cao một dòng chữ, lề trên dưới ngăn, cao tiêu đề
GX, GY = 70, 70                   # khoảng cách ngang / dọc giữa các hộp


def ten_phuong_thuc(text):
    return re.sub(r'^\[[^\]]*\]\s*', '', text).strip()


def thu_thap(trang_so):
    """Gom tác nhân, lớp và phương thức từ các trang trình tự của một UC."""
    lop = OrderedDict()            # tên -> {'kind', 'ops'}
    lien_ket = OrderedDict()       # (a, b) -> True, a là bên gửi
    for d in v.D:
        if int(d.page[:2]) not in trang_so:
            continue
        nh = {}
        for k, kind, lab, _ in d.lls:
            if kind == 'actor':
                nh[k] = ('actor', [TEN_TAC_NHAN.get(t.strip(), t.strip()) for t in lab.split('/')])
            else:
                nh[k] = (kind, [lab.lstrip(':')])
            for ten in nh[k][1]:
                lop.setdefault(ten, {'kind': kind, 'ops': OrderedDict()})
        for st in d.steps:
            if st['t'] == 'ret' and nh[st['b']][0] == 'control' and nh[st['a']][0] == 'entity':
                ten = st['text']
                if not ten.startswith('ketQua') and ten != 'danhSachDaLoc':
                    lop[nh[st['b']][1][0]].setdefault('attrs', OrderedDict())[ten] = True
            if st['t'] not in ('msg', 'self'):
                continue
            ka, kb = nh[st['a']], nh[st['b']]
            if st['t'] == 'msg':
                for a in ka[1]:
                    for b in kb[1]:
                        if a != b:
                            lien_ket[(a, b)] = True
            if ka[0] != 'actor' and kb[0] != 'actor':
                lop[kb[1][0]]['ops'][ten_phuong_thuc(st['text']) + ''] = True
    return lop, lien_ket


def rong(lines, ten):
    n = max([len(x) for x in lines] + [len(ten) + 2, 12])
    return int(n * 6.6 + 24)


def kich(ten, kind, attrs, ops):
    if kind == 'actor':                    # hình người cao 60, tên ghi bên dưới
        return int(len(ten) * 6.6 + 16), 60, 0, 0
    w = rong(attrs + ops, ten)
    ha = round(len(attrs) * LH + 2 * PAD) if attrs else 10
    ho = round(len(ops) * LH + 2 * PAD) if ops else 10
    return w, HDR + ha + 8 + ho, ha, ho


class Ve:
    def __init__(self):
        self.o, self.n = [], 100

    def id(self):
        self.n += 1
        return 'c%d' % self.n

    def hop(self, ten, kind, attrs, ops, x, y):
        w, h, ha, ho = kich(ten, kind, attrs, ops)
        cid = self.id()
        if kind == 'actor':
            self.o.append('<mxCell id="%s" value="%s" style="shape=umlActor;verticalLabelPosition=bottom;'
                          'verticalAlign=top;html=1;outlineConnect=0;fontSize=11;fillColor=#FFFFFF;'
                          'strokeColor=#333333;" vertex="1" parent="1">'
                          '<mxGeometry x="%d" y="%d" width="36" height="60" as="geometry"/></mxCell>'
                          % (cid, html.escape(ten, quote=True), x + (w - 36) // 2, y))
            return cid
        nhan = '<i style="font-size:10px">«%s»</i><br>%s' % (kind, html.escape(ten))
        self.o.append('<mxCell id="%s" value="%s" style="swimlane;fontStyle=0;align=center;verticalAlign=top;'
                      'childLayout=stackLayout;horizontal=1;startSize=%d;horizontalStack=0;resizeParent=1;'
                      'resizeParentMax=0;resizeLast=0;collapsible=0;marginBottom=0;html=1;fontSize=11;'
                      'fillColor=%s;strokeColor=%s;swimlaneFillColor=%s;" vertex="1" parent="1">'
                      '<mxGeometry x="%d" y="%d" width="%d" height="%d" as="geometry"/></mxCell>'
                      % (cid, html.escape(nhan, quote=True), HDR, NEN, VIEN, NEN, x, y, w, h))
        chu = ('text;strokeColor=none;fillColor=none;align=left;verticalAlign=top;spacingLeft=5;spacingTop=0;'
               'overflow=hidden;rotatable=0;whiteSpace=nowrap;html=1;fontSize=11;')
        self.o.append('<mxCell id="%s" value="%s" style="%s" vertex="1" parent="%s">'
                      '<mxGeometry y="%d" width="%d" height="%d" as="geometry"/></mxCell>'
                      % (self.id(), html.escape('<br>'.join(attrs), quote=True), chu, cid, HDR, w, ha))
        self.o.append('<mxCell id="%s" value="" style="line;strokeWidth=1;fillColor=none;align=left;verticalAlign=middle;'
                      'spacingTop=-1;spacingLeft=3;spacingRight=3;rotatable=0;labelPosition=right;points=[];'
                      'portConstraint=eastwest;strokeColor=%s;" vertex="1" parent="%s">'
                      '<mxGeometry y="%d" width="%d" height="8" as="geometry"/></mxCell>'
                      % (self.id(), VIEN, cid, HDR + ha, w))
        self.o.append('<mxCell id="%s" value="%s" style="%s" vertex="1" parent="%s">'
                      '<mxGeometry y="%d" width="%d" height="%d" as="geometry"/></mxCell>'
                      % (self.id(), html.escape('<br>'.join(ops), quote=True), chu, cid, HDR + ha + 8, w, ho))
        return cid

    def noi(self, a, b, ra, vao, boi_a='', boi_b='', diem=()):
        eid = self.id()
        pts = ''.join('<mxPoint x="%d" y="%d"/>' % p for p in diem)
        self.o.append('<mxCell id="%s" value="" style="edgeStyle=orthogonalEdgeStyle;rounded=0;html=1;endArrow=none;'
                      'jumpStyle=arc;jumpSize=8;strokeColor=#333333;exitX=%.4f;exitY=%.4f;exitDx=0;exitDy=0;'
                      'entryX=%.4f;entryY=%.4f;entryDx=0;entryDy=0;" edge="1" parent="1" source="%s" target="%s">'
                      '<mxGeometry relative="1" as="geometry">%s</mxGeometry></mxCell>'
                      % (eid, ra[0], ra[1], vao[0], vao[1], a, b, '<Array as="points">%s</Array>' % pts if pts else ''))
        for dau, nhan, p in ((-1, boi_a, ra), (1, boi_b, vao)):
            if not nhan:
                continue
            ngang = p[0] in (0, 1)          # nhãn lệch khỏi nét: cạnh trái/phải thì lên trên, cạnh trên/dưới thì sang phải
            ox = (9 if p[0] == 1 else -9) if ngang else 9
            oy = -9 if ngang else (11 if p[1] == 1 else -11)
            self.o.append('<mxCell id="%s" value="%s" style="edgeLabel;resizable=0;html=1;fontSize=11;'
                          'labelBackgroundColor=none;" vertex="1" connectable="0" parent="%s">'
                          '<mxGeometry x="%d" relative="1" as="geometry"><mxPoint x="%d" y="%d" as="offset"/>'
                          '</mxGeometry></mxCell>' % (self.id(), nhan, eid, dau, ox, oy))


def ve_trang(ten_trang, trang_so):
    lop, lien_ket = thu_thap(trang_so)
    loai = lambda k: [t for t, c in lop.items() if c['kind'] == k]
    tac_nhan, giao_dien, dieu_khien, thuc_the = loai('actor'), loai('boundary'), loai('control'), loai('entity')
    nd = {}
    for t, c in lop.items():
        if c['kind'] == 'entity':
            attrs = ['-' + a for a in THUOC_TINH[t].split()]
        elif c['kind'] == 'boundary':
            attrs = ['-' + a for a in THUOC_TINH_UI[t].split()]
        elif c['kind'] == 'control':     # #db: kết nối CSDL kế thừa từ BaseController; còn lại là đối tượng nhận về từ thực thể
            attrs = ['#db'] + ['-' + a for a in c.get('attrs', {})]
        else:
            attrs = []
        nd[t] = (attrs, ['+' + o for o in c['ops']])
    kt = {t: kich(t, lop[t]['kind'], *nd[t])[:2] for t in lop}          # (rộng, cao)
    P = {}                                                               # t -> [x, y]
    cy = lambda t: P[t][1] + kt[t][1] / 2

    def day_xuong(ds):                     # đẩy các hộp cùng cột cho khỏi chồng nhau
        ds = sorted(ds, key=lambda t: P[t][1])
        for a, b in zip(ds, ds[1:]):
            P[b][1] = max(P[b][1], P[a][1] + kt[a][1] + (60 if lop[a]['kind'] == 'actor' else 40))

    X0 = 40
    X1 = X0 + max(kt[t][0] for t in tac_nhan) + GX
    X2 = X1 + max(kt[t][0] for t in giao_dien) + GX
    X3 = X2 + max(kt[t][0] for t in dieu_khien) + GX + 40
    y = 40
    for c in dieu_khien:
        P[c] = [X2, y]
        y += kt[c][1] + 110
    for u in giao_dien:
        cs = [c for c in dieu_khien if (u, c) in lien_ket] or dieu_khien[:1]
        P[u] = [X1, sum(cy(c) for c in cs) / len(cs) - kt[u][1] / 2]
    day_xuong(giao_dien)
    # tác nhân: chia đều điểm nối bên trái mỗi giao diện
    vao_ui = {}
    for u in giao_dien:
        ts = [t for t in tac_nhan if (t, u) in lien_ket]
        for i, t in enumerate(ts):
            vao_ui[(t, u)] = (i + 1) / (len(ts) + 1)
    for t in tac_nhan:
        us = [u for u in giao_dien if (t, u) in lien_ket]
        yc = P[us[0]][1] + kt[us[0]][1] * vao_ui[(t, us[0])] if us else 60
        P[t] = [X0 + (X1 - GX - X0 - kt[t][0]) / 2, yc - kt[t][1] / 2]     # các hình người cùng một trục dọc
    day_xuong(tac_nhan)

    chinh = max(thuc_the, key=lambda t: len(lop[t]['ops']))
    ui_day = max(P[u][1] + kt[u][1] for u in giao_dien)       # đáy và cạnh phải cột giao diện
    ui_phai = max(P[u][0] + kt[u][0] for u in giao_dien)
    duoi, duoi_chinh = [], False
    if len(dieu_khien) == 1:
        c = dieu_khien[0]
        P[chinh] = [X3, 40]
        duoi = [t for t in thuc_the if t != chinh]
        if duoi:
            W = sum(kt[t][0] for t in duoi) + GX * (len(duoi) - 1)
            tam = P[c][0] + kt[c][0] / 2
            x = max(X1, min(tam - W / 2, X3 - 50 - W))
            y = P[c][1] + kt[c][1] + 110
            if x + W > X3 - 50:                       # không lọt dưới controller: xuống dưới thực thể chính
                x = max(X1, tam - W / 2)
                y = max(y, 40 + kt[chinh][1] + 80)
                duoi_chinh = True
            if x < ui_phai + 20:                      # hàng dưới thò sang dưới cột giao diện: hạ thấp hơn đáy giao diện
                y = max(y, ui_day + 80)
            for t in duoi:
                P[t] = [x, y]
                x += kt[t][0] + GX
        phai = [chinh]
    else:
        phai, y = [], 40
        for t in thuc_the:
            P[t] = [X3, y]
            y += kt[t][1] + 40
            phai.append(t)

    for t in P:                            # làm tròn để nét thẳng không bị lệch nửa điểm ảnh
        P[t] = [round(P[t][0]), round(P[t][1])]
    ve = Ve()
    o = {t: ve.hop(t, lop[t]['kind'], nd[t][0], nd[t][1], P[t][0], P[t][1]) for t in lop}

    def thang_hang(a, b, fa=None):
        """Điểm ra (cạnh phải a) / vào (cạnh trái b) cho nét thẳng nếu hai hộp có phần chồng theo chiều dọc."""
        tren = max(P[a][1] + 12, P[b][1] + 40)
        duoi_ = min(P[a][1] + kt[a][1] - 12, P[b][1] + kt[b][1] - 12)
        if tren <= duoi_:
            yy = (tren + duoi_) / 2 if fa is None else min(max(P[a][1] + kt[a][1] * fa, tren), duoi_)
            return (1, (yy - P[a][1]) / kt[a][1]), (0, (yy - P[b][1]) / kt[b][1]), ()
        return (1, 0.5), (0, 0.25), ()

    for (t, u), f in vao_ui.items():
        yy = P[u][1] + kt[u][1] * f
        ve.noi(o[t], o[u], (1, (yy - P[t][1]) / kt[t][1]) if P[t][1] < yy < P[t][1] + kt[t][1] else (1, 0.5), (0, f))
    for u in giao_dien:
        for c in dieu_khien:
            if (u, c) in lien_ket:
                ra, vao, _ = thang_hang(u, c)
                ve.noi(o[u], o[c], ra, vao, '1', '1')
    # điều khiển – thực thể
    canh_phai = [(c, t) for c in dieu_khien for t in phai if (c, t) in lien_ket]
    for k, (c, t) in enumerate(canh_phai):
        if len(dieu_khien) == 1:
            ra, vao, _ = thang_hang(c, t)
            ve.noi(o[c], o[t], ra, vao, '1', '*')
            continue
        ra_c = [x for x in canh_phai if x[0] == c]
        vao_t = [x for x in canh_phai if x[1] == t]
        fa = (ra_c.index((c, t)) + 1) / (len(ra_c) + 1)
        fb = (vao_t.index((c, t)) + 1) / (len(vao_t) + 1)
        ya, yb = P[c][1] + kt[c][1] * fa, P[t][1] + kt[t][1] * fb
        xm = P[c][0] + kt[c][0] + 18 + (X3 - P[c][0] - kt[c][0] - 36) * (k + 1) / (len(canh_phai) + 1)
        ve.noi(o[c], o[t], (1, fa), (0, fb), '1', '*', diem=[(xm, ya), (xm, yb)])
    for c in dieu_khien:
        ds = [t for t in duoi if (c, t) in lien_ket]
        for i, t in enumerate(ds):
            fa = (i + 1) / (len(ds) + 1)
            xa = P[c][0] + kt[c][0] * fa
            xb = P[t][0] + kt[t][0] / 2
            if abs(xa - xb) < 30 and P[c][0] + 15 < xb < P[c][0] + kt[c][0] - 15:     # gần thẳng: cho thẳng hẳn
                ve.noi(o[c], o[t], ((xb - P[c][0]) / kt[c][0], 1), (0.5, 0), '1', '*')
                continue
            y0 = P[c][1] + kt[c][1] + 30
            if duoi_chinh:                 # hàng dưới nằm dưới thực thể chính: đi ngang bên dưới nó
                y0 = max(y0, 40 + kt[chinh][1] + 25)
            if min(xa, xb) < ui_phai + 10:    # đoạn ngang chạy dưới cột giao diện: đi thấp hơn đáy giao diện
                y0 = max(y0, ui_day + 25)
            yg = y0 + 14 * i
            ve.noi(o[c], o[t], (fa, 1), (0.5, 0), '1', '*', diem=[(xa, yg), (xb, yg)])
    return ('<diagram id="lop%s" name="%s"><mxGraphModel dx="1600" dy="1200" grid="1" gridSize="10" guides="1" '
            'tooltips="1" connect="1" arrows="1" fold="1" page="0" pageScale="1" math="0" shadow="0"><root>'
            '<mxCell id="0"/><mxCell id="1" parent="0"/>%s</root></mxGraphModel></diagram>'
            % (ten_trang[:2], html.escape(ten_trang, quote=True), ''.join(ve.o)))


def main():
    trang = [ve_trang(t, ps) for t, _, ps in UC]
    open(FILE_LOP, 'w', encoding='utf-8').write('<mxfile host="ve_lop_thuc_the.py">%s</mxfile>' % ''.join(trang))
    print('Đã ghi', FILE_LOP, '-', len(trang), 'trang')
    for t, ten_uc, ps in UC:
        lop, _ = thu_thap(ps)
        print('  %s: %s' % (t[:2], ', '.join('%s(%d)' % (k, len(c['ops'])) for k, c in lop.items() if c['kind'] != 'actor')))
    if '--khong-anh' not in sys.argv:
        import xuat_anh
        xuat_anh.FILE_DRAWIO = FILE_LOP
        xuat_anh.THU_MUC_ANH = THU_MUC_ANH
        sys.argv = [sys.argv[0]] + [x for x in sys.argv[1:] if x.isdigit()]
        xuat_anh.main()


if __name__ == '__main__':
    main()
