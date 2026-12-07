using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using DATN_StudentMangement.Filters;
using DATN_StudentMangement.Helpers;
using DATN_StudentMangement.Models;

namespace DATN_StudentMangement.Controllers
{
    /// <summary>
    /// Trưởng khoa (giảng viên được gán ở Khoa.MaTruongKhoa): tổng quan khoa, bảng điểm chờ duyệt
    /// (thao tác duyệt / trả lại nằm ở BangDiemController) và phân công giảng viên dạy các lớp học phần của khoa.
    /// Vai trò được kiểm tra lại trong CSDL ở mọi action.
    /// </summary>
    [YeuCauQuyen(HangSo.Quyen.GiangVien)]
    public class TruongKhoaController : BaseController
    {
        public ActionResult Index(string namHoc, string hocKi)
        {
            var khoa = KhoaCuaToi();
            if (khoa == null) return new HttpStatusCodeResult(403, "Bạn không phải Trưởng khoa.");

            ChonHocKy(ref namHoc, ref hocKi);
            string maKhoa = khoa.MaKhoa;

            var lopHocKy = db.LopHPs.Where(l => l.Monhoc.MaKhoa == maKhoa && l.NamHoc == namHoc && l.HocKi == hocKi);
            var demTrangThai = lopHocKy.Select(l => l.TrangThaiBangDiem).ToList()
                .GroupBy(t => TrangThaiBangDiem.ChuanHoa(t))
                .ToDictionary(g => g.Key, g => g.Count());

            var model = new TruongKhoaTongQuan
            {
                Khoa = khoa,
                NamHoc = namHoc,
                HocKi = hocKi,
                SoGiangVien = db.GiangViens.Count(g => g.MaKhoa == maKhoa),
                SoLopHocPhan = lopHocKy.Count(),
                SoLopChuaPhanCong = lopHocKy.Count(l => l.MaGV == null),
                TheoTrangThai = TrangThaiBangDiem.TatCa.ToDictionary(t => t, t => demTrangThai.ContainsKey(t) ? demTrangThai[t] : 0),
                // Bảng điểm chờ duyệt: mọi học kỳ (bảng điểm cũ còn tồn cũng phải xử lý), gửi trước xử lý trước.
                ChoDuyet = BangDiemHelper.LayDanhSach(db.LopHPs.Where(l => l.Monhoc.MaKhoa == maKhoa
                                                                          && l.TrangThaiBangDiem == TrangThaiBangDiem.ChoDuyet))
                    .OrderBy(x => x.NgayGui ?? DateTime.MaxValue).ToList(),
                ChuaPhanCong = BangDiemHelper.LayDanhSach(lopHocKy.Where(l => l.MaGV == null))
            };

            ViewBag.DSNamHoc = DanhSachNamHoc(maKhoa, namHoc);
            return View(model);
        }

        /// <summary>Danh sách lớp học phần của khoa trong một học kỳ, kèm giảng viên đang dạy.</summary>
        public ActionResult PhanCong(string namHoc, string hocKi)
        {
            var khoa = KhoaCuaToi();
            if (khoa == null) return new HttpStatusCodeResult(403, "Bạn không phải Trưởng khoa.");

            ChonHocKy(ref namHoc, ref hocKi);
            string maKhoa = khoa.MaKhoa;

            var ds = db.LopHPs
                .Where(l => l.Monhoc.MaKhoa == maKhoa && l.NamHoc == namHoc && l.HocKi == hocKi)
                .Select(l => new PhanCongDong
                {
                    MaLHP = l.MaLHP,
                    TenMH = l.Monhoc.TenMH,
                    Thu = l.Thu,
                    Buoi = l.Buoi,
                    MaGV = l.MaGV,
                    TenGV = l.GiangVien.HoTen,
                    TrangThaiBangDiem = l.TrangThaiBangDiem,
                    SiSo = l.ChiTietLopHPs.Count()
                })
                .ToList();
            foreach (var x in ds) x.TrangThaiBangDiem = TrangThaiBangDiem.ChuanHoa(x.TrangThaiBangDiem);
            ds = ds.OrderBy(x => x.MaGV == null ? 0 : 1)
                   .ThenBy(x => HangSo.DanhSachThu.IndexOf(x.Thu ?? ""))
                   .ThenBy(x => HangSo.DanhSachBuoi.IndexOf(x.Buoi ?? ""))
                   .ThenBy(x => x.MaLHP)
                   .ToList();

            // Số lớp mỗi giảng viên đang dạy trong học kỳ (mọi khoa) để cân đối khối lượng giảng dạy.
            ViewBag.SoLopTheoGV = db.LopHPs
                .Where(l => l.NamHoc == namHoc && l.HocKi == hocKi && l.MaGV != null)
                .GroupBy(l => l.MaGV)
                .Select(g => new { g.Key, SoLop = g.Count() })
                .ToList()
                .ToDictionary(x => x.Key, x => x.SoLop);
            ViewBag.DSGiangVien = db.GiangViens.Where(g => g.MaKhoa == maKhoa).OrderBy(g => g.MaGV).ToList();
            ViewBag.Khoa = khoa;
            ViewBag.NamHoc = namHoc;
            ViewBag.HocKi = hocKi;
            ViewBag.DSNamHoc = DanhSachNamHoc(maKhoa, namHoc);
            return View(ds);
        }

        /// <summary>
        /// Phân công (hoặc đổi) giảng viên dạy một lớp học phần của khoa. Chỉ đổi được khi bảng điểm còn "Đang nhập",
        /// giảng viên phải thuộc khoa và không bị trùng lịch (cùng năm học, học kỳ, thứ, buổi).
        /// </summary>
        [HttpPost]
        [ActionName("PhanCong")]
        [ValidateAntiForgeryToken]
        public ActionResult LuuPhanCong(string maLHP, string maGV)
        {
            var khoa = KhoaCuaToi();
            if (khoa == null) return new HttpStatusCodeResult(403, "Bạn không phải Trưởng khoa.");

            var lhp = string.IsNullOrEmpty(maLHP) ? null : db.LopHPs.Find(maLHP);
            if (lhp == null) return HttpNotFound();
            if (PhanQuyenHelper.KhoaCuaLop(lhp) != khoa.MaKhoa)
                return new HttpStatusCodeResult(403, "Lớp học phần không thuộc khoa bạn quản lý.");

            var quayLai = RedirectToAction("PhanCong", new { namHoc = lhp.NamHoc, hocKi = lhp.HocKi });

            if (!BangDiemHelper.DangNhap(lhp))
            {
                BaoLoi("Bảng điểm lớp " + maLHP + " đã gửi duyệt / công bố, không thể đổi giảng viên.");
                return quayLai;
            }

            maGV = (maGV ?? "").Trim();
            var gv = maGV.Length == 0 ? null : db.GiangViens.Find(maGV);
            if (gv == null || gv.MaKhoa != khoa.MaKhoa)
            {
                BaoLoi("Hãy chọn một giảng viên thuộc " + khoa.TenKhoa + ".");
                return quayLai;
            }
            if (lhp.MaGV == gv.MaGV)
            {
                ThongBao("Lớp " + maLHP + " đã do " + gv.HoTen + " phụ trách.");
                return quayLai;
            }

            if (!string.IsNullOrEmpty(lhp.Thu) && !string.IsNullOrEmpty(lhp.Buoi))
            {
                var trung = db.LopHPs
                    .Where(l => l.MaLHP != lhp.MaLHP && l.MaGV == gv.MaGV && l.NamHoc == lhp.NamHoc
                                && l.HocKi == lhp.HocKi && l.Thu == lhp.Thu && l.Buoi == lhp.Buoi)
                    .Select(l => l.MaLHP)
                    .FirstOrDefault();
                if (trung != null)
                {
                    BaoLoi(gv.HoTen + " đã dạy lớp " + trung + " vào " + lhp.Thu + " buổi " + lhp.Buoi.ToLower()
                           + " (" + lhp.HocKi + " " + lhp.NamHoc + "). Hãy chọn giảng viên khác.");
                    return quayLai;
                }
            }

            string gvCu = lhp.MaGV;
            lhp.MaGV = gv.MaGV;
            GhiNhatKy(NhatKyHelper.HanhDong.PhanCongGiangVien, lhp.MaLHP,
                      "Phân công " + gv.MaGV + " (" + gv.HoTen + ")" + (gvCu != null ? ", thay " + gvCu : "") + ".");
            db.SaveChanges();

            ThongBao("Đã phân công " + gv.HoTen + " dạy lớp " + maLHP + ".");
            return quayLai;
        }

        private Khoa KhoaCuaToi()
        {
            string maKhoa = MaKhoaTruongKhoa;
            return maKhoa == null ? null : db.Khoas.Find(maKhoa);
        }

        /// <summary>Mặc định là học kỳ hiện tại.</summary>
        private static void ChonHocKy(ref string namHoc, ref string hocKi)
        {
            if (!string.IsNullOrEmpty(namHoc) && !string.IsNullOrEmpty(hocKi)) return;
            var hk = HocKyHelper.HocKyHienTai(DateTime.Today);
            namHoc = hk.NamHoc;
            hocKi = hk.HocKi;
        }

        /// <summary>Các năm học có lớp của khoa, cộng năm học đang chọn; mới nhất trước.</summary>
        private List<string> DanhSachNamHoc(string maKhoa, string namHocDangChon)
        {
            var ds = db.LopHPs.Where(l => l.Monhoc.MaKhoa == maKhoa && l.NamHoc != null && l.NamHoc != "")
                .Select(l => l.NamHoc).Distinct().ToList();
            if (!string.IsNullOrEmpty(namHocDangChon) && !ds.Contains(namHocDangChon)) ds.Add(namHocDangChon);
            return ds.OrderByDescending(n => n).ToList();
        }
    }
}
