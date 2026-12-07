using System;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;
using DATN_StudentMangement.Filters;
using DATN_StudentMangement.Helpers;
using DATN_StudentMangement.Models;

namespace DATN_StudentMangement.Controllers
{
    /// <summary>
    /// Xử lý đơn phúc khảo:
    ///  - Phòng Đào tạo tiếp nhận: chuyển cho giảng viên dạy lớp chấm lại, hoặc từ chối (kèm lý do);
    ///  - Giảng viên chấm lại bài thi: cập nhật điểm thi, tính lại điểm tổng kết, ghi lịch sử sửa điểm.
    /// Sinh viên gửi đơn ở Cổng sinh viên (CongSinhVienController).
    /// </summary>
    [YeuCauQuyen(HangSo.Quyen.PhongDaoTao, HangSo.Quyen.GiangVien)]
    public class PhucKhaoController : BaseController
    {
        /// <summary>Giá trị lọc "mọi trạng thái" (chuỗi rỗng bị MVC đổi thành null nên cần giá trị riêng).</summary>
        public const string TatCaTrangThai = "tatca";

        /// <summary>
        /// Phòng Đào tạo: mọi đơn; giảng viên: các đơn đã được chuyển về lớp mình dạy.
        /// Mặc định hiển thị các đơn đang chờ người xem xử lý.
        /// </summary>
        public ActionResult Index(string trangThai)
        {
            var q = from p in db.PhucKhaos
                    join l in db.LopHPs on p.MaLHP equals l.MaLHP
                    join s in db.Sinhviens on p.MaSV equals s.MaSV
                    join ct in db.ChiTietLopHPs on new { p.MaLHP, p.MaSV } equals new { ct.MaLHP, ct.MaSV }
                    select new { p, l, s, ct };

            string maGV = MaGVHienTai;
            if (LaGiangVien)
            {
                q = q.Where(x => x.l.MaGV == maGV
                                 && (x.p.TrangThai == TrangThaiPhucKhao.DaChuyenGV || x.p.TrangThai == TrangThaiPhucKhao.DaCoKetQua));
            }

            if (string.IsNullOrEmpty(trangThai))
            {
                trangThai = LaGiangVien ? TrangThaiPhucKhao.DaChuyenGV : TrangThaiPhucKhao.ChoTiepNhan;
            }
            if (trangThai != TatCaTrangThai)
            {
                string tt = trangThai;
                q = q.Where(x => x.p.TrangThai == tt);
            }

            var ds = q.OrderByDescending(x => x.p.NgayGui)
                .Select(x => new PhucKhaoDong
                {
                    PhucKhao = x.p,
                    HoTenSV = x.s.HoTen,
                    TenMH = x.l.Monhoc.TenMH,
                    MaGV = x.l.MaGV,
                    TenGV = x.l.GiangVien.HoTen,
                    NamHoc = x.l.NamHoc,
                    HocKi = x.l.HocKi,
                    DiemTongKet = x.ct.DiemTongKet
                })
                .ToList();

            // Số đơn theo trạng thái (cho các tab lọc).
            var dem = LaGiangVien
                ? from p in db.PhucKhaos
                  join l in db.LopHPs on p.MaLHP equals l.MaLHP
                  where l.MaGV == maGV
                        && (p.TrangThai == TrangThaiPhucKhao.DaChuyenGV || p.TrangThai == TrangThaiPhucKhao.DaCoKetQua)
                  select p
                : db.PhucKhaos;
            ViewBag.DemTheoTrangThai = dem.GroupBy(p => p.TrangThai).Select(g => new { g.Key, SoLuong = g.Count() })
                .ToList().ToDictionary(x => x.Key ?? "", x => x.SoLuong);
            ViewBag.TrangThai = trangThai;
            ViewBag.LaGiangVien = LaGiangVien;
            return View(ds);
        }

        /// <summary>Phòng Đào tạo chuyển đơn cho giảng viên dạy lớp chấm lại.</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [YeuCauQuyen(HangSo.Quyen.PhongDaoTao)]
        public ActionResult ChuyenGV(int id, string ghiChu)
        {
            var pk = db.PhucKhaos.Find(id);
            if (pk == null) return HttpNotFound();
            if (pk.TrangThai != TrangThaiPhucKhao.ChoTiepNhan)
            {
                BaoLoi("Đơn phúc khảo #" + id + " đã được xử lý.");
                return RedirectToAction("Index");
            }

            var lhp = db.LopHPs.Find(pk.MaLHP);
            if (lhp == null || string.IsNullOrEmpty(lhp.MaGV))
            {
                BaoLoi("Lớp " + pk.MaLHP + " chưa có giảng viên phụ trách, chưa chuyển được đơn.");
                return RedirectToAction("Index");
            }

            pk.TrangThai = TrangThaiPhucKhao.DaChuyenGV;
            pk.NgayChuyenGV = DateTime.Now;
            ghiChu = (ghiChu ?? "").Trim();
            if (ghiChu.Length > 0) pk.GhiChu = CatChuoi("Phòng Đào tạo: " + ghiChu, 500);
            GhiNhatKy(NhatKyHelper.HanhDong.ChuyenPhucKhao, pk.MaLHP,
                      "Đơn #" + id + " của " + pk.MaSV + " chuyển cho " + lhp.MaGV + ".");
            db.SaveChanges();

            ThongBao("Đã chuyển đơn phúc khảo #" + id + " cho giảng viên " + lhp.MaGV + ".");
            return RedirectToAction("Index");
        }

        /// <summary>Phòng Đào tạo từ chối đơn (không hợp lệ, quá hạn…) – bắt buộc ghi lý do để sinh viên biết.</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [YeuCauQuyen(HangSo.Quyen.PhongDaoTao)]
        public ActionResult TuChoi(int id, string lyDo)
        {
            var pk = db.PhucKhaos.Find(id);
            if (pk == null) return HttpNotFound();
            if (pk.TrangThai != TrangThaiPhucKhao.ChoTiepNhan && pk.TrangThai != TrangThaiPhucKhao.DaChuyenGV)
            {
                BaoLoi("Đơn phúc khảo #" + id + " đã có kết quả, không thể từ chối.");
                return RedirectToAction("Index");
            }

            lyDo = (lyDo ?? "").Trim();
            if (lyDo.Length < 5 || lyDo.Length > 450)
            {
                BaoLoi("Vui lòng ghi lý do từ chối (từ 5 đến 450 ký tự).");
                return RedirectToAction("Index");
            }

            pk.TrangThai = TrangThaiPhucKhao.TuChoi;
            pk.NgayXuLy = DateTime.Now;
            pk.NguoiXuLy = TenDangNhapHienTai;
            pk.GhiChu = CatChuoi("Từ chối: " + lyDo, 500);
            GhiNhatKy(NhatKyHelper.HanhDong.TuChoiPhucKhao, pk.MaLHP, "Đơn #" + id + " của " + pk.MaSV + ": " + lyDo);
            db.SaveChanges();

            ThongBao("Đã từ chối đơn phúc khảo #" + id + ".");
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Giảng viên dạy lớp nhập điểm thi sau khi chấm lại. Điểm tổng kết được tính lại theo tỷ lệ của môn;
        /// thay đổi được ghi vào lịch sử sửa điểm (kể cả khi bảng điểm đã công bố – đây là ngoại lệ hợp lệ duy nhất).
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [YeuCauQuyen(HangSo.Quyen.GiangVien)]
        public ActionResult ChamLai(int id, string diemThiMoi, string ghiChu)
        {
            var pk = db.PhucKhaos.Find(id);
            if (pk == null) return HttpNotFound();
            var lhp = db.LopHPs.Find(pk.MaLHP);
            if (lhp == null || lhp.MaGV != MaGVHienTai)
                return new HttpStatusCodeResult(403, "Bạn không dạy lớp học phần này.");
            if (pk.TrangThai != TrangThaiPhucKhao.DaChuyenGV)
            {
                BaoLoi("Đơn phúc khảo #" + id + " không ở trạng thái chờ giảng viên chấm.");
                return RedirectToAction("Index");
            }

            double diem;
            if (!DocDiem(diemThiMoi, out diem))
            {
                BaoLoi("Điểm thi sau phúc khảo phải là số từ 0 đến 10.");
                return RedirectToAction("Index");
            }

            var ct = db.ChiTietLopHPs.Find(pk.MaLHP, pk.MaSV);
            if (ct == null)
            {
                BaoLoi("Không tìm thấy điểm của sinh viên " + pk.MaSV + " trong lớp " + pk.MaLHP + ".");
                return RedirectToAction("Index");
            }

            double? tx1Cu = ct.DiemTX1, tx2Cu = ct.DiemTX2, thiCu = ct.DiemThi, tkCu = ct.DiemTongKet;
            int? vangCu = ct.SoBuoiVang;
            ct.DiemThi = diem;
            DiemHelper.CapNhatTongKet(ct, lhp.Monhoc);
            NhatKyHelper.GhiSuaDiem(db, ct.MaLHP, ct.MaSV, TenDangNhapHienTai,
                                    BangDiemHelper.MoTaThayDoi(tx1Cu, tx2Cu, thiCu, vangCu, tkCu, ct),
                                    "Phúc khảo (đơn #" + id + ")");

            ghiChu = (ghiChu ?? "").Trim();
            pk.DiemThiCu = thiCu;
            pk.DiemThiMoi = diem;
            pk.TrangThai = TrangThaiPhucKhao.DaCoKetQua;
            pk.NgayXuLy = DateTime.Now;
            pk.NguoiXuLy = TenDangNhapHienTai;
            if (ghiChu.Length > 0) pk.GhiChu = CatChuoi(ghiChu, 500);

            bool doiDiem = !thiCu.HasValue || Math.Abs(thiCu.Value - diem) > 1e-9;
            GhiNhatKy(NhatKyHelper.HanhDong.ChamPhucKhao, pk.MaLHP,
                      "Đơn #" + id + " của " + pk.MaSV + ": điểm thi " + DiemHelper.HienThi(thiCu) + " → " + DiemHelper.HienThi(diem)
                      + "; tổng kết " + DiemHelper.HienThi(tkCu) + " → " + DiemHelper.HienThi(ct.DiemTongKet) + ".");
            db.SaveChanges();

            ThongBao(doiDiem
                ? "Đã cập nhật kết quả phúc khảo: điểm thi " + DiemHelper.HienThi(thiCu) + " → " + DiemHelper.HienThi(diem) + "."
                : "Đã ghi kết quả phúc khảo: giữ nguyên điểm thi " + DiemHelper.HienThi(diem) + ".");
            return RedirectToAction("Index");
        }

        /// <summary>Đọc điểm 0–10, chấp nhận cả dấu phẩy và dấu chấm thập phân.</summary>
        private static bool DocDiem(string s, out double diem)
        {
            diem = 0;
            if (string.IsNullOrWhiteSpace(s)) return false;
            if (!double.TryParse(s.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out diem)) return false;
            if (double.IsNaN(diem) || diem < DiemHelper.DiemToiThieu || diem > DiemHelper.DiemToiDa) return false;
            diem = Math.Round(diem, 2, MidpointRounding.AwayFromZero);
            return true;
        }

        private static string CatChuoi(string s, int doDai)
        {
            return s == null || s.Length <= doDai ? s : s.Substring(0, doDai);
        }
    }
}
