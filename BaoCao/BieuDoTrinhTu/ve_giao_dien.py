# -*- coding: utf-8 -*-
"""
Vẽ 6 màn hình minh họa cho mục 3.4 (bản phác thảo kiểu wireframe, theo kiểu ảnh tự vẽ ban đầu):
khung viền đen, nút viền xám, ô nhập nền xám nhạt, bảng có hàng tiêu đề xám, form nổi bo góc,
mũi tên đỏ chỉ từ nút tới form/hộp thoại mà nút đó mở ra.

Nội dung lấy theo các view thật của nhánh feature/tac-nhan (Views/HeThong/DangNhap, SinhVien/Index,
MonHoc/Index, GiangVien/Index, LopHP/Index, LopHP/DanhSachSinhVien). Mọi thuộc tính của lớp giao diện
trong biểu đồ lớp (THUOC_TINH_UI ở ve_lop_thuc_the.py) đều có mặt trên hình tương ứng.

Chạy:  python ve_giao_dien.py            -> GiaoDien_SOVIA.drawio + anh_giao_dien/<NN-ten>.png
       python ve_giao_dien.py --khong-anh
       python ve_giao_dien.py 2          (chỉ xuất ảnh trang 2)
"""
import html
import os
import re
import sys

THU_MUC = os.path.dirname(os.path.abspath(__file__))
FILE_GD = os.path.join(THU_MUC, 'GiaoDien_SOVIA.drawio')
THU_MUC_ANH = os.path.join(THU_MUC, 'anh_giao_dien')

F = 'fontFamily=Arial;'
S_KHUNG = 'rounded=0;whiteSpace=wrap;html=1;fillColor=#FFFFFF;strokeColor=#333333;strokeWidth=2;' + F
S_CHU = 'text;html=1;whiteSpace=wrap;align=left;verticalAlign=middle;fontSize=12;fontColor=#222222;' + F
S_NUT = 'rounded=1;arcSize=12;whiteSpace=wrap;html=1;fillColor=#FFFFFF;strokeColor=#555555;fontSize=12;fontColor=#222222;' + F
S_NHAP = ('rounded=1;arcSize=10;whiteSpace=wrap;html=1;fillColor=#F6F7F8;strokeColor=#B5B5B5;fontSize=12;'
          'fontColor=#666666;align=left;spacingLeft=8;' + F)
S_O = 'rounded=0;whiteSpace=wrap;html=1;fillColor=#FFFFFF;strokeColor=#9A9A9A;fontSize=12;fontColor=#222222;' + F
S_O_DAU = 'rounded=0;whiteSpace=wrap;html=1;fillColor=#EEEEEE;strokeColor=#555555;fontSize=12;fontStyle=1;fontColor=#222222;' + F
S_FORM = 'rounded=1;arcSize=5;whiteSpace=wrap;html=1;fillColor=#FFFFFF;strokeColor=#333333;strokeWidth=2;shadow=1;' + F
S_THE = 'rounded=1;arcSize=8;whiteSpace=wrap;html=1;fillColor=#FFFFFF;strokeColor=#B5B5B5;' + F
S_MUI_TEN = ('endArrow=block;endFill=1;html=1;strokeColor=#E00000;strokeWidth=2;fontColor=#E00000;fontSize=13;'
             'fontStyle=1;labelBackgroundColor=#FFFFFF;rounded=0;' + F)
MAU_NUT = {
    'xanh': 'fillColor=#0D6EFD;strokeColor=#0A58CA;fontColor=#FFFFFF;fontStyle=1;',
    'xam': 'fillColor=#6C757D;strokeColor=#565E64;fontColor=#FFFFFF;fontStyle=1;',
    'vang': 'fillColor=#FFC107;strokeColor=#CC9A06;fontColor=#222222;',
    'do': 'fillColor=#DC3545;strokeColor=#B02A37;fontColor=#FFFFFF;',
    'la': 'fillColor=#198754;strokeColor=#146C43;fontColor=#FFFFFF;',
    'lam': 'fillColor=#0DCAF0;strokeColor=#0AA2C0;fontColor=#222222;',
}
MAU_NHAN = {
    'Đang học': '#198754', 'Bảo lưu': '#B58100', 'Đã tốt nghiệp': '#0A7EA4',
    'Đang nhập': '#6C757D', 'Chờ duyệt': '#B58100', 'Đã công bố': '#198754',
    'Đạt': '#198754', 'Không đạt': '#DC3545', 'Cấm thi': '#DC3545',
}


def chu_html(s):
    return html.escape(s, quote=False).replace('\n', '<br>')


class Trang:
    def __init__(self, ten):
        self.ten, self.o, self.n, self.mui = ten, [], 1, []

    def hop(self, x, y, w, h, chu='', kieu=S_O):
        self.n += 1
        i = 'g%d' % self.n
        self.o.append('<mxCell id="%s" value="%s" style="%s" vertex="1" parent="1"><mxGeometry x="%g" y="%g" '
                      'width="%g" height="%g" as="geometry"/></mxCell>'
                      % (i, html.escape(chu_html(chu), quote=True), kieu, x, y, w, h))
        return (x, y, w, h)

    def chu(self, x, y, w, h, s, co=12, dam=False, mau='#222222', canh='left', nghieng=False):
        kieu = (S_CHU + 'fontSize=%d;fontColor=%s;align=%s;fontStyle=%d;'
                % (co, mau, canh, (1 if dam else 0) | (2 if nghieng else 0)))
        return self.hop(x, y, w, h, s, kieu)

    def nut(self, x, y, w, h, s, mau=None, co=12):
        return self.hop(x, y, w, h, s, S_NUT + (MAU_NUT[mau] if mau else '') + 'fontSize=%d;' % co)

    def nhap(self, x, y, w, nhan=None, goi_y='', chon=False, h=28, chi_doc=False):
        """Nhãn phía trên, ô nhập phía dưới. chon=True: ô chọn (có dấu ▾)."""
        if nhan is not None:
            self.chu(x, y, w, 18, nhan, 12)
            y += 20
        kieu = S_NHAP + ('fillColor=#E9ECEF;' if chi_doc else '')
        o = self.hop(x, y, w, h, goi_y, kieu)
        if chon:
            self.chu(x + w - 22, y, 18, h, '▾', 13, mau='#555555', canh='center')
        return o

    def the_nhan(self, x, y, w, s, h=20):
        mau = MAU_NHAN.get(s, '#555555')
        return self.hop(x, y, w, h, s, 'rounded=1;arcSize=40;whiteSpace=wrap;html=1;fillColor=%s;strokeColor=none;'
                        'fontColor=#FFFFFF;fontSize=11;fontStyle=1;' % mau + F)

    def bang(self, x, y, w, cot, dong, h_dau=30, h_dong=34):
        """cot: [(tiêu đề, trọng số)]; ô của dòng: chuỗi, hoặc ('nhap', s), ('nut', [(ký hiệu, màu)]), ('nhan', s), ('chk', b)."""
        tong = sum(t for _, t in cot)
        rong = [w * t / tong for _, t in cot]
        xs = [x + sum(rong[:k]) for k in range(len(cot))]
        for k, (td, _) in enumerate(cot):
            self.hop(xs[k], y, rong[k], h_dau, td, S_O_DAU)
        vi_tri = []
        for r, d in enumerate(dong):
            yy = y + h_dau + r * h_dong
            hang = []
            for k, c in enumerate(d):
                if isinstance(c, str):
                    canh = 'left;spacingLeft=6' if rong[k] > 110 else 'center'
                    self.hop(xs[k], yy, rong[k], h_dong, c, S_O + 'align=%s;' % canh)
                    hang.append(None)
                    continue
                self.hop(xs[k], yy, rong[k], h_dong, '', S_O)
                loai = c[0]
                if loai == 'nhap':
                    bw = min(rong[k] - 10, 52)
                    self.hop(xs[k] + (rong[k] - bw) / 2, yy + 5, bw, h_dong - 10, c[1], S_NHAP + 'align=center;spacingLeft=0;fontColor=#222222;')
                elif loai == 'nhan':
                    bw = min(rong[k] - 12, 86)
                    self.the_nhan(xs[k] + (rong[k] - bw) / 2, yy + 7, bw, c[1])
                elif loai == 'chk':
                    self.chu(xs[k], yy, rong[k], h_dong, '☑' if c[1] else '☐', 16, canh='center')
                elif loai == 'nut':
                    n = len(c[1])
                    bx = xs[k] + (rong[k] - (n * 26 + (n - 1) * 6)) / 2
                    o = []
                    for ky, mau in c[1]:
                        o.append(self.nut(bx, yy + 6, 26, h_dong - 12, ky, mau, 12))
                        bx += 32
                    hang.append(o)
                    continue
                hang.append(None)
            vi_tri.append(hang)
        return y + h_dau + len(dong) * h_dong, vi_tri

    def khung(self, w, h):
        """Khung ngoài cùng, đặt xuống dưới mọi hình khác (vẽ sau khi đã biết chiều cao)."""
        self.hop(0, 0, w, h, '', S_KHUNG)
        self.o.insert(0, self.o.pop())

    def form(self, x, y, w, h, tieu_de, dong_x=True):
        """h = 0: chưa biết chiều cao, đặt sau bằng dat_cao_form."""
        self._form_i = len(self.o)
        f = self.hop(x, y, w, h or 1, '', S_FORM)
        self.chu(x + 20, y + 12, w - 60, 28, tieu_de, 16, dam=True)
        if dong_x:
            self.chu(x + w - 36, y + 12, 22, 28, '✕', 14, mau='#666666', canh='center')
        self.hop(x + 1, y + 48, w - 2, 1, '', 'line;strokeColor=#CCCCCC;html=1;')
        return f

    def dat_cao_form(self, h):
        i = self._form_i
        self.o[i] = re.sub(r'height="[^"]*"', 'height="%g"' % h, self.o[i])

    def the_so(self, x, y, w, nhan, so, mau='#0D6EFD'):
        self.hop(x, y, w, 64, '', S_THE)
        self.chu(x + 12, y + 6, w - 20, 20, nhan, 12, mau='#666666')
        self.chu(x + 12, y + 28, w - 20, 28, so, 20, dam=True, mau=mau)

    def mui_ten(self, x1, y1, x2, y2, nhan='', diem=(), vi_tri_nhan=None):
        self.n += 1
        pts = ''.join('<mxPoint x="%g" y="%g"/>' % p for p in diem)
        nh = ''
        if vi_tri_nhan is not None:
            nh = '<mxPoint x="%g" y="0" as="offset"/>' % 0
        self.mui.append('<mxCell id="g%d" value="%s" style="%s" edge="1" parent="1"><mxGeometry %s relative="1" '
                        'as="geometry"><mxPoint x="%g" y="%g" as="sourcePoint"/><mxPoint x="%g" y="%g" as="targetPoint"/>'
                        '%s</mxGeometry></mxCell>'
                        % (self.n, html.escape(nhan, quote=True), S_MUI_TEN,
                           'x="%g"' % vi_tri_nhan if vi_tri_nhan is not None else '',
                           x1, y1, x2, y2, '<Array as="points">%s</Array>' % pts if pts else ''))

    def xml(self, so):
        return ('<diagram id="gd%s" name="%s"><mxGraphModel dx="1400" dy="1000" grid="0" gridSize="10" guides="1" '
                'tooltips="1" connect="1" arrows="1" fold="1" page="0" pageScale="1" math="0" shadow="0"><root>'
                '<mxCell id="0"/><mxCell id="1" parent="0"/>%s%s</root></mxGraphModel></diagram>'
                % (so, html.escape(self.ten, quote=True), ''.join(self.o), ''.join(self.mui)))


def giua(o):
    x, y, w, h = o
    return x + w / 2, y + h / 2


def thanh_dt(t, x, y, w, ten_muc='mục'):
    """Thanh của DataTables: số dòng mỗi trang và ô tìm kiếm."""
    t.chu(x, y, 60, 28, 'Hiển thị', 12)
    t.nhap(x + 58, y, 60, goi_y='10', chon=True)
    t.chu(x + 124, y, 160, 28, ten_muc, 12)
    t.chu(x + w - 290, y, 70, 28, 'Tìm kiếm:', 12)
    return t.nhap(x + w - 215, y, 215, goi_y='')


def phan_trang(t, x, y, het, s):
    """Dòng 'Đang xem…' bên trái, các nút phân trang kết thúc tại hoành độ het."""
    t.chu(x, y, 400, 26, s, 11, mau='#666666')
    bx = het - 198
    for c in ['Trước', '1', '2', '3', 'Sau']:
        bw = 46 if len(c) > 1 else 30
        t.nut(bx, y, bw, 26, c, 'xanh' if c == '1' else None, 11)
        bx += bw + 4


def hop_xac_nhan(t, x, y, cau, w=260):
    t.hop(x, y, w, 120, '', S_FORM)
    t.chu(x + 14, y + 10, w - 28, 50, cau, 12)
    t.nut(x + w - 160, y + 74, 66, 28, 'Hủy', 'xam')
    t.nut(x + w - 84, y + 74, 66, 28, 'Xóa', 'do')
    return (x, y, w, 120)


# Bố cục chung của các màn hình danh sách: nội dung từ x = 20 tới R, lề phải (tới W) dành cho mũi tên "Thêm".
W, R = 1100, 1020
LE = W - 40


def dau_trang(t, tieu_de, nut_phu, ten_them, rong_them, y=20):
    """Tiêu đề bên trái, các nút bên phải; nút thêm sát mép R. Trả về hình chữ nhật của nút thêm."""
    t.chu(20, y - 2, 440, 34, tieu_de, 20, dam=True)
    x = R - rong_them
    nt = t.nut(x, y, rong_them, 32, ten_them)
    for s, w in reversed(nut_phu):
        x -= 10 + w
        t.nut(x, y, w, 32, s)
    return nt


def mui_ten_them(t, nut, dich, nhan):
    """Từ mép phải nút thêm, chạy dọc lề phải rồi rẽ trái vào mép phải form."""
    x0, y0 = nut[0] + nut[2], nut[1] + nut[3] / 2
    t.mui_ten(x0, y0, dich[0], dich[1], nhan, diem=[(LE, y0), (LE, dich[1])])


def mui_ten_sua_xoa(t, sua, xoa, fy, dich_sua_x, xn):
    """Hai mũi tên đi từ dòng cuối của bảng xuống: Sửa vào form, Xóa vào hộp xác nhận."""
    xs = sua[0] + sua[2] / 2
    t.mui_ten(xs, sua[1] + sua[3], dich_sua_x, fy, 'Sửa', diem=[(xs, fy - 35), (dich_sua_x, fy - 35)])
    xx = xoa[0] + xoa[2] / 2
    t.mui_ten(xx, xoa[1] + xoa[3], xx, xn[1], 'Xóa')


def phan_duoi(t, y2, vt, chu_pt, ve_form, cau_xoa, nut_them, nhan_them, chu_thich=None):
    """Phân trang, form (bên trái) và hộp xác nhận xóa (bên phải) nằm dưới bảng, cùng ba mũi tên. Trả về chiều cao khung."""
    thao_tac = vt[-1][-1]
    py = y2 + 10
    phan_trang(t, 20, py, thao_tac[0][0] - 30, chu_pt)
    if chu_thich:
        t.chu(20, py + 30, 640, 20, chu_thich, 11, mau='#E00000', nghieng=True)
    fy = py + 26 + 70
    fx, fw, fh = ve_form(fy)
    xn = hop_xac_nhan(t, R - 260, fy, cau_xoa)
    mui_ten_them(t, nut_them, (fx + fw, xn[1] + xn[3] + 40), nhan_them)
    mui_ten_sua_xoa(t, thao_tac[-2], thao_tac[-1], fy, fx + fw - 60, xn)
    return fy + fh + 30


def nut_form(t, fx, fy, fw, y, ten_luu='Lưu dữ liệu', huy=True):
    """Hàng nút cuối form; trả về chiều cao form."""
    t.nut(fx + fw - 140, y, 120, 34, ten_luu, 'xanh')
    if huy:
        t.nut(fx + fw - 250, y, 100, 34, 'Hủy', 'xam')
    fh = y + 34 + 16 - fy
    t.dat_cao_form(fh)
    return fh


def the_thong_bao(t, x, y, w, h, s, nen, vien, mau, co=11):
    return t.hop(x, y, w, h, s, 'rounded=1;arcSize=8;whiteSpace=wrap;html=1;fillColor=%s;strokeColor=%s;fontColor=%s;'
                 'fontSize=%d;align=left;spacingLeft=8;' % (nen, vien, mau, co) + F)


# =====================================================================================
def man_dang_nhap():
    t = Trang('01 Man hinh Dang nhap')
    t.hop(0, 0, 760, 520, '', S_KHUNG)
    t.chu(0, 22, 760, 36, 'ĐẠI HỌC SOVIA', 22, dam=True, canh='center')
    cx, cy, cw = 200, 78, 360
    t.hop(cx, cy, cw, 410, '', S_FORM + 'arcSize=3;')
    t.chu(cx, cy + 22, cw, 30, 'ĐĂNG NHẬP', 20, dam=True, canh='center')
    t.chu(cx, cy + 54, cw, 20, 'Hệ thống quản lý đào tạo', 12, mau='#777777', canh='center')
    t.hop(cx + 30, cy + 88, cw - 60, 40, '⚠ Tên đăng nhập hoặc mật khẩu không đúng.',
          'rounded=1;arcSize=10;whiteSpace=wrap;html=1;fillColor=#F8D7DA;strokeColor=#E4A0A7;fontColor=#842029;'
          'fontSize=12;align=left;spacingLeft=10;dashed=1;' + F)
    t.nhap(cx + 30, cy + 146, cw - 60, 'Tên đăng nhập', 'Nhập tên đăng nhập', h=38)
    t.nhap(cx + 30, cy + 214, cw - 60, 'Mật khẩu', '••••••••', h=38)
    t.hop(cx + 30, cy + 300, cw - 60, 46, 'ĐĂNG NHẬP', S_NUT + 'strokeColor=#333333;strokeWidth=2;fontStyle=1;fontSize=14;')
    t.chu(596, 150, 150, 56, 'Chỉ hiện khi đăng nhập sai hoặc tài khoản bị khóa', 11, mau='#E00000', nghieng=True)
    t.mui_ten(590, 178, cx + cw - 30, cy + 108)
    return t


def man_sinh_vien():
    t = Trang('02 Man hinh Quan li sinh vien')
    nut_them = dau_trang(t, 'DANH SÁCH SINH VIÊN', [('Nhập từ Excel', 120), ('Xuất Excel', 110)], 'Thêm sinh viên', 150)
    for k, (nh, so, mau) in enumerate([('Tổng sinh viên', '120', '#0D6EFD'), ('Đang học', '98', '#198754'),
                                       ('Đã tốt nghiệp', '10', '#0A7EA4'), ('Bảo lưu', '7', '#B58100'),
                                       ('Đình chỉ', '5', '#DC3545')]):
        t.the_so(20 + k * 203, 68, 188, nh, so, mau)
    for k, (nh, gy) in enumerate([('Lọc theo Khóa', '-- Tất cả khóa --'), ('Lọc theo Ngành', '-- Tất cả ngành --'),
                                  ('Lọc theo Trạng thái', '-- Tất cả trạng thái --')]):
        t.nhap(20 + k * 345, 150, 310, nh, gy, chon=True)
    thanh_dt(t, 20, 214, R - 20, 'sinh viên')
    cot = [('Ảnh', 6), ('Mã SV', 10), ('Họ và tên', 18), ('Khóa', 6), ('Lớp', 10), ('Ngành học', 20), ('Trạng thái', 12), ('Thao tác', 11)]
    nut = ('nut', [('✎', 'vang'), ('✖', 'do')])
    y2, vt = t.bang(20, 256, R - 20, cot, [
        ['[Ảnh]', 'SV17001', 'Nguyễn Văn An', 'K17', 'CNTT01', 'Công nghệ thông tin', ('nhan', 'Đang học'), nut],
        ['[Ảnh]', 'SV17002', 'Lê Thị Bình', 'K17', 'CNTT01', 'Công nghệ thông tin', ('nhan', 'Đang học'), nut],
        ['[Ảnh]', 'SV16015', 'Phạm Minh Cường', 'K16', 'KT02', 'Kế toán', ('nhan', 'Bảo lưu'), nut],
    ])

    def form(fy):
        fx, fw = 20, 600
        t.form(fx, fy, fw, 0, 'Thông tin sinh viên')
        c1, c2, cw = fx + 24, fx + 312, 264
        yy = fy + 62
        t.nhap(c1, yy, cw, 'Khóa nhập học (VD: K17)', 'Nhập khóa để sinh mã...')
        t.nhap(c2, yy, cw, 'Mã sinh viên (tự sinh khi lưu)', 'SV17003', chi_doc=True)
        yy += 60
        t.nhap(c1, yy, cw, 'Họ và tên', '')
        t.nhap(c2, yy, cw, 'Giới tính', 'Nam', chon=True)
        yy += 60
        t.nhap(c1, yy, cw, 'Ngày sinh', 'dd/mm/yyyy')
        t.nhap(c2, yy, cw, 'Số điện thoại', '')
        yy += 60
        t.nhap(c1, yy, cw, 'Email', '')
        t.nhap(c2, yy, cw, 'Ngành học', '')
        yy += 60
        t.nhap(c1, yy, cw, 'Lớp hành chính', '-- Chưa xếp lớp --', chon=True)
        t.nhap(c2, yy, cw, 'Trạng thái học tập', 'Đang học', chon=True)
        yy += 62
        the_thong_bao(t, c1, yy, fw - 48, 42, 'Sinh viên mới được cấp tài khoản đăng nhập: tên đăng nhập và mật khẩu ban '
                      'đầu đều là mã sinh viên (bắt buộc đổi mật khẩu ở lần đăng nhập đầu).', '#E7F1FF', '#B6D4FE', '#084298')
        yy += 52
        t.chu(c1, yy, 200, 18, 'Ảnh đại diện', 12)
        t.nut(c1, yy + 22, 90, 28, 'Chọn tệp')
        t.chu(c1 + 98, yy + 22, 420, 28, 'Chưa có tệp nào được chọn (JPG, PNG, WEBP, tối đa 2 MB)', 11, mau='#666666')
        fh = nut_form(t, fx, fy, fw, yy + 66)
        return fx, fw, fh

    H = phan_duoi(t, y2, vt, 'Đang xem 1 đến 3 trong tổng số 120 sinh viên', form,
                  'Xác nhận xóa sinh viên SV16015 và tài khoản đăng nhập của sinh viên này?', nut_them, 'Thêm')
    t.khung(W, H)
    return t


def man_mon_hoc():
    t = Trang('03 Man hinh Quan li mon hoc')
    nut_them = dau_trang(t, 'DANH SÁCH MÔN HỌC', [('Nhập từ Excel', 120), ('Xuất Excel', 110)], 'Thêm môn học', 150)
    thanh_dt(t, 20, 74, R - 20, 'môn học')
    cot = [('Mã MH', 8), ('Tên môn học', 20), ('Khoa quản lý', 18), ('Số TC', 6), ('Tỷ lệ TX1 (%)', 10),
           ('Tỷ lệ TX2 (%)', 10), ('Tỷ lệ Thi (%)', 10), ('Thao tác', 10)]
    nut = ('nut', [('✎', 'vang'), ('✖', 'do')])
    y2, vt = t.bang(20, 116, R - 20, cot, [
        ['MH001', 'Lập trình Web', 'Công nghệ thông tin', '3', '10', '20', '70', nut],
        ['MH002', 'Cơ sở dữ liệu', 'Công nghệ thông tin', '3', '10', '20', '70', nut],
        ['MH003', 'Nguyên lý kế toán', 'Kinh tế', '2', '20', '20', '60', nut],
    ])

    def form(fy):
        fx, fw = 20, 560
        t.form(fx, fy, fw, 0, 'Thêm môn học')
        c1, c2, cw = fx + 24, fx + 292, 244
        yy = fy + 62
        t.nhap(c1, yy, cw, 'Mã môn học (tự sinh)', 'MH025', chi_doc=True)
        t.nhap(c2, yy, cw, 'Tên môn học', '')
        yy += 62
        t.nhap(c1, yy, cw, 'Số tín chỉ', '3')
        t.nhap(c2, yy, cw, 'Khoa quản lý môn', '-- Chưa phân khoa --', chon=True)
        yy += 62
        bw = (fw - 48 - 2 * 18) / 3
        for k, nh in enumerate(['Tỷ lệ TX1 (%)', 'Tỷ lệ TX2 (%)', 'Tỷ lệ Thi (%)']):
            t.nhap(c1 + k * (bw + 18), yy, bw, nh, ['10', '20', '70'][k])
        t.chu(c1, yy + 54, fw - 48, 20, 'Tổng ba tỷ lệ phải bằng 100.', 11, mau='#666666', nghieng=True)
        fh = nut_form(t, fx, fy, fw, yy + 90, 'Lưu')
        return fx, fw, fh

    H = phan_duoi(t, y2, vt, 'Đang xem 1 đến 3 trong tổng số 24 môn học', form, 'Xác nhận xóa môn học MH003?',
                  nut_them, 'Thêm')
    t.khung(W, H)
    return t


def man_giang_vien():
    t = Trang('04 Man hinh Quan li giang vien')
    nut_them = dau_trang(t, 'DANH SÁCH GIẢNG VIÊN', [('Xuất Excel', 110)], 'Thêm giảng viên', 160)
    t.nhap(20, 70, 310, 'Lọc theo Học hàm', '-- Tất cả học hàm --', chon=True)
    t.nhap(365, 70, 310, 'Lọc theo Học vị', '-- Tất cả học vị --', chon=True)
    thanh_dt(t, 20, 134, R - 20, 'giảng viên')
    cot = [('Ảnh', 6), ('Mã GV', 9), ('Họ và tên', 18), ('Email', 20), ('Chuyên ngành', 18), ('Khoa', 16), ('Thao tác', 10)]
    nut = ('nut', [('✎', 'vang'), ('✖', 'do')])
    y2, vt = t.bang(20, 176, R - 20, cot, [
        ['[Ảnh]', 'GV001', 'Trần Thị Hoa', 'hoatt@sovia.edu.vn', 'Kỹ thuật phần mềm', 'Công nghệ thông tin', nut],
        ['[Ảnh]', 'GV002', 'Nguyễn Văn Nam', 'namnv@sovia.edu.vn', 'Hệ thống thông tin', 'Công nghệ thông tin', nut],
        ['[Ảnh]', 'GV010', 'Lê Thu Trang', 'tranglt@sovia.edu.vn', 'Kế toán doanh nghiệp', 'Kinh tế', nut],
    ])

    def form(fy):
        fx, fw = 20, 600
        t.form(fx, fy, fw, 0, 'Thông tin giảng viên')
        c1, c2, cw = fx + 24, fx + 312, 264
        yy = fy + 62
        t.nhap(c1, yy, cw, 'Mã giảng viên (tự sinh)', 'GV019', chi_doc=True)
        t.nhap(c2, yy, cw, 'Mật khẩu (Tài khoản)', 'Bắt buộc, tối thiểu 6 ký tự')
        yy += 60
        t.nhap(c1, yy, cw, 'Họ và tên', '')
        t.nhap(c2, yy, cw, 'Giới tính', 'Nam', chon=True)
        yy += 60
        t.nhap(c1, yy, cw, 'Ngày sinh', 'dd/mm/yyyy')
        t.nhap(c2, yy, cw, 'Số điện thoại', '')
        yy += 60
        t.nhap(c1, yy, cw, 'Email', '')
        t.nhap(c2, yy, cw, 'Chuyên ngành', '')
        yy += 60
        t.nhap(c1, yy, cw, 'Học hàm', '-- Không có --', chon=True)
        t.nhap(c2, yy, cw, 'Học vị', 'Thạc sĩ', chon=True)
        yy += 60
        t.nhap(c1, yy, cw, 'Khoa', '-- Chưa thuộc khoa --', chon=True)
        t.chu(c2, yy, 200, 18, 'Ảnh đại diện', 12)
        t.nut(c2, yy + 20, 90, 28, 'Chọn tệp')
        t.chu(c2 + 98, yy + 20, 170, 28, 'Chưa có tệp nào', 11, mau='#666666')
        fh = nut_form(t, fx, fy, fw, yy + 68)
        return fx, fw, fh

    H = phan_duoi(t, y2, vt, 'Đang xem 1 đến 3 trong tổng số 18 giảng viên', form,
                  'Xác nhận xóa giảng viên GV010 và tài khoản đăng nhập của giảng viên này?', nut_them, 'Thêm')
    t.khung(W, H)
    return t


def man_lop_hp():
    t = Trang('05 Man hinh Quan li lop hoc phan')
    the_thong_bao(t, 20, 16, R - 20, 40, '⏰ Có 2 lớp đã quá hạn nộp điểm nhưng giảng viên chưa gửi bảng điểm đi duyệt.',
                  '#FFF3CD', '#FFE69C', '#664D03', 12)
    t.nut(R - 240, 22, 226, 28, 'Xem các bảng điểm đang nhập', None, 11)
    nut_tao = dau_trang(t, 'DANH SÁCH LỚP HỌC PHẦN', [], 'Tạo lớp học phần', 170, y=72)
    for k, (nh, gy) in enumerate([('Năm học', '-- Tất cả năm --'), ('Học kỳ', '-- Tất cả kỳ --'), ('Thứ', '-- Tất cả ngày --')]):
        t.nhap(20 + k * 345, 118, 310, nh, gy, chon=True)
    thanh_dt(t, 20, 182, R - 20, 'lớp học phần')
    cot = [('Mã Lớp HP', 11), ('Tên môn học', 15), ('Giảng viên', 15), ('Kỳ/Năm học', 12), ('Thứ', 6), ('Buổi', 7),
           ('Sĩ số', 7), ('Bảng điểm', 11), ('Thao tác', 13)]
    nut = ('nut', [('☰', 'lam'), ('✎', 'vang'), ('✖', 'do')])
    y2, vt = t.bang(20, 224, R - 20, cot, [
        ['LHP2026001', 'Lập trình Web', 'Trần Thị Hoa', '1 (2026-2027)', '3', 'Sáng', '32/40', ('nhan', 'Đang nhập'), nut],
        ['LHP2026002', 'Cơ sở dữ liệu', 'Nguyễn Văn Nam', '1 (2026-2027)', '5', 'Chiều', '40/40', ('nhan', 'Chờ duyệt'), nut],
        ['LHP2025014', 'Nguyên lý kế toán', 'Chưa phân công', '2 (2025-2026)', '2', 'Sáng', '25/45', ('nhan', 'Đã công bố'), nut],
    ])

    def form(fy):
        fx, fw = 20, 600
        t.form(fx, fy, fw, 0, 'Thông tin lớp học phần')
        c1, c2, cw = fx + 24, fx + 312, 264
        yy = fy + 62
        t.nhap(c1, yy, cw, 'Mã lớp học phần (tự sinh)', 'LHP2026037', chi_doc=True)
        t.nhap(c2, yy, cw, 'Môn học', 'Lập trình Web', chon=True)
        yy += 62
        t.nhap(c1, yy, fw - 48, 'Giảng viên phụ trách', '-- Chưa phân công (Trưởng khoa phân công sau) --', chon=True)
        yy += 62
        t.nhap(c1, yy, cw, 'Năm học', '2026-2027', chon=True)
        t.nhap(c2, yy, cw, 'Học kỳ', '1', chon=True)
        yy += 62
        t.nhap(c1, yy, cw, 'Thứ', '3', chon=True)
        t.nhap(c2, yy, cw, 'Buổi học', 'Sáng', chon=True)
        yy += 62
        t.nhap(c1, yy, cw, 'Sĩ số tối đa', '40')
        t.nhap(c2, yy, cw, 'Số buổi học', 'Theo số tín chỉ')
        fh = nut_form(t, fx, fy, fw, yy + 68, huy=False)
        return fx, fw, fh

    H = phan_duoi(t, y2, vt, 'Đang xem 1 đến 3 trong tổng số 36 lớp học phần', form,
                  'Xác nhận xóa lớp học phần LHP2025014? Lớp đã có sinh viên thì không xóa được.', nut_tao, 'Tạo lớp',
                  chu_thich='Nút ☰ mở màn hình danh sách sinh viên của lớp (Hình 3.47).')
    t.khung(W, H)
    return t


def man_sv_lop_hp():
    t = Trang('06 Man hinh Quan li sinh vien trong lop hoc phan')
    t.nut(20, 16, 100, 30, 'Quay lại')
    t.chu(20, 56, 700, 30, 'LỚP: LẬP TRÌNH WEB (LHP2026001)', 18, dam=True)
    t.chu(20, 86, 880, 40, 'Giảng viên: Trần Thị Hoa | Kỳ: 1 | Năm: 2026-2027 | Thứ: 3 | Buổi: Sáng | Tỷ lệ điểm: TX1 10%, '
          'TX2 20%, Thi 70% | Số buổi học: 15 (cấm thi khi vắng quá 3 buổi) | Bảng điểm:', 11, mau='#555555')
    t.the_nhan(R - 100, 96, 84, 'Đang nhập')
    the_thong_bao(t, 20, 134, R - 20, 40, 'ⓘ Nhập đủ điểm và số buổi vắng cho cả lớp, sau đó gửi bảng điểm cho Trưởng khoa duyệt.',
                  '#E7F1FF', '#B6D4FE', '#084298', 12)
    t.nut(R - 200, 140, 186, 28, 'Kiểm tra và gửi duyệt', 'xanh', 11)
    for k, (nh, so, mau) in enumerate([('Sĩ số', '32 / 40', '#0D6EFD'), ('Điểm TB (30 SV đã có điểm)', '6.8', '#198754'),
                                       ('Tỷ lệ đạt (tổng kết ≥ 4.0)', '90%', '#B58100')]):
        t.the_so(20 + k * 345, 188, 310, nh, so, mau)
    x = R - 122
    nut_them = t.nut(x, 270, 122, 32, 'Thêm sinh viên')
    for s, w in [('Nhập điểm từ Excel', 150), ('DS không đạt (Excel)', 150), ('Xuất Excel', 104)]:
        x -= 8 + w
        t.nut(x, 270, w, 32, s)
    cot = [('Mã SV', 10), ('Họ và tên', 18), ('Vắng', 7), ('TX1', 8), ('TX2', 8), ('Thi', 8), ('Tổng kết', 9),
           ('Điểm chữ', 8), ('Kết quả', 11), ('Thao tác', 10)]
    nut = ('nut', [('✔', 'la'), ('✖', 'do')])
    n = lambda s: ('nhap', s)
    y2, vt = t.bang(20, 316, R - 20, cot, [
        ['SV17001', 'Nguyễn Văn An', n('0'), n('8.0'), n('7.5'), n('8.0'), '7.9', 'B', ('nhan', 'Đạt'), nut],
        ['SV17002', 'Lê Thị Bình', n('1'), n('6.0'), n('7.0'), n('5.5'), '5.9', 'C', ('nhan', 'Đạt'), nut],
        ['SV17005', 'Phạm Văn Cường', n('4'), n('5.0'), n('4.0'), n('0'), '0.9', 'F', ('nhan', 'Cấm thi'), nut],
    ], h_dong=38)
    t.chu(20, y2 + 8, 700, 20, 'Nút ✔ lưu điểm của từng sinh viên, nút ✖ xóa sinh viên khỏi lớp.', 11,
          mau='#E00000', nghieng=True)
    fy = y2 + 56
    fx, fw = 20, 600
    t.form(fx, fy, fw, 0, 'Thêm sinh viên vào lớp (còn 8 chỗ trống)')
    t.nhap(fx + 24, fy + 64, fw - 48, None, 'Nhập mã hoặc tên sinh viên để tìm kiếm nhanh...', h=32)
    cot2 = [('☐', 5), ('Mã SV', 12), ('Họ tên', 22), ('Khóa', 7), ('Ngành học', 22)]
    yb, _ = t.bang(fx + 24, fy + 110, fw - 48, cot2, [
        [('chk', True), 'SV17003', 'Hoàng Văn Dũng', 'K17', 'Công nghệ thông tin'],
        [('chk', True), 'SV17004', 'Đỗ Thị Hạnh', 'K17', 'Công nghệ thông tin'],
        [('chk', False), 'SV17008', 'Vũ Minh Khoa', 'K17', 'Công nghệ thông tin'],
        [('chk', False), 'SV18002', 'Bùi Thanh Lan', 'K18', 'Công nghệ thông tin'],
    ], h_dong=32)
    fh = nut_form(t, fx, fy, fw, yb + 20, 'Thêm đã chọn')
    ex = (R - 300, fy, 300, 150)
    t.hop(*ex, '', S_FORM)
    t.chu(ex[0] + 14, ex[1] + 10, 272, 24, 'Nhập điểm từ Excel', 13, dam=True)
    t.chu(ex[0] + 14, ex[1] + 36, 272, 40, 'Chọn tệp Excel (.xlsx) có các cột: Mã SV, Vắng, TX1, TX2, Thi', 11, mau='#555555')
    t.nut(ex[0] + 14, ex[1] + 90, 90, 28, 'Chọn tệp')
    t.chu(ex[0] + 112, ex[1] + 90, 180, 28, 'diem_LHP2026001.xlsx', 11, mau='#666666')
    t.chu(ex[0], ex[1] + ex[3] + 6, ex[2], 36, 'Hộp này mở ra khi bấm nút Nhập điểm từ Excel.', 11,
          mau='#E00000', nghieng=True)
    mui_ten_them(t, nut_them, (fx + fw, ex[1] + ex[3] + 80), 'Thêm')
    t.khung(W, fy + fh + 30)
    return t


TRANG = [man_dang_nhap, man_sinh_vien, man_mon_hoc, man_giang_vien, man_lop_hp, man_sv_lop_hp]


def main():
    ds = [f() for f in TRANG]
    open(FILE_GD, 'w', encoding='utf-8').write(
        '<mxfile host="ve_giao_dien.py">%s</mxfile>' % ''.join(t.xml('%02d' % (k + 1)) for k, t in enumerate(ds)))
    print('Đã ghi', FILE_GD, '-', len(ds), 'trang')
    if '--khong-anh' not in sys.argv:
        import xuat_anh
        xuat_anh.FILE_DRAWIO = FILE_GD
        xuat_anh.THU_MUC_ANH = THU_MUC_ANH
        sys.argv = [sys.argv[0]] + [x for x in sys.argv[1:] if x.isdigit()]
        xuat_anh.main()


if __name__ == '__main__':
    main()
