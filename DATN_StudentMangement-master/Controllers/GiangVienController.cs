using System;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DATN_StudentMangement.Filters;
using DATN_StudentMangement.Helpers;
using DATN_StudentMangement.Models;

namespace DATN_StudentMangement.Controllers
{
    [YeuCauQuyen(HangSo.Quyen.PhongDaoTao)]
    public class GiangVienController : BaseController
    {
        public ActionResult Index(string hocHam, string hocVi)
        {
            ViewBag.DSHocHam = db.GiangViens.Select(g => g.HocHam).Distinct().Where(h => h != null && h != "").ToList();
            ViewBag.DSHocVi = db.GiangViens.Select(g => g.HocVi).Distinct().Where(h => h != null && h != "").ToList();

            // Mã GV dự kiến cho form thêm (mã thật được sinh lại ở server khi lưu).
            ViewBag.NextMaGV = SinhMaHelper.MaGVKeTiep(db);
            ViewBag.DSKhoa = db.Khoas.OrderBy(k => k.TenKhoa).ToList();

            var query = db.GiangViens.AsQueryable();
            if (!string.IsNullOrEmpty(hocHam)) query = query.Where(g => g.HocHam == hocHam);
            if (!string.IsNullOrEmpty(hocVi)) query = query.Where(g => g.HocVi == hocVi);

            return View(query.OrderBy(g => g.MaGV).ToList());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LuuThongTin(GiangVienForm form, HttpPostedFileBase fileAnh)
        {
            if (!ModelState.IsValid)
            {
                BaoLoi(LoiModelState());
                return RedirectToAction("Index");
            }
            if (!string.IsNullOrEmpty(form.GioiTinh) && !HangSo.DanhSachGioiTinh.Contains(form.GioiTinh))
            {
                BaoLoi("Giới tính không hợp lệ.");
                return RedirectToAction("Index");
            }
            string loiAnh = AnhDaiDienHelper.KiemTra(fileAnh);
            if (loiAnh != null)
            {
                BaoLoi(loiAnh);
                return RedirectToAction("Index");
            }

            string maKhoa = string.IsNullOrWhiteSpace(form.MaKhoa) ? null : form.MaKhoa.Trim();
            if (maKhoa != null && db.Khoas.Find(maKhoa) == null)
            {
                BaoLoi("Khoa " + maKhoa + " không tồn tại.");
                return RedirectToAction("Index");
            }

            bool laSua = form.CheDo == CheDoForm.Sua;
            if (laSua && !string.IsNullOrEmpty(form.MaGV)
                && db.Khoas.Any(k => k.MaTruongKhoa == form.MaGV && (maKhoa == null || k.MaKhoa != maKhoa)))
            {
                BaoLoi("Giảng viên " + form.MaGV + " đang là Trưởng khoa nên không thể chuyển sang khoa khác. Hãy đổi Trưởng khoa trước.");
                return RedirectToAction("Index");
            }
            if (!laSua && string.IsNullOrEmpty(form.MatKhau))
            {
                BaoLoi("Vui lòng đặt mật khẩu ban đầu (tối thiểu " + HangSo.DoDaiMatKhauToiThieu + " ký tự) cho tài khoản giảng viên.");
                return RedirectToAction("Index");
            }

            string anhMoi = null, anhCu = null;
            if (fileAnh != null && fileAnh.ContentLength > 0)
            {
                anhMoi = AnhDaiDienHelper.Luu(Server, fileAnh, AnhDaiDienHelper.ThuMucGiangVien, "GV");
            }

            string thongBao;
            // Thêm GV gồm 2 bước (tạo tài khoản → tạo hồ sơ GV) nên đặt trong 1 transaction:
            // lỗi ở bước nào thì cũng không để lại tài khoản "mồ côi".
            using (var tran = db.Database.BeginTransaction())
            {
                try
                {
                    GiangVien gv;
                    if (laSua)
                    {
                        gv = string.IsNullOrEmpty(form.MaGV) ? null : db.GiangViens.Find(form.MaGV);
                        if (gv == null)
                        {
                            tran.Rollback();
                            if (anhMoi != null) AnhDaiDienHelper.XoaAnhCu(Server, anhMoi, null);
                            BaoLoi("Không tìm thấy giảng viên cần cập nhật.");
                            return RedirectToAction("Index");
                        }

                        // Có nhập mật khẩu mới thì cập nhật tài khoản (băm PBKDF2).
                        if (!string.IsNullOrEmpty(form.MatKhau) && gv.MaTK.HasValue)
                        {
                            var tkCu = db.TaiKhoans.Find(gv.MaTK.Value);
                            if (tkCu != null) tkCu.MatKhau = MatKhauHelper.BamMatKhau(form.MatKhau);
                        }
                        thongBao = "Cập nhật giảng viên thành công.";
                    }
                    else
                    {
                        string maGV = SinhMaHelper.MaGVKeTiep(db);
                        if (db.TaiKhoans.Any(t => t.TenDangNhap == maGV))
                        {
                            tran.Rollback();
                            if (anhMoi != null) AnhDaiDienHelper.XoaAnhCu(Server, anhMoi, null);
                            BaoLoi("Tên đăng nhập " + maGV + " đã tồn tại. Vui lòng kiểm tra lại dữ liệu tài khoản.");
                            return RedirectToAction("Index");
                        }

                        var tk = new TaiKhoan
                        {
                            TenDangNhap = maGV,
                            MatKhau = MatKhauHelper.BamMatKhau(form.MatKhau),
                            Quyen = HangSo.Quyen.GiangVien,
                            HoTen = form.HoTen.Trim(),
                            HoatDong = true
                        };
                        db.TaiKhoans.Add(tk);
                        db.SaveChanges(); // lấy tk.Id

                        gv = new GiangVien { MaGV = maGV, MaTK = tk.Id };
                        db.GiangViens.Add(gv);
                        thongBao = "Thêm mới giảng viên thành công. Mã GV / tên đăng nhập: " + maGV + ".";
                    }

                    gv.HoTen = form.HoTen.Trim();
                    gv.GioiTinh = form.GioiTinh;
                    gv.NgaySinh = form.NgaySinh;
                    gv.SoDT = form.SoDT;
                    gv.Email = form.Email;
                    gv.ChuyenNganh = form.ChuyenNganh;
                    gv.HocHam = form.HocHam;
                    gv.HocVi = form.HocVi;
                    gv.MaKhoa = maKhoa;
                    if (laSua && gv.TaiKhoan != null) gv.TaiKhoan.HoTen = gv.HoTen;
                    if (anhMoi != null)
                    {
                        anhCu = gv.AnhDaiDien;
                        gv.AnhDaiDien = anhMoi;
                    }

                    db.SaveChanges();
                    tran.Commit();
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    System.Diagnostics.Trace.TraceError("Lưu giảng viên lỗi: {0}", ex);
                    if (anhMoi != null) AnhDaiDienHelper.XoaAnhCu(Server, anhMoi, null);
                    BaoLoi("Không lưu được giảng viên, dữ liệu chưa thay đổi. Vui lòng thử lại.");
                    return RedirectToAction("Index");
                }
            }

            if (anhCu != null) AnhDaiDienHelper.XoaAnhCu(Server, anhCu, AnhDangDuocDung);
            ThongBao(thongBao);
            return RedirectToAction("Index");
        }

        private bool AnhDangDuocDung(string duongDan)
        {
            return db.Sinhviens.Any(s => s.AnhDaiDien == duongDan) || db.GiangViens.Any(g => g.AnhDaiDien == duongDan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Xoa(string id)
        {
            var gv = string.IsNullOrEmpty(id) ? null : db.GiangViens.Find(id);
            if (gv == null)
            {
                BaoLoi("Không tìm thấy giảng viên cần xóa.");
                return RedirectToAction("Index");
            }
            if (gv.LopHPs.Any())
            {
                BaoLoi("Không thể xóa vì giảng viên đang phụ trách lớp học phần.");
                return RedirectToAction("Index");
            }
            if (db.Khoas.Any(k => k.MaTruongKhoa == gv.MaGV) || db.LopHanhChinhs.Any(l => l.MaGVCoVan == gv.MaGV))
            {
                BaoLoi("Không thể xóa vì giảng viên đang là Trưởng khoa hoặc cố vấn học tập. Hãy đổi người phụ trách trước.");
                return RedirectToAction("Index");
            }

            string anh = gv.AnhDaiDien;
            try
            {
                var tk = gv.MaTK.HasValue ? db.TaiKhoans.Find(gv.MaTK.Value) : null;
                db.GiangViens.Remove(gv);
                if (tk != null) db.TaiKhoans.Remove(tk);
                db.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                System.Diagnostics.Trace.TraceError("Xóa giảng viên lỗi: {0}", ex);
                BaoLoi("Không thể xóa giảng viên này do còn dữ liệu liên quan.");
                return RedirectToAction("Index");
            }

            AnhDaiDienHelper.XoaAnhCu(Server, anh, AnhDangDuocDung);
            ThongBao("Xóa giảng viên thành công.");
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult XuatExcel()
        {
            var dsGiangVien = db.GiangViens.OrderBy(g => g.MaGV).ToList();
            string[] tieuDe = { "Mã GV", "Họ và tên", "Giới tính", "Ngày sinh", "Số điện thoại", "Email", "Học hàm", "Học vị", "Chuyên ngành" };
            var cacDong = dsGiangVien.Select(g => new object[]
            {
                g.MaGV, g.HoTen, g.GioiTinh,
                g.NgaySinh.HasValue ? g.NgaySinh.Value.ToString("dd/MM/yyyy") : "",
                g.SoDT, g.Email, g.HocHam, g.HocVi, g.ChuyenNganh
            });

            byte[] noiDung = ExcelHelper.TaoFile("DanhSachGiangVien", tieuDe, cacDong);
            return File(noiDung, ExcelHelper.ContentTypeXlsx, "DanhSachGiangVien_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx");
        }
    }
}
