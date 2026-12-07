using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using DATN_StudentMangement.Models;

namespace DATN_StudentMangement.Helpers
{
    /// <summary>
    /// Sinh mã tự động ở phía server. Số thứ tự được so sánh theo GIÁ TRỊ SỐ (không theo chuỗi),
    /// nên "SV161000" vẫn được coi là lớn hơn "SV16999".
    /// </summary>
    public static class SinhMaHelper
    {
        /// <summary>Khóa K1 nhập học năm 2006 → năm nhập học = 2005 + số khóa (K16 → 2021).</summary>
        private const int NamGocCuaKhoa = 2005;
        private const int ThoiGianDaoTao = 4;

        private static readonly Regex _khoaCoNam = new Regex(@"\((\d{4})\s*-\s*(\d{4})\)");
        private static readonly Regex _soKhoa = new Regex(@"^\s*K\s*(\d{1,3})\b", RegexOptions.IgnoreCase);

        /// <summary>
        /// Chuẩn hóa tên khóa về dạng của dữ liệu mẫu: "K16" → "K16 (2021-2025)".
        /// Trả về null nếu không nhận ra khóa.
        /// </summary>
        public static string ChuanHoaKhoa(string khoa)
        {
            if (string.IsNullOrWhiteSpace(khoa)) return null;
            khoa = khoa.Trim();

            var mSo = _soKhoa.Match(khoa);
            var mNam = _khoaCoNam.Match(khoa);
            if (!mSo.Success) return null;

            int soKhoa = int.Parse(mSo.Groups[1].Value);
            if (soKhoa <= 0) return null;

            int namBatDau = mNam.Success ? int.Parse(mNam.Groups[1].Value) : NamGocCuaKhoa + soKhoa;
            int namKetThuc = mNam.Success ? int.Parse(mNam.Groups[2].Value) : namBatDau + ThoiGianDaoTao;
            if (namKetThuc <= namBatDau) return null;

            return "K" + soKhoa + " (" + namBatDau + "-" + namKetThuc + ")";
        }

        /// <summary>Năm nhập học suy ra từ khóa; null nếu khóa không hợp lệ.</summary>
        public static int? NamNhapHoc(string khoa)
        {
            string chuan = ChuanHoaKhoa(khoa);
            if (chuan == null) return null;
            return int.Parse(_khoaCoNam.Match(chuan).Groups[1].Value);
        }

        /// <summary>Tiền tố mã SV theo định dạng dữ liệu mẫu: "SV" + 2 số cuối năm nhập học (K16 → "SV21").</summary>
        public static string TienToMaSV(string khoa)
        {
            int? nam = NamNhapHoc(khoa);
            if (!nam.HasValue) return null;
            return "SV" + (nam.Value % 100).ToString("D2");
        }

        /// <summary>Số thứ tự lớn nhất đang dùng cho các mã dạng [tiền tố][đúng doDaiSo chữ số] (doDaiSo = 0: không giới hạn).</summary>
        public static int SoLonNhat(IEnumerable<string> dsMa, string tienTo, int doDaiSo)
        {
            int max = 0;
            foreach (var ma in dsMa)
            {
                if (ma == null || !ma.StartsWith(tienTo)) continue;
                string phanSo = ma.Substring(tienTo.Length);
                if (phanSo.Length == 0 || (doDaiSo > 0 && phanSo.Length != doDaiSo) || !phanSo.All(char.IsDigit)) continue;
                int so;
                if (int.TryParse(phanSo, out so) && so > max) max = so;
            }
            return max;
        }

        /// <summary>Mã SV kế tiếp, ví dụ SV210001. Trả về null nếu khóa không hợp lệ.</summary>
        public static string MaSVKeTiep(QuanLiSinhVien_SOVIAEntities db, string khoa, int boQua = 0)
        {
            string tienTo = TienToMaSV(khoa);
            if (tienTo == null) return null;
            var dsMa = db.Sinhviens.Where(s => s.MaSV.StartsWith(tienTo)).Select(s => s.MaSV).ToList();
            return tienTo + (SoLonNhat(dsMa, tienTo, 4) + 1 + boQua).ToString("D4");
        }

        /// <summary>Mã GV kế tiếp theo định dạng dữ liệu mẫu (GV01, GV02, …, GV100).</summary>
        public static string MaGVKeTiep(QuanLiSinhVien_SOVIAEntities db)
        {
            const string tienTo = "GV";
            var dsMa = db.GiangViens.Where(g => g.MaGV.StartsWith(tienTo)).Select(g => g.MaGV).ToList();
            return tienTo + (SoLonNhat(dsMa, tienTo, 0) + 1).ToString("D2");
        }

        /// <summary>Mã môn học kế tiếp, giữ tiền tố đang dùng nhiều nhất (dữ liệu mẫu: IT101 → IT113).</summary>
        public static string MaMHKeTiep(QuanLiSinhVien_SOVIAEntities db, int boQua = 0)
        {
            var dsMa = db.Monhocs.Select(m => m.MaMH).ToList();
            var regex = new Regex(@"^([A-Za-z]+)(\d+)$");
            var nhom = dsMa.Select(ma => regex.Match(ma ?? ""))
                           .Where(m => m.Success)
                           .GroupBy(m => m.Groups[1].Value)
                           .OrderByDescending(g => g.Count())
                           .FirstOrDefault();

            string tienTo = nhom != null ? nhom.Key : "MH";
            int doDai = nhom != null ? nhom.Max(m => m.Groups[2].Value.Length) : 3;
            int so = SoLonNhat(dsMa, tienTo, 0) + 1 + boQua;
            return tienTo + so.ToString("D" + doDai);
        }

        /// <summary>Mã lớp HP kế tiếp, ví dụ LHP_2526_K1_001. Trả về null nếu năm học / học kỳ không hợp lệ.</summary>
        public static string MaLHPKeTiep(QuanLiSinhVien_SOVIAEntities db, string namHoc, string hocKi)
        {
            if (!HocKyHelper.NamHocHopLe(namHoc) || !HocKyHelper.HocKiHopLe(hocKi)) return null;

            string yearPart = namHoc.Substring(2, 2) + namHoc.Substring(7, 2);
            string kiPart;
            switch (hocKi)
            {
                case HangSo.HocKy.KyXuan: kiPart = "KX"; break;
                case HangSo.HocKy.Ky2: kiPart = "K2"; break;
                case HangSo.HocKy.KyHe: kiPart = "KH"; break;
                default: kiPart = "K1"; break;
            }
            string tienTo = "LHP_" + yearPart + "_" + kiPart + "_";

            var dsMa = db.LopHPs.Where(l => l.MaLHP.StartsWith(tienTo)).Select(l => l.MaLHP).ToList();
            return tienTo + (SoLonNhat(dsMa, tienTo, 0) + 1).ToString("D3");
        }
    }
}
