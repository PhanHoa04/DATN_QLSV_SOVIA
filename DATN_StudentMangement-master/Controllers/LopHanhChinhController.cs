using System.Linq;
using System.Web.Mvc;
using DATN_StudentMangement.Filters;
using DATN_StudentMangement.Helpers;
using DATN_StudentMangement.Models;

namespace DATN_StudentMangement.Controllers
{
    /// <summary>
    /// Phòng Đào tạo: lớp hành chính (lớp sinh hoạt theo khóa + ngành), gán cố vấn học tập,
    /// xem kết quả học tập của cả lớp và hồ sơ học tập từng sinh viên. Lãnh đạo được xem.
    /// </summary>
    [YeuCauQuyen(HangSo.Quyen.PhongDaoTao, HangSo.Quyen.LanhDao)]
    public class LopHanhChinhController : BaseController
    {
        public ActionResult Index(string maKhoa, string khoaHoc)
        {
            var q = db.LopHanhChinhs.AsQueryable();
            if (!string.IsNullOrEmpty(maKhoa)) q = q.Where(l => l.MaKhoa == maKhoa);
            if (!string.IsNullOrEmpty(khoaHoc)) q = q.Where(l => l.KhoaHoc == khoaHoc);

            var ds = q.OrderBy(l => l.MaKhoa).ThenBy(l => l.MaLop)
                .Select(l => new LopHanhChinhDong
                {
                    MaLop = l.MaLop,
                    TenLop = l.TenLop,
                    MaKhoa = l.MaKhoa,
                    TenKhoa = l.Khoa != null ? l.Khoa.TenKhoa : null,
                    KhoaHoc = l.KhoaHoc,
                    NganhHoc = l.NganhHoc,
                    MaGVCoVan = l.MaGVCoVan,
                    TenCoVan = l.CoVan != null ? l.CoVan.HoTen : null,
                    SiSo = l.Sinhviens.Count()
                })
                .ToList();

            ViewBag.MaKhoa = maKhoa;
            ViewBag.KhoaHoc = khoaHoc;
            ViewBag.DSKhoa = db.Khoas.OrderBy(k => k.MaKhoa).ToList();
            ViewBag.DSKhoaHoc = db.Sinhviens.Select(s => s.KhoaNhapHoc).Where(k => k != null && k != "").Distinct().OrderBy(k => k).ToList();
            ViewBag.DSNganh = db.Sinhviens.Select(s => s.NganhHoc).Where(n => n != null && n != "").Distinct().OrderBy(n => n).ToList();
            ViewBag.DSGiangVien = db.GiangViens.OrderBy(g => g.MaKhoa).ThenBy(g => g.MaGV).ToList();
            ViewBag.SoSinhVienChuaCoLop = db.Sinhviens.Count(s => s.MaLop == null);
            ViewBag.ChiXem = LaLanhDao;
            return View(ds);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [YeuCauQuyen(HangSo.Quyen.PhongDaoTao)]
        public ActionResult Luu(LopHanhChinhForm form)
        {
            if (!ModelState.IsValid)
            {
                BaoLoi(LoiModelState());
                return RedirectToAction("Index");
            }

            string maLop = form.MaLop.Trim().ToUpperInvariant();
            bool laThem = form.CheDo == CheDoForm.Them;
            var lop = db.LopHanhChinhs.Find(maLop);
            if (laThem && lop != null)
            {
                BaoLoi("Mã lớp \"" + maLop + "\" đã tồn tại.");
                return RedirectToAction("Index");
            }
            if (!laThem && lop == null) return HttpNotFound();

            if (db.Khoas.Find(form.MaKhoa) == null)
            {
                BaoLoi("Khoa không hợp lệ.");
                return RedirectToAction("Index");
            }

            string maCoVan = string.IsNullOrWhiteSpace(form.MaGVCoVan) ? null : form.MaGVCoVan.Trim();
            if (maCoVan != null && db.GiangViens.Find(maCoVan) == null)
            {
                BaoLoi("Không tìm thấy giảng viên " + maCoVan + ".");
                return RedirectToAction("Index");
            }

            string khoaHoc = string.IsNullOrWhiteSpace(form.KhoaHoc) ? null : (SinhMaHelper.ChuanHoaKhoa(form.KhoaHoc) ?? form.KhoaHoc.Trim());

            if (laThem)
            {
                lop = new LopHanhChinh { MaLop = maLop };
                db.LopHanhChinhs.Add(lop);
            }
            lop.TenLop = form.TenLop.Trim();
            lop.MaKhoa = form.MaKhoa;
            lop.KhoaHoc = khoaHoc;
            lop.NganhHoc = string.IsNullOrWhiteSpace(form.NganhHoc) ? null : form.NganhHoc.Trim();
            lop.MaGVCoVan = maCoVan;

            GhiNhatKy(NhatKyHelper.HanhDong.CapNhatLopHanhChinh, maLop,
                      (laThem ? "Thêm lớp " : "Sửa lớp ") + lop.TenLop + "; cố vấn: " + (maCoVan ?? "(chưa phân công)"));
            db.SaveChanges();

            ThongBao((laThem ? "Đã thêm lớp " : "Đã cập nhật lớp ") + maLop + ".");
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [YeuCauQuyen(HangSo.Quyen.PhongDaoTao)]
        public ActionResult Xoa(string id)
        {
            var lop = db.LopHanhChinhs.Find(id);
            if (lop == null) return HttpNotFound();

            if (db.Sinhviens.Any(s => s.MaLop == id))
            {
                BaoLoi("Không thể xóa lớp " + id + " vì lớp còn sinh viên.");
                return RedirectToAction("Index");
            }

            db.LopHanhChinhs.Remove(lop);
            GhiNhatKy(NhatKyHelper.HanhDong.XoaLopHanhChinh, id, lop.TenLop);
            db.SaveChanges();

            ThongBao("Đã xóa lớp " + id + ".");
            return RedirectToAction("Index");
        }

        /// <summary>Xếp các sinh viên chưa có lớp vào lớp hành chính cùng khóa + ngành (nếu lớp đó đã có).</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [YeuCauQuyen(HangSo.Quyen.PhongDaoTao)]
        public ActionResult XepLopTuDong()
        {
            var dsLop = db.LopHanhChinhs.Where(l => l.KhoaHoc != null && l.NganhHoc != null).ToList();
            var dsSV = db.Sinhviens.Where(s => s.MaLop == null).ToList();

            int dem = 0;
            foreach (var sv in dsSV)
            {
                var lop = dsLop.Where(l => l.KhoaHoc == sv.KhoaNhapHoc && l.NganhHoc == sv.NganhHoc)
                               .OrderBy(l => l.MaLop)
                               .FirstOrDefault();
                if (lop == null) continue;
                sv.MaLop = lop.MaLop;
                dem++;
            }

            if (dem > 0)
            {
                GhiNhatKy(NhatKyHelper.HanhDong.CapNhatLopHanhChinh, "Xếp lớp tự động", "Xếp " + dem + " sinh viên vào lớp hành chính.");
                db.SaveChanges();
            }
            int conLai = dsSV.Count - dem;
            ThongBao("Đã xếp " + dem + " sinh viên vào lớp."
                     + (conLai > 0 ? " Còn " + conLai + " sinh viên chưa có lớp phù hợp (cần tạo lớp cùng khóa + ngành)." : ""));
            return RedirectToAction("Index");
        }

        public ActionResult ChiTiet(string id, string loc)
        {
            var lop = db.LopHanhChinhs.Find(id);
            if (lop == null) return HttpNotFound();

            ViewBag.Loc = loc;
            ViewBag.QuayLai = Url.Action("Index");
            return View("ChiTietLop", HoSoHelper.TaoChiTietLop(db, lop, loc, "HoSo", "LopHanhChinh"));
        }

        public ActionResult XuatExcel(string id)
        {
            var lop = db.LopHanhChinhs.Find(id);
            if (lop == null) return HttpNotFound();

            var ct = HoSoHelper.TaoChiTietLop(db, lop, null, null, null);
            byte[] file = ExcelHelper.TaoFile(lop.MaLop, HoSoHelper.TieuDeExcelLop, HoSoHelper.DongExcelLop(ct));
            return File(file, ExcelHelper.ContentTypeXlsx, "KetQuaHocTap_" + lop.MaLop + ".xlsx");
        }

        /// <summary>Hồ sơ học tập (bảng điểm toàn khóa) của một sinh viên bất kỳ.</summary>
        public ActionResult HoSo(string id)
        {
            var sv = db.Sinhviens.Find(id);
            if (sv == null) return HttpNotFound();

            ViewBag.QuayLai = string.IsNullOrEmpty(sv.MaLop) ? Url.Action("Index") : Url.Action("ChiTiet", new { id = sv.MaLop });
            return View("HoSoHocTap", HoSoHelper.TaoHoSo(db, sv));
        }
    }
}
