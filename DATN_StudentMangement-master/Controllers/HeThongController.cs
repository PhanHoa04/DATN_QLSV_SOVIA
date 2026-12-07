using System;
using System.Linq;
using System.Web;
using System.Web.Caching;
using System.Web.Configuration;
using System.Web.Mvc;
using DATN_StudentMangement.Filters;
using DATN_StudentMangement.Helpers;
using DATN_StudentMangement.Models;

namespace DATN_StudentMangement.Controllers
{
    public class HeThongController : BaseController
    {
        private const string CookieHoanTatDangNhap = "SOVIA_DN";
        private const string TienToCache = "SOVIA_DN_";

        /// <summary>Thông tin đăng nhập chuyển tạm sang session mới (sau khi đổi Session ID).</summary>
        [Serializable]
        private class PhienDangNhap
        {
            public string Quyen;
            public string TenDangNhap;
            public int MaTK;
            public string MaGV;
            public string HoTen;
        }

        [HttpGet]
        public ActionResult DangNhap()
        {
            Session.Clear();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DangNhap(string tenDangNhap, string matKhau)
        {
            tenDangNhap = (tenDangNhap ?? "").Trim();
            if (tenDangNhap.Length == 0 || string.IsNullOrEmpty(matKhau))
            {
                ViewBag.ErrorMessage = "Vui lòng nhập tên đăng nhập và mật khẩu.";
                return View();
            }

            int phutKhoa = GioiHanDangNhap.SoPhutConKhoa(tenDangNhap);
            if (phutKhoa > 0)
            {
                ViewBag.ErrorMessage = "Tài khoản tạm bị khóa do đăng nhập sai nhiều lần. Vui lòng thử lại sau " + phutKhoa + " phút.";
                return View();
            }

            var tk = db.TaiKhoans.FirstOrDefault(a => a.TenDangNhap == tenDangNhap);
            bool canNangCap;
            if (tk == null || !MatKhauHelper.KiemTra(matKhau, tk.MatKhau, out canNangCap))
            {
                GioiHanDangNhap.GhiNhanSai(tenDangNhap);
                ViewBag.ErrorMessage = "Tên đăng nhập hoặc mật khẩu không chính xác.";
                return View();
            }

            var phien = new PhienDangNhap { Quyen = tk.Quyen, TenDangNhap = tk.TenDangNhap, MaTK = tk.Id };
            if (tk.Quyen == HangSo.Quyen.Admin)
            {
                phien.HoTen = "Quản trị viên";
            }
            else if (tk.Quyen == HangSo.Quyen.GiangVien)
            {
                var gv = db.GiangViens.FirstOrDefault(g => g.MaTK == tk.Id);
                if (gv == null)
                {
                    ViewBag.ErrorMessage = "Tài khoản giảng viên này chưa được gắn với hồ sơ giảng viên. Vui lòng liên hệ quản trị viên.";
                    return View();
                }
                phien.MaGV = gv.MaGV;
                phien.HoTen = gv.HoTen;
            }
            else
            {
                ViewBag.ErrorMessage = "Tài khoản không có quyền truy cập hệ thống.";
                return View();
            }

            GioiHanDangNhap.XoaBoDem(tenDangNhap);

            // Tự nâng cấp hash cũ (SHA-256 không salt) sang PBKDF2 ngay khi đăng nhập thành công.
            if (canNangCap)
            {
                tk.MatKhau = MatKhauHelper.BamMatKhau(matKhau);
                db.SaveChanges();
            }

            // Chống session fixation: bỏ session hiện tại + xóa cookie Session ID, rồi tạo session mới ở request kế tiếp.
            string token = Guid.NewGuid().ToString("N");
            HttpRuntime.Cache.Insert(TienToCache + token, phien, null, DateTime.UtcNow.AddMinutes(1), Cache.NoSlidingExpiration);

            Session.Clear();
            Session.Abandon();
            Response.Cookies.Add(new HttpCookie(TenCookieSession(), "") { Expires = DateTime.Now.AddYears(-1), HttpOnly = true });
            Response.Cookies.Add(new HttpCookie(CookieHoanTatDangNhap, token) { HttpOnly = true, Secure = Request.IsSecureConnection });

            return RedirectToAction("HoanTatDangNhap");
        }

        /// <summary>Bước 2 của đăng nhập: request này đã có Session ID mới, chép thông tin đăng nhập vào session.</summary>
        [HttpGet]
        public ActionResult HoanTatDangNhap()
        {
            var cookie = Request.Cookies[CookieHoanTatDangNhap];
            Response.Cookies.Add(new HttpCookie(CookieHoanTatDangNhap, "") { Expires = DateTime.Now.AddYears(-1), HttpOnly = true });

            PhienDangNhap phien = null;
            if (cookie != null && !string.IsNullOrEmpty(cookie.Value))
            {
                phien = HttpRuntime.Cache.Remove(TienToCache + cookie.Value) as PhienDangNhap;
            }
            if (phien == null) return RedirectToAction("DangNhap");

            Session[HangSo.SessionKey.Quyen] = phien.Quyen;
            Session[HangSo.SessionKey.TenDangNhap] = phien.TenDangNhap;
            Session[HangSo.SessionKey.MaTK] = phien.MaTK;
            Session[HangSo.SessionKey.HoTen] = phien.HoTen;
            if (phien.MaGV != null) Session[HangSo.SessionKey.MaGV] = phien.MaGV;

            return RedirectToAction("Index", "LopHP");
        }

        public ActionResult DangXuat()
        {
            Session.Clear();
            Session.Abandon();
            Response.Cookies.Add(new HttpCookie(TenCookieSession(), "") { Expires = DateTime.Now.AddYears(-1), HttpOnly = true });
            return RedirectToAction("DangNhap", "HeThong");
        }

        [HttpGet]
        [YeuCauQuyen]
        public ActionResult DoiMatKhau()
        {
            return View();
        }

        [HttpPost]
        [YeuCauQuyen]
        [ValidateAntiForgeryToken]
        public ActionResult DoiMatKhau(DoiMatKhauForm form)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ErrorMessage = LoiModelState();
                return View();
            }

            int maTK = Convert.ToInt32(Session[HangSo.SessionKey.MaTK]);
            var tk = db.TaiKhoans.Find(maTK);
            if (tk == null) return RedirectToAction("DangNhap", "HeThong");

            bool canNangCap;
            if (!MatKhauHelper.KiemTra(form.MatKhauCu, tk.MatKhau, out canNangCap))
            {
                ViewBag.ErrorMessage = "Mật khẩu cũ không chính xác.";
                return View();
            }

            tk.MatKhau = MatKhauHelper.BamMatKhau(form.MatKhauMoi);
            db.SaveChanges();

            ThongBao("Đổi mật khẩu thành công.");
            return RedirectToAction("Index", "LopHP");
        }

        private static string TenCookieSession()
        {
            var cauHinh = WebConfigurationManager.GetSection("system.web/sessionState") as SessionStateSection;
            return cauHinh != null && !string.IsNullOrEmpty(cauHinh.CookieName) ? cauHinh.CookieName : "ASP.NET_SessionId";
        }
    }
}
