using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DATN_StudentMangement.Filters;
using DATN_StudentMangement.Helpers;
using DATN_StudentMangement.Models;
using OfficeOpenXml;

namespace DATN_StudentMangement.Controllers
{
    // Mặc định: Admin và Giảng viên. Các action chỉ dành cho Admin gắn thêm [YeuCauQuyen(HangSo.Quyen.Admin)]
    // (bộ lọc ở cấp action thay thế bộ lọc ở cấp controller).
    [YeuCauQuyen(HangSo.Quyen.Admin, HangSo.Quyen.GiangVien)]
    public class LopHPController : BaseController
    {
        public ActionResult Index(string namHoc, string hocKi, string thu)
        {
            // Không còn tự khóa lớp (ghi DB) trong request GET: Admin chủ động khóa bằng nút "Khóa các lớp quá hạn".
            var query = db.LopHPs.Include(l => l.Monhoc).Include(l => l.GiangVien).AsQueryable();

            if (LaGiangVien)
            {
                string maGV = MaGVHienTai;
                query = query.Where(l => l.MaGV == maGV);
            }

            if (!string.IsNullOrEmpty(namHoc)) query = query.Where(l => l.NamHoc == namHoc);
            if (!string.IsNullOrEmpty(hocKi)) query = query.Where(l => l.HocKi == hocKi);
            if (!string.IsNullOrEmpty(thu)) query = query.Where(l => l.Thu == thu);

            var dsLop = query.OrderByDescending(l => l.NamHoc).ThenBy(l => l.MaLHP).ToList();

            var namHocTrongDB = db.LopHPs.Select(l => l.NamHoc).Distinct().ToList();
            ViewBag.DSNamHoc = namHocTrongDB.Where(n => !string.IsNullOrEmpty(n)).OrderByDescending(n => n).ToList();
            ViewBag.DSHocKi = HangSo.HocKy.TatCa;
            ViewBag.DSThu = HangSo.DanhSachThu;
            ViewBag.DSBuoi = HangSo.DanhSachBuoi;

            var current = HocKyHelper.HocKyHienTai(DateTime.Now);
            ViewBag.CurrentNamHoc = current.NamHoc;
            ViewBag.CurrentHocKi = current.HocKi;
            ViewBag.SelectedNamHoc = namHoc;
            ViewBag.SelectedHocKi = hocKi;
            ViewBag.SelectedThu = thu;

            var maLop = dsLop.Select(l => l.MaLHP).ToList();
            ViewBag.SiSoHienTai = db.ChiTietLopHPs.Where(c => maLop.Contains(c.MaLHP))
                .GroupBy(c => c.MaLHP)
                .Select(g => new { g.Key, SoLuong = g.Count() })
                .ToDictionary(x => x.Key, x => x.SoLuong);

            if (LaAdmin)
            {
                ViewBag.DSMonHoc = db.Monhocs.OrderBy(m => m.TenMH).ToList();
                ViewBag.DSGiangVien = db.GiangViens.OrderBy(g => g.HoTen).ToList();
                ViewBag.DefaultMaLHP = SinhMaHelper.MaLHPKeTiep(db, current.NamHoc, current.HocKi);
                ViewBag.DSNamHocChon = HocKyHelper.DanhSachNamHocChon(DateTime.Now)
                    .Union(namHocTrongDB.Where(HocKyHelper.NamHocHopLe))
                    .OrderBy(n => n).ToList();

                var homNay = DateTime.Today;
                ViewBag.SoLopQuaHan = db.LopHPs.Where(l => l.TrangThai != HangSo.TrangThaiLop.DaKhoa).ToList()
                    .Count(l => HocKyHelper.QuaHanNhapDiem(l, homNay));
            }

            return View(dsLop);
        }

        [HttpPost]
        [YeuCauQuyen(HangSo.Quyen.Admin)]
        [ValidateAntiForgeryToken]
        public ActionResult LuuThongTin(LopHPForm form)
        {
            if (!ModelState.IsValid)
            {
                BaoLoi(LoiModelState());
                return RedirectToAction("Index");
            }
            if (!HocKyHelper.NamHocHopLe(form.NamHoc) || !HocKyHelper.HocKiHopLe(form.HocKi)
                || !HangSo.DanhSachThu.Contains(form.Thu) || !HangSo.DanhSachBuoi.Contains(form.Buoi))
            {
                BaoLoi("Năm học, học kỳ, thứ hoặc buổi học không hợp lệ.");
                return RedirectToAction("Index");
            }
            if (db.Monhocs.Find(form.MaMH) == null)
            {
                BaoLoi("Môn học không tồn tại.");
                return RedirectToAction("Index");
            }
            if (!string.IsNullOrEmpty(form.MaGV) && db.GiangViens.Find(form.MaGV) == null)
            {
                BaoLoi("Giảng viên không tồn tại.");
                return RedirectToAction("Index");
            }

            bool laSua = form.CheDo == CheDoForm.Sua;
            LopHP lhp = null;
            if (laSua)
            {
                lhp = string.IsNullOrEmpty(form.MaLHP) ? null : db.LopHPs.Find(form.MaLHP);
                if (lhp == null)
                {
                    BaoLoi("Không tìm thấy lớp học phần cần cập nhật.");
                    return RedirectToAction("Index");
                }
                if (lhp.TrangThai == HangSo.TrangThaiLop.DaKhoa)
                {
                    BaoLoi("Lớp " + lhp.MaLHP + " đã khóa nên không thể sửa. Hãy mở khóa lớp trước.");
                    return RedirectToAction("Index");
                }
                int soSVHienTai = lhp.ChiTietLopHPs.Count;
                if (form.SiSoToiDa.Value < soSVHienTai)
                {
                    BaoLoi("Sĩ số tối đa không được nhỏ hơn số sinh viên hiện có trong lớp (" + soSVHienTai + ").");
                    return RedirectToAction("Index");
                }
            }

            // Kiểm tra trùng lịch giảng viên (bỏ qua chính lớp đang sửa và các lớp đã khóa).
            if (!string.IsNullOrEmpty(form.MaGV))
            {
                string maHienTai = laSua ? lhp.MaLHP : "";
                var conflict = db.LopHPs.FirstOrDefault(l =>
                    l.MaGV == form.MaGV &&
                    l.NamHoc == form.NamHoc &&
                    l.HocKi == form.HocKi &&
                    l.Thu == form.Thu &&
                    l.Buoi == form.Buoi &&
                    l.TrangThai != HangSo.TrangThaiLop.DaKhoa &&
                    l.MaLHP != maHienTai);

                if (conflict != null)
                {
                    BaoLoi("Giảng viên đã có lịch dạy lớp " + conflict.MaLHP + " vào " + form.Thu + " - " + form.Buoi
                           + " (" + form.HocKi + ", " + form.NamHoc + "). Không thể xếp lịch trùng.");
                    return RedirectToAction("Index");
                }
            }

            if (!laSua)
            {
                // Mã do server sinh → hai Admin cùng mở form cũng không ghi đè lớp của nhau.
                lhp = new LopHP
                {
                    MaLHP = SinhMaHelper.MaLHPKeTiep(db, form.NamHoc, form.HocKi),
                    TrangThai = HangSo.TrangThaiLop.MoDangKy
                };
                db.LopHPs.Add(lhp);
            }

            bool doiMon = laSua && lhp.MaMH != form.MaMH;
            lhp.MaMH = form.MaMH;
            lhp.MaGV = string.IsNullOrEmpty(form.MaGV) ? null : form.MaGV;
            lhp.NamHoc = form.NamHoc;
            lhp.HocKi = form.HocKi;
            lhp.Thu = form.Thu;
            lhp.Buoi = form.Buoi;
            lhp.SiSoToiDa = form.SiSoToiDa;

            if (doiMon)
            {
                // Đổi môn → tỷ lệ điểm đổi theo → tính lại điểm tổng kết của lớp.
                var monMoi = db.Monhocs.Find(form.MaMH);
                foreach (var ct in lhp.ChiTietLopHPs) DiemHelper.CapNhatTongKet(ct, monMoi);
            }

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                System.Diagnostics.Trace.TraceError("Lưu lớp học phần lỗi: {0}", ex);
                BaoLoi("Không lưu được lớp học phần (mã lớp có thể vừa bị trùng do thao tác đồng thời). Vui lòng thử lại.");
                return RedirectToAction("Index");
            }

            ThongBao(laSua ? "Cập nhật lớp học phần thành công." : "Tạo lớp học phần " + lhp.MaLHP + " thành công.");
            return RedirectToAction("Index");
        }

        [HttpPost]
        [YeuCauQuyen(HangSo.Quyen.Admin)]
        [ValidateAntiForgeryToken]
        public ActionResult Xoa(string id)
        {
            var lhp = string.IsNullOrEmpty(id) ? null : db.LopHPs.Find(id);
            if (lhp == null)
            {
                BaoLoi("Không tìm thấy lớp học phần cần xóa.");
                return RedirectToAction("Index");
            }
            if (lhp.TrangThai == HangSo.TrangThaiLop.DaKhoa)
            {
                BaoLoi("Lớp " + lhp.MaLHP + " đã khóa nên không thể xóa.");
                return RedirectToAction("Index");
            }
            // Không cho xóa lớp đã có sinh viên/điểm (trước đây FK ON DELETE CASCADE xóa luôn toàn bộ điểm).
            if (lhp.ChiTietLopHPs.Any())
            {
                BaoLoi("Không thể xóa lớp " + lhp.MaLHP + " vì đã có sinh viên và điểm số. Hãy xóa sinh viên khỏi lớp trước.");
                return RedirectToAction("Index");
            }

            try
            {
                db.LopHPs.Remove(lhp);
                db.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                System.Diagnostics.Trace.TraceError("Xóa lớp học phần lỗi: {0}", ex);
                BaoLoi("Không thể xóa lớp này vì đã có dữ liệu sinh viên hoặc điểm số.");
                return RedirectToAction("Index");
            }

            ThongBao("Xóa lớp học phần thành công.");
            return RedirectToAction("Index");
        }

        [HttpPost]
        [YeuCauQuyen(HangSo.Quyen.Admin)]
        [ValidateAntiForgeryToken]
        public ActionResult KhoaLop(string id)
        {
            var lhp = string.IsNullOrEmpty(id) ? null : db.LopHPs.Find(id);
            if (lhp == null)
            {
                BaoLoi("Không tìm thấy lớp học phần.");
                return RedirectToAction("Index");
            }
            lhp.TrangThai = HangSo.TrangThaiLop.DaKhoa;
            db.SaveChanges();
            ThongBao("Đã khóa lớp " + lhp.MaLHP + ". Giảng viên không thể sửa điểm lớp này nữa.");
            return RedirectToAction("Index");
        }

        [HttpPost]
        [YeuCauQuyen(HangSo.Quyen.Admin)]
        [ValidateAntiForgeryToken]
        public ActionResult MoKhoaLop(string id)
        {
            var lhp = string.IsNullOrEmpty(id) ? null : db.LopHPs.Find(id);
            if (lhp == null)
            {
                BaoLoi("Không tìm thấy lớp học phần.");
                return RedirectToAction("Index");
            }
            lhp.TrangThai = HangSo.TrangThaiLop.MoDangKy;
            db.SaveChanges();
            ThongBao("Đã mở khóa lớp " + lhp.MaLHP + ". Có thể sửa thông tin lớp và nhập điểm lại.");
            return RedirectToAction("Index");
        }

        /// <summary>Khóa tất cả lớp đã quá hạn nộp điểm (kết thúc học kỳ + <see cref="HangSo.SoNgayHanNhapDiem"/> ngày).</summary>
        [HttpPost]
        [YeuCauQuyen(HangSo.Quyen.Admin)]
        [ValidateAntiForgeryToken]
        public ActionResult KhoaLopQuaHan()
        {
            var homNay = DateTime.Today;
            var dsQuaHan = db.LopHPs.Where(l => l.TrangThai != HangSo.TrangThaiLop.DaKhoa).ToList()
                .Where(l => HocKyHelper.QuaHanNhapDiem(l, homNay)).ToList();

            foreach (var lhp in dsQuaHan) lhp.TrangThai = HangSo.TrangThaiLop.DaKhoa;
            db.SaveChanges();

            ThongBao(dsQuaHan.Count == 0 ? "Không có lớp nào quá hạn nộp điểm." : "Đã khóa " + dsQuaHan.Count + " lớp quá hạn nộp điểm.");
            return RedirectToAction("Index");
        }

        public ActionResult DanhSachSinhVien(string id, string search)
        {
            var lhp = string.IsNullOrEmpty(id) ? null : db.LopHPs.Find(id);
            if (lhp == null) return HttpNotFound();
            if (!CoQuyenVoiLop(lhp)) return new HttpStatusCodeResult(403, "Bạn không có quyền truy cập lớp này.");

            ViewBag.LopHP = lhp;
            var query = db.ChiTietLopHPs.Include(c => c.Sinhvien).Where(k => k.MaLHP == id);
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(s => s.Sinhvien.HoTen.Contains(search) || s.MaSV.Contains(search));
            }

            var dsSinhVienTrongLop = query.OrderBy(c => c.MaSV).ToList();

            // Thống kê chỉ tính các SV đã có điểm tổng kết; SV "chưa có điểm" (null) không kéo điểm TB xuống.
            var dsCoDiem = dsSinhVienTrongLop.Where(s => s.DiemTongKet.HasValue).Select(s => s.DiemTongKet.Value).ToList();
            ViewBag.TongSinhVien = dsSinhVienTrongLop.Count;
            ViewBag.SoSVCoDiem = dsCoDiem.Count;
            ViewBag.DiemTrungBinh = dsCoDiem.Count > 0 ? (double?)Math.Round(dsCoDiem.Average(), 2) : null;
            ViewBag.TyLeDat = dsCoDiem.Count > 0 ? (double?)Math.Round(dsCoDiem.Count(d => d >= HangSo.DiemDat) * 100.0 / dsCoDiem.Count, 1) : null;
            ViewBag.SiSoHienTai = db.ChiTietLopHPs.Count(c => c.MaLHP == id);

            if (LaAdmin && lhp.TrangThai != HangSo.TrangThaiLop.DaKhoa)
            {
                ViewBag.DSSinhVienNgoaiLop = db.Sinhviens
                    .Where(s => !db.ChiTietLopHPs.Any(c => c.MaLHP == id && c.MaSV == s.MaSV))
                    .OrderBy(s => s.MaSV)
                    .ToList();
            }

            return View(dsSinhVienTrongLop);
        }

        private bool TrungLich(string maSV, LopHP lop)
        {
            string maLHP = lop.MaLHP, namHoc = lop.NamHoc, hocKi = lop.HocKi, thu = lop.Thu, buoi = lop.Buoi;
            return db.ChiTietLopHPs.Any(c => c.MaSV == maSV &&
                c.MaLHP != maLHP &&
                c.LopHP.NamHoc == namHoc &&
                c.LopHP.HocKi == hocKi &&
                c.LopHP.Thu == thu &&
                c.LopHP.Buoi == buoi);
        }

        [HttpPost]
        [YeuCauQuyen(HangSo.Quyen.Admin)]
        [ValidateAntiForgeryToken]
        public ActionResult ThemNhieuSinhVien(string maLHP, string[] selectedMaSV)
        {
            var targetClass = string.IsNullOrEmpty(maLHP) ? null : db.LopHPs.Find(maLHP);
            if (targetClass == null) return HttpNotFound();
            if (targetClass.TrangThai == HangSo.TrangThaiLop.DaKhoa)
            {
                BaoLoi("Lớp đã khóa, không thể thêm sinh viên.");
                return RedirectToAction("DanhSachSinhVien", new { id = maLHP });
            }
            if (selectedMaSV == null || selectedMaSV.Length == 0)
            {
                BaoLoi("Chưa chọn sinh viên nào.");
                return RedirectToAction("DanhSachSinhVien", new { id = maLHP });
            }

            var maDaChon = selectedMaSV.Where(m => !string.IsNullOrWhiteSpace(m)).Distinct().ToList();
            var maTrongLop = new HashSet<string>(db.ChiTietLopHPs.Where(c => c.MaLHP == maLHP).Select(c => c.MaSV).ToList(), StringComparer.OrdinalIgnoreCase);
            var svTonTai = db.Sinhviens.Where(s => maDaChon.Contains(s.MaSV)).Select(s => s.MaSV).ToList();

            var dsThem = new List<string>();
            int countConflict = 0;
            foreach (var maSV in svTonTai)
            {
                if (maTrongLop.Contains(maSV)) continue;
                if (TrungLich(maSV, targetClass)) { countConflict++; continue; }
                dsThem.Add(maSV);
            }

            if (targetClass.SiSoToiDa.HasValue && maTrongLop.Count + dsThem.Count > targetClass.SiSoToiDa.Value)
            {
                int conLai = Math.Max(0, targetClass.SiSoToiDa.Value - maTrongLop.Count);
                BaoLoi("Vượt sĩ số tối đa (" + targetClass.SiSoToiDa.Value + "): lớp chỉ còn " + conLai + " chỗ trống nhưng có "
                       + dsThem.Count + " sinh viên cần thêm. Chưa thêm sinh viên nào.");
                return RedirectToAction("DanhSachSinhVien", new { id = maLHP });
            }

            foreach (var maSV in dsThem)
            {
                // Sinh viên mới vào lớp: "chưa có điểm" (null), không phải điểm 0.
                db.ChiTietLopHPs.Add(new ChiTietLopHP
                {
                    MaLHP = targetClass.MaLHP,
                    MaSV = maSV,
                    DiemTX1 = null,
                    DiemTX2 = null,
                    DiemThi = null,
                    DiemTongKet = null,
                    SoBuoiVang = 0
                });
            }
            db.SaveChanges();

            ThongBao("Đã thêm thành công " + dsThem.Count + " sinh viên vào lớp.");
            if (countConflict > 0)
            {
                BaoLoi("Có " + countConflict + " sinh viên bị bỏ qua do trùng lịch (cùng thứ, buổi, học kỳ, năm học).");
            }
            return RedirectToAction("DanhSachSinhVien", new { id = maLHP });
        }

        [HttpPost]
        [YeuCauQuyen(HangSo.Quyen.Admin)]
        [ValidateAntiForgeryToken]
        public ActionResult XoaSinhVienKhoiLop(string maLHP, string maSV)
        {
            var lhp = string.IsNullOrEmpty(maLHP) ? null : db.LopHPs.Find(maLHP);
            if (lhp == null) return HttpNotFound();
            if (lhp.TrangThai == HangSo.TrangThaiLop.DaKhoa)
            {
                BaoLoi("Lớp đã khóa, không thể xóa sinh viên khỏi lớp.");
                return RedirectToAction("DanhSachSinhVien", new { id = maLHP });
            }

            var ct = db.ChiTietLopHPs.FirstOrDefault(k => k.MaLHP == maLHP && k.MaSV == maSV);
            if (ct != null)
            {
                db.ChiTietLopHPs.Remove(ct);
                db.SaveChanges();
                ThongBao("Đã xóa sinh viên " + maSV + " khỏi lớp.");
            }
            return RedirectToAction("DanhSachSinhVien", new { id = maLHP });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CapNhatDiem(CapNhatDiemForm form)
        {
            var lhp = form == null || string.IsNullOrEmpty(form.MaLHP) ? null : db.LopHPs.Find(form.MaLHP);
            if (lhp == null) return HttpNotFound();
            if (!CoQuyenVoiLop(lhp)) return new HttpStatusCodeResult(403, "Bạn không có quyền sửa điểm lớp này.");

            if (lhp.TrangThai == HangSo.TrangThaiLop.DaKhoa)
            {
                BaoLoi("Lớp đã khóa, không thể sửa điểm.");
                return RedirectToAction("DanhSachSinhVien", new { id = lhp.MaLHP });
            }
            if (!ModelState.IsValid)
            {
                BaoLoi("Sinh viên " + form.MaSV + ": " + LoiModelState());
                return RedirectToAction("DanhSachSinhVien", new { id = lhp.MaLHP });
            }

            var ct = db.ChiTietLopHPs.FirstOrDefault(k => k.MaLHP == lhp.MaLHP && k.MaSV == form.MaSV);
            if (ct == null)
            {
                BaoLoi("Sinh viên " + form.MaSV + " không thuộc lớp này.");
                return RedirectToAction("DanhSachSinhVien", new { id = lhp.MaLHP });
            }

            // Ô để trống = chưa có điểm (null).
            ct.DiemTX1 = form.DiemTX1;
            ct.DiemTX2 = form.DiemTX2;
            ct.DiemThi = form.DiemThi;
            ct.SoBuoiVang = form.SoBuoiVang ?? 0;
            DiemHelper.CapNhatTongKet(ct, lhp.Monhoc);

            db.SaveChanges();
            ThongBao("Cập nhật điểm sinh viên " + ct.MaSV + " thành công.");
            return RedirectToAction("DanhSachSinhVien", new { id = lhp.MaLHP });
        }

        /// <summary>Mã lớp dự kiến cho form tạo lớp (mã thật được sinh lại ở server khi lưu).</summary>
        [HttpGet]
        [YeuCauQuyen(HangSo.Quyen.Admin)]
        public JsonResult GetNextMaLHP(string namHoc, string hocKi)
        {
            return Json(new { code = SinhMaHelper.MaLHPKeTiep(db, namHoc, hocKi) ?? "" }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult XuatExcelSinhVien(string id)
        {
            var lhp = string.IsNullOrEmpty(id) ? null : db.LopHPs.Find(id);
            if (lhp == null) return HttpNotFound();
            // Giảng viên chỉ được xuất bảng điểm lớp mình phụ trách.
            if (!CoQuyenVoiLop(lhp)) return new HttpStatusCodeResult(403, "Bạn không có quyền xuất bảng điểm lớp này.");

            var dsSinhVien = db.ChiTietLopHPs.Include(c => c.Sinhvien).Where(c => c.MaLHP == id).OrderBy(c => c.MaSV).ToList();

            // Cùng thứ tự cột với file import điểm → có thể xuất ra, nhập điểm rồi nhập lại.
            string[] tieuDe = { "Mã SV", "Họ tên", "Số buổi vắng", "Điểm TX1", "Điểm TX2", "Điểm Thi", "Tổng kết", "Điểm chữ" };
            var cacDong = dsSinhVien.Select(item => new object[]
            {
                item.MaSV,
                item.Sinhvien != null ? item.Sinhvien.HoTen : "",
                item.SoBuoiVang,
                item.DiemTX1,
                item.DiemTX2,
                item.DiemThi,
                item.DiemTongKet,
                DiemHelper.DiemChu(item.DiemTongKet)
            });

            byte[] noiDung = ExcelHelper.TaoFile("DSSV_" + id, tieuDe, cacDong);
            return File(noiDung, ExcelHelper.ContentTypeXlsx, "DSSV_" + id + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx");
        }

        /// <summary>
        /// Import điểm. Cột: 1 Mã SV, 2 Họ tên (bỏ qua), 3 Số buổi vắng, 4 TX1, 5 TX2, 6 Thi.
        /// - Ô trống: giữ nguyên giá trị cũ (không ghi đè bằng 0).
        /// - Điểm phải trong [0, 10], số buổi vắng ≥ 0.
        /// - Giảng viên chỉ cập nhật điểm SV đã có trong lớp; Admin được thêm SV vào lớp (kiểm tra trùng lịch, sĩ số).
        /// - Có dòng lỗi thì không lưu dòng nào; lưu trong 1 transaction.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ImportExcelSinhVien(string maLHP, HttpPostedFileBase fileExcel)
        {
            var lhp = string.IsNullOrEmpty(maLHP) ? null : db.LopHPs.Find(maLHP);
            if (lhp == null) return HttpNotFound();
            if (!CoQuyenVoiLop(lhp)) return new HttpStatusCodeResult(403, "Bạn không có quyền nhập điểm lớp này.");
            if (lhp.TrangThai == HangSo.TrangThaiLop.DaKhoa)
            {
                BaoLoi("Lớp đã khóa, không thể nhập điểm.");
                return RedirectToAction("DanhSachSinhVien", new { id = maLHP });
            }

            string loi = ExcelHelper.KiemTraFile(fileExcel);
            if (loi != null)
            {
                BaoLoi(loi);
                return RedirectToAction("DanhSachSinhVien", new { id = maLHP });
            }

            ExcelPackage package;
            var ws = ExcelHelper.MoSheetDau(fileExcel, out package, out loi);
            using (package)
            {
                if (ws == null)
                {
                    BaoLoi(loi);
                    return RedirectToAction("DanhSachSinhVien", new { id = maLHP });
                }

                var ctTrongLop = db.ChiTietLopHPs.Where(c => c.MaLHP == lhp.MaLHP).ToList()
                    .ToDictionary(c => c.MaSV, StringComparer.OrdinalIgnoreCase);
                var maTrongFile = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                var dsLoi = new List<string>();
                var dsThem = new List<ChiTietLopHP>();
                int soCapNhat = 0;

                for (int row = 2; row <= ws.Dimension.End.Row; row++)
                {
                    string maSV = ExcelHelper.LayChuoi(ws, row, 1);

                    int? vang;
                    double? tx1, tx2, thi;
                    var loiDong = new List<string>();
                    if (!ExcelHelper.DocSoNguyen(ws, row, 3, out vang)) loiDong.Add("số buổi vắng phải là số nguyên");
                    else if (vang.HasValue && vang.Value < 0) loiDong.Add("số buổi vắng không được âm");
                    if (!ExcelHelper.DocSoThuc(ws, row, 4, out tx1)) loiDong.Add("điểm TX1 không phải số");
                    else if (!DiemHelper.HopLe(tx1)) loiDong.Add("điểm TX1 phải từ 0 đến 10");
                    if (!ExcelHelper.DocSoThuc(ws, row, 5, out tx2)) loiDong.Add("điểm TX2 không phải số");
                    else if (!DiemHelper.HopLe(tx2)) loiDong.Add("điểm TX2 phải từ 0 đến 10");
                    if (!ExcelHelper.DocSoThuc(ws, row, 6, out thi)) loiDong.Add("điểm thi không phải số");
                    else if (!DiemHelper.HopLe(thi)) loiDong.Add("điểm thi phải từ 0 đến 10");

                    if (maSV == "")
                    {
                        if (loiDong.Count == 0 && !vang.HasValue && !tx1.HasValue && !tx2.HasValue && !thi.HasValue) continue; // dòng trống
                        loiDong.Insert(0, "thiếu mã sinh viên");
                    }
                    else if (!maTrongFile.Add(maSV))
                    {
                        loiDong.Insert(0, "mã sinh viên " + maSV + " bị lặp lại trong tệp");
                    }

                    if (loiDong.Count > 0)
                    {
                        dsLoi.Add("Dòng " + row + ": " + string.Join("; ", loiDong) + ".");
                        continue;
                    }

                    ChiTietLopHP ct;
                    if (ctTrongLop.TryGetValue(maSV, out ct))
                    {
                        // Chỉ ghi các ô có giá trị; ô trống giữ điểm cũ.
                        if (vang.HasValue) ct.SoBuoiVang = vang;
                        if (tx1.HasValue) ct.DiemTX1 = tx1;
                        if (tx2.HasValue) ct.DiemTX2 = tx2;
                        if (thi.HasValue) ct.DiemThi = thi;
                        DiemHelper.CapNhatTongKet(ct, lhp.Monhoc);
                        soCapNhat++;
                        continue;
                    }

                    if (!LaAdmin)
                    {
                        dsLoi.Add("Dòng " + row + ": sinh viên " + maSV + " không thuộc lớp này (giảng viên chỉ được cập nhật điểm, không được thêm sinh viên).");
                        continue;
                    }

                    var sv = db.Sinhviens.Find(maSV);
                    if (sv == null)
                    {
                        dsLoi.Add("Dòng " + row + ": không tồn tại sinh viên có mã " + maSV + ".");
                        continue;
                    }
                    if (TrungLich(sv.MaSV, lhp))
                    {
                        dsLoi.Add("Dòng " + row + ": sinh viên " + sv.MaSV + " trùng lịch với lớp khác cùng thứ, buổi, học kỳ, năm học.");
                        continue;
                    }

                    dsThem.Add(new ChiTietLopHP
                    {
                        MaLHP = lhp.MaLHP,
                        MaSV = sv.MaSV,
                        SoBuoiVang = vang ?? 0,
                        DiemTX1 = tx1,
                        DiemTX2 = tx2,
                        DiemThi = thi,
                        DiemTongKet = DiemHelper.TinhDiemTongKet(tx1, tx2, thi, lhp.Monhoc)
                    });
                }

                if (dsThem.Count > 0 && lhp.SiSoToiDa.HasValue && ctTrongLop.Count + dsThem.Count > lhp.SiSoToiDa.Value)
                {
                    dsLoi.Add("Vượt sĩ số tối đa " + lhp.SiSoToiDa.Value + ": lớp đang có " + ctTrongLop.Count
                              + " sinh viên, tệp muốn thêm " + dsThem.Count + " sinh viên mới.");
                }

                if (dsLoi.Count > 0)
                {
                    TempData["DanhSachLoi"] = dsLoi.Take(30).ToList();
                    BaoLoi("Chưa lưu dữ liệu nào vì tệp có " + dsLoi.Count + " lỗi. Hãy sửa các dòng dưới đây rồi nhập lại.");
                    return RedirectToAction("DanhSachSinhVien", new { id = maLHP });
                }
                if (soCapNhat + dsThem.Count == 0)
                {
                    BaoLoi("Tệp Excel không có dòng dữ liệu nào.");
                    return RedirectToAction("DanhSachSinhVien", new { id = maLHP });
                }

                using (var tran = db.Database.BeginTransaction())
                {
                    try
                    {
                        db.ChiTietLopHPs.AddRange(dsThem);
                        db.SaveChanges();
                        tran.Commit();
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        System.Diagnostics.Trace.TraceError("Import điểm lỗi: {0}", ex);
                        BaoLoi("Lỗi khi lưu dữ liệu, chưa có thay đổi nào được lưu. Vui lòng thử lại.");
                        return RedirectToAction("DanhSachSinhVien", new { id = maLHP });
                    }
                }

                ThongBao("Đã cập nhật điểm cho " + soCapNhat + " sinh viên"
                         + (dsThem.Count > 0 ? ", thêm " + dsThem.Count + " sinh viên mới vào lớp" : "") + " từ tệp Excel.");
            }
            return RedirectToAction("DanhSachSinhVien", new { id = maLHP });
        }
    }
}
