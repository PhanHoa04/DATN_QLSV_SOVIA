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
    /// Báo cáo học vụ:
    ///  - Danh sách sinh viên không đạt / bị cấm thi theo học kỳ, khoa, môn, lớp học phần, lớp hành chính (kèm xuất Excel);
    ///  - Phổ điểm và tỷ lệ đạt theo môn học, giảng viên, lớp học phần.
    /// Phạm vi dữ liệu: Phòng Đào tạo, Lãnh đạo – toàn trường; giảng viên – lớp mình dạy,
    /// các lớp thuộc khoa mình làm Trưởng khoa và sinh viên các lớp mình làm cố vấn.
    /// </summary>
    [YeuCauQuyen(HangSo.Quyen.PhongDaoTao, HangSo.Quyen.LanhDao, HangSo.Quyen.GiangVien)]
    public class BaoCaoController : BaseController
    {
        /// <summary>Một lượt học đã đánh giá (dùng nội bộ khi tổng hợp).</summary>
        private class LuotHoc
        {
            public ChiTietLopHP Diem { get; set; }
            public LopHP Lop { get; set; }
            public KetQuaHocPhan KetQua { get; set; }
            public string DiemChu { get; set; }
        }

        public ActionResult KhongDat(BoLocBaoCao boLoc)
        {
            boLoc = boLoc ?? new BoLocBaoCao();
            var ds = LayDanhSachKhongDat(boLoc);
            NapDuLieuBoLoc(boLoc);
            return View(ds);
        }

        public ActionResult XuatKhongDat(BoLocBaoCao boLoc)
        {
            boLoc = boLoc ?? new BoLocBaoCao();
            var ds = LayDanhSachKhongDat(boLoc);

            int stt = 0;
            var dong = ds.Select(x => new object[]
            {
                ++stt,
                x.MaSV,
                x.HoTen,
                x.MaLop,
                x.MaLHP,
                x.TenMH,
                x.TenGV,
                x.HocKi + " " + x.NamHoc,
                x.DiemTX1,
                x.DiemTX2,
                x.DiemThi,
                x.DiemTongKet,
                (x.SoBuoiVang ?? 0) + "/" + x.SoBuoiHoc,
                QuyCheHelper.TenKetQua(x.KetQua),
                x.TrangThaiBangDiem
            }).ToList();

            var tieuDe = new[]
            {
                "STT", "Mã SV", "Họ và tên", "Lớp", "Lớp học phần", "Môn học", "Giảng viên", "Học kỳ",
                "TX1", "TX2", "Thi", "Tổng kết", "Vắng/Số buổi", "Kết quả", "Trạng thái bảng điểm"
            };
            string tenFile = boLoc.Loai == "camthi" ? "DanhSachCamThi" : "DanhSachKhongDat";
            if (!string.IsNullOrEmpty(boLoc.MaLHP)) tenFile += "_" + boLoc.MaLHP;
            else if (!string.IsNullOrEmpty(boLoc.NamHoc)) tenFile += "_" + boLoc.NamHoc + (string.IsNullOrEmpty(boLoc.HocKi) ? "" : "_" + boLoc.HocKi.Replace(" ", ""));

            byte[] file = ExcelHelper.TaoFile(boLoc.Loai == "camthi" ? "Cấm thi" : "Không đạt", tieuDe, dong);
            return File(file, ExcelHelper.ContentTypeXlsx, tenFile + ".xlsx");
        }

        public ActionResult PhoDiem(BoLocBaoCao boLoc)
        {
            boLoc = boLoc ?? new BoLocBaoCao();
            var model = TinhPhoDiem(boLoc);
            NapDuLieuBoLoc(boLoc);
            return View(model);
        }

        /// <summary>Xuất bảng tỷ lệ đạt theo nhóm: nhom = "mon" | "gv" | "lop".</summary>
        public ActionResult XuatThongKe(BoLocBaoCao boLoc, string nhom)
        {
            boLoc = boLoc ?? new BoLocBaoCao();
            var model = TinhPhoDiem(boLoc);

            List<ThongKeNhom> ds;
            string cotMa, tenSheet;
            switch (nhom)
            {
                case "gv":
                    ds = model.TheoGiangVien; cotMa = "Mã GV"; tenSheet = "Theo giảng viên"; break;
                case "lop":
                    ds = model.TheoLop; cotMa = "Lớp học phần"; tenSheet = "Theo lớp học phần"; break;
                default:
                    ds = model.TheoMon; cotMa = "Mã môn"; tenSheet = "Theo môn học"; nhom = "mon"; break;
            }

            var dong = ds.Select(x => new object[]
            {
                x.Ma, x.Ten, x.SoLop, x.SoLuot, x.Dat, x.KhongDat, x.CamThi, x.TyLeDat, x.DiemTrungBinh
            }).ToList();
            var tieuDe = new[] { cotMa, "Tên", "Số lớp", "Số lượt", "Đạt", "Không đạt", "Cấm thi", "Tỷ lệ đạt (%)", "Điểm TB" };
            byte[] file = ExcelHelper.TaoFile(tenSheet, tieuDe, dong);
            return File(file, ExcelHelper.ContentTypeXlsx, "ThongKeKetQua_" + nhom + ".xlsx");
        }

        // ------------------------------------------------------------------ xử lý dữ liệu

        /// <summary>Điểm các lượt học trong phạm vi được xem, đã áp dụng bộ lọc (chưa tải về).</summary>
        private IQueryable<ChiTietLopHP> TruyVan(BoLocBaoCao boLoc)
        {
            IQueryable<ChiTietLopHP> q = db.ChiTietLopHPs;

            if (LaGiangVien)
            {
                string maGV = MaGVHienTai;
                string khoaTK = MaKhoaTruongKhoa;
                var lopCoVan = PhanQuyenHelper.LopCoVan(db, maGV);
                q = q.Where(ct => ct.LopHP.MaGV == maGV
                                  || (khoaTK != null && ct.LopHP.Monhoc.MaKhoa == khoaTK)
                                  || lopCoVan.Contains(ct.Sinhvien.MaLop));
            }

            if (boLoc.ChiDaCongBo) q = q.Where(ct => ct.LopHP.TrangThaiBangDiem == TrangThaiBangDiem.DaCongBo);

            string namHoc = boLoc.NamHoc, hocKi = boLoc.HocKi, maKhoa = boLoc.MaKhoa,
                   maMH = boLoc.MaMH, maLHP = boLoc.MaLHP, maLop = boLoc.MaLop;
            if (!string.IsNullOrEmpty(namHoc)) q = q.Where(ct => ct.LopHP.NamHoc == namHoc);
            if (!string.IsNullOrEmpty(hocKi)) q = q.Where(ct => ct.LopHP.HocKi == hocKi);
            if (!string.IsNullOrEmpty(maKhoa)) q = q.Where(ct => ct.LopHP.Monhoc.MaKhoa == maKhoa);
            if (!string.IsNullOrEmpty(maMH)) q = q.Where(ct => ct.LopHP.MaMH == maMH);
            if (!string.IsNullOrEmpty(maLHP)) q = q.Where(ct => ct.MaLHP == maLHP);
            if (!string.IsNullOrEmpty(maLop)) q = q.Where(ct => ct.Sinhvien.MaLop == maLop);
            return q;
        }

        private List<LuotHoc> TaiLuotHoc(IQueryable<ChiTietLopHP> q)
        {
            return q.Include(ct => ct.LopHP.Monhoc)
                    .Include(ct => ct.LopHP.GiangVien)
                    .Include(ct => ct.Sinhvien)
                    .ToList()
                    .Select(ct => new LuotHoc
                    {
                        Diem = ct,
                        Lop = ct.LopHP,
                        KetQua = QuyCheHelper.DanhGia(ct, ct.LopHP),
                        DiemChu = QuyCheHelper.DiemChu(ct, ct.LopHP)
                    })
                    .ToList();
        }

        private List<DongKhongDat> LayDanhSachKhongDat(BoLocBaoCao boLoc)
        {
            var q = TruyVan(boLoc);

            // Lọc sơ bộ trong CSDL (tập cha của kết quả cuối): có buổi vắng hoặc điểm dưới ngưỡng.
            double diemDat = HangSo.DiemDat;
            double nguongThi = QuyCheHelper.DiemThiToiThieu;
            if (boLoc.Loai == "camthi")
                q = q.Where(ct => ct.SoBuoiVang > 0);
            else
                q = q.Where(ct => ct.SoBuoiVang > 0 || ct.DiemTongKet < diemDat || (nguongThi > 0 && ct.DiemThi < nguongThi));

            return TaiLuotHoc(q)
                .Where(x => boLoc.Loai == "camthi" ? x.KetQua == KetQuaHocPhan.CamThi
                          : boLoc.Loai == "khongdat" ? x.KetQua == KetQuaHocPhan.KhongDat
                          : QuyCheHelper.LaKhongDat(x.KetQua))
                .Select(x => new DongKhongDat
                {
                    MaSV = x.Diem.MaSV,
                    HoTen = x.Diem.Sinhvien != null ? x.Diem.Sinhvien.HoTen : "",
                    MaLop = x.Diem.Sinhvien != null ? x.Diem.Sinhvien.MaLop : "",
                    MaLHP = x.Diem.MaLHP,
                    MaMH = x.Lop.MaMH,
                    TenMH = x.Lop.Monhoc != null ? x.Lop.Monhoc.TenMH : x.Lop.MaMH,
                    TenGV = x.Lop.GiangVien != null ? x.Lop.GiangVien.HoTen : "",
                    NamHoc = x.Lop.NamHoc,
                    HocKi = x.Lop.HocKi,
                    DiemTX1 = x.Diem.DiemTX1,
                    DiemTX2 = x.Diem.DiemTX2,
                    DiemThi = x.Diem.DiemThi,
                    DiemTongKet = x.Diem.DiemTongKet,
                    SoBuoiVang = x.Diem.SoBuoiVang,
                    SoBuoiHoc = QuyCheHelper.SoBuoiHoc(x.Lop),
                    KetQua = x.KetQua,
                    TrangThaiBangDiem = TrangThaiBangDiem.ChuanHoa(x.Lop.TrangThaiBangDiem)
                })
                .OrderByDescending(x => KetQuaHocTapHelper.ThuTuHocKy(x.NamHoc, x.HocKi))
                .ThenBy(x => x.MaLHP)
                .ThenBy(x => x.MaSV)
                .ToList();
        }

        private PhoDiemViewModel TinhPhoDiem(BoLocBaoCao boLoc)
        {
            var ds = TaiLuotHoc(TruyVan(boLoc)).Where(x => x.KetQua != KetQuaHocPhan.ChuaCoDiem).ToList();

            var model = new PhoDiemViewModel
            {
                BoLoc = boLoc,
                PhoDiem = BangDiemHelper.ThuTuDiemChu.ToDictionary(c => c, c => 0),
                TongLuot = ds.Count,
                TongDat = ds.Count(x => x.KetQua == KetQuaHocPhan.Dat),
                TongKhongDat = ds.Count(x => x.KetQua == KetQuaHocPhan.KhongDat),
                TongCamThi = ds.Count(x => x.KetQua == KetQuaHocPhan.CamThi)
            };
            foreach (var x in ds)
            {
                if (model.PhoDiem.ContainsKey(x.DiemChu)) model.PhoDiem[x.DiemChu]++;
            }

            model.TheoMon = Nhom(ds, x => x.Lop.MaMH,
                                 x => x.Lop.Monhoc != null ? x.Lop.Monhoc.TenMH : x.Lop.MaMH);
            model.TheoGiangVien = Nhom(ds, x => x.Lop.MaGV ?? "",
                                       x => x.Lop.GiangVien != null ? x.Lop.GiangVien.HoTen : "(chưa phân công)");
            model.TheoLop = Nhom(ds, x => x.Lop.MaLHP,
                                 x => (x.Lop.Monhoc != null ? x.Lop.Monhoc.TenMH : x.Lop.MaMH)
                                      + " – " + (x.Lop.GiangVien != null ? x.Lop.GiangVien.HoTen : "chưa phân công")
                                      + " (" + x.Lop.HocKi + " " + x.Lop.NamHoc + ")");
            return model;
        }

        /// <summary>Gom nhóm các lượt học, nhóm có nhiều lượt không đạt / cấm thi nhất xếp trước.</summary>
        private static List<ThongKeNhom> Nhom(IEnumerable<LuotHoc> ds, Func<LuotHoc, string> layMa, Func<LuotHoc, string> layTen)
        {
            return ds.GroupBy(layMa)
                .Select(g =>
                {
                    var dsTongKet = g.Where(x => x.KetQua != KetQuaHocPhan.CamThi && x.Diem.DiemTongKet.HasValue)
                                     .Select(x => x.Diem.DiemTongKet.Value).ToList();
                    return new ThongKeNhom
                    {
                        Ma = g.Key,
                        Ten = layTen(g.First()),
                        SoLop = g.Select(x => x.Lop.MaLHP).Distinct().Count(),
                        SoLuot = g.Count(),
                        Dat = g.Count(x => x.KetQua == KetQuaHocPhan.Dat),
                        KhongDat = g.Count(x => x.KetQua == KetQuaHocPhan.KhongDat),
                        CamThi = g.Count(x => x.KetQua == KetQuaHocPhan.CamThi),
                        DiemTrungBinh = dsTongKet.Count == 0 ? (double?)null : Math.Round(dsTongKet.Average(), 2)
                    };
                })
                .OrderByDescending(x => x.KhongDat + x.CamThi)
                .ThenBy(x => x.Ma)
                .ToList();
        }

        /// <summary>Dữ liệu cho các ô chọn của bộ lọc (giới hạn theo phạm vi của người xem).</summary>
        private void NapDuLieuBoLoc(BoLocBaoCao boLoc)
        {
            ViewBag.BoLoc = boLoc;
            ViewBag.DSNamHoc = db.LopHPs.Select(l => l.NamHoc).Where(n => n != null && n != "")
                .Distinct().OrderByDescending(n => n).ToList();
            ViewBag.DSKhoa = db.Khoas.OrderBy(k => k.MaKhoa).ToList();

            var dsMon = db.Monhocs.AsQueryable();
            if (!string.IsNullOrEmpty(boLoc.MaKhoa))
            {
                string maKhoa = boLoc.MaKhoa;
                dsMon = dsMon.Where(m => m.MaKhoa == maKhoa);
            }
            ViewBag.DSMonHoc = dsMon.OrderBy(m => m.MaMH).ToList();

            var dsLop = db.LopHanhChinhs.AsQueryable();
            var lopHP = db.LopHPs.AsQueryable();
            if (LaGiangVien)
            {
                string maGV = MaGVHienTai;
                string khoaTK = MaKhoaTruongKhoa;
                dsLop = dsLop.Where(l => l.MaGVCoVan == maGV || (khoaTK != null && l.MaKhoa == khoaTK));
                lopHP = lopHP.Where(l => l.MaGV == maGV || (khoaTK != null && l.Monhoc.MaKhoa == khoaTK));
            }
            ViewBag.DSLopHanhChinh = dsLop.OrderBy(l => l.MaLop).ToList();

            string namHoc = boLoc.NamHoc, hocKi = boLoc.HocKi, maMH = boLoc.MaMH;
            if (!string.IsNullOrEmpty(namHoc)) lopHP = lopHP.Where(l => l.NamHoc == namHoc);
            if (!string.IsNullOrEmpty(hocKi)) lopHP = lopHP.Where(l => l.HocKi == hocKi);
            if (!string.IsNullOrEmpty(maMH)) lopHP = lopHP.Where(l => l.MaMH == maMH);
            ViewBag.DSLopHP = BangDiemHelper.LayDanhSach(lopHP);
            ViewBag.LaGiangVien = LaGiangVien;
        }
    }
}
