using System.Linq;
using System.Web.Mvc;
using DATN_StudentMangement.Filters;
using DATN_StudentMangement.Helpers;
using DATN_StudentMangement.Models;

namespace DATN_StudentMangement.Controllers
{
    /// <summary>Quản trị hệ thống: danh mục khoa và bổ nhiệm Trưởng khoa.</summary>
    [YeuCauQuyen(HangSo.Quyen.Admin)]
    public class KhoaController : BaseController
    {
        public ActionResult Index()
        {
            var ds = db.Khoas.OrderBy(k => k.MaKhoa)
                .Select(k => new KhoaDong
                {
                    MaKhoa = k.MaKhoa,
                    TenKhoa = k.TenKhoa,
                    MaTruongKhoa = k.MaTruongKhoa,
                    TenTruongKhoa = k.TruongKhoa != null ? k.TruongKhoa.HoTen : null,
                    SoGiangVien = k.GiangViens.Count(),
                    SoMonHoc = k.Monhocs.Count(),
                    SoLopHanhChinh = k.LopHanhChinhs.Count()
                })
                .ToList();

            // Danh sách giảng viên để chọn Trưởng khoa (view lọc theo khoa đang sửa).
            ViewBag.DSGiangVien = db.GiangViens.OrderBy(g => g.MaGV).ToList();
            ViewBag.SoGiangVienChuaCoKhoa = db.GiangViens.Count(g => g.MaKhoa == null);
            ViewBag.SoMonHocChuaCoKhoa = db.Monhocs.Count(m => m.MaKhoa == null);
            return View(ds);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Luu(KhoaForm form)
        {
            if (!ModelState.IsValid)
            {
                BaoLoi(LoiModelState());
                return RedirectToAction("Index");
            }

            string maKhoa = form.MaKhoa.Trim();
            string maTruongKhoa = string.IsNullOrWhiteSpace(form.MaTruongKhoa) ? null : form.MaTruongKhoa.Trim();
            bool laThem = form.CheDo == CheDoForm.Them;

            var khoa = db.Khoas.Find(maKhoa);
            if (laThem && khoa != null)
            {
                BaoLoi("Mã khoa \"" + maKhoa + "\" đã tồn tại.");
                return RedirectToAction("Index");
            }
            if (!laThem && khoa == null) return HttpNotFound();

            if (maTruongKhoa != null)
            {
                var gv = db.GiangViens.Find(maTruongKhoa);
                if (gv == null)
                {
                    BaoLoi("Không tìm thấy giảng viên " + maTruongKhoa + ".");
                    return RedirectToAction("Index");
                }
                if (gv.MaKhoa != maKhoa)
                {
                    BaoLoi("Trưởng khoa phải là giảng viên thuộc khoa này (" + gv.HoTen + " đang thuộc khoa "
                           + (gv.MaKhoa ?? "chưa xác định") + ").");
                    return RedirectToAction("Index");
                }
                if (db.Khoas.Any(k => k.MaTruongKhoa == maTruongKhoa && k.MaKhoa != maKhoa))
                {
                    BaoLoi(gv.HoTen + " đang là Trưởng khoa của khoa khác.");
                    return RedirectToAction("Index");
                }
            }

            if (laThem)
            {
                khoa = new Khoa { MaKhoa = maKhoa };
                db.Khoas.Add(khoa);
            }
            khoa.TenKhoa = form.TenKhoa.Trim();
            khoa.MaTruongKhoa = maTruongKhoa;

            GhiNhatKy(NhatKyHelper.HanhDong.CapNhatKhoa, maKhoa,
                      (laThem ? "Thêm khoa " : "Sửa khoa ") + khoa.TenKhoa + "; Trưởng khoa: " + (maTruongKhoa ?? "(chưa bổ nhiệm)"));
            db.SaveChanges();

            ThongBao((laThem ? "Đã thêm khoa " : "Đã cập nhật khoa ") + khoa.TenKhoa + ".");
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Xoa(string id)
        {
            var khoa = db.Khoas.Find(id);
            if (khoa == null) return HttpNotFound();

            if (db.GiangViens.Any(g => g.MaKhoa == id) || db.Monhocs.Any(m => m.MaKhoa == id) || db.LopHanhChinhs.Any(l => l.MaKhoa == id))
            {
                BaoLoi("Không thể xóa khoa " + khoa.TenKhoa + " vì còn giảng viên, môn học hoặc lớp hành chính thuộc khoa.");
                return RedirectToAction("Index");
            }

            db.Khoas.Remove(khoa);
            GhiNhatKy(NhatKyHelper.HanhDong.XoaKhoa, id, khoa.TenKhoa);
            db.SaveChanges();

            ThongBao("Đã xóa khoa " + khoa.TenKhoa + ".");
            return RedirectToAction("Index");
        }
    }
}
