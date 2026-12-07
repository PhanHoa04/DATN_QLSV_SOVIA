using System;
using System.Collections.Generic;
using System.Linq;
using DATN_StudentMangement.Models;

namespace DATN_StudentMangement.Helpers
{
    /// <summary>Dựng dữ liệu cho trang hồ sơ học tập và danh sách lớp hành chính (dùng chung cho PĐT, cố vấn, sinh viên).</summary>
    public static class HoSoHelper
    {
        public static HoSoHocTap TaoHoSo(QuanLiSinhVien_SOVIAEntities db, Sinhvien sv)
        {
            var lop = string.IsNullOrEmpty(sv.MaLop) ? null : db.LopHanhChinhs.Find(sv.MaLop);
            Khoa khoa = lop != null && !string.IsNullOrEmpty(lop.MaKhoa) ? db.Khoas.Find(lop.MaKhoa) : null;
            GiangVien coVan = lop != null && !string.IsNullOrEmpty(lop.MaGVCoVan) ? db.GiangViens.Find(lop.MaGVCoVan) : null;
            return new HoSoHocTap
            {
                SinhVien = sv,
                Lop = lop,
                TenKhoa = khoa != null ? khoa.TenKhoa : "",
                CoVan = coVan,
                TongKet = KetQuaHocTapHelper.Tinh(db, sv)
            };
        }

        /// <param name="loc">"" = tất cả; "no" = có học phần nợ; "canhbao" = bị cảnh báo kết quả học tập.</param>
        public static LopHanhChinhChiTiet TaoChiTietLop(QuanLiSinhVien_SOVIAEntities db, LopHanhChinh lop, string loc,
                                                       string actionHoSo, string controllerHoSo)
        {
            var dsSV = db.Sinhviens.Where(s => s.MaLop == lop.MaLop).OrderBy(s => s.MaSV).ToList();
            var tongKet = KetQuaHocTapHelper.TinhNhieu(db, dsSV);

            var ds = dsSV.Select(s => new SinhVienTongKet
            {
                SinhVien = s,
                TongKet = tongKet.ContainsKey(s.MaSV) ? tongKet[s.MaSV] : new TongKetHocTap { MaSV = s.MaSV }
            }).ToList();

            var dsDiemTB = ds.Where(x => x.TongKet.DiemTBTichLuy4.HasValue).Select(x => x.TongKet.DiemTBTichLuy4.Value).ToList();
            int siSo = ds.Count;
            int soCoNo = ds.Count(x => x.TongKet.MonNo.Count > 0);
            int soCanhBao = ds.Count(x => x.TongKet.BiCanhBao);

            if (loc == "no") ds = ds.Where(x => x.TongKet.MonNo.Count > 0).ToList();
            else if (loc == "canhbao") ds = ds.Where(x => x.TongKet.BiCanhBao).ToList();

            Khoa khoa = string.IsNullOrEmpty(lop.MaKhoa) ? null : db.Khoas.Find(lop.MaKhoa);
            GiangVien coVan = string.IsNullOrEmpty(lop.MaGVCoVan) ? null : db.GiangViens.Find(lop.MaGVCoVan);
            return new LopHanhChinhChiTiet
            {
                Lop = lop,
                TenKhoa = khoa != null ? khoa.TenKhoa : "",
                TenCoVan = coVan != null ? coVan.HoTen : "",
                EmailCoVan = coVan != null ? coVan.Email : "",
                DanhSach = ds,
                SiSo = siSo,
                SoCoHocPhanNo = soCoNo,
                SoBiCanhBao = soCanhBao,
                DiemTBTichLuyLop = dsDiemTB.Count == 0 ? (double?)null : Math.Round(dsDiemTB.Average(), 2),
                ActionHoSo = actionHoSo,
                ControllerHoSo = controllerHoSo
            };
        }

        /// <summary>Các dòng Excel cho danh sách lớp hành chính kèm kết quả học tập.</summary>
        public static IEnumerable<object[]> DongExcelLop(LopHanhChinhChiTiet ct)
        {
            int stt = 0;
            foreach (var x in ct.DanhSach)
            {
                stt++;
                var tk = x.TongKet;
                yield return new object[]
                {
                    stt,
                    x.SinhVien.MaSV,
                    x.SinhVien.HoTen,
                    x.SinhVien.TrangThaiHocTap,
                    tk.TinChiTichLuy,
                    tk.DiemTBTichLuy4,
                    tk.DiemTBTichLuy10,
                    tk.XepLoai,
                    tk.MonNo.Count,
                    string.Join("; ", tk.MonNo.Select(m => m.TenMH)),
                    tk.BiCanhBao ? "Có" : "",
                    string.Join(" ", tk.CanhBao)
                };
            }
        }

        public static readonly string[] TieuDeExcelLop =
        {
            "STT", "Mã SV", "Họ và tên", "Trạng thái", "TC tích lũy", "ĐTB tích lũy (hệ 4)", "ĐTB tích lũy (hệ 10)",
            "Xếp loại", "Số học phần nợ", "Học phần nợ", "Cảnh báo học vụ", "Lý do cảnh báo"
        };
    }
}
