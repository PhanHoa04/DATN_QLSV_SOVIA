using System;
using System.Linq;
using System.Web.Mvc;
using DATN_StudentMangement.Filters;
using DATN_StudentMangement.Helpers;
using DATN_StudentMangement.Models;

namespace DATN_StudentMangement.Controllers
{
    /// <summary>
    /// Cổng thông tin sinh viên: thông tin cá nhân, lịch học, kết quả học tập (chỉ bảng điểm đã công bố),
    /// điểm trung bình, cảnh báo học vụ và gửi phúc khảo.
    /// </summary>
    [YeuCauQuyen(HangSo.Quyen.SinhVien)]
    public class CongSinhVienController : BaseController
    {
        private Sinhvien SinhVienHienTai()
        {
            return string.IsNullOrEmpty(MaSVHienTai) ? null : db.Sinhviens.Find(MaSVHienTai);
        }

        public ActionResult Index()
        {
            var sv = SinhVienHienTai();
            if (sv == null) return RedirectToAction("DangXuat", "HeThong");

            var hk = HocKyHelper.HocKyHienTai(DateTime.Today);
            ViewBag.NamHoc = hk.NamHoc;
            ViewBag.HocKi = hk.HocKi;
            ViewBag.LopHocKyNay = KetQuaHocTapHelper.LopTrongHocKy(db, sv.MaSV, hk.NamHoc, hk.HocKi)
                .OrderBy(l => HangSo.DanhSachThu.IndexOf(l.Thu ?? "")).ThenBy(l => l.Buoi).ToList();
            ViewBag.SoPhucKhaoDangXuLy = db.PhucKhaos.Count(p => p.MaSV == sv.MaSV
                && (p.TrangThai == TrangThaiPhucKhao.ChoTiepNhan || p.TrangThai == TrangThaiPhucKhao.DaChuyenGV));
            return View(HoSoHelper.TaoHoSo(db, sv));
        }

        public ActionResult LichHoc(string namHoc, string hocKi)
        {
            var sv = SinhVienHienTai();
            if (sv == null) return RedirectToAction("DangXuat", "HeThong");

            // Các học kỳ sinh viên có lớp, mới nhất trước.
            var dsHocKy = db.ChiTietLopHPs.Where(ct => ct.MaSV == sv.MaSV)
                .Select(ct => new { ct.LopHP.NamHoc, ct.LopHP.HocKi })
                .Distinct()
                .ToList()
                .Select(x => new ThongTinHocKy { NamHoc = x.NamHoc, HocKi = x.HocKi })
                .OrderByDescending(x => KetQuaHocTapHelper.ThuTuHocKy(x.NamHoc, x.HocKi))
                .ToList();

            if (string.IsNullOrEmpty(namHoc) || string.IsNullOrEmpty(hocKi))
            {
                var hienTai = HocKyHelper.HocKyHienTai(DateTime.Today);
                bool coHocKyHienTai = dsHocKy.Any(x => x.NamHoc == hienTai.NamHoc && x.HocKi == hienTai.HocKi);
                var chon = coHocKyHienTai || dsHocKy.Count == 0 ? hienTai : dsHocKy[0];
                namHoc = chon.NamHoc;
                hocKi = chon.HocKi;
            }

            ViewBag.DSHocKy = dsHocKy;
            ViewBag.NamHoc = namHoc;
            ViewBag.HocKi = hocKi;
            var dsLop = KetQuaHocTapHelper.LopTrongHocKy(db, sv.MaSV, namHoc, hocKi)
                .OrderBy(l => HangSo.DanhSachThu.IndexOf(l.Thu ?? "")).ThenBy(l => HangSo.DanhSachBuoi.IndexOf(l.Buoi ?? ""))
                .ToList();
            return View(dsLop);
        }

        public ActionResult KetQua()
        {
            var sv = SinhVienHienTai();
            if (sv == null) return RedirectToAction("DangXuat", "HeThong");

            ViewBag.LaSinhVien = true;
            return View("HoSoHocTap", HoSoHelper.TaoHoSo(db, sv));
        }

        public ActionResult PhucKhao()
        {
            var sv = SinhVienHienTai();
            if (sv == null) return RedirectToAction("DangXuat", "HeThong");

            var dsDon = (from p in db.PhucKhaos
                         join l in db.LopHPs on p.MaLHP equals l.MaLHP
                         where p.MaSV == sv.MaSV
                         orderby p.NgayGui descending
                         select new PhucKhaoDong
                         {
                             PhucKhao = p,
                             TenMH = l.Monhoc != null ? l.Monhoc.TenMH : l.MaMH,
                             MaGV = l.MaGV,
                             TenGV = l.GiangVien != null ? l.GiangVien.HoTen : null,
                             NamHoc = l.NamHoc,
                             HocKi = l.HocKi
                         }).ToList();

            // Học phần đã công bố, còn hạn, không bị cấm thi và chưa có đơn còn hiệu lực → được gửi phúc khảo.
            var daGui = new System.Collections.Generic.HashSet<string>(
                dsDon.Where(d => TrangThaiPhucKhao.ConHieuLuc(d.PhucKhao.TrangThai)).Select(d => d.PhucKhao.MaLHP));
            var dsDiem = db.ChiTietLopHPs
                .Where(ct => ct.MaSV == sv.MaSV && ct.LopHP.TrangThaiBangDiem == TrangThaiBangDiem.DaCongBo)
                .Select(ct => new { Diem = ct, Lop = ct.LopHP, Mon = ct.LopHP.Monhoc })
                .ToList();
            var homNay = DateTime.Today;
            ViewBag.DuocGui = dsDiem
                .Where(x => !daGui.Contains(x.Diem.MaLHP)
                            && QuyCheHelper.ConHanPhucKhao(x.Lop, homNay)
                            && !QuyCheHelper.BiCamThi(x.Diem.SoBuoiVang, x.Lop))
                .Select(x => new HocPhanPhucKhao
                {
                    MaLHP = x.Diem.MaLHP,
                    TenMH = x.Mon != null ? x.Mon.TenMH : x.Lop.MaMH,
                    NamHoc = x.Lop.NamHoc,
                    HocKi = x.Lop.HocKi,
                    DiemThi = x.Diem.DiemThi,
                    DiemTongKet = x.Diem.DiemTongKet,
                    HanPhucKhao = QuyCheHelper.HanPhucKhao(x.Lop)
                })
                .OrderBy(x => x.TenMH)
                .ToList();
            ViewBag.SoNgayPhucKhao = QuyCheHelper.SoNgayPhucKhao;
            return View(dsDon);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GuiPhucKhao(string maLHP, string lyDo)
        {
            var sv = SinhVienHienTai();
            if (sv == null) return RedirectToAction("DangXuat", "HeThong");

            lyDo = (lyDo ?? "").Trim();
            if (lyDo.Length < 10 || lyDo.Length > 500)
            {
                BaoLoi("Vui lòng nêu lý do phúc khảo (từ 10 đến 500 ký tự).");
                return RedirectToAction("PhucKhao");
            }

            var ct = string.IsNullOrEmpty(maLHP) ? null : db.ChiTietLopHPs.Find(maLHP, sv.MaSV);
            var lop = ct != null ? ct.LopHP : null;
            if (ct == null || lop == null)
            {
                BaoLoi("Bạn không học lớp học phần này.");
                return RedirectToAction("PhucKhao");
            }
            if (!QuyCheHelper.ConHanPhucKhao(lop, DateTime.Today))
            {
                BaoLoi("Học phần chưa công bố điểm hoặc đã hết hạn phúc khảo (" + QuyCheHelper.SoNgayPhucKhao + " ngày kể từ ngày công bố).");
                return RedirectToAction("PhucKhao");
            }
            if (QuyCheHelper.BiCamThi(ct.SoBuoiVang, lop))
            {
                BaoLoi("Bạn bị cấm thi học phần này nên không có bài thi để phúc khảo.");
                return RedirectToAction("PhucKhao");
            }
            if (db.PhucKhaos.Any(p => p.MaLHP == maLHP && p.MaSV == sv.MaSV && p.TrangThai != TrangThaiPhucKhao.TuChoi))
            {
                BaoLoi("Bạn đã gửi phúc khảo cho học phần này.");
                return RedirectToAction("PhucKhao");
            }

            db.PhucKhaos.Add(new PhucKhao
            {
                MaLHP = maLHP,
                MaSV = sv.MaSV,
                LyDo = lyDo,
                TrangThai = TrangThaiPhucKhao.ChoTiepNhan,
                NgayGui = DateTime.Now,
                DiemThiCu = ct.DiemThi
            });
            GhiNhatKy(NhatKyHelper.HanhDong.GuiPhucKhao, maLHP, "Sinh viên " + sv.MaSV + " gửi phúc khảo.");
            db.SaveChanges();

            ThongBao("Đã gửi đơn phúc khảo. Phòng Đào tạo sẽ tiếp nhận và chuyển cho giảng viên chấm lại.");
            return RedirectToAction("PhucKhao");
        }
    }
}
