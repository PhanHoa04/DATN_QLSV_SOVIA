using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using DATN_StudentMangement.Filters;
using DATN_StudentMangement.Helpers;
using DATN_StudentMangement.Models;

namespace DATN_StudentMangement.Controllers
{
    /// <summary>
    /// Quy trình duyệt bảng điểm hai cấp:
    ///   Giảng viên gửi (Đang nhập → Chờ duyệt) → Trưởng khoa duyệt (→ Đã duyệt) hoặc trả lại (→ Đang nhập, kèm lý do)
    ///   → Phòng Đào tạo công bố (→ Đã công bố: sinh viên xem được, điểm bị khóa) hoặc trả lại.
    /// Phòng Đào tạo có thể mở lại bảng điểm đã công bố khi cần sửa sai sót (bắt buộc ghi lý do).
    /// </summary>
    [YeuCauQuyen(HangSo.Quyen.GiangVien, HangSo.Quyen.PhongDaoTao, HangSo.Quyen.LanhDao)]
    public class BangDiemController : BaseController
    {
        private static readonly string[] HanhDongQuyTrinh =
        {
            NhatKyHelper.HanhDong.PhanCongGiangVien,
            NhatKyHelper.HanhDong.GuiDuyet,
            NhatKyHelper.HanhDong.DuyetBangDiem,
            NhatKyHelper.HanhDong.TraLaiBangDiem,
            NhatKyHelper.HanhDong.CongBoBangDiem,
            NhatKyHelper.HanhDong.MoLaiBangDiem
        };

        /// <summary>
        /// Danh sách bảng điểm theo phạm vi: Phòng Đào tạo / Lãnh đạo – toàn trường;
        /// giảng viên – lớp mình dạy (phamVi = "cuatoi") hoặc lớp thuộc khoa mình làm Trưởng khoa (phamVi = "khoa").
        /// </summary>
        public ActionResult Index(string trangThai, string namHoc, string hocKi, string maKhoa, string phamVi)
        {
            var q = db.LopHPs.AsQueryable();
            string khoaTK = MaKhoaTruongKhoa;

            if (LaGiangVien)
            {
                if (phamVi == "khoa" && khoaTK != null)
                {
                    q = q.Where(l => l.Monhoc.MaKhoa == khoaTK);
                }
                else
                {
                    phamVi = "cuatoi";
                    string maGV = MaGVHienTai;
                    q = q.Where(l => l.MaGV == maGV);
                }
            }
            else if (!string.IsNullOrEmpty(maKhoa))
            {
                q = q.Where(l => l.Monhoc.MaKhoa == maKhoa);
            }

            if (!string.IsNullOrEmpty(trangThai))
            {
                q = trangThai == TrangThaiBangDiem.DangNhap
                    ? q.Where(l => l.TrangThaiBangDiem == trangThai || l.TrangThaiBangDiem == null)
                    : q.Where(l => l.TrangThaiBangDiem == trangThai);
            }
            if (!string.IsNullOrEmpty(namHoc)) q = q.Where(l => l.NamHoc == namHoc);
            if (!string.IsNullOrEmpty(hocKi)) q = q.Where(l => l.HocKi == hocKi);

            var ds = BangDiemHelper.LayDanhSach(q);

            ViewBag.TrangThai = trangThai;
            ViewBag.NamHoc = namHoc;
            ViewBag.HocKi = hocKi;
            ViewBag.MaKhoa = maKhoa;
            ViewBag.PhamVi = phamVi;
            ViewBag.KhoaTruongKhoa = khoaTK;
            ViewBag.DSNamHoc = db.LopHPs.Select(l => l.NamHoc).Where(n => n != null && n != "").Distinct().OrderByDescending(n => n).ToList();
            ViewBag.DSKhoa = db.Khoas.OrderBy(k => k.MaKhoa).ToList();
            return View(ds);
        }

        public ActionResult ChiTiet(string id)
        {
            var lhp = string.IsNullOrEmpty(id) ? null : db.LopHPs.Find(id);
            if (lhp == null) return HttpNotFound();

            string khoaTK = MaKhoaTruongKhoa;
            if (!PhanQuyenHelper.CoTheXemLop(lhp, QuyenHienTai, MaGVHienTai, khoaTK))
                return new HttpStatusCodeResult(403, "Bạn không có quyền xem bảng điểm lớp này.");

            var dsDiem = db.ChiTietLopHPs.Include(ct => ct.Sinhvien).Where(ct => ct.MaLHP == id).OrderBy(ct => ct.MaSV).ToList();
            var dsCoPhucKhao = new HashSet<string>(db.PhucKhaos
                .Where(p => p.MaLHP == id && p.TrangThai != TrangThaiPhucKhao.TuChoi)
                .Select(p => p.MaSV).ToList());

            var mh = lhp.Monhoc;
            Khoa khoa = mh != null && !string.IsNullOrEmpty(mh.MaKhoa) ? db.Khoas.Find(mh.MaKhoa) : null;
            string trangThai = TrangThaiBangDiem.ChuanHoa(lhp.TrangThaiBangDiem);
            bool coTheDuyet = PhanQuyenHelper.CoTheDuyet(lhp, QuyenHienTai, khoaTK);

            var model = new BangDiemChiTiet
            {
                Lop = lhp,
                TenMH = mh != null ? mh.TenMH : lhp.MaMH,
                SoTinChi = mh != null ? mh.SoTinChi : HangSo.SoTinChiMacDinh,
                TenGV = lhp.GiangVien != null ? lhp.GiangVien.HoTen : "(chưa phân công)",
                TenKhoa = khoa != null ? khoa.TenKhoa : "",
                SoBuoiHoc = QuyCheHelper.SoBuoiHoc(lhp),
                SoBuoiVangToiDa = QuyCheHelper.SoBuoiVangToiDa(lhp),
                DanhSach = dsDiem.Select(ct => new DongDiemSinhVien
                {
                    Diem = ct,
                    HoTen = ct.Sinhvien != null ? ct.Sinhvien.HoTen : "",
                    MaLop = ct.Sinhvien != null ? ct.Sinhvien.MaLop : "",
                    KetQua = QuyCheHelper.DanhGia(ct, lhp),
                    DiemChu = QuyCheHelper.DiemChu(ct, lhp),
                    CoPhucKhao = dsCoPhucKhao.Contains(ct.MaSV)
                }).ToList(),
                ThongKe = BangDiemHelper.ThongKe(lhp, dsDiem),
                QuaTrinh = db.NhatKyHeThongs.Where(n => n.DoiTuong == id && HanhDongQuyTrinh.Contains(n.HanhDong))
                    .OrderBy(n => n.ThoiGian).ThenBy(n => n.Id).ToList(),
                LichSuSuaDiem = db.LichSuSuaDiems.Where(l => l.MaLHP == id)
                    .OrderByDescending(l => l.ThoiGian).ThenByDescending(l => l.Id).Take(200).ToList(),
                CoTheNhapDiem = PhanQuyenHelper.CoTheNhapDiem(lhp, QuyenHienTai, MaGVHienTai),
                CoTheDuyet = coTheDuyet,
                CoTheTraLai = coTheDuyet || (LaPhongDaoTao && trangThai == TrangThaiBangDiem.DaDuyet),
                CoTheCongBo = LaPhongDaoTao && trangThai == TrangThaiBangDiem.DaDuyet,
                CoTheMoLai = LaPhongDaoTao && trangThai == TrangThaiBangDiem.DaCongBo
            };
            model.CoTheGuiDuyet = model.CoTheNhapDiem;
            return View(model);
        }

        /// <summary>Giảng viên gửi bảng điểm cho Trưởng khoa duyệt.</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [YeuCauQuyen(HangSo.Quyen.GiangVien)]
        public ActionResult GuiDuyet(string id, string quayLai)
        {
            var lhp = string.IsNullOrEmpty(id) ? null : db.LopHPs.Find(id);
            if (lhp == null) return HttpNotFound();
            if (!PhanQuyenHelper.CoTheNhapDiem(lhp, QuyenHienTai, MaGVHienTai))
            {
                BaoLoi("Chỉ giảng viên dạy lớp mới được gửi duyệt, và chỉ khi bảng điểm đang ở trạng thái \"Đang nhập\".");
                return QuayLai(quayLai, id);
            }

            var dsDiem = db.ChiTietLopHPs.Where(ct => ct.MaLHP == id).ToList();

            // Sinh viên vắng quá quy định: điểm thi = 0 (ghi lịch sử từng em).
            var giaTriCu = dsDiem.ToDictionary(ct => ct.MaSV, ct => new { ct.DiemTX1, ct.DiemTX2, ct.DiemThi, ct.SoBuoiVang, ct.DiemTongKet });
            var dsCamThi = BangDiemHelper.DienDiemThiCamThi(lhp, dsDiem, lhp.Monhoc);

            var loi = BangDiemHelper.KiemTraGuiDuyet(lhp, dsDiem);
            if (loi.Count > 0)
            {
                BaoLoi("Chưa gửi duyệt được: " + string.Join(" ", loi));
                return QuayLai(quayLai, id);
            }

            foreach (var ct in dsCamThi)
            {
                var cu = giaTriCu[ct.MaSV];
                NhatKyHelper.GhiSuaDiem(db, id, ct.MaSV, TenDangNhapHienTai,
                    BangDiemHelper.MoTaThayDoi(cu.DiemTX1, cu.DiemTX2, cu.DiemThi, cu.SoBuoiVang, cu.DiemTongKet, ct),
                    "Cấm thi (vắng quá " + QuyCheHelper.TyLeVangToiDa + "% số buổi) – điểm thi 0");
            }

            lhp.TrangThaiBangDiem = TrangThaiBangDiem.ChoDuyet;
            lhp.NgayGui = DateTime.Now;
            GhiNhatKy(NhatKyHelper.HanhDong.GuiDuyet, id,
                      "Gửi bảng điểm " + dsDiem.Count + " sinh viên" + (dsCamThi.Count > 0 ? "; " + dsCamThi.Count + " SV cấm thi nhận điểm thi 0" : "") + ".");
            db.SaveChanges();

            ThongBao("Đã gửi bảng điểm lớp " + id + " cho Trưởng khoa duyệt."
                     + (dsCamThi.Count > 0 ? " " + dsCamThi.Count + " sinh viên bị cấm thi đã được ghi điểm thi 0." : ""));
            return QuayLai(quayLai, id);
        }

        /// <summary>Trưởng khoa duyệt bảng điểm lớp thuộc khoa mình.</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [YeuCauQuyen(HangSo.Quyen.GiangVien)]
        public ActionResult Duyet(string id, string quayLai)
        {
            var lhp = string.IsNullOrEmpty(id) ? null : db.LopHPs.Find(id);
            if (lhp == null) return HttpNotFound();
            if (!PhanQuyenHelper.CoTheDuyet(lhp, QuyenHienTai, MaKhoaTruongKhoa))
            {
                BaoLoi("Chỉ Trưởng khoa quản lý môn học mới được duyệt, và chỉ khi bảng điểm đang chờ duyệt.");
                return QuayLai(quayLai, id);
            }

            lhp.TrangThaiBangDiem = TrangThaiBangDiem.DaDuyet;
            lhp.NgayDuyet = DateTime.Now;
            lhp.NguoiDuyet = MaGVHienTai;
            lhp.LyDoTraLai = null;
            GhiNhatKy(NhatKyHelper.HanhDong.DuyetBangDiem, id, "Trưởng khoa " + Session[HangSo.SessionKey.HoTen] + " duyệt bảng điểm.");
            db.SaveChanges();

            ThongBao("Đã duyệt bảng điểm lớp " + id + ". Bảng điểm chuyển sang Phòng Đào tạo để công bố.");
            return QuayLai(quayLai, id);
        }

        /// <summary>Trả lại bảng điểm cho giảng viên: Trưởng khoa (khi chờ duyệt) hoặc Phòng Đào tạo (khi đã duyệt).</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [YeuCauQuyen(HangSo.Quyen.GiangVien, HangSo.Quyen.PhongDaoTao)]
        public ActionResult TraLai(string id, string lyDo, string quayLai)
        {
            var lhp = string.IsNullOrEmpty(id) ? null : db.LopHPs.Find(id);
            if (lhp == null) return HttpNotFound();

            bool duocTraLai = PhanQuyenHelper.CoTheDuyet(lhp, QuyenHienTai, MaKhoaTruongKhoa)
                              || (LaPhongDaoTao && lhp.TrangThaiBangDiem == TrangThaiBangDiem.DaDuyet);
            if (!duocTraLai)
            {
                BaoLoi("Bạn không thể trả lại bảng điểm ở trạng thái hiện tại.");
                return QuayLai(quayLai, id);
            }

            lyDo = (lyDo ?? "").Trim();
            if (lyDo.Length < 5 || lyDo.Length > 450)
            {
                BaoLoi("Vui lòng ghi lý do trả lại (từ 5 đến 450 ký tự) để giảng viên biết cần sửa gì.");
                return QuayLai(quayLai, id);
            }

            string nguoiTra = LaPhongDaoTao ? "Phòng Đào tạo" : "Trưởng khoa";
            lhp.TrangThaiBangDiem = TrangThaiBangDiem.DangNhap;
            lhp.LyDoTraLai = nguoiTra + ": " + lyDo;
            lhp.NgayDuyet = null;
            lhp.NguoiDuyet = null;
            GhiNhatKy(NhatKyHelper.HanhDong.TraLaiBangDiem, id, nguoiTra + " trả lại: " + lyDo);
            db.SaveChanges();

            ThongBao("Đã trả lại bảng điểm lớp " + id + " cho giảng viên.");
            return QuayLai(quayLai, id);
        }

        /// <summary>Phòng Đào tạo công bố bảng điểm đã duyệt: sinh viên xem được điểm, bảng điểm bị khóa.</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [YeuCauQuyen(HangSo.Quyen.PhongDaoTao)]
        public ActionResult CongBo(string id, string quayLai)
        {
            var lhp = string.IsNullOrEmpty(id) ? null : db.LopHPs.Find(id);
            if (lhp == null) return HttpNotFound();
            if (lhp.TrangThaiBangDiem != TrangThaiBangDiem.DaDuyet)
            {
                BaoLoi("Chỉ công bố được bảng điểm đã được Trưởng khoa duyệt.");
                return QuayLai(quayLai, id);
            }

            ThucHienCongBo(lhp);
            db.SaveChanges();

            ThongBao("Đã công bố bảng điểm lớp " + id + ". Sinh viên đã xem được điểm.");
            return QuayLai(quayLai, id);
        }

        /// <summary>Công bố đồng loạt các bảng điểm đã duyệt được chọn.</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [YeuCauQuyen(HangSo.Quyen.PhongDaoTao)]
        public ActionResult CongBoNhieu(string[] dsMaLHP)
        {
            var dsMa = (dsMaLHP ?? new string[0]).Where(m => !string.IsNullOrEmpty(m)).Distinct().ToList();
            var dsLop = db.LopHPs.Where(l => dsMa.Contains(l.MaLHP) && l.TrangThaiBangDiem == TrangThaiBangDiem.DaDuyet).ToList();
            if (dsLop.Count == 0)
            {
                BaoLoi("Hãy chọn ít nhất một bảng điểm đã duyệt để công bố.");
                return RedirectToAction("Index", new { trangThai = TrangThaiBangDiem.DaDuyet });
            }

            foreach (var lhp in dsLop) ThucHienCongBo(lhp);
            db.SaveChanges();

            ThongBao("Đã công bố " + dsLop.Count + " bảng điểm.");
            return RedirectToAction("Index", new { trangThai = TrangThaiBangDiem.DaDuyet });
        }

        /// <summary>Phòng Đào tạo mở lại bảng điểm đã công bố để giảng viên sửa sai sót (sinh viên tạm không xem được).</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [YeuCauQuyen(HangSo.Quyen.PhongDaoTao)]
        public ActionResult MoLai(string id, string lyDo, string quayLai)
        {
            var lhp = string.IsNullOrEmpty(id) ? null : db.LopHPs.Find(id);
            if (lhp == null) return HttpNotFound();
            if (lhp.TrangThaiBangDiem != TrangThaiBangDiem.DaCongBo)
            {
                BaoLoi("Chỉ mở lại được bảng điểm đã công bố.");
                return QuayLai(quayLai, id);
            }

            lyDo = (lyDo ?? "").Trim();
            if (lyDo.Length < 5 || lyDo.Length > 450)
            {
                BaoLoi("Vui lòng ghi lý do mở lại bảng điểm (từ 5 đến 450 ký tự).");
                return QuayLai(quayLai, id);
            }

            lhp.TrangThaiBangDiem = TrangThaiBangDiem.DangNhap;
            lhp.TrangThai = HangSo.TrangThaiLop.MoDangKy;
            lhp.LyDoTraLai = "Phòng Đào tạo mở lại: " + lyDo;
            lhp.NgayDuyet = null;
            lhp.NguoiDuyet = null;
            lhp.NgayCongBo = null;
            lhp.NguoiCongBo = null;
            GhiNhatKy(NhatKyHelper.HanhDong.MoLaiBangDiem, id, lyDo);
            db.SaveChanges();

            ThongBao("Đã mở lại bảng điểm lớp " + id + ". Giảng viên sửa xong cần gửi duyệt lại.");
            return QuayLai(quayLai, id);
        }

        /// <summary>Xuất bảng điểm chính thức của lớp (kèm điểm chữ, kết quả, trạng thái duyệt).</summary>
        public ActionResult XuatExcel(string id)
        {
            var lhp = string.IsNullOrEmpty(id) ? null : db.LopHPs.Find(id);
            if (lhp == null) return HttpNotFound();
            if (!PhanQuyenHelper.CoTheXemLop(lhp, QuyenHienTai, MaGVHienTai, MaKhoaTruongKhoa))
                return new HttpStatusCodeResult(403, "Bạn không có quyền xem bảng điểm lớp này.");

            var dsDiem = db.ChiTietLopHPs.Include(ct => ct.Sinhvien).Where(ct => ct.MaLHP == id).OrderBy(ct => ct.MaSV).ToList();
            int stt = 0;
            var dong = dsDiem.Select(ct => new object[]
            {
                ++stt,
                ct.MaSV,
                ct.Sinhvien != null ? ct.Sinhvien.HoTen : "",
                ct.Sinhvien != null ? ct.Sinhvien.MaLop : "",
                ct.DiemTX1,
                ct.DiemTX2,
                ct.DiemThi,
                ct.DiemTongKet,
                QuyCheHelper.DiemChu(ct, lhp),
                ct.SoBuoiVang,
                QuyCheHelper.TenKetQua(QuyCheHelper.DanhGia(ct, lhp))
            }).ToList();

            var tieuDe = new[] { "STT", "Mã SV", "Họ và tên", "Lớp", "TX1", "TX2", "Thi", "Tổng kết", "Điểm chữ", "Số buổi vắng", "Kết quả" };
            byte[] file = ExcelHelper.TaoFile(id, tieuDe, dong);
            return File(file, ExcelHelper.ContentTypeXlsx, "BangDiem_" + id + "_" + TrangThaiBangDiem.ChuanHoa(lhp.TrangThaiBangDiem).Replace(" ", "") + ".xlsx");
        }

        private void ThucHienCongBo(LopHP lhp)
        {
            lhp.TrangThaiBangDiem = TrangThaiBangDiem.DaCongBo;
            lhp.TrangThai = HangSo.TrangThaiLop.DaKhoa;
            lhp.NgayCongBo = DateTime.Now;
            lhp.NguoiCongBo = TenDangNhapHienTai;
            lhp.LyDoTraLai = null;
            GhiNhatKy(NhatKyHelper.HanhDong.CongBoBangDiem, lhp.MaLHP, "Công bố điểm cho sinh viên và khóa bảng điểm.");
        }

        /// <summary>Quay lại trang trước (chỉ nhận đường dẫn nội bộ), mặc định là trang chi tiết bảng điểm.</summary>
        private ActionResult QuayLai(string quayLai, string maLHP)
        {
            if (!string.IsNullOrEmpty(quayLai) && Url.IsLocalUrl(quayLai)) return Redirect(quayLai);
            return RedirectToAction("ChiTiet", new { id = maLHP });
        }
    }
}
