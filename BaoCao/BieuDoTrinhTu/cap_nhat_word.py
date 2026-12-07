# Cập nhật bản sao file Word theo DO_AN_Bao_Cao.md. Luôn đọc từ file Word gốc (không ghi vào nó).
import re, html, copy, unicodedata, sys, os
import docx
from docx.oxml.ns import qn
from docx.text.paragraph import Paragraph
from docx.shared import Emu
from lxml import etree
from PIL import Image

# Thư mục BaoCao (thư mục cha của BieuDoTrinhTu).
GOC_MD = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
GOC = os.path.join(GOC_MD, 'ĐỒ ÁN Báo Cáo.docx')
RA = os.path.join(GOC_MD, 'ĐỒ ÁN Báo Cáo - cập nhật.docx')
MD = os.path.join(GOC_MD, 'DO_AN_Bao_Cao.md')
W = 'http://schemas.openxmlformats.org/wordprocessingml/2006/main'
NS = 'xmlns:w="%s"' % W
N = lambda s: unicodedata.normalize('NFC', s)

d = docx.Document(GOC)
body = d.element.body
els = list(body.iterchildren())
md = [N(l) for l in open(MD, encoding='utf-8').read().split('\n')]

CW = 8787                     # bề rộng vùng chữ (dxa): A4 21 cm, lề trái 3,5 cm, lề phải 2 cm
MAXW, MAXH = 5580000, 7600000  # EMU: ảnh rộng tối đa 15,5 cm, cao tối đa ~21 cm


from docx.oxml import parse_xml


def X(s):
    return parse_xml('<root %s>%s</root>' % (NS, s))[0]


def txt(el):
    return N(''.join(t.text or '' for t in el.iter(qn('w:t'))))


# ---------------- chữ trong dòng: **đậm**, <b>, <i>, <br> ----------------
def tach_chu(s):
    s = re.sub(r'\*\*(.+?)\*\*', r'<b>\1</b>', s)
    parts = re.split(r'(<b>|</b>|<i>|</i>|<br\s*/?>)', s)
    b = i = False
    out = []
    for p in parts:
        if p == '<b>': b = True
        elif p == '</b>': b = False
        elif p == '<i>': i = True
        elif p == '</i>': i = False
        elif re.match(r'<br', p or ''): out.append(('BR', b, i))
        elif p:
            p = html.unescape(re.sub(r'<[^>]+>', '', p))
            if p: out.append((p, b, i))
    return out


def cac_run(s, rpr_goc=''):
    xs = []
    for t, b, i in tach_chu(s):
        rpr = ('<w:b/><w:bCs/>' if b else '') + ('<w:i/><w:iCs/>' if i else '') + rpr_goc
        rpr = '<w:rPr>%s</w:rPr>' % rpr if rpr else ''
        if t == 'BR':
            xs.append('<w:r>%s<w:br/></w:r>' % rpr)
        else:
            xs.append('<w:r>%s<w:t xml:space="preserve">%s</w:t></w:r>' % (rpr, html.escape(t, quote=False)))
    return ''.join(xs)


PPR = {
    'h1': '<w:pPr><w:pStyle w:val="2"/><w:keepNext/><w:spacing w:before="240" w:after="120"/><w:jc w:val="both"/></w:pPr>',
    'h2': '<w:pPr><w:pStyle w:val="3"/><w:keepNext/><w:spacing w:before="240" w:after="120"/><w:ind w:firstLine="0"/></w:pPr>',
    'body': '<w:pPr><w:pStyle w:val="10"/><w:spacing w:before="120" w:after="120"/></w:pPr>',
    'bullet': '<w:pPr><w:pStyle w:val="10"/><w:numPr><w:ilvl w:val="0"/><w:numId w:val="%s"/></w:numPr>'
              '<w:spacing w:before="120" w:after="120"/></w:pPr>',
    'cap_fig': '<w:pPr><w:pStyle w:val="42"/><w:spacing w:before="60" w:after="240"/><w:ind w:firstLine="0"/></w:pPr>',
    'cap_tbl': '<w:pPr><w:pStyle w:val="54"/><w:keepNext/><w:spacing w:before="240" w:after="120"/><w:ind w:firstLine="0"/></w:pPr>',
    'img': '<w:pPr><w:keepNext/><w:spacing w:before="120" w:after="0" w:line="240" w:lineRule="auto"/>'
           '<w:ind w:firstLine="0"/><w:jc w:val="center"/></w:pPr>',
}
BULLET_ID = '7'


def doan(loai, s='', num=None):
    ppr = PPR[loai] % (num or BULLET_ID) if loai == 'bullet' else PPR[loai]
    return X('<w:p>%s%s</w:p>' % (ppr, cac_run(s)))


def ngat_trang():
    return X('<w:p><w:pPr><w:ind w:firstLine="0"/></w:pPr><w:r><w:br w:type="page"/></w:r></w:p>')


def anh(duong_dan):
    p = X('<w:p>%s</w:p>' % PPR['img'])
    w, h = Image.open(duong_dan).size
    ew, eh = MAXW, MAXW * h / w
    if eh > MAXH:
        eh, ew = MAXH, MAXH * w / h
    Paragraph(p, d._body).add_run().add_picture(duong_dan, width=Emu(int(ew)), height=Emu(int(eh)))
    return p


# ---------------- bảng ----------------
VIEN = ''.join('<w:%s w:val="single" w:sz="4" w:space="0" w:color="000000"/>' % k
               for k in ('top', 'left', 'bottom', 'right', 'insideH', 'insideV'))


def o_doan(s, giua=False):
    ppr = ('<w:pPr><w:pStyle w:val="53"/><w:spacing w:before="40" w:after="40" w:line="264" w:lineRule="auto"/>'
           '<w:ind w:left="0" w:firstLine="0"/><w:jc w:val="%s"/></w:pPr>' % ('center' if giua else 'left'))
    return '<w:p>%s%s</w:p>' % (ppr, cac_run(s, '<w:sz w:val="26"/><w:szCs w:val="26"/>'))


def bang(hang, rong, dau_lap=False, giu=1):
    """hang: list các hàng, mỗi hàng là list ô (chữ, colspan, rowspan, giữa). rong: bề rộng các cột lưới (dxa)."""
    nc = len(rong)
    xs = ['<w:tbl><w:tblPr><w:tblStyle w:val="9"/><w:tblW w:w="%d" w:type="dxa"/><w:jc w:val="center"/>'
          '<w:tblBorders>%s</w:tblBorders><w:tblLayout w:type="fixed"/><w:tblCellMar><w:top w:w="0" w:type="dxa"/>'
          '<w:left w:w="100" w:type="dxa"/><w:bottom w:w="0" w:type="dxa"/><w:right w:w="100" w:type="dxa"/>'
          '</w:tblCellMar><w:tblLook w:val="04A0"/></w:tblPr><w:tblGrid>%s</w:tblGrid>'
          % (sum(rong), VIEN, ''.join('<w:gridCol w:w="%d"/>' % r for r in rong))]
    noi = {}                                   # (hàng, cột) -> colspan của ô gộp dọc đang kéo xuống
    for r, ds in enumerate(hang):
        tr = ['<w:tr><w:trPr>%s</w:trPr>' % ('<w:tblHeader/>' if dau_lap and r == 0 else '<w:cantSplit/>')]
        c, k = 0, 0
        while c < nc:
            if (r, c) in noi:
                sp = noi[(r, c)]
                tr.append('<w:tc><w:tcPr><w:tcW w:w="%d" w:type="dxa"/>%s<w:vMerge/></w:tcPr>%s</w:tc>'
                          % (sum(rong[c:c + sp]), '<w:gridSpan w:val="%d"/>' % sp if sp > 1 else '', o_doan('')))
                c += sp
                continue
            if k >= len(ds):
                sp = nc - c
                tr.append('<w:tc><w:tcPr><w:tcW w:w="%d" w:type="dxa"/>%s</w:tcPr>%s</w:tc>'
                          % (sum(rong[c:]), '<w:gridSpan w:val="%d"/>' % sp if sp > 1 else '', o_doan('')))
                break
            chu, cs, rs, giua = ds[k]
            k += 1
            cs = min(cs, nc - c)
            for j in range(1, rs):
                noi[(r + j, c)] = cs
            tr.append('<w:tc><w:tcPr><w:tcW w:w="%d" w:type="dxa"/>%s%s<w:vAlign w:val="%s"/></w:tcPr>%s</w:tc>'
                      % (sum(rong[c:c + cs]), '<w:gridSpan w:val="%d"/>' % cs if cs > 1 else '',
                         '<w:vMerge w:val="restart"/>' if rs > 1 else '', 'top' if rs > 1 else 'center',
                         o_doan(chu, giua)))
            c += cs
        tr.append('</w:tr>')
        t = ''.join(tr)
        if r < giu:
            t = t.replace('<w:pPr><w:pStyle w:val="53"/>', '<w:pPr><w:pStyle w:val="53"/><w:keepNext/>')
        xs.append(t)
    xs.append('</w:tbl>')
    return X(''.join(xs))


def chia_rong(trong_so):
    t = sum(trong_so)
    r = [int(CW * w / t) for w in trong_so]
    r[-1] += CW - sum(r)
    return r


def bang_ong(dong):
    """Bảng markdown dạng | a | b |."""
    hang = [[c.strip() for c in l.strip().strip('|').split('|')] for l in dong if not re.match(r'^\|[\s:|-]+\|$', l.strip())]
    nc = len(hang[0])
    dau = [re.sub(r'\*\*', '', c) for c in hang[0]]
    if dau[:2] == ['Tên trường', 'Kiểu dữ liệu']:
        rong = [2400, 2500, 1000, 2887]
    else:
        co_dinh, ts = {}, {}
        for j in range(nc):
            col = [len(re.sub(r'\*\*|<[^>]+>', '', h[j])) for h in hang[1:] if j < len(h)]
            dai = max(col or [8])
            tu = max(len(w) for w in dau[j].split())
            if dai <= 16:
                co_dinh[j] = max(dai, tu) * 130 + 450
            else:
                ts[j] = max(len(dau[j]) * 0.9, min(dai, 60))
        con = CW - sum(co_dinh.values())
        tong = sum(ts.values())
        rong = [co_dinh[j] if j in co_dinh else int(con * ts[j] / tong) for j in range(nc)]
        rong[-1] += CW - sum(rong)
    ngan = [all(len(re.sub(r'\*\*|<[^>]+>', '', h[j])) <= 12 for h in hang[1:] if j < len(h)) for j in range(nc)]
    if dau[:2] == ['Tên trường', 'Kiểu dữ liệu']:
        ngan = [False, False, True, False]
    ds = []
    for r, h in enumerate(hang):
        ds.append([(('**%s**' % dau[j]) if r == 0 else h[j], 1, 1, r == 0 or ngan[j]) for j in range(min(nc, len(h)))])
    return bang(ds, rong, dau_lap=True)


def bang_html(khoi):
    s = '\n'.join(khoi)
    ds = []
    for tr in re.findall(r'<tr>(.*?)</tr>', s, re.S):
        hang = []
        for attrs, chu in re.findall(r'<td([^>]*)>(.*?)</td>', tr, re.S):
            cs = int((re.search(r'colspan="(\d+)"', attrs) or [0, 1])[1])
            rs = int((re.search(r'rowspan="(\d+)"', attrs) or [0, 1])[1])
            chu = chu.strip()
            giua = bool(re.fullmatch(r'#|\d+[a-z]?|UC\d+|<b>.*</b>', chu))
            hang.append((chu, cs, rs, giua))
        ds.append(hang)
    nc = sum(c[1] for c in ds[0])
    if nc == 8:
        rong = [1700, 640, 980, 980, 1122, 1122, 1122, 1121]
    else:
        rong = chia_rong([1] * nc)
    return bang(ds, rong, giu=4)


# ---------------- md -> phần tử Word ----------------
def chuyen(dong, ngat_truoc_h1=False):
    out, i, so_h1 = [], 0, 0
    while i < len(dong):
        l = dong[i].rstrip()
        s = l.strip()
        if not s or s == '---':
            i += 1
            continue
        if s.startswith('|'):
            j = i
            while j < len(dong) and dong[j].strip().startswith('|'):
                j += 1
            out.append(bang_ong(dong[i:j]))
            i = j
            continue
        if s.startswith('<table'):
            j = i
            while not dong[j].strip().startswith('</table'):
                j += 1
            out.append(bang_html(dong[i:j + 1]))
            i = j + 1
            continue
        m = re.match(r'^(#{2,4}) (.*)$', s)
        if m:
            if len(m.group(1)) == 2:
                if ngat_truoc_h1 and so_h1:
                    out.append(ngat_trang())
                so_h1 += 1
            out.append(doan('h1' if len(m.group(1)) == 2 else 'h2', m.group(2).replace('**', '')))
        elif s.startswith('!['):
            out.append(anh(os.path.join(GOC_MD, re.search(r'\]\((.*?)\)', s).group(1).replace('/', os.sep))))
        elif s.startswith('<p align="center"><b>'):
            out.append(doan('cap_tbl', re.sub(r'<[^>]+>', '', s)))
        elif s.startswith('<p align="center"><i>'):
            out.append(doan('cap_fig', re.sub(r'<[^>]+>', '', s)))
        elif s.startswith('- '):
            out.append(doan('bullet', s[2:]))
        elif s.startswith('#'):
            raise ValueError('Tiêu đề chương lọt vào vùng: ' + s)
        else:
            j = i + 1
            while j < len(dong) and dong[j].strip() and not re.match(r'^(#|\||<|- |!\[|---)', dong[j].strip()):
                s += ' ' + dong[j].strip()
                j += 1
            out.append(doan('body', s))
            i = j
            continue
        i += 1
    return out


def thay_vung(a, b, moi, giu_ngat=False):
    """Xóa els[a..b] (gồm cả hai đầu) và đặt các phần tử mới vào chỗ đó."""
    truoc = els[a]
    for e in moi:
        truoc.addprevious(e)
    for e in els[a:b + 1]:
        body.remove(e)
    if giu_ngat:
        moi[-1].addnext(ngat_trang())


def dat_chu(p, s):
    """Thay chữ của đoạn p, giữ định dạng đoạn."""
    for c in list(p):
        if c.tag != qn('w:pPr'):
            p.remove(c)
    for r in X('<w:p>%s</w:p>' % cac_run(s)):
        p.append(r)


def tim_md(tieu_de, bat_dau=0):
    for k in range(bat_dau, len(md)):
        if md[k].strip() == N(tieu_de):
            return k
    raise KeyError(tieu_de)


def tim_el(chu, kieu=None):
    for k, e in enumerate(els):
        if e.tag == qn('w:p') and txt(e).strip() == N(chu):
            return k
    raise KeyError(chu)


def co_ngat(e):
    return any(b.get(qn('w:type')) == 'page' for b in e.iter(qn('w:br')))


def sach(s):
    s = re.sub(r'<[^>]+>', '', s).replace('**', '')
    s = re.sub(r'^\s*(#+|-)\s+', '', s)
    return re.sub(r'\s+', ' ', s).strip()


nhat_ky = []

# ===== 1. MỞ ĐẦU và CHƯƠNG 1: chỉ sửa những đoạn đã đổi =====
m0, m1, m2 = tim_md('# MỞ ĐẦU'), tim_md('# CHƯƠNG 1: TỔNG QUAN VỀ DỰ ÁN XÂY DỰNG ỨNG DỤNG WEB QUẢN LÝ SINH VIÊN TRƯỜNG ĐẠI HỌC SOVIA'), tim_md('# CHƯƠNG 2: PHÂN TÍCH YÊU CẦU WEBSITE QUẢN LÍ SINH VIÊN CHO TRƯỜNG ĐẠI HỌC SOVIA')
e_md, e_c1, e_c2 = tim_el('MỞ ĐẦU'), tim_el('CHƯƠNG 1'), tim_el('CHƯƠNG 2')
doan_md = [l.strip() for l in md[m0:m2] if l.strip() and not l.strip().startswith(('#', '<', '|', '!', '---'))]

# 1.1.3: thay cả hai danh sách (chức năng, nhóm người dùng)
e_dau = tim_el('Hệ thống cung cấp các chức năng chính bao gồm:')
e_cuoi = tim_el('1.2. GIỚI THIỆU VỀ CÔNG NGHỆ, NGÔN NGỮ SỬ DỤNG')
k_dau = tim_md('Hệ thống cung cấp các chức năng chính bao gồm:', m1)
k_cuoi = tim_md('## 1.2. GIỚI THIỆU VỀ CÔNG NGHỆ, NGÔN NGỮ SỬ DỤNG', m1)
moi = chuyen(md[k_dau + 1:k_cuoi])
for e in moi:
    np_ = e.find('.//' + qn('w:numId'))
    if np_ is not None:
        np_.set(qn('w:val'), '2')
thay_vung(e_dau + 1, e_cuoi - 1, moi)
nhat_ky.append('1.1.3: thay %d phần tử bằng %d đoạn' % (e_cuoi - 1 - e_dau, len(moi)))

# các đoạn còn lại: khớp theo 40 ký tự đầu
bo_qua = set(els[e_dau + 1:e_cuoi])
for k in range(e_md, e_c2):
    e = els[k]
    if e in bo_qua or e.tag != qn('w:p') or e.getparent() is None:
        continue
    t = re.sub(r'\s+', ' ', txt(e)).strip()
    if len(t) < 40:
        continue
    ung = [s for s in doan_md if sach(s)[:40] == t[:40]]
    if len(ung) == 1 and sach(ung[0]) != t:
        dat_chu(e, ung[0][2:] if ung[0].startswith('- ') else ung[0])
        nhat_ky.append('sửa đoạn: ' + t[:60])

# các đoạn đổi cả phần đầu (không khớp được theo 40 ký tự): khớp theo tiền tố ngắn, mỗi bên đúng một đoạn
for tien_to_word, tien_to_md in [('DataTables (v1.13', '**DataTables (v1.13'), ('Thư viện EPPlus:', '**Thư viện EPPlus:**'),
                                 ('Chương 1:', '**Chương 1:**'), ('Chương 2:', '**Chương 2:**'),
                                 ('Chương 3:', '**Chương 3:**'), ('Chương 4:', '**Chương 4:**')]:
    ung_e = [e for e in els[e_md:e_c2] if e.tag == qn('w:p') and e.getparent() is not None and txt(e).strip().startswith(tien_to_word)]
    ung_m = [s for s in doan_md if s.startswith(tien_to_md)]
    assert len(ung_e) == 1 and len(ung_m) == 1, (tien_to_word, len(ung_e), len(ung_m))
    if sach(ung_m[0]) != re.sub(r'\s+', ' ', txt(ung_e[0])).strip():
        dat_chu(ung_e[0], ung_m[0])
        nhat_ky.append('sửa đoạn: ' + sach(ung_m[0])[:60])

# đoạn SHA-256 -> PBKDF2
e_sha = [e for e in els[e_c1:e_c2] if txt(e).startswith('Thuật toán mã hóa SHA-256')][0]
dat_chu(e_sha, [s for s in doan_md if s.startswith('**Băm mật khẩu bằng PBKDF2:**')][0])
nhat_ky.append('thay đoạn SHA-256 bằng PBKDF2')

# Bảng 1.1
bang11 = [e for e in els[e_c1:e_c2] if e.tag == qn('w:tbl')][0]
s_md = '\n'.join(md[m1:m2])
for nhan in ('Người sử dụng', 'Sản phẩm'):
    gt = re.search(r'<td>%s</td>\s*<td[^>]*>(.*?)</td>' % nhan, s_md, re.S).group(1).strip()
    for tr in bang11.iter(qn('w:tr')):
        tcs = tr.findall(qn('w:tc'))
        if txt(tcs[0]).strip() == nhan:
            ps = tcs[1].findall(qn('w:p'))
            for p in ps[1:]:
                tcs[1].remove(p)
            r0 = ps[0].find(qn('w:r'))
            rpr = etree.tostring(r0.find(qn('w:rPr'))).decode() if r0 is not None and r0.find(qn('w:rPr')) is not None else ''
            for c in list(ps[0]):
                if c.tag != qn('w:pPr'):
                    ps[0].remove(c)
            for r in X('<w:p><w:r>%s<w:t xml:space="preserve">%s</w:t></w:r></w:p>' % (rpr, html.escape(gt, quote=False))):
                ps[0].append(r)
            nhat_ky.append('Bảng 1.1: ' + nhan)

# ===== 2. CHƯƠNG 2: thay toàn bộ nội dung =====
e_c3 = tim_el('CHƯƠNG 3')
a = tim_el('2.1. CÁC TÁC NHÂN HỆ THỐNG')
assert co_ngat(els[e_c3 - 1])
m3 = tim_md('# CHƯƠNG 3: THIẾT KẾ WEBSITE QUẢN LÍ SINH VIÊN CHO TRƯỜNG ĐẠI HỌC SOVIA')
moi = chuyen(md[m2 + 1:m3], ngat_truoc_h1=True)
thay_vung(a, e_c3 - 1, moi, giu_ngat=True)
nhat_ky.append('Chương 2: %d phần tử mới' % len(moi))

# ===== 3. Mục 3.2 =====
e32, e33, e34 = tim_el('3.2. THIẾT KẾ CẤU TRÚC WEBSITE'), tim_el('3.3. THIẾT KẾ DỮ LIỆU'), tim_el('3.4. THIẾT KẾ GIAO DIỆN NGƯỜI SỬ DỤNG')
assert co_ngat(els[e33 - 1]) and co_ngat(els[e34 - 1])
k32, k33, k34 = tim_md('## 3.2. THIẾT KẾ CẤU TRÚC WEBSITE'), tim_md('## 3.3. THIẾT KẾ DỮ LIỆU'), tim_md('## 3.4. THIẾT KẾ GIAO DIỆN NGƯỜI SỬ DỤNG')
moi = chuyen(md[k32 + 1:k33])
thay_vung(e32 + 1, e33 - 2, moi)
nhat_ky.append('Mục 3.2: %d phần tử mới, %d ảnh' % (len(moi), sum(1 for e in moi if e.find('.//' + qn('w:drawing')) is not None)))

# ===== 4. Mục 3.3 =====
moi = chuyen(md[k33 + 1:k34])
thay_vung(e33 + 1, e34 - 2, moi)
nhat_ky.append('Mục 3.3: %d phần tử mới' % len(moi))

# ===== 5. Mục 3.4: thay cả mục bằng 6 màn hình vẽ lại (anh_giao_dien) =====
e_c4 = tim_el('CHƯƠNG 4')
assert co_ngat(els[e_c4 - 1])
k_c4 = tim_md('# CHƯƠNG 4: CÀI ĐẶT VÀ KIỂM THỬ WEBSITE QUẢN LÍ SINH VIÊN CHO TRƯỜNG ĐẠI HỌC SOVIA')
moi = chuyen(md[k34 + 1:k_c4])
thay_vung(e34 + 1, e_c4 - 2, moi)
nhat_ky.append('Mục 3.4: %d phần tử mới, %d ảnh' % (len(moi), sum(1 for e in moi if e.find('.//' + qn('w:drawing')) is not None)))

# ===== 5b. CHƯƠNG 4: thay cả 4.1 và 4.2 (bảng kiểm thử mới) =====
e41, e_kl = tim_el('4.1. CÀI ĐẶT PHẦN MỀM'), tim_el('KẾT LUẬN')
assert co_ngat(els[e_kl - 1])
k41, k_kl = tim_md('## 4.1. CÀI ĐẶT PHẦN MỀM'), tim_md('# KẾT LUẬN')
moi = chuyen(md[k41:k_kl], ngat_truoc_h1=True)
thay_vung(e41, e_kl - 2, moi)
nhat_ky.append('Chương 4: %d phần tử mới, %d bảng' % (len(moi), sum(1 for e in moi if e.tag == qn('w:tbl'))))

# ===== 6. KẾT LUẬN =====
e_kl, e_tl = tim_el('KẾT LUẬN'), tim_el('TÀI LIỆU THAM KHẢO')
assert co_ngat(els[e_tl - 1])
k_kl, k_tl = tim_md('# KẾT LUẬN'), tim_md('# TÀI LIỆU THAM KHẢO')
moi = []
for e in chuyen(md[k_kl + 1:k_tl]):
    if e.find(qn('w:pPr') + '/' + qn('w:pStyle')) is not None and e.find(qn('w:pPr') + '/' + qn('w:pStyle')).get(qn('w:val')) == '2':
        e.find(qn('w:pPr') + '/' + qn('w:pStyle')).set(qn('w:val'), '3')     # "1. Kết quả đạt được" là Heading 2 như bản cũ
        e.find(qn('w:pPr')).remove(e.find(qn('w:pPr') + '/' + qn('w:jc')))
        e.find(qn('w:pPr')).append(X('<w:ind w:firstLine="0"/>'))
    moi.append(e)
thay_vung(e_kl + 1, e_tl - 2, moi)
nhat_ky.append('Kết luận: %d phần tử mới' % len(moi))

d.save(RA)
print('\n'.join(nhat_ky))
print('Đã ghi', RA)
