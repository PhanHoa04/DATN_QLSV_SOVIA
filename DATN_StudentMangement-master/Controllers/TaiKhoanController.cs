using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web.Mvc;
using DATN_StudentMangement.Filters;
using DATN_StudentMangement.Helpers;
using DATN_StudentMangement.Models;

namespace DATN_StudentMangement.Controllers
{
    /// <summary>
    /// Quản trị hệ thống: quản lý tài khoản và phân quyền.
    /// Tài khoản giảng viên / sinh viên được tạo cùng hồ sơ (Phòng Đào tạo); ở đây chỉ tạo tài khoản
    /// Quản trị, Phòng Đào tạo, Lãnh đạo – và khóa/mở khóa, đặt lại mật khẩu cho mọi tài khoản.
    /// </summary>
    [YeuCauQuyen(HangSo.Quyen.Admin)]
    public class TaiKhoanController : BaseController
    {
        private static readonly string[] QuyenTaoTrucTiep = { HangSo.Quyen.Admin, HangSo.Quyen.PhongDaoTao, HangSo.Quyen.LanhDao };

        /// <summary>quyen: "CanBo" (mặc định – mọi tài khoản trừ sinh viên), "TatCa", hoặc một quyền cụ thể.</summary>
        public ActionResult Index(string quyen, string trangThai, string tuKhoa)
        {
            if (string.IsNullOrEmpty(quyen)) quyen = "CanBo";

            var q = db.TaiKhoans.AsQueryable();
            if (quyen == "CanBo") q = q.Where(t => t.Quyen != HangSo.Quyen.SinhVien);
            else if (quyen != "TatCa") q = q.Where(t => t.Quyen == quyen);

            if (trangThai == "hoatdong") q = q.Where(t => t.HoatDong);
            else if (trangThai == "khoa") q = q.Where(t => !t.HoatDong);

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                string k = tuKhoa.Trim();
                q = q.Where(t => t.TenDangNhap.Contains(k) || t.HoTen.Contains(k));
            }

            var ds = q.OrderBy(t => t.Quyen).ThenBy(t => t.TenDangNhap)
                .Select(t => new TaiKhoanDong
                {
                    Id = t.Id,
                    TenDangNhap = t.TenDangNhap,
                    HoTen = t.HoTen,
                    Quyen = t.Quyen,
                    GanVoi = t.GiangViens.Select(g => g.MaGV).FirstOrDefault() ?? t.Sinhviens.Select(s => s.MaSV).FirstOrDefault(),
                    HoatDong = t.HoatDong,
                    PhaiDoiMatKhau = t.PhaiDoiMatKhau,
                    LanDangNhapCuoi = t.LanDangNhapCuoi
                })
                .ToList();

            ViewBag.ThongKe = db.TaiKhoans.GroupBy(t => t.Quyen)
                .Select(g => new { Quyen = g.Key, SoLuong = g.Count() })
                .ToList()
                .ToDictionary(x => x.Quyen ?? "", x => x.SoLuong);
            ViewBag.SoTaiKhoanKhoa = db.TaiKhoans.Count(t => !t.HoatDong);
            ViewBag.SoSinhVienChuaCoTaiKhoan = db.Sinhviens.Count(s => s.MaTK == null);
            ViewBag.Quyen = quyen;
            ViewBag.TrangThai = trangThai;
            ViewBag.TuKhoa = tuKhoa;
            ViewBag.QuyenTaoTrucTiep = QuyenTaoTrucTiep;
            return View(ds);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Them(TaiKhoanForm form)
        {
            if (!ModelState.IsValid)
            {
                BaoLoi(LoiModelState());
                return RedirectToAction("Index");
            }
            if (!QuyenTaoTrucTiep.Contains(form.Quyen))
            {
                BaoLoi("Tài khoản giảng viên/sinh viên được tạo cùng hồ sơ giảng viên/sinh viên.");
                return RedirectToAction("Index");
            }

            string ten = form.TenDangNhap.Trim();
            if (db.TaiKhoans.Any(t => t.TenDangNhap == ten))
            {
                BaoLoi("Tên đăng nhập \"" + ten + "\" đã tồn tại.");
                return RedirectToAction("Index");
            }

            db.TaiKhoans.Add(new TaiKhoan
            {
                TenDangNhap = ten,
                HoTen = form.HoTen.Trim(),
                Quyen = form.Quyen,
                MatKhau = MatKhauHelper.BamMatKhau(form.MatKhau),
                HoatDong = true,
                PhaiDoiMatKhau = form.PhaiDoiMatKhau
            });
            GhiNhatKy(NhatKyHelper.HanhDong.TaoTaiKhoan, ten, "Quyền: " + PhanQuyenHelper.TenQuyen(form.Quyen));
            db.SaveChanges();

            ThongBao("Đã tạo tài khoản " + ten + " (" + PhanQuyenHelper.TenQuyen(form.Quyen) + ").");
            return RedirectToAction("Index", new { quyen = form.Quyen });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult KhoaMo(int id, string quyen)
        {
            var tk = db.TaiKhoans.Find(id);
            if (tk == null) return HttpNotFound();

            if (tk.Id == MaTKHienTai)
            {
                BaoLoi("Không thể tự khóa tài khoản đang đăng nhập.");
                return RedirectToAction("Index", new { quyen });
            }
            if (tk.HoatDong && tk.Quyen == HangSo.Quyen.Admin
                && db.TaiKhoans.Count(t => t.Quyen == HangSo.Quyen.Admin && t.HoatDong) <= 1)
            {
                BaoLoi("Phải còn ít nhất một tài khoản quản trị đang hoạt động.");
                return RedirectToAction("Index", new { quyen });
            }

            tk.HoatDong = !tk.HoatDong;
            GhiNhatKy(tk.HoatDong ? NhatKyHelper.HanhDong.MoKhoaTaiKhoan : NhatKyHelper.HanhDong.KhoaTaiKhoan, tk.TenDangNhap, null);
            db.SaveChanges();

            ThongBao((tk.HoatDong ? "Đã mở khóa" : "Đã khóa") + " tài khoản " + tk.TenDangNhap + ".");
            return RedirectToAction("Index", new { quyen });
        }

        /// <summary>Đặt lại mật khẩu: sinh mật khẩu tạm ngẫu nhiên, hiển thị một lần, bắt buộc đổi ở lần đăng nhập sau.</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DatLaiMatKhau(int id, string quyen)
        {
            var tk = db.TaiKhoans.Find(id);
            if (tk == null) return HttpNotFound();

            string matKhauTam = SinhMatKhauTam(10);
            tk.MatKhau = MatKhauHelper.BamMatKhau(matKhauTam);
            tk.PhaiDoiMatKhau = true;
            GhiNhatKy(NhatKyHelper.HanhDong.DatLaiMatKhau, tk.TenDangNhap, null);
            db.SaveChanges();

            // Hiển thị trong khung riêng không tự ẩn (thông báo thường tự ẩn sau 4 giây) để kịp sao chép.
            TempData["MatKhauTam"] = matKhauTam;
            TempData["MatKhauTamCua"] = tk.TenDangNhap;
            return RedirectToAction("Index", new { quyen });
        }

        /// <summary>Tạo tài khoản cho các sinh viên chưa có: tên đăng nhập = mã SV, mật khẩu ban đầu = mã SV, bắt buộc đổi.</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult TaoTaiKhoanSinhVien()
        {
            int soTao = TaiKhoanSinhVienHelper.TaoChoSinhVienChuaCo(db);
            if (soTao > 0)
            {
                GhiNhatKy(NhatKyHelper.HanhDong.TaoTaiKhoan, "Sinh viên", "Tạo " + soTao + " tài khoản sinh viên.");
                db.SaveChanges();
                ThongBao("Đã tạo " + soTao + " tài khoản sinh viên (mật khẩu ban đầu = mã sinh viên).");
            }
            else
            {
                ThongBao("Mọi sinh viên đều đã có tài khoản.");
            }
            return RedirectToAction("Index", new { quyen = HangSo.Quyen.SinhVien });
        }

        private static string SinhMatKhauTam(int doDai)
        {
            const string kyTu = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789";
            var sb = new StringBuilder(doDai);
            var buf = new byte[4];
            using (var rng = RandomNumberGenerator.Create())
            {
                for (int i = 0; i < doDai; i++)
                {
                    rng.GetBytes(buf);
                    uint so = BitConverter.ToUInt32(buf, 0);
                    sb.Append(kyTu[(int)(so % (uint)kyTu.Length)]);
                }
            }
            return sb.ToString();
        }
    }
}
