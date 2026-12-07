using System;
using System.Collections.Generic;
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
    public class MonHocController : BaseController
    {
        public ActionResult Index()
        {
            ViewBag.NextMaMH = SinhMaHelper.MaMHKeTiep(db);
            ViewBag.DSKhoa = db.Khoas.OrderBy(k => k.TenKhoa).ToList();
            return View(db.Monhocs.OrderBy(m => m.MaMH).ToList());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LuuThongTin(MonHocForm form)
        {
            // ModelState.IsValid đã gồm kiểm tra tổng tỷ lệ TX1 + TX2 + Thi = 100 (MonHocForm.Validate).
            if (!ModelState.IsValid)
            {
                BaoLoi(LoiModelState());
                return RedirectToAction("Index");
            }

            string maKhoa = string.IsNullOrWhiteSpace(form.MaKhoa) ? null : form.MaKhoa.Trim();
            if (maKhoa != null && db.Khoas.Find(maKhoa) == null)
            {
                BaoLoi("Khoa " + maKhoa + " không tồn tại.");
                return RedirectToAction("Index");
            }

            bool laSua = form.CheDo == CheDoForm.Sua;
            Monhoc monHoc;
            if (laSua)
            {
                monHoc = string.IsNullOrEmpty(form.MaMH) ? null : db.Monhocs.Find(form.MaMH);
                if (monHoc == null)
                {
                    BaoLoi("Không tìm thấy môn học cần cập nhật.");
                    return RedirectToAction("Index");
                }
            }
            else
            {
                monHoc = new Monhoc { MaMH = SinhMaHelper.MaMHKeTiep(db) };
                db.Monhocs.Add(monHoc);
            }

            bool doiTyLe = laSua && (monHoc.TyLeTX1 != form.TyLeTX1 || monHoc.TyLeTX2 != form.TyLeTX2 || monHoc.TyLeThi != form.TyLeThi);

            monHoc.TenMH = form.TenMH.Trim();
            monHoc.SoTinChi = form.SoTinChi.Value;
            monHoc.TyLeTX1 = form.TyLeTX1;
            monHoc.TyLeTX2 = form.TyLeTX2;
            monHoc.TyLeThi = form.TyLeThi;
            monHoc.MaKhoa = maKhoa;

            // Đổi tỷ lệ → tính lại điểm tổng kết các lớp của môn mà bảng điểm còn "Đang nhập" (dùng chung 1 công thức).
            // Bảng điểm đã gửi duyệt / đã công bố giữ nguyên kết quả đã duyệt; mỗi thay đổi được ghi lịch sử sửa điểm.
            if (doiTyLe)
            {
                var dsDiem = db.ChiTietLopHPs.Where(c => c.LopHP.MaMH == monHoc.MaMH && c.LopHP.TrangThaiBangDiem == TrangThaiBangDiem.DangNhap).ToList();
                foreach (var ct in dsDiem)
                {
                    double? tongKetCu = ct.DiemTongKet;
                    DiemHelper.CapNhatTongKet(ct, monHoc);
                    NhatKyHelper.GhiSuaDiem(db, ct.MaLHP, ct.MaSV, TenDangNhapHienTai,
                        BangDiemHelper.MoTaDoiTongKet(tongKetCu, ct.DiemTongKet), "Đổi tỷ lệ điểm môn " + monHoc.MaMH);
                }
            }

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                System.Diagnostics.Trace.TraceError("Lưu môn học lỗi: {0}", ex);
                BaoLoi("Không lưu được môn học. Vui lòng thử lại.");
                return RedirectToAction("Index");
            }

            ThongBao(laSua ? "Cập nhật môn học thành công." : "Thêm mới môn học thành công. Mã môn: " + monHoc.MaMH + ".");
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Import môn học. Cột: 1 Tên môn, 2 Số tín chỉ, 3 Tỷ lệ TX1, 4 Tỷ lệ TX2, 5 Tỷ lệ thi.
        /// Có dòng lỗi thì không nhập dòng nào và báo lỗi theo từng dòng.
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
                var dsMoi = new List<Monhoc>();
                var tenTrongFile = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                var tenDaCo = new HashSet<string>(db.Monhocs.Select(m => m.TenMH).Where(t => t != null).ToList(), StringComparer.OrdinalIgnoreCase);

                for (int row = 2; row <= ws.Dimension.End.Row; row++)
                {
                    string tenMH = ExcelHelper.LayChuoi(ws, row, 1);
                    int? soTC, t1, t2, tThi;
                    bool soTCOk = ExcelHelper.DocSoNguyen(ws, row, 2, out soTC);
                    bool t1Ok = ExcelHelper.DocSoNguyen(ws, row, 3, out t1);
                    bool t2Ok = ExcelHelper.DocSoNguyen(ws, row, 4, out t2);
                    bool tThiOk = ExcelHelper.DocSoNguyen(ws, row, 5, out tThi);

                    if (tenMH == "" && soTC == null && t1 == null && t2 == null && tThi == null && soTCOk && t1Ok && t2Ok && tThiOk) continue; // dòng trống

                    var loiDong = new List<string>();
                    if (tenMH == "") loiDong.Add("thiếu tên môn học");
                    else if (tenMH.Length > 100) loiDong.Add("tên môn học quá 100 ký tự");
                    else if (!tenTrongFile.Add(tenMH)) loiDong.Add("tên môn bị trùng với một dòng khác trong tệp");
                    else if (tenDaCo.Contains(tenMH)) loiDong.Add("môn học đã tồn tại trong hệ thống");

                    if (!soTCOk) loiDong.Add("số tín chỉ không phải số nguyên");
                    else if (soTC.HasValue && (soTC.Value < 1 || soTC.Value > 10)) loiDong.Add("số tín chỉ phải từ 1 đến 10");

                    if (!t1Ok || !t2Ok || !tThiOk)
                    {
                        loiDong.Add("tỷ lệ điểm phải là số nguyên");
                    }
                    else if (t1 == null && t2 == null && tThi == null)
                    {
                        t1 = HangSo.TyLeTX1MacDinh; t2 = HangSo.TyLeTX2MacDinh; tThi = HangSo.TyLeThiMacDinh;
                    }
                    else if (t1 == null || t2 == null || tThi == null)
                    {
                        loiDong.Add("phải nhập đủ cả 3 tỷ lệ TX1, TX2, Thi (hoặc để trống cả 3 để dùng mặc định "
                                    + HangSo.TyLeTX1MacDinh + "/" + HangSo.TyLeTX2MacDinh + "/" + HangSo.TyLeThiMacDinh + ")");
                    }
                    else if (t1 < 0 || t2 < 0 || tThi < 0 || t1 + t2 + tThi != 100)
                    {
                        loiDong.Add("tổng tỷ lệ TX1 + TX2 + Thi phải bằng 100 (đang là " + (t1 + t2 + tThi) + ")");
                    }

                    if (loiDong.Count > 0)
                    {
                        dsLoi.Add("Dòng " + row + ": " + string.Join("; ", loiDong) + ".");
                        continue;
                    }

                    dsMoi.Add(new Monhoc
                    {
                        MaMH = SinhMaHelper.MaMHKeTiep(db, dsMoi.Count),
                        TenMH = tenMH,
                        SoTinChi = soTC ?? HangSo.SoTinChiMacDinh,
                        TyLeTX1 = t1,
                        TyLeTX2 = t2,
                        TyLeThi = tThi
                    });
                }

                if (dsLoi.Count > 0)
                {
                    TempData["DanhSachLoi"] = dsLoi.Take(30).ToList();
                    BaoLoi("Chưa nhập môn học nào vì tệp có " + dsLoi.Count + " dòng lỗi. Hãy sửa các dòng dưới đây rồi nhập lại.");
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
                        db.Monhocs.AddRange(dsMoi);
                        db.SaveChanges();
                        tran.Commit();
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        System.Diagnostics.Trace.TraceError("Import môn học lỗi: {0}", ex);
                        BaoLoi("Lỗi khi lưu dữ liệu, chưa có môn học nào được thêm. Vui lòng thử lại.");
                        return RedirectToAction("Index");
                    }
                }

                ThongBao("Đã thêm thành công " + dsMoi.Count + " môn học từ tệp Excel.");
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult XuatExcel()
        {
            var dsMonHoc = db.Monhocs.OrderBy(m => m.MaMH).ToList();
            string[] tieuDe = { "Mã môn học", "Tên môn học", "Số tín chỉ", "Tỷ lệ TX1 (%)", "Tỷ lệ TX2 (%)", "Tỷ lệ Thi (%)" };
            var cacDong = dsMonHoc.Select(mh => new object[] { mh.MaMH, mh.TenMH, mh.SoTinChi, mh.TyLeTX1, mh.TyLeTX2, mh.TyLeThi });

            byte[] noiDung = ExcelHelper.TaoFile("DanhSachMonHoc", tieuDe, cacDong);
            return File(noiDung, ExcelHelper.ContentTypeXlsx, "DanhSachMonHoc_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Xoa(string id)
        {
            var mh = string.IsNullOrEmpty(id) ? null : db.Monhocs.Find(id);
            if (mh == null)
            {
                BaoLoi("Không tìm thấy môn học cần xóa.");
                return RedirectToAction("Index");
            }
            if (mh.LopHPs.Any())
            {
                BaoLoi("Không thể xóa vì môn học đã có lớp học phần.");
                return RedirectToAction("Index");
            }

            try
            {
                db.Monhocs.Remove(mh);
                db.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                System.Diagnostics.Trace.TraceError("Xóa môn học lỗi: {0}", ex);
                BaoLoi("Không thể xóa môn học này do còn dữ liệu liên quan.");
                return RedirectToAction("Index");
            }

            ThongBao("Xóa môn học thành công.");
            return RedirectToAction("Index");
        }
    }
}
