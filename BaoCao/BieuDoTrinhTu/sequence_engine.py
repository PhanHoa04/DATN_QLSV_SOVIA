# -*- coding: utf-8 -*-
"""
Bộ dựng biểu đồ trình tự (UML sequence diagram) ra file draw.io (.drawio).

Mỗi biểu đồ được mô tả bằng danh sách bước:
  msg(a, b, nhãn)   – thông điệp gọi (nét liền, mũi tên đặc)
  ret(a, b, nhãn)   – thông điệp trả về (nét đứt, mũi tên mở)
  self_(a, nhãn)    – thông điệp tự gọi
  frag(loại, điều kiện) / els(điều kiện) / end()   – khối alt / opt / loop

Bộ dựng tự tính vị trí lifeline, thanh kích hoạt (activation), khung alt/opt/loop
và đánh số thông điệp. Thanh kích hoạt: nhận lời gọi thì bật, trả về thì tắt;
ở mỗi nhánh else, trạng thái kích hoạt được khôi phục như đầu khối alt.
"""
import html
from xml.sax.saxutils import quoteattr

CHAR_W = 6.2        # độ rộng ước lượng 1 ký tự (px) ở cỡ chữ 12
FONT = 12
ROW = 30            # khoảng cách giữa 2 thông điệp
LINE_H = 15         # chiều cao 1 dòng chữ
MAXC_MSG = 28       # số ký tự tối đa mỗi dòng nhãn thông điệp
MAXC_SELF = 26      # số ký tự tối đa mỗi dòng nhãn tự gọi
SELF_H = 20         # chiều cao vòng tự gọi
SELF_W = 30         # độ rộng vòng tự gọi
MIN_GAP = 105       # khoảng cách tối thiểu giữa 2 lifeline
TOP = 60            # đỉnh lifeline
HEAD = 40           # chiều cao biểu tượng đầu lifeline
ACT_W = 10          # bề rộng thanh kích hoạt
LL_W = {'actor': 30, 'boundary': 50, 'control': 40, 'entity': 40}
PARTICIPANT = {'actor': 'umlActor', 'boundary': 'umlBoundary', 'control': 'umlControl', 'entity': 'umlEntity'}
STEREO = {'actor': 'tác nhân', 'boundary': 'boundary – giao diện', 'control': 'control – điều khiển', 'entity': 'entity – thực thể'}


WARNINGS = []


def tw(s):
    return len(s) * CHAR_W


def wrap(text, maxc):
    """Ngắt nhãn dài thành nhiều dòng (theo khoảng trắng)."""
    words = text.split(' ')
    lines, cur = [], ''
    for w in words:
        if cur and len(cur) + 1 + len(w) > maxc:
            lines.append(cur)
            cur = w
        else:
            cur = (cur + ' ' + w) if cur else w
    if cur:
        lines.append(cur)
    return lines


def twl(lines):
    return max(tw(l) for l in lines)


def hl(lines):
    return '<br>'.join(h(l) for l in lines)


def qa(s):
    return quoteattr(s)


def h(s):
    return html.escape(s, quote=True)


class Diagram:
    def __init__(self, page, title, lifelines, code=None, note=None, ghichu=None):
        self.page = page            # tên trang trong file draw.io
        self.title = title          # nhãn khung "sd ..."
        self.lls = lifelines        # [(khóa, loại, nhãn, mô tả)]
        self.code = code or []      # vị trí trong mã nguồn (cho file phân tích)
        self.note = note            # ghi chú hiển thị dưới biểu đồ
        self.ghichu = ghichu or []  # ghi chú thêm cho file phân tích
        self.steps = []

    # ---- DSL ----
    def msg(self, a, b, text):
        self.steps.append({'t': 'msg', 'a': a, 'b': b, 'text': text})

    def ret(self, a, b, text):
        self.steps.append({'t': 'ret', 'a': a, 'b': b, 'text': text})

    def self_(self, a, text):
        self.steps.append({'t': 'self', 'a': a, 'b': a, 'text': text})

    def frag(self, kind, guard):
        self.steps.append({'t': 'frag', 'kind': kind, 'guard': guard})

    def alt(self, guard):
        self.frag('alt', guard)

    def opt(self, guard):
        self.frag('opt', guard)

    def loop(self, guard):
        self.frag('loop', guard)

    def els(self, guard):
        self.steps.append({'t': 'else', 'guard': guard})

    def end(self):
        self.steps.append({'t': 'end'})

    # ---- kiểm tra ----
    def validate(self):
        keys = {k for k, *_ in self.lls}
        depth = 0
        for st in self.steps:
            if st['t'] in ('msg', 'ret', 'self'):
                assert st['a'] in keys and st['b'] in keys, (self.page, st)
            elif st['t'] == 'frag':
                depth += 1
            elif st['t'] == 'else':
                assert depth > 0, (self.page, st)
            elif st['t'] == 'end':
                depth -= 1
                assert depth >= 0, (self.page, st)
        assert depth == 0, (self.page, 'khối chưa đóng')

    # ---- đánh số ----
    def number(self):
        n = 0
        for st in self.steps:
            if st['t'] in ('msg', 'ret', 'self'):
                n += 1
                st['n'] = n
                st['label'] = '%d: %s' % (n, st['text'])
                maxc = MAXC_SELF if st['t'] == 'self' else MAXC_MSG
                prefix = '%d: ' % n
                # Số thứ tự luôn đứng cùng dòng với chữ đầu tiên của nhãn.
                lines = wrap(prefix.replace(' ', ' ') + st['text'], maxc)
                st['lines'] = [l.replace(' ', ' ') for l in lines]


def build_page(d, pid):
    d.validate()
    d.number()
    keys = [k for k, *_ in d.lls]
    idx = {k: i for i, k in enumerate(keys)}
    kind = {k: t for k, t, *_ in d.lls}
    lab = {k: l for k, t, l, *_ in d.lls}
    n = len(keys)

    # ---------- 1. Khoảng cách ngang giữa các lifeline ----------
    gaps = [float(MIN_GAP)] * max(0, n - 1)
    for i in range(n - 1):
        gaps[i] = max(gaps[i], tw(lab[keys[i]]) / 2 + tw(lab[keys[i + 1]]) / 2 + 24)
    right_extra = 70.0
    reqs = []
    for st in d.steps:
        if st['t'] in ('msg', 'ret'):
            a, b = sorted((idx[st['a']], idx[st['b']]))
            reqs.append((a, b, twl(st['lines']) + 30))
        elif st['t'] == 'self':
            i = idx[st['a']]
            w = ACT_W / 2 + SELF_W + 6 + twl(st['lines']) + 14
            if i < n - 1:
                reqs.append((i, i + 1, w))
            else:
                right_extra = max(right_extra, w)
    reqs.sort(key=lambda r: r[1] - r[0])
    for a, b, w in reqs:
        cur = sum(gaps[a:b])
        if cur < w:
            add = (w - cur) / (b - a)
            for i in range(a, b):
                gaps[i] += add
    cx = {}
    x = max(100.0, tw(lab[keys[0]]) / 2 + 40)
    for i, k in enumerate(keys):
        cx[k] = x
        if i < n - 1:
            x += gaps[i]

    # ---------- 2. Bố trí theo chiều dọc + thanh kích hoạt ----------
    def layout():
        y = TOP + HEAD + 26
        count = {k: 0 for k in keys}
        segs = {k: [] for k in keys}
        opened = {}
        stack = []
        frames = []

        def seg_open(k, ys):
            if kind[k] == 'actor':
                return
            opened[k] = ys

        def seg_close(k, ye):
            if kind[k] == 'actor' or k not in opened:
                return
            segs[k].append([opened.pop(k), ye])

        def activate(k, ys):
            if kind[k] == 'actor':
                return
            if count[k] == 0:
                seg_open(k, ys)
            count[k] += 1

        def ensure_active(k, ys):
            if kind[k] == 'actor':
                return
            if count[k] == 0:
                seg_open(k, ys)
                count[k] = 1

        def deactivate(k, ye):
            if kind[k] == 'actor':
                return
            if count[k] > 0:
                count[k] -= 1
                if count[k] == 0:
                    seg_close(k, ye)

        def mark(members, rights):
            for fr, _ in stack:
                fr['members'].update(members)
                fr['rights'].extend(rights)

        for st in d.steps:
            t = st['t']
            if t in ('msg', 'ret'):
                y += ROW + LINE_H * (len(st['lines']) - 1)
                st['y'] = y
                a, b = st['a'], st['b']
                if t == 'msg':
                    ensure_active(a, y - 10)
                    activate(b, y)
                else:
                    ensure_active(b, y - 10)
                    deactivate(a, y)
                mark({idx[a], idx[b]}, [])
            elif t == 'self':
                nl = len(st['lines'])
                sh = max(SELF_H, LINE_H * nl + 2)
                y += ROW - 6 + max(0, (LINE_H * nl - SELF_H) // 2)
                st['y'] = y
                st['y2'] = y + sh
                ensure_active(st['a'], y - 10)
                right = cx[st['a']] + ACT_W / 2 + SELF_W + 6 + twl(st['lines']) + 8
                mark({idx[st['a']]}, [right])
                y += sh
            elif t == 'frag':
                y += 16
                gl = len(st.get('glines', [st['guard']]))
                fr = {'kind': st['kind'], 'top': y, 'gsteps': [(st, y + 22)], 'seps': [],
                      'depth': len(stack), 'members': set(), 'rights': [],
                      'parent': stack[-1][0] if stack else None}
                frames.append(fr)
                stack.append((fr, dict(count)))
                y += 38 + LINE_H * (gl - 1)
            elif t == 'else':
                y += 14
                gl = len(st.get('glines', [st['guard']]))
                fr, snap = stack[-1]
                fr['seps'].append(y)
                fr['gsteps'].append((st, y + 2))
                for k in keys:
                    if kind[k] == 'actor':
                        continue
                    if count[k] < snap[k]:
                        if count[k] == 0:
                            seg_open(k, y + 2)
                        count[k] = snap[k]
                    elif count[k] > snap[k]:
                        count[k] = snap[k]
                        if count[k] == 0:
                            seg_close(k, y)
                y += 14 + LINE_H * (gl - 1)
            elif t == 'end':
                y += 14
                fr, _ = stack.pop()
                fr['bottom'] = y
                y += 2
        y_end = y + 24
        for k in list(opened.keys()):
            seg_close(k, y_end - 8)
        ll_h = y_end + 16 - TOP

        # ---------- 3. Kích thước khung alt/opt/loop ----------
        for fr in frames:
            mi, ma = min(fr['members']), max(fr['members'])
            fr['left'] = cx[keys[mi]] - 60 + fr['depth'] * 10
            # nhãn "alt/opt/loop" (rộng 46) không được nằm đè lên thanh kích hoạt
            for _ in range(len(keys)):
                hit = [k for k in keys
                       if fr['left'] - 2 < cx[k] + ACT_W / 2 and cx[k] - ACT_W / 2 < fr['left'] + 48
                       and any(s0 < fr['top'] + 20 and fr['top'] < e0 for s0, e0 in segs[k])]
                if not hit:
                    break
                fr['left'] = min(cx[k] for k in hit) - ACT_W / 2 - 50
            right = cx[keys[ma]] + 60 - fr['depth'] * 10
            if fr['rights']:
                right = max(right, max(fr['rights']) + 6)
            fr['right'] = max(right, fr['left'] + 140)
        for fr in sorted(frames, key=lambda f: -f['depth']):
            p = fr['parent']
            if p is not None:
                p['right'] = max(p['right'], fr['right'] + 10)
                p['left'] = min(p['left'], fr['left'] - 10)
        return segs, frames, y_end, ll_h

    def place_guards(segs, frames):
        """Đặt chữ điều kiện [..] vào chỗ trống không đè thanh kích hoạt; quá dài thì xuống dòng."""
        changed = False
        for fr in sorted(frames, key=lambda f: -f['depth']):
            for st, ytop in fr['gsteps']:
                text = st['guard']
                gl_old = len(st.get('glines', [text]))
                y0, y1 = ytop, ytop + LINE_H * gl_old + 1
                obst = []
                for k in keys:
                    if not (fr['left'] < cx[k] < fr['right']):
                        continue
                    for s0, e0 in segs[k]:
                        if s0 < y1 and y0 < e0:
                            obst.append((cx[k] - ACT_W / 2 - 4, cx[k] + ACT_W / 2 + 4))
                obst.sort()
                slots, x = [], fr['left'] + 6
                for o0, o1 in obst:
                    if o0 > x:
                        slots.append((x, o0))
                    x = max(x, o1)
                slots.append((x, fr['right'] - 6))
                best = None
                # ưu tiên ô trống bên trái nhất (đúng vị trí quen thuộc của guard), cho phép tối đa 2 dòng
                for a0, a1 in slots:
                    wdt = a1 - a0
                    if wdt >= tw(text) + 4:
                        best = (a0, [text])
                        break
                    if wdt >= 130:
                        lines = wrap(text, max(12, int((wdt - 4) / CHAR_W)))
                        if len(lines) <= 2 and twl(lines) + 4 <= wdt:
                            best = (a0, lines)
                            break
                if best is None:
                    cands = []
                    for a0, a1 in slots:
                        wdt = a1 - a0
                        if wdt < 100:
                            continue
                        lines = wrap(text, max(12, int((wdt - 4) / CHAR_W)))
                        cands.append((len(lines), a0, lines))
                    if cands:
                        cands.sort(key=lambda c: (c[0], c[1]))
                        best = (cands[0][1], cands[0][2])
                    else:
                        a0 = slots[-1][0]
                        best = (a0, [text])
                        need = a0 + tw(text) + 10
                        f = fr
                        while f is not None and f['right'] < need:
                            f['right'] = need
                            need += 10
                            f = f['parent']
                st['gx'] = best[0]
                if len(best[1]) != gl_old:
                    changed = True
                st['glines'] = best[1]
        return changed

    for _ in range(3):
        segs, frames, y_end, ll_h = layout()
        if not place_guards(segs, frames):
            break

    # ---------- 4. Xuất XML ----------
    cells = []
    nid = [0]
    boxes = []   # (loại, x, y, w, h, chữ) – dùng để tự kiểm tra chữ đè nhau

    def new_id():
        nid[0] += 1
        return '%s-%d' % (pid, nid[0])

    def vertex(value_html, style, x, y, w, hgt, parent='1', cid=None):
        cid = cid or new_id()
        cells.append('<mxCell id="%s" value=%s style=%s vertex="1" parent="%s">'
                     '<mxGeometry x="%.1f" y="%.1f" width="%.1f" height="%.1f" as="geometry"/></mxCell>'
                     % (cid, qa(value_html), qa(style), parent, x, y, w, hgt))
        return cid

    def line(x1, y1, x2, y2, style):
        cells.append('<mxCell id="%s" value="" style=%s edge="1" parent="1">'
                     '<mxGeometry relative="1" as="geometry">'
                     '<mxPoint x="%.1f" y="%.1f" as="sourcePoint"/><mxPoint x="%.1f" y="%.1f" as="targetPoint"/>'
                     '</mxGeometry></mxCell>' % (new_id(), qa(style), x1, y1, x2, y2))

    max_right = cx[keys[-1]] + right_extra
    for fr in frames:
        max_right = max(max_right, fr['right'])
    for k in keys:
        max_right = max(max_right, cx[k] + tw(lab[k]) / 2 + 10)

    note_h = 0
    note_lines = []
    if d.note:
        note_w = max_right - 40
        for para in d.note.split('\n'):
            note_lines.append(para)
        chars_per_line = max(20, int((note_w - 36) / CHAR_W))
        nl = sum(max(1, len(wrap(p, chars_per_line))) for p in note_lines)
        note_h = nl * 17 + 14

    frame_bottom = TOP + ll_h + 16 + (note_h + 14 if note_h else 0)

    # khung "sd" bao toàn biểu đồ
    sd_label = 'sd ' + d.title
    vertex(h(sd_label),
           'shape=umlFrame;whiteSpace=wrap;html=1;pointerEvents=0;recursiveResize=0;container=0;collapsible=0;'
           'width=%d;height=24;fillColor=none;fontStyle=1;fontSize=%d;' % (int(tw(sd_label) * 1.2 + 30), FONT + 1),
           10, 10, max_right + 10, frame_bottom - 10)

    # khung alt / opt / loop (vẽ trước để nằm dưới)
    guard_cells = []
    for fr in frames:
        vertex(h(fr['kind']),
               'shape=umlFrame;whiteSpace=wrap;html=1;pointerEvents=0;recursiveResize=0;container=0;collapsible=0;'
               'width=46;height=20;fillColor=none;fontStyle=1;fontSize=%d;' % FONT,
               fr['left'], fr['top'], fr['right'] - fr['left'], fr['bottom'] - fr['top'])
        for sy in fr['seps']:
            line(fr['left'], sy, fr['right'], sy, 'endArrow=none;dashed=1;html=1;rounded=0;dashPattern=8 4;')
        boxes.append(('tab', fr['left'], fr['top'], 46, 20, fr['kind']))
        for st, ytop in fr['gsteps']:
            gls = st['glines']
            gh = LINE_H * len(gls) + 1
            boxes.append(('guard', st['gx'], ytop, twl(gls) + 4, gh, st['guard']))
            guard_cells.append((gls, st['gx'], ytop, gh))

    # lifeline + thanh kích hoạt
    ll_id = {}
    seg_ids = {k: [] for k in keys}
    for k in keys:
        w = LL_W[kind[k]]
        style = ('shape=umlLifeline;participant=%s;perimeter=lifelinePerimeter;html=1;container=1;dropTarget=0;'
                 'collapsible=0;recursiveResize=0;outlineConnect=0;portConstraint=eastwest;verticalAlign=top;'
                 'spacingTop=%d;size=%d;labelBackgroundColor=#ffffff;fontStyle=1;fontSize=%d;'
                 % (PARTICIPANT[kind[k]], HEAD + 2, HEAD, FONT))
        lid = vertex(h(lab[k]), style, cx[k] - w / 2, TOP, w, ll_h)
        boxes.append(('head', cx[k] - tw(lab[k]) / 2, TOP + HEAD + 2, tw(lab[k]), 15, lab[k]))
        ll_id[k] = lid
        for s, e in segs[k]:
            if e - s < 10:
                e = s + 10
            sid = vertex('', 'html=1;points=[];perimeter=orthogonalPerimeter;outlineConnect=0;targetShapes=umlLifeline;'
                             'portConstraint=eastwest;fillColor=#ffffff;',
                         w / 2 - ACT_W / 2, s - TOP, ACT_W, e - s, parent=lid)
            seg_ids[k].append((s, e, sid))

    # chữ điều kiện [..] vẽ sau lifeline để nền trắng che nét đứt
    for gls, gx, gy, gh in guard_cells:
        vertex(hl(gls), 'text;html=1;align=left;verticalAlign=top;spacing=0;spacingLeft=2;fontSize=%d;fontStyle=2;labelBackgroundColor=#ffffff;' % FONT,
               gx, gy, twl(gls) + 8, gh)

    def endpoint(k, yy, side):
        """Trả về (id ô, x tương đối, y tương đối) để gắn mũi tên."""
        if kind[k] != 'actor':
            for s, e, sid in seg_ids[k]:
                if s - 0.6 <= yy <= e + 0.6:
                    return sid, side, (yy - s) / (e - s)
        return ll_id[k], 0.5, (yy - TOP) / ll_h

    for st in d.steps:
        t = st['t']
        if t in ('msg', 'ret'):
            a, b = st['a'], st['b']
            to_right = cx[b] > cx[a]
            sid, sx, sy = endpoint(a, st['y'], 1 if to_right else 0)
            tid, tx, ty = endpoint(b, st['y'], 0 if to_right else 1)
            if t == 'msg':
                base = 'html=1;verticalAlign=bottom;endArrow=block;endFill=1;endSize=8;rounded=0;fontSize=%d;labelBackgroundColor=#ffffff;' % FONT
            else:
                base = 'html=1;verticalAlign=bottom;endArrow=open;endSize=8;dashed=1;rounded=0;fontSize=%d;labelBackgroundColor=#ffffff;' % FONT
            style = base + ('exitX=%.4f;exitY=%.4f;exitDx=0;exitDy=0;exitPerimeter=0;'
                            'entryX=%.4f;entryY=%.4f;entryDx=0;entryDy=0;entryPerimeter=0;' % (sx, sy, tx, ty))
            cells.append('<mxCell id="%s" value=%s style=%s edge="1" parent="1" source="%s" target="%s">'
                         '<mxGeometry relative="1" as="geometry"/></mxCell>'
                         % (new_id(), qa(hl(st['lines'])), qa(style), sid, tid))
            lw, lh = twl(st['lines']), LINE_H * len(st['lines'])
            mx = (cx[a] + cx[b]) / 2
            boxes.append(('msg', mx - lw / 2, st['y'] - 2 - lh, lw, lh, st['label']))
            if abs(cx[b] - cx[a]) - ACT_W - 16 < lw:
                WARNINGS.append('%s: nhãn dài hơn mũi tên: %s' % (d.page, st['label']))
        elif t == 'self':
            a = st['a']
            sid, sx, sy = endpoint(a, st['y'], 1)
            tid, tx, ty = endpoint(a, st['y2'], 1)
            xr = cx[a] + ACT_W / 2 + SELF_W
            style = ('html=1;align=left;spacingLeft=4;verticalAlign=middle;endArrow=block;endFill=1;endSize=7;labelBackgroundColor=#ffffff;'
                     'rounded=0;fontSize=%d;exitX=%.4f;exitY=%.4f;exitDx=0;exitDy=0;exitPerimeter=0;'
                     'entryX=%.4f;entryY=%.4f;entryDx=0;entryDy=0;entryPerimeter=0;' % (FONT, sx, sy, tx, ty))
            cells.append('<mxCell id="%s" value=%s style=%s edge="1" parent="1" source="%s" target="%s">'
                         '<mxGeometry relative="1" as="geometry"><Array as="points">'
                         '<mxPoint x="%.1f" y="%.1f"/><mxPoint x="%.1f" y="%.1f"/></Array></mxGeometry></mxCell>'
                         % (new_id(), qa(hl(st['lines'])), qa(style), sid, tid, xr, st['y'], xr, st['y2']))
            lw, lh = twl(st['lines']), LINE_H * len(st['lines'])
            boxes.append(('self', xr + 4, (st['y'] + st['y2']) / 2 - lh / 2, lw, lh, st['label']))
            boxes.append(('loop', cx[a] + ACT_W / 2, st['y'], SELF_W, st['y2'] - st['y'], st['label']))

    if note_h:
        value = '<br>'.join(h(p) for p in note_lines)
        vertex(value, 'shape=note;whiteSpace=wrap;html=1;size=14;align=left;verticalAlign=top;spacingLeft=8;spacingRight=18;'
                      'spacingTop=4;fontSize=%d;fillColor=#fff2cc;strokeColor=#d6b656;' % FONT,
               30, TOP + ll_h + 16, max_right - 40, note_h)

    # ---------- 5. Tự kiểm tra: chữ đè chữ, chữ đè thanh kích hoạt ----------
    texts = [b for b in boxes if b[0] != 'loop']
    def ov(p, q, m=1):
        return p[1] < q[1] + q[3] - m and q[1] < p[1] + p[3] - m and p[2] < q[2] + q[4] - m and q[2] < p[2] + p[4] - m
    for i in range(len(texts)):
        for j in range(i + 1, len(texts)):
            if texts[i][0] == 'tab' and texts[j][0] == 'guard':
                continue
            if ov(texts[i], texts[j]):
                WARNINGS.append('%s: chữ đè nhau: [%s] %s  <->  [%s] %s' % (d.page, texts[i][0], texts[i][5], texts[j][0], texts[j][5]))
    for b in boxes:
        if b[0] in ('msg', 'self', 'guard', 'tab'):
            for k in keys:
                for s0, e0 in segs[k]:
                    bar = ('bar', cx[k] - ACT_W / 2, s0, ACT_W, e0 - s0, k)
                    if ov(b, bar, 2):
                        WARNINGS.append('%s: chữ đè thanh kích hoạt %s: %s' % (d.page, lab[k], b[5]))

    body = '<mxCell id="0"/><mxCell id="1" parent="0"/>' + ''.join(cells)
    return ('<diagram id="%s" name=%s><mxGraphModel dx="1400" dy="900" grid="1" gridSize="10" guides="1" '
            'tooltips="1" connect="1" arrows="1" fold="1" page="0" pageScale="1" pageWidth="1169" '
            'pageHeight="827" math="0" shadow="0"><root>%s</root></mxGraphModel></diagram>'
            % (pid, qa(d.page), body))


def build_file(diagrams):
    pages = [build_page(d, 'p%02d' % (i + 1)) for i, d in enumerate(diagrams)]
    return '<mxfile host="drawio" type="device">' + ''.join(pages) + '</mxfile>'


def build_markdown(d):
    """Mô tả luồng của một biểu đồ dưới dạng Markdown (dùng cho file phân tích)."""
    if 'n' not in next((s for s in d.steps if s['t'] in ('msg', 'ret', 'self')), {}):
        d.number()
    lab = {k: l for k, t, l, *_ in d.lls}
    out = []
    indent = 0
    for st in d.steps:
        pad = '  ' * indent
        t = st['t']
        if t == 'msg':
            out.append('%s- **%d.** %s → %s: %s' % (pad, st['n'], lab[st['a']], lab[st['b']], st['text']))
        elif t == 'ret':
            out.append('%s- **%d.** %s ⇢ %s *(trả về)*: %s' % (pad, st['n'], lab[st['a']], lab[st['b']], st['text']))
        elif t == 'self':
            out.append('%s- **%d.** %s tự gọi: %s' % (pad, st['n'], lab[st['a']], st['text']))
        elif t == 'frag':
            out.append('%s- **%s** %s' % (pad, st['kind'], st['guard']))
            indent += 1
        elif t == 'else':
            out.append('%s- **else** %s' % ('  ' * (indent - 1), st['guard']))
        elif t == 'end':
            indent -= 1
    return '\n'.join(out)
