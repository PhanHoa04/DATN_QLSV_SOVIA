using System.Linq;
using System.Web.Mvc;
using DATN_StudentMangement.Filters;
using DATN_StudentMangement.Helpers;
using DATN_StudentMangement.Models;

namespace DATN_StudentMangement.Controllers
{
    /// <summary>
    /// Cố vấn học tập (giảng viên được gán ở LopHanhChinh.MaGVCoVan): theo dõi kết quả học tập,
    /// học phần nợ và cảnh báo học vụ của sinh viên lớp mình phụ trách.
    /// </summary>
    [YeuCauQuyen(HangSo.Quyen.GiangVien)]
    public class CoVanController : BaseController
    {
        public ActionResult Index()
        {
            var dsLop = db.LopHanhChinhs.Where(l => l.MaGVCoVan == MaGVHienTai).OrderBy(l => l.MaLop)
                .Select(l => new LopHanhChinhDong
                {
                    MaLop = l.MaLop,
                    TenLop = l.TenLop,
                    MaKhoa = l.MaKhoa,
                    TenKhoa = l.Khoa != null ? l.Khoa.TenKhoa : null,
                    KhoaHoc = l.KhoaHoc,
                    NganhHoc = l.NganhHoc,
                    MaGVCoVan = l.MaGVCoVan,
                    SiSo = l.Sinhviens.Count()
                })
                .ToList();

            if (dsLop.Count == 0)
            {
                BaoLoi("Bạn chưa được phân công làm cố vấn học tập cho lớp nào.");
                return RedirectToAction("Index", "LopHP");
            }
            if (dsLop.Count == 1) return RedirectToAction("Lop", new { id = dsLop[0].MaLop });
            return View(dsLop);
        }

        public ActionResult Lop(string id, string loc)
        {
            var lop = db.LopHanhChinhs.Find(id);
            if (lop == null) return HttpNotFound();
            if (lop.MaGVCoVan != MaGVHienTai) return new HttpStatusCodeResult(403, "Bạn không phải cố vấn học tập của lớp này.");

            ViewBag.Loc = loc;
            ViewBag.QuayLai = Url.Action("Index");
            ViewBag.LaCoVan = true;
            return View("ChiTietLop", HoSoHelper.TaoChiTietLop(db, lop, loc, "SinhVien", "CoVan"));
        }

        public ActionResult XuatExcel(string id)
        {
            var lop = db.LopHanhChinhs.Find(id);
            if (lop == null) return HttpNotFound();
            if (lop.MaGVCoVan != MaGVHienTai) return new HttpStatusCodeResult(403, "Bạn không phải cố vấn học tập của lớp này.");

            var ct = HoSoHelper.TaoChiTietLop(db, lop, null, null, null);
            byte[] file = ExcelHelper.TaoFile(lop.MaLop, HoSoHelper.TieuDeExcelLop, HoSoHelper.DongExcelLop(ct));
            return File(file, ExcelHelper.ContentTypeXlsx, "KetQuaHocTap_" + lop.MaLop + ".xlsx");
        }

        /// <summary>Hồ sơ học tập của một sinh viên thuộc lớp mình cố vấn.</summary>
        public ActionResult SinhVien(string id)
        {
            var sv = db.Sinhviens.Find(id);
            if (sv == null) return HttpNotFound();

            bool laCoVan = !string.IsNullOrEmpty(sv.MaLop)
                           && db.LopHanhChinhs.Any(l => l.MaLop == sv.MaLop && l.MaGVCoVan == MaGVHienTai);
            if (!laCoVan) return new HttpStatusCodeResult(403, "Sinh viên không thuộc lớp bạn cố vấn.");

            ViewBag.QuayLai = Url.Action("Lop", new { id = sv.MaLop });
            return View("HoSoHocTap", HoSoHelper.TaoHoSo(db, sv));
        }
    }
}
