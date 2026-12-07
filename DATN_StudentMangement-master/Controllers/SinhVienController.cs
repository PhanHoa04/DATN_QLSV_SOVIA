using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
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
    [YeuCauQuyen(HangSo.Quyen.PhongDaoTao)]
    public class SinhVienController : BaseController
    {
        public ActionResult Index(string khoa, string nganh, string trangThai)
        {
            ViewBag.DSKhoa = db.Sinhviens.Select(s => s.KhoaNhapHoc).Distinct().Where(k => k != null && k != "").OrderBy(k => k).ToList();
            ViewBag.DSNganh = db.Sinhviens.Select(s => s.NganhHoc).Distinct().Where(n => n != null && n != "").OrderBy(n => n).ToList();
            ViewBag.DSTrangThai = HangSo.TrangThaiSV.TatCa;
            ViewBag.DSLopHanhChinh = db.LopHanhChinhs.OrderBy(l => l.MaLop).ToList();

            var dsSinhVien = LocSinhVien(khoa, nganh, trangThai).ToList();

            ViewBag.TongSinhVien = dsSinhVien.Count;
            ViewBag.DangHoc = dsSinhVien.Count(s => s.TrangThaiHocTap == HangSo.TrangThaiSV.DangHoc);
            ViewBag.DaTotNghiep = dsSinhVien.Count(s => s.TrangThaiHocTap == HangSo.TrangThaiSV.DaTotNghiep);
            ViewBag.BaoLuu = dsSinhVien.Count(s => s.TrangThaiHocTap == HangSo.TrangThaiSV.BaoLuu);
            ViewBag.DinhChi = dsSinhVien.Count(s => s.TrangThaiHocTap == HangSo.TrangThaiSV.DinhChi);

            return View(dsSinhVien);
        }

        private IQueryable<Sinhvien> LocSinhVien(string khoa, string nganh, string trangThai)
        {
            var query = db.Sinhviens.AsQueryable();
            if (!string.IsNullOrEmpty(khoa)) query = query.Where(s => s.KhoaNhapHoc == khoa);
            if (!string.IsNullOrEmpty(nganh)) query = query.Where(s => s.NganhHoc == nganh);
            if (!string.IsNullOrEmpty(trangThai)) query = query.Where(s => s.TrangThaiHocTap == trangThai);
            return query.OrderBy(s => s.MaSV);
        }

        /// <summary>Mã SV dự kiến (chỉ để hiển thị trên form; mã thật được sinh lại ở server khi lưu).</summary>
        [HttpGet]
        public JsonResult GetNextMaSV(string khoa)
        {
            string khoaChuan = SinhMaHelper.ChuanHoaKhoa(khoa);
            string ma = khoaChuan == null ? "" : SinhMaHelper.MaSVKeTiep(db, khoaChuan);
            return Json(new { code = ma, khoa = khoaChuan ?? "" }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LuuThongTin(SinhVienForm form, HttpPostedFileBase fileAnh)
        {
            if (!ModelState.IsValid)
            {
                BaoLoi(LoiModelState());
                return RedirectToAction("Index");
            }

            string khoa = SinhMaHelper.ChuanHoaKhoa(form.KhoaNhapHoc);
            if (khoa == null)
            {
                BaoLoi("Khóa nhập học không hợp lệ. Hãy nhập dạng K17 hoặc K17 (2022-2026).");
                return RedirectToAction("Index");
            }
            if (!string.IsNullOrEmpty(form.GioiTinh) && !HangSo.DanhSachGioiTinh.Contains(form.GioiTinh))
            {
                BaoLoi("Giới tính không hợp lệ.");
                return RedirectToAction("Index");
            }
            if (!string.IsNullOrEmpty(form.TrangThaiHocTap) && !HangSo.TrangThaiSV.TatCa.Contains(form.TrangThaiHocTap))
            {
                BaoLoi("Trạng thái học tập không hợp lệ.");
                return RedirectToAction("Index");
            }
            string maLop = string.IsNullOrWhiteSpace(form.MaLop) ? null : form.MaLop.Trim();
            if (maLop != null && db.LopHanhChinhs.Find(maLop) == null)
            {
                BaoLoi("Lớp hành chính " + maLop + " không tồn tại.");
                return RedirectToAction("Index");
            }
            string loiAnh = AnhDaiDienHelper.KiemTra(fileAnh);
            if (loiAnh != null)
            {
                BaoLoi(loiAnh);
                return RedirectToAction("Index");
            }

            Sinhvien sv;
            bool laSua = form.CheDo == CheDoForm.Sua;
            if (laSua)
            {
                sv = string.IsNullOrEmpty(form.MaSV) ? null : db.Sinhviens.Find(form.MaSV);
                if (sv == null)
                {
                    BaoLoi("Không tìm thấy sinh viên cần cập nhật.");
                    return RedirectToAction("Index");
                }
            }
            else
            {
                // Thêm mới: mã luôn do server sinh, không dùng mã client gửi lên → không bao giờ ghi đè bản ghi đã có.
                sv = new Sinhvien { MaSV = SinhMaHelper.MaSVKeTiep(db, khoa) };
                db.Sinhviens.Add(sv);
            }

            sv.HoTen = form.HoTen.Trim();
            sv.GioiTinh = form.GioiTinh;
            sv.NgaySinh = form.NgaySinh;
            sv.SoDT = form.SoDT;
            sv.Email = form.Email;
            sv.KhoaNhapHoc = khoa;
            sv.NganhHoc = form.NganhHoc;
            sv.TrangThaiHocTap = string.IsNullOrEmpty(form.TrangThaiHocTap) ? HangSo.TrangThaiSV.DangHoc : form.TrangThaiHocTap;
            sv.MaLop = maLop;

            // Sinh viên mới được cấp tài khoản ngay: tên đăng nhập = mã SV, mật khẩu ban đầu = mã SV (buộc đổi khi đăng nhập lần đầu).
            bool daTaoTaiKhoan = !laSua && TaiKhoanSinhVienHelper.TaoNeuChuaCo(db, sv);
            if (laSua && sv.TaiKhoan != null) sv.TaiKhoan.HoTen = sv.HoTen;

            string anhCu = null, anhMoi = null;
            if (fileAnh != null && fileAnh.ContentLength > 0)
            {
                anhCu = sv.AnhDaiDien;
                anhMoi = AnhDaiDienHelper.Luu(Server, fileAnh, AnhDaiDienHelper.ThuMucSinhVien, "SV");
                sv.AnhDaiDien = anhMoi;
            }

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                System.Diagnostics.Trace.TraceError("Lưu sinh viên lỗi: {0}", ex);
                if (anhMoi != null) AnhDaiDienHelper.XoaAnhCu(Server, anhMoi, null);
                BaoLoi("Không lưu được dữ liệu (mã sinh viên có thể vừa bị trùng do thao tác đồng thời). Vui lòng thử lại.");
                return RedirectToAction("Index");
            }

            if (anhCu != null) AnhDaiDienHelper.XoaAnhCu(Server, anhCu, AnhDangDuocDung);

            ThongBao(laSua ? "Cập nhật thông tin sinh viên thành công."
                           : "Thêm mới sinh viên thành công. Mã sinh viên: " + sv.MaSV + "."
                             + (daTaoTaiKhoan ? " Tài khoản đăng nhập: " + sv.MaSV + ", mật khẩu ban đầu là mã sinh viên." : ""));
            return RedirectToAction("Index");
        }

        private bool AnhDangDuocDung(string duongDan)
        {
            return db.Sinhviens.Any(s => s.AnhDaiDien == duongDan) || db.GiangViens.Any(g => g.AnhDaiDien == duongDan);
        }

        /// <summary>
        /// Import danh sách sinh viên. Cột: 1 Họ tên, 2 Giới tính, 3 Ngày sinh, 4 SĐT, 5 Email, 6 Khóa, 7 Ngành, 8 Trạng thái.
        /// Kiểm tra toàn bộ tệp trước; nếu có dòng lỗi thì không nhập dòng nào và báo lỗi theo từng dòng.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ImportExcel(HttpPostedFileBase fileExcel)
        {
            string loi = ExcelHelper.KiemTraFile(fileExcel);
            if (loi != null)
            {
                BaoLoi(loi);
                return RedirectToAction("Index");
            }

            ExcelPackage package;
            var ws = ExcelHelper.MoSheetDau(fileExcel, out package, out loi);
            using (package)
            {
                if (ws == null)
                {
                    BaoLoi(loi);
                    return RedirectToAction("Index");
                }

                var dsLoi = new List<string>();
                var dsMoi = new List<Sinhvien>();
                var emailTrongFile = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                var soMaDaCap = new Dictionary<string, int>();
                var kiemTraEmail = new EmailAddressAttribute();

                for (int row = 2; row <= ws.Dimension.End.Row; row++)
                {
                    string hoTen = ExcelHelper.LayChuoi(ws, row, 1);
                    string gioiTinh = ExcelHelper.LayChuoi(ws, row, 2);
                    string soDT = ExcelHelper.LayChuoi(ws, row, 4);
                    string email = ExcelHelper.LayChuoi(ws, row, 5);
                    string khoaNhap = ExcelHelper.LayChuoi(ws, row, 6);
                    string nganh = ExcelHelper.LayChuoi(ws, row, 7);
                    string trangThai = ExcelHelper.LayChuoi(ws, row, 8);

                    if (hoTen == "" && khoaNhap == "" && email == "" && soDT == "" && nganh == "") continue; // dòng trống

                    var loiDong = new List<string>();
                    if (hoTen == "") loiDong.Add("thiếu họ tên");
                    else if (hoTen.Length > 100) loiDong.Add("họ tên quá 100 ký tự");

                    string khoa = SinhMaHelper.ChuanHoaKhoa(khoaNhap);
                    if (khoa == null) loiDong.Add("khóa \"" + khoaNhap + "\" không hợp lệ (ví dụ đúng: K17)");

                    if (gioiTinh != "" && !HangSo.DanhSachGioiTinh.Contains(gioiTinh)) loiDong.Add("giới tính phải là Nam hoặc Nữ");

                    DateTime? ngaySinh;
                    if (!ExcelHelper.DocNgay(ws, row, 3, out ngaySinh)) loiDong.Add("ngày sinh không hợp lệ (dùng dạng dd/MM/yyyy)");

                    if (soDT.Length > 15) loiDong.Add("số điện thoại quá 15 ký tự");

                    if (email != "")
                    {
                        if (email.Length > 100 || !kiemTraEmail.IsValid(email)) loiDong.Add("email không hợp lệ");
                        else if (!emailTrongFile.Add(email)) loiDong.Add("email bị trùng với một dòng khác trong tệp");
                        else if (db.Sinhviens.Any(s => s.Email == email)) loiDong.Add("email đã tồn tại trong hệ thống");
                    }

                    if (trangThai == "Tốt nghiệp") trangThai = HangSo.TrangThaiSV.DaTotNghiep;
                    if (trangThai == "") trangThai = HangSo.TrangThaiSV.DangHoc;
                    else if (!HangSo.TrangThaiSV.TatCa.Contains(trangThai)) loiDong.Add("trạng thái \"" + trangThai + "\" không hợp lệ");

                    if (nganh.Length > 100) loiDong.Add("ngành học quá 100 ký tự");

                    if (loiDong.Count > 0)
                    {
                        dsLoi.Add("Dòng " + row + ": " + string.Join("; ", loiDong) + ".");
                        continue;
                    }

                    string tienTo = SinhMaHelper.TienToMaSV(khoa);
                    int daCap;
                    soMaDaCap.TryGetValue(tienTo, out daCap);
                    soMaDaCap[tienTo] = daCap + 1;

                    dsMoi.Add(new Sinhvien
                    {
                        MaSV = SinhMaHelper.MaSVKeTiep(db, khoa, daCap),
                        HoTen = hoTen,
                        GioiTinh = gioiTinh == "" ? null : gioiTinh,
                        NgaySinh = ngaySinh,
                        SoDT = soDT == "" ? null : soDT,
                        Email = email == "" ? null : email,
                        KhoaNhapHoc = khoa,
                        NganhHoc = nganh == "" ? null : nganh,
                        TrangThaiHocTap = trangThai
                    });
                }

                if (dsLoi.Count > 0)
                {
                    TempData["DanhSachLoi"] = dsLoi.Take(30).ToList();
                    BaoLoi("Chưa nhập sinh viên nào vì tệp có " + dsLoi.Count + " dòng lỗi. Hãy sửa các dòng dưới đây rồi nhập lại.");
                    return RedirectToAction("Index");
                }
                if (dsMoi.Count == 0)
                {
                    BaoLoi("Tệp Excel không có dòng dữ liệu nào.");
                    return RedirectToAction("Index");
                }

                using (var tran = db.Database.BeginTransaction())
                {
                    try
                    {
                        db.Sinhviens.AddRange(dsMoi);
                        foreach (var svMoi in dsMoi) TaiKhoanSinhVienHelper.TaoNeuChuaCo(db, svMoi);
                        db.SaveChanges();
                        tran.Commit();
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        System.Diagnostics.Trace.TraceError("Import sinh viên lỗi: {0}", ex);
                        BaoLoi("Lỗi khi lưu dữ liệu, chưa có sinh viên nào được thêm. Vui lòng thử lại.");
                        return RedirectToAction("Index");
                    }
                }

                ThongBao("Đã thêm thành công " + dsMoi.Count + " sinh viên từ tệp Excel (kèm tài khoản đăng nhập: tên đăng nhập và mật khẩu ban đầu là mã sinh viên).");
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult XuatExcel(string khoa, string nganh, string trangThai)
        {
            var dsSinhVien = LocSinhVien(khoa, nganh, trangThai).ToList();
            string[] tieuDe = { "Mã SV", "Họ và tên", "Giới tính", "Ngày sinh", "Số điện thoại", "Email", "Khóa", "Ngành học", "Trạng thái", "Lớp" };
            var cacDong = dsSinhVien.Select(sv => new object[]
            {
                sv.MaSV, sv.HoTen, sv.GioiTinh,
                sv.NgaySinh.HasValue ? sv.NgaySinh.Value.ToString("dd/MM/yyyy") : "",
                sv.SoDT, sv.Email, sv.KhoaNhapHoc, sv.NganhHoc, sv.TrangThaiHocTap, sv.MaLop
            });

            byte[] noiDung = ExcelHelper.TaoFile("DanhSachSinhVien", tieuDe, cacDong);
            return File(noiDung, ExcelHelper.ContentTypeXlsx, "DanhSachSinhVien_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Xoa(string id)
        {
            var sv = string.IsNullOrEmpty(id) ? null : db.Sinhviens.Find(id);
            if (sv == null)
            {
                BaoLoi("Không tìm thấy sinh viên cần xóa.");
                return RedirectToAction("Index");
            }
            if (sv.ChiTietLopHPs.Any())
            {
                BaoLoi("Không thể xóa vì sinh viên đã tham gia lớp học phần.");
                return RedirectToAction("Index");
            }

            string anh = sv.AnhDaiDien;
            try
            {
                // Xóa luôn tài khoản đăng nhập của sinh viên (EF xóa hồ sơ trước, tài khoản sau theo khóa ngoại).
                var tk = sv.MaTK.HasValue ? db.TaiKhoans.Find(sv.MaTK.Value) : null;
                db.Sinhviens.Remove(sv);
                if (tk != null && tk.Quyen == HangSo.Quyen.SinhVien) db.TaiKhoans.Remove(tk);
                db.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                System.Diagnostics.Trace.TraceError("Xóa sinh viên lỗi: {0}", ex);
                BaoLoi("Không thể xóa sinh viên này do còn dữ liệu liên quan.");
                return RedirectToAction("Index");
            }

            AnhDaiDienHelper.XoaAnhCu(Server, anh, AnhDangDuocDung);
            ThongBao("Xóa sinh viên thành công.");
            return RedirectToAction("Index");
        }
    }
}
