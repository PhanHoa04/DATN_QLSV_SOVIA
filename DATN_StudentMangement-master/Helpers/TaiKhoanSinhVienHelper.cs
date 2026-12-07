using System;
using System.Collections.Generic;
using System.Linq;
using DATN_StudentMangement.Models;

namespace DATN_StudentMangement.Helpers
{
    /// <summary>
    /// Tài khoản đăng nhập của sinh viên: tên đăng nhập = mã sinh viên, mật khẩu ban đầu = mã sinh viên,
    /// bắt buộc đổi mật khẩu ở lần đăng nhập đầu tiên.
    /// Các hàm chỉ thêm vào DbContext; nơi gọi tự SaveChanges.
    /// </summary>
    public static class TaiKhoanSinhVienHelper
    {
        /// <summary>Tạo (hoặc gắn lại) tài khoản cho một sinh viên chưa có. Trả về true nếu đã tạo/gắn.</summary>
        public static bool TaoNeuChuaCo(QuanLiSinhVien_SOVIAEntities db, Sinhvien sv)
        {
            if (sv == null || sv.MaTK.HasValue || sv.TaiKhoan != null) return false;

            var daCo = db.TaiKhoans.Local.FirstOrDefault(t => string.Equals(t.TenDangNhap, sv.MaSV, StringComparison.OrdinalIgnoreCase))
                       ?? db.TaiKhoans.FirstOrDefault(t => t.TenDangNhap == sv.MaSV);
            return TaoHoacGan(db, sv, daCo);
        }

        /// <summary>Tạo tài khoản cho mọi sinh viên chưa có tài khoản. Trả về số tài khoản đã tạo/gắn.</summary>
        public static int TaoChoSinhVienChuaCo(QuanLiSinhVien_SOVIAEntities db)
        {
            var dsSV = db.Sinhviens.Where(s => s.MaTK == null).ToList();
            if (dsSV.Count == 0) return 0;

            var dsMa = dsSV.Select(s => s.MaSV).ToList();
            var taiKhoanTrungTen = db.TaiKhoans.Where(t => dsMa.Contains(t.TenDangNhap)).ToList()
                .GroupBy(t => t.TenDangNhap, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

            int dem = 0;
            foreach (var sv in dsSV)
            {
                TaiKhoan daCo;
                taiKhoanTrungTen.TryGetValue(sv.MaSV, out daCo);
                if (TaoHoacGan(db, sv, daCo)) dem++;
            }
            return dem;
        }

        private static bool TaoHoacGan(QuanLiSinhVien_SOVIAEntities db, Sinhvien sv, TaiKhoan daCo)
        {
            if (daCo != null)
            {
                // Đã có tài khoản sinh viên trùng tên (chưa gắn) → gắn lại; trùng với tài khoản cán bộ → bỏ qua.
                if (daCo.Quyen != HangSo.Quyen.SinhVien) return false;
                if (db.Sinhviens.Local.Any(s => s != sv && s.MaTK == daCo.Id && daCo.Id > 0)) return false;
                sv.TaiKhoan = daCo;
                return true;
            }

            var tk = new TaiKhoan
            {
                TenDangNhap = sv.MaSV,
                HoTen = sv.HoTen,
                Quyen = HangSo.Quyen.SinhVien,
                MatKhau = MatKhauHelper.BamMatKhauTam(sv.MaSV),
                HoatDong = true,
                PhaiDoiMatKhau = true
            };
            db.TaiKhoans.Add(tk);
            sv.TaiKhoan = tk;
            return true;
        }

        /// <summary>Xóa tài khoản của sinh viên (gọi trước khi xóa hồ sơ sinh viên).</summary>
        public static void XoaTaiKhoan(QuanLiSinhVien_SOVIAEntities db, Sinhvien sv)
        {
            if (sv == null || !sv.MaTK.HasValue) return;
            var tk = db.TaiKhoans.Find(sv.MaTK.Value);
            sv.MaTK = null;
            sv.TaiKhoan = null;
            if (tk != null && tk.Quyen == HangSo.Quyen.SinhVien) db.TaiKhoans.Remove(tk);
        }
    }
}
