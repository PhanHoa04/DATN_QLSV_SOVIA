# -*- coding: utf-8 -*-
"""
Xuất từng trang của BieuDoTrinhTu_SOVIA.drawio ra ảnh PNG (để chèn vào báo cáo).
Chạy:  python xuat_anh.py            (xuất tất cả)
       python xuat_anh.py 1 13 22    (chỉ xuất các trang được liệt kê)
Kết quả: thư mục anh/ cạnh file này, tên tệp dạng 01-dang-nhap.png.

Cách làm: mỗi trang được nhúng vào một trang HTML dùng viewer-static của diagrams.net, Chrome chạy ngầm
(headless, hồ sơ trình duyệt riêng trong thư mục tạm) chụp lại, rồi Pillow cắt bỏ viền trắng.
Cần mạng để tải viewer-static.min.js; sơ đồ được vẽ ngay trên máy, không gửi đi đâu.
"""
import html
import json
import os
import re
import shutil
import subprocess
import sys
import tempfile
import unicodedata

from PIL import Image, ImageChops

THU_MUC = os.path.dirname(os.path.abspath(__file__))
FILE_DRAWIO = os.path.join(THU_MUC, 'BieuDoTrinhTu_SOVIA.drawio')
THU_MUC_ANH = os.path.join(THU_MUC, 'anh')
CHROME = [r'C:\Program Files\Google\Chrome\Application\chrome.exe',
          r'C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe']
TY_LE = 2          # device scale factor: ảnh nét khi in
LE = 12            # lề trắng giữ lại quanh hình (px, trước khi nhân TY_LE)


def ten_tep(ten_trang):
    s = unicodedata.normalize('NFD', ten_trang.replace('đ', 'd').replace('Đ', 'D'))
    s = ''.join(c for c in s if unicodedata.category(c) != 'Mn').lower()
    s = re.sub(r'[^a-z0-9]+', '-', s).strip('-')
    return s + '.png'


def kich_thuoc(trang_xml):
    w = h = 0
    for m in re.finditer(r'<mxGeometry ([^>]*)', trang_xml):
        a = dict(re.findall(r'(\w+)="([^"]*)"', m.group(1)))
        if 'width' in a and 'height' in a:
            w = max(w, float(a.get('x', 0)) + float(a['width']))
            h = max(h, float(a.get('y', 0)) + float(a['height']))
    return int(w), int(h)


def cat_vien(duong_dan):
    anh = Image.open(duong_dan).convert('RGB')
    nen = Image.new('RGB', anh.size, (255, 255, 255))
    hop = ImageChops.difference(anh, nen).getbbox()
    if hop:
        le = LE * TY_LE
        hop = (max(0, hop[0] - le), max(0, hop[1] - le), min(anh.width, hop[2] + le), min(anh.height, hop[3] + le))
        anh = anh.crop(hop)
    anh.save(duong_dan, optimize=True)
    return anh.size


def main():
    chrome = next((c for c in CHROME if os.path.exists(c)), None)
    if not chrome:
        sys.exit('Không tìm thấy Chrome / Edge.')
    xml = open(FILE_DRAWIO, encoding='utf-8').read()
    cac_trang = re.findall(r'(<diagram .*?</diagram>)', xml, re.S)
    chon = {int(x) for x in sys.argv[1:]}
    os.makedirs(THU_MUC_ANH, exist_ok=True)
    tam = tempfile.mkdtemp(prefix='xuat_anh_')
    try:
        for i, trang in enumerate(cac_trang, 1):
            if chon and i not in chon:
                continue
            ten = re.search(r'name="([^"]*)"', trang).group(1)
            w, h = kich_thuoc(trang)
            cfg = {'xml': '<mxfile>' + trang + '</mxfile>', 'toolbar': '', 'nav': False,
                   'resize': True, 'lightbox': False, 'border': 20}
            doc = ('<!DOCTYPE html><html><head><meta charset="utf-8"></head>'
                   '<body style="margin:0;background:#fff">'
                   '<div class="mxgraph" data-mxgraph="%s"></div>'
                   '<script src="https://viewer.diagrams.net/js/viewer-static.min.js"></script></body></html>'
                   % html.escape(json.dumps(cfg), quote=True))
            trang_html = os.path.join(tam, 'p%02d.html' % i)
            open(trang_html, 'w', encoding='utf-8').write(doc)
            ra = os.path.join(THU_MUC_ANH, ten_tep(ten))
            subprocess.run([chrome, '--headless=new', '--disable-gpu', '--hide-scrollbars',
                            '--user-data-dir=' + os.path.join(tam, 'hoso'),
                            '--force-device-scale-factor=%d' % TY_LE,
                            '--window-size=%d,%d' % (w + 120, h + 120),
                            '--virtual-time-budget=20000',
                            '--screenshot=' + ra, 'file:///' + trang_html.replace('\\', '/')],
                           check=True, stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL, timeout=180)
            kt = cat_vien(ra)
            print('%02d  %-45s %dx%d' % (i, os.path.basename(ra), kt[0], kt[1]))
    finally:
        shutil.rmtree(tam, ignore_errors=True)


if __name__ == '__main__':
    main()
