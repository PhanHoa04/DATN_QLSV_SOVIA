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
    // Mặc định: Phòng Đào tạo và Giảng viên. Các action chỉ dành cho Phòng Đào tạo gắn thêm [YeuCauQuyen(HangSo.Quyen.PhongDaoTao)]
    // (bộ lọc ở cấp action thay thế bộ lọc ở cấp controller).
    // Điểm chỉ do giảng viên phụ trách lớp nhập, khi bảng điểm đang ở trạng thái "Đang nhập";
    // duyệt / công bố / mở lại bảng điểm nằm ở BangDiemController.
    [YeuCauQuyen(HangSo.Quyen.PhongDaoTao, HangSo.Quyen.GiangVien)]
    public class LopHPController : BaseController
    {
        public ActionResult Index(string namHoc, string hocKi, string thu)
        {
            // Không tự khóa lớp trong request GET: lớp được khóa khi Phòng Đào tạo công bố bảng điểm.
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

            if (LaPhongDaoTao)
            {
                ViewBag.DSMonHoc = db.Monhocs.OrderBy(m => m.TenMH).ToList();
                ViewBag.DSGiangVien = db.GiangViens.OrderBy(g => g.HoTen).ToList();
                ViewBag.DefaultMaLHP = SinhMaHelper.MaLHPKeTiep(db, current.NamHoc, current.HocKi);
                ViewBag.DSNamHocChon = HocKyHelper.DanhSachNamHocChon(DateTime.Now)
                    .Union(namHocTrongDB.Where(HocKyHelper.NamHocHopLe))
                    .OrderBy(n => n).ToList();

                // Lớp đã quá hạn nộp điểm mà bảng điểm vẫn chưa gửi duyệt → Phòng Đào tạo nhắc giảng viên.
                var homNay = DateTime.Today;
                ViewBag.SoLopQuaHan = db.LopHPs.Where(l => l.TrangThaiBangDiem == TrangThaiBangDiem.DangNhap).ToList()
                    .Count(l => HocKyHelper.QuaHanNhapDiem(l, homNay));
            }

            return View(dsLop);
        }

        [HttpPost]
        [YeuCauQuyen(HangSo.Quyen.PhongDaoTao)]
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
                if (!BangDiemHelper.ChoPhepSuaLop(lhp))
                {
                    BaoLoi("Bảng điểm lớp " + lhp.MaLHP + " đang ở trạng thái \"" + TrangThaiBangDiem.ChuanHoa(lhp.TrangThaiBangDiem)
                           + "\" nên không thể sửa thông tin lớp.");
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
            lhp.SoBuoiHoc = form.SoBuoiHoc;

            if (doiMon)
            {
                // Đổi môn → tỷ lệ điểm đổi theo → tính lại điểm tổng kết của lớp.
                var monMoi = db.Monhocs.Find(form.MaMH);
                foreach (var ct in lhp.ChiTietLopHPs)
                {
                    double? tongKetCu = ct.DiemTongKet;
                    DiemHelper.CapNhatTongKet(ct, monMoi);
                    NhatKyHelper.GhiSuaDiem(db, lhp.MaLHP, ct.MaSV, TenDangNhapHienTai,
                        BangDiemHelper.MoTaDoiTongKet(tongKetCu, ct.DiemTongKet), "Đổi môn học của lớp sang " + form.MaMH);
                }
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
        [YeuCauQuyen(HangSo.Quyen.PhongDaoTao)]
        [ValidateAntiForgeryToken]
        public ActionResult Xoa(string id)
        {
            var lhp = string.IsNullOrEmpty(id) ? null : db.LopHPs.Find(id);
            if (lhp == null)
            {
                BaoLoi("Không tìm thấy lớp học phần cần xóa.");
                return RedirectToAction("Index");
            }
            if (!BangDiemHelper.ChoPhepSuaLop(lhp))
            {
                BaoLoi("Lớp " + lhp.MaLHP + " đã gửi duyệt / công bố bảng điểm nên không thể xóa.");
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

            ViewBag.CoTheNhapDiem = PhanQuyenHelper.CoTheNhapDiem(lhp, QuyenHienTai, MaGVHienTai);
            ViewBag.CoTheSuaDanhSach = LaPhongDaoTao && BangDiemHelper.ChoPhepSuaLop(lhp);
            if ((bool)ViewBag.CoTheSuaDanhSach)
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
        [YeuCauQuyen(HangSo.Quyen.PhongDaoTao)]
        [ValidateAntiForgeryToken]
        public ActionResult ThemNhieuSinhVien(string maLHP, string[] selectedMaSV)
        {
            var targetClass = string.IsNullOrEmpty(maLHP) ? null : db.LopHPs.Find(maLHP);
            if (targetClass == null) return HttpNotFound();
            if (!BangDiemHelper.ChoPhepSuaLop(targetClass))
            {
                BaoLoi("Bảng điểm lớp đã gửi duyệt / công bố, không thể thêm sinh viên.");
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
        [YeuCauQuyen(HangSo.Quyen.PhongDaoTao)]
        [ValidateAntiForgeryToken]
        public ActionResult XoaSinhVienKhoiLop(string maLHP, string maSV)
        {
            var lhp = string.IsNullOrEmpty(maLHP) ? null : db.LopHPs.Find(maLHP);
            if (lhp == null) return HttpNotFound();
            if (!BangDiemHelper.ChoPhepSuaLop(lhp))
            {
                BaoLoi("Bảng điểm lớp đã gửi duyệt / công bố, không thể xóa sinh viên khỏi lớp.");
                return RedirectToAction("DanhSachSinhVien", new { id = maLHP });
            }

            var ct = db.ChiTietLopHPs.FirstOrDefault(k => k.MaLHP == maLHP && k.MaSV == maSV);
            if (ct != null && ct.PhucKhaos.Any())
            {
                BaoLoi("Sinh viên " + maSV + " đã có đơn phúc khảo ở lớp này nên không thể xóa khỏi lớp.");
                return RedirectToAction("DanhSachSinhVien", new { id = maLHP });
            }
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
            if (!LaGiangVien || lhp.MaGV != MaGVHienTai)
                return new HttpStatusCodeResult(403, "Chỉ giảng viên phụ trách lớp mới được nhập điểm.");

            if (!BangDiemHelper.ChoPhepSuaDiem(lhp))
            {
                BaoLoi("Bảng điểm đang ở trạng thái \"" + TrangThaiBangDiem.ChuanHoa(lhp.TrangThaiBangDiem)
                       + "\", không thể sửa điểm. Cần Trưởng khoa / Phòng Đào tạo trả lại hoặc mở lại bảng điểm.");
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

            double? tx1Cu = ct.DiemTX1, tx2Cu = ct.DiemTX2, thiCu = ct.DiemThi, tongKetCu = ct.DiemTongKet;
            int? vangCu = ct.SoBuoiVang;

            // Ô để trống = chưa có điểm (null).
            ct.DiemTX1 = form.DiemTX1;
            ct.DiemTX2 = form.DiemTX2;
            ct.DiemThi = form.DiemThi;
            ct.SoBuoiVang = form.SoBuoiVang ?? 0;
            DiemHelper.CapNhatTongKet(ct, lhp.Monhoc);

            NhatKyHelper.GhiSuaDiem(db, lhp.MaLHP, ct.MaSV, TenDangNhapHienTai,
                BangDiemHelper.MoTaThayDoi(tx1Cu, tx2Cu, thiCu, vangCu, tongKetCu, ct), "Nhập điểm trên web");
            db.SaveChanges();
            ThongBao("Cập nhật điểm sinh viên " + ct.MaSV + " thành công.");
            return RedirectToAction("DanhSachSinhVien", new { id = lhp.MaLHP });
        }

        /// <summary>Mã lớp dự kiến cho form tạo lớp (mã thật được sinh lại ở server khi lưu).</summary>
        [HttpGet]
        [YeuCauQuyen(HangSo.Quyen.PhongDaoTao)]
        public JsonResult GetNextMaLHP(string namHoc, string hocKi)
        {
            return Json(new { code = SinhMaHelper.MaLHPKeTiep(db, namHoc, hocKi) ?? "" }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult XuatExcelSinhVien(string id)
        {
            var lhp = string.IsNullOrEmpty(id) ? null : db.LopHPs.Find(id);
            if (lhp == null) return HttpNotFound();
            // Giảng viên chỉ được xuất bảng điểm lớp mình phụ trách (Trưởng khoa: các lớp thuộc khoa).
            if (!CoTheXemLop(lhp)) return new HttpStatusCodeResult(403, "Bạn không có quyền xuất bảng điểm lớp này.");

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
        /// - Chỉ giảng viên phụ trách lớp, khi bảng điểm đang "Đang nhập"; chỉ cập nhật điểm SV đã có trong lớp
        ///   (danh sách lớp do Phòng Đào tạo quản lý). Mỗi dòng thay đổi được ghi vào lịch sử sửa điểm.
        /// - Có dòng lỗi thì không lưu dòng nào; lưu trong 1 transaction.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ImportExcelSinhVien(string maLHP, HttpPostedFileBase fileExcel)
        {
            var lhp = string.IsNullOrEmpty(maLHP) ? null : db.LopHPs.Find(maLHP);
            if (lhp == null) return HttpNotFound();
            if (!LaGiangVien || lhp.MaGV != MaGVHienTai)
                return new HttpStatusCodeResult(403, "Chỉ giảng viên phụ trách lớp mới được nhập điểm.");
            if (!BangDiemHelper.ChoPhepSuaDiem(lhp))
            {
                BaoLoi("Bảng điểm đang ở trạng thái \"" + TrangThaiBangDiem.ChuanHoa(lhp.TrangThaiBangDiem) + "\", không thể nhập điểm.");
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
                    if (!ctTrongLop.TryGetValue(maSV, out ct))
                    {
                        dsLoi.Add("Dòng " + row + ": sinh viên " + maSV + " không thuộc lớp này (danh sách lớp do Phòng Đào tạo quản lý).");
                        continue;
                    }

                    double? tx1Cu = ct.DiemTX1, tx2Cu = ct.DiemTX2, thiCu = ct.DiemThi, tongKetCu = ct.DiemTongKet;
                    int? vangCu = ct.SoBuoiVang;

                    // Chỉ ghi các ô có giá trị; ô trống giữ điểm cũ.
                    if (vang.HasValue) ct.SoBuoiVang = vang;
                    if (tx1.HasValue) ct.DiemTX1 = tx1;
                    if (tx2.HasValue) ct.DiemTX2 = tx2;
                    if (thi.HasValue) ct.DiemThi = thi;
                    DiemHelper.CapNhatTongKet(ct, lhp.Monhoc);
                    NhatKyHelper.GhiSuaDiem(db, lhp.MaLHP, ct.MaSV, TenDangNhapHienTai,
                        BangDiemHelper.MoTaThayDoi(tx1Cu, tx2Cu, thiCu, vangCu, tongKetCu, ct), "Nhập điểm từ Excel");
                    soCapNhat++;
                }

                if (dsLoi.Count > 0)
                {
                    TempData["DanhSachLoi"] = dsLoi.Take(30).ToList();
                    BaoLoi("Chưa lưu dữ liệu nào vì tệp có " + dsLoi.Count + " lỗi. Hãy sửa các dòng dưới đây rồi nhập lại.");
                    return RedirectToAction("DanhSachSinhVien", new { id = maLHP });
                }
                if (soCapNhat == 0)
                {
                    BaoLoi("Tệp Excel không có dòng dữ liệu nào.");
                    return RedirectToAction("DanhSachSinhVien", new { id = maLHP });
                }

                using (var tran = db.Database.BeginTransaction())
                {
                    try
                    {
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

                ThongBao("Đã cập nhật điểm cho " + soCapNhat + " sinh viên từ tệp Excel.");
            }
            return RedirectToAction("DanhSachSinhVien", new { id = maLHP });
        }
    }
}
