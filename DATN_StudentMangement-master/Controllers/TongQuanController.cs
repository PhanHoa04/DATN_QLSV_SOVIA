using System;
using System.Linq;
using System.Web.Mvc;
using DATN_StudentMangement.Filters;
using DATN_StudentMangement.Helpers;

namespace DATN_StudentMangement.Controllers
{
    // Trang tổng quan và endpoint JSON thống kê: Phòng Đào tạo và Lãnh đạo trường (trước đây GetThongKeKhoa không cần đăng nhập).
    [YeuCauQuyen(HangSo.Quyen.PhongDaoTao, HangSo.Quyen.LanhDao)]
    public class TongQuanController : BaseController
    {
        public ActionResult Index()
        {
            var thongKeTrangThai = db.Sinhviens
                .GroupBy(s => s.TrangThaiHocTap)
                .Select(g => new { Ten = g.Key, SoLuong = g.Count() })
                .ToList();

            ViewBag.LabelsTrangThai = thongKeTrangThai.Select(x => string.IsNullOrEmpty(x.Ten) ? "Khác" : x.Ten).ToArray();
            ViewBag.DataTrangThai = thongKeTrangThai.Select(x => x.SoLuong).ToArray();

            var thongKeNganh = db.Sinhviens
                .GroupBy(s => s.NganhHoc)
                .Select(g => new { Ten = g.Key, SoLuong = g.Count() })
                .ToList();

            ViewBag.LabelsNganh = thongKeNganh.Select(x => string.IsNullOrEmpty(x.Ten) ? "Khác" : x.Ten).ToArray();
            ViewBag.DataNganh = thongKeNganh.Select(x => x.SoLuong).ToArray();

            var thongKeKhoa = db.Sinhviens
                .GroupBy(s => s.KhoaNhapHoc)
                .Select(g => new { Ten = g.Key, SoLuong = g.Count() })
                .OrderBy(x => x.Ten)
                .ToList();

            ViewBag.LabelsKhoa = thongKeKhoa.Select(x => string.IsNullOrEmpty(x.Ten) ? "Khác" : x.Ten).ToArray();
            ViewBag.DataKhoa = thongKeKhoa.Select(x => x.SoLuong).ToArray();

            ViewBag.DSNganh = db.Sinhviens.Select(s => s.NganhHoc).Distinct().Where(n => n != null && n != "").OrderBy(n => n).ToList();

            ViewBag.TongSinhVien = db.Sinhviens.Count();
            ViewBag.TongGiangVien = db.GiangViens.Count();
            ViewBag.TongLopHP = db.LopHPs.Count(l => l.TrangThai != HangSo.TrangThaiLop.DaKhoa);

            // Tiến độ bảng điểm toàn trường theo quy trình Đang nhập → Chờ duyệt → Đã duyệt → Đã công bố.
            var demTrangThai = db.LopHPs
                .GroupBy(l => l.TrangThaiBangDiem)
                .Select(g => new { TrangThai = g.Key, SoLuong = g.Count() })
                .ToList();
            ViewBag.TienDoBangDiem = TrangThaiBangDiem.TatCa.ToDictionary(
                t => t,
                t => demTrangThai.Where(x => TrangThaiBangDiem.ChuanHoa(x.TrangThai) == t).Sum(x => x.SoLuong));

            // Việc Phòng Đào tạo cần xử lý (Lãnh đạo chỉ xem số liệu, không có thao tác).
            if (LaPhongDaoTao)
            {
                var homNay = DateTime.Today;
                ViewBag.SoLopQuaHan = db.LopHPs.Where(l => l.TrangThaiBangDiem == TrangThaiBangDiem.DangNhap).ToList()
                    .Count(l => HocKyHelper.QuaHanNhapDiem(l, homNay));
                ViewBag.SoPhucKhaoChoTiepNhan = db.PhucKhaos.Count(p => p.TrangThai == TrangThaiPhucKhao.ChoTiepNhan);
                ViewBag.SoLopChuaPhanCong = db.LopHPs.Count(l => l.MaGV == null && l.TrangThai != HangSo.TrangThaiLop.DaKhoa);
            }

            return View();
        }

        [HttpGet]
        public JsonResult GetThongKeKhoa(string nganh)
        {
            var query = db.Sinhviens.AsQueryable();
            if (!string.IsNullOrEmpty(nganh))
            {
                query = query.Where(s => s.NganhHoc == nganh);
            }

            var thongKeKhoa = query
                .GroupBy(s => s.KhoaNhapHoc)
                .Select(g => new { Ten = g.Key, SoLuong = g.Count() })
                .OrderBy(x => x.Ten)
                .ToList();

            var labels = thongKeKhoa.Select(x => string.IsNullOrEmpty(x.Ten) ? "Khác" : x.Ten).ToArray();
            var data = thongKeKhoa.Select(x => x.SoLuong).ToArray();

            return Json(new { labels = labels, data = data }, JsonRequestBehavior.AllowGet);
        }
    }
}