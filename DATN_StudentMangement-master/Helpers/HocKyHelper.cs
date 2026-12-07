using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using DATN_StudentMangement.Models;

namespace DATN_StudentMangement.Helpers
{
    public class ThongTinHocKy
    {
        public string NamHoc { get; set; }
        public string HocKi { get; set; }
    }

    /// <summary>
    /// Các phép tính về năm học / học kỳ. Quy ước: Kỳ 1 (tháng 9–12), Kỳ Xuân (tháng 1–2), Kỳ 2 (tháng 3–6), Kỳ Hè (tháng 7–8).
    /// </summary>
    public static class HocKyHelper
    {
        private static readonly Regex _namHocRegex = new Regex(@"^(\d{4})-(\d{4})$");

        public static ThongTinHocKy HocKyHienTai(DateTime ngay)
        {
            int month = ngay.Month;
            int year = ngay.Year;
            if (month >= 9) return new ThongTinHocKy { NamHoc = year + "-" + (year + 1), HocKi = HangSo.HocKy.Ky1 };
            if (month <= 2) return new ThongTinHocKy { NamHoc = (year - 1) + "-" + year, HocKi = HangSo.HocKy.KyXuan };
            if (month <= 6) return new ThongTinHocKy { NamHoc = (year - 1) + "-" + year, HocKi = HangSo.HocKy.Ky2 };
            return new ThongTinHocKy { NamHoc = (year - 1) + "-" + year, HocKi = HangSo.HocKy.KyHe };
        }

        /// <summary>Kiểm tra năm học dạng "2025-2026" (năm sau = năm trước + 1).</summary>
        public static bool NamHocHopLe(string namHoc)
        {
            if (string.IsNullOrEmpty(namHoc)) return false;
            var m = _namHocRegex.Match(namHoc);
            return m.Success && int.Parse(m.Groups[2].Value) == int.Parse(m.Groups[1].Value) + 1;
        }

        public static bool HocKiHopLe(string hocKi)
        {
            return hocKi != null && HangSo.HocKy.TatCa.Contains(hocKi);
        }

        /// <summary>Ngày kết thúc học kỳ; null nếu năm học / học kỳ không đúng định dạng.</summary>
        public static DateTime? NgayKetThuc(string namHoc, string hocKi)
        {
            if (!NamHocHopLe(namHoc) || !HocKiHopLe(hocKi)) return null;
            int namDau = int.Parse(namHoc.Substring(0, 4));
            switch (hocKi)
            {
                case HangSo.HocKy.Ky1: return new DateTime(namDau, 12, 31);
                case HangSo.HocKy.KyXuan: return new DateTime(namDau + 1, 3, 1).AddDays(-1);
                case HangSo.HocKy.Ky2: return new DateTime(namDau + 1, 6, 30);
                default: return new DateTime(namDau + 1, 8, 31);
            }
        }

        /// <summary>Lớp đã quá hạn nộp điểm (kết thúc học kỳ + <see cref="HangSo.SoNgayHanNhapDiem"/> ngày) và chưa khóa.</summary>
        public static bool QuaHanNhapDiem(LopHP lhp, DateTime homNay)
        {
            if (lhp == null || lhp.TrangThai == HangSo.TrangThaiLop.DaKhoa) return false;
            DateTime? ketThuc = NgayKetThuc(lhp.NamHoc, lhp.HocKi);
            return ketThuc.HasValue && homNay.Date > ketThuc.Value.AddDays(HangSo.SoNgayHanNhapDiem);
        }

        public static string ThuTrongTuan(DayOfWeek d)
        {
            switch (d)
            {
                case DayOfWeek.Monday: return "Thứ 2";
                case DayOfWeek.Tuesday: return "Thứ 3";
                case DayOfWeek.Wednesday: return "Thứ 4";
                case DayOfWeek.Thursday: return "Thứ 5";
                case DayOfWeek.Friday: return "Thứ 6";
                case DayOfWeek.Saturday: return "Thứ 7";
                default: return "Chủ nhật";
            }
        }

        /// <summary>Danh sách năm học cho ô chọn: từ 2 năm trước đến 3 năm sau năm học hiện tại.</summary>
        public static List<string> DanhSachNamHocChon(DateTime homNay)
        {
            int namDau = int.Parse(HocKyHienTai(homNay).NamHoc.Substring(0, 4));
            var ds = new List<string>();
            for (int i = namDau - 2; i <= namDau + 3; i++)
            {
                ds.Add(i + "-" + (i + 1));
            }
            return ds;
        }
    }
}
