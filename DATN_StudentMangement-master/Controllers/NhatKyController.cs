using System;
using System.Linq;
using System.Web.Mvc;
using DATN_StudentMangement.Filters;
using DATN_StudentMangement.Helpers;

namespace DATN_StudentMangement.Controllers
{
    /// <summary>
    /// Quản trị hệ thống: tra cứu nhật ký thao tác và lịch sử sửa điểm.
    /// Phòng Đào tạo được xem riêng lịch sử sửa điểm (phục vụ đối soát khi duyệt / phúc khảo).
    /// </summary>
    [YeuCauQuyen(HangSo.Quyen.Admin)]
    public class NhatKyController : BaseController
    {
        private const int SoDongToiDa = 1000;

        public ActionResult Index(DateTime? tuNgay, DateTime? denNgay, string taiKhoan, string hanhDong)
        {
            var q = db.NhatKyHeThongs.AsQueryable();
            if (tuNgay.HasValue)
            {
                DateTime tu = tuNgay.Value.Date;
                q = q.Where(n => n.ThoiGian >= tu);
            }
            if (denNgay.HasValue)
            {
                DateTime den = denNgay.Value.Date.AddDays(1);
                q = q.Where(n => n.ThoiGian < den);
            }
            if (!string.IsNullOrWhiteSpace(taiKhoan))
            {
                string tk = taiKhoan.Trim();
                q = q.Where(n => n.TenDangNhap.Contains(tk));
            }
            if (!string.IsNullOrWhiteSpace(hanhDong)) q = q.Where(n => n.HanhDong == hanhDong);

            ViewBag.TuNgay = tuNgay;
            ViewBag.DenNgay = denNgay;
            ViewBag.TaiKhoan = taiKhoan;
            ViewBag.HanhDong = hanhDong;
            ViewBag.DSHanhDong = db.NhatKyHeThongs.Select(n => n.HanhDong).Distinct().OrderBy(h => h).ToList();
            ViewBag.SoDongToiDa = SoDongToiDa;
            return View(q.OrderByDescending(n => n.ThoiGian).ThenByDescending(n => n.Id).Take(SoDongToiDa).ToList());
        }

        // Thuộc tính ở action thay thế thuộc tính ở lớp (YeuCauQuyen có AllowMultiple = false).
        [YeuCauQuyen(HangSo.Quyen.Admin, HangSo.Quyen.PhongDaoTao)]
        public ActionResult SuaDiem(string maLHP, string maSV, DateTime? tuNgay, DateTime? denNgay)
        {
            var q = db.LichSuSuaDiems.AsQueryable();
            if (!string.IsNullOrWhiteSpace(maLHP))
            {
                string lhp = maLHP.Trim();
                q = q.Where(l => l.MaLHP.Contains(lhp));
            }
            if (!string.IsNullOrWhiteSpace(maSV))
            {
                string sv = maSV.Trim();
                q = q.Where(l => l.MaSV.Contains(sv));
            }
            if (tuNgay.HasValue)
            {
                DateTime tu = tuNgay.Value.Date;
                q = q.Where(l => l.ThoiGian >= tu);
            }
            if (denNgay.HasValue)
            {
                DateTime den = denNgay.Value.Date.AddDays(1);
                q = q.Where(l => l.ThoiGian < den);
            }

            ViewBag.MaLHP = maLHP;
            ViewBag.MaSV = maSV;
            ViewBag.TuNgay = tuNgay;
            ViewBag.DenNgay = denNgay;
            ViewBag.SoDongToiDa = SoDongToiDa;
            return View(q.OrderByDescending(l => l.ThoiGian).ThenByDescending(l => l.Id).Take(SoDongToiDa).ToList());
        }
    }
}
