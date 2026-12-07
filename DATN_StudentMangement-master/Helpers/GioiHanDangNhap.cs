using System;
using System.Collections.Concurrent;

namespace DATN_StudentMangement.Helpers
{
    /// <summary>
    /// Giới hạn số lần đăng nhập sai theo tên đăng nhập (lưu trong bộ nhớ của ứng dụng).
    /// Sai liên tiếp <see cref="HangSo.SoLanDangNhapSaiToiDa"/> lần thì tạm khóa <see cref="HangSo.SoPhutKhoaDangNhap"/> phút.
    /// Bộ đếm mất khi khởi động lại ứng dụng – đủ dùng cho quy mô một máy chủ.
    /// </summary>
    public static class GioiHanDangNhap
    {
        private class TrangThai
        {
            public int SoLanSai;
            public DateTime? KhoaDen;
        }

        private static readonly ConcurrentDictionary<string, TrangThai> _duLieu =
            new ConcurrentDictionary<string, TrangThai>(StringComparer.OrdinalIgnoreCase);

        /// <summary>Trả về số phút còn bị khóa (0 nếu không bị khóa).</summary>
        public static int SoPhutConKhoa(string tenDangNhap)
        {
            if (string.IsNullOrEmpty(tenDangNhap)) return 0;
            TrangThai tt;
            if (!_duLieu.TryGetValue(tenDangNhap, out tt)) return 0;
            lock (tt)
            {
                if (tt.KhoaDen.HasValue && tt.KhoaDen.Value > DateTime.UtcNow)
                {
                    return (int)Math.Ceiling((tt.KhoaDen.Value - DateTime.UtcNow).TotalMinutes);
                }
                return 0;
            }
        }

        public static void GhiNhanSai(string tenDangNhap)
        {
            if (string.IsNullOrEmpty(tenDangNhap)) return;
            var tt = _duLieu.GetOrAdd(tenDangNhap, _ => new TrangThai());
            lock (tt)
            {
                if (tt.KhoaDen.HasValue && tt.KhoaDen.Value <= DateTime.UtcNow)
                {
                    tt.KhoaDen = null;
                    tt.SoLanSai = 0;
                }
                tt.SoLanSai++;
                if (tt.SoLanSai >= HangSo.SoLanDangNhapSaiToiDa)
                {
                    tt.KhoaDen = DateTime.UtcNow.AddMinutes(HangSo.SoPhutKhoaDangNhap);
                }
            }
        }

        public static void XoaBoDem(string tenDangNhap)
        {
            if (string.IsNullOrEmpty(tenDangNhap)) return;
            TrangThai tt;
            _duLieu.TryRemove(tenDangNhap, out tt);
        }
    }
}
