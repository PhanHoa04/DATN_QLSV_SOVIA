using System;
using System.Web;
using DATN_StudentMangement.Models;

namespace DATN_StudentMangement.Helpers
{
    /// <summary>
    /// Ghi nhật ký hệ thống (NhatKyHeThong) và lịch sử sửa điểm (LichSuSuaDiem).
    /// Các hàm chỉ thêm bản ghi vào DbContext; nơi gọi tự SaveChanges cùng với thao tác chính
    /// để nhật ký và dữ liệu được lưu trong cùng một lần (không có nhật ký "ma" khi thao tác lỗi).
    /// </summary>
    public static class NhatKyHelper
    {
        public static class HanhDong
        {
            public const string DangNhap = "Đăng nhập";
            public const string DangNhapThatBai = "Đăng nhập thất bại";
            public const string DoiMatKhau = "Đổi mật khẩu";
            public const string TaoTaiKhoan = "Tạo tài khoản";
            public const string KhoaTaiKhoan = "Khóa tài khoản";
            public const string MoKhoaTaiKhoan = "Mở khóa tài khoản";
            public const string DatLaiMatKhau = "Đặt lại mật khẩu";
            public const string CapNhatKhoa = "Cập nhật khoa";
            public const string XoaKhoa = "Xóa khoa";
            public const string CapNhatLopHanhChinh = "Cập nhật lớp hành chính";
            public const string XoaLopHanhChinh = "Xóa lớp hành chính";
            public const string PhanCongGiangVien = "Phân công giảng viên";
            public const string GuiDuyet = "Gửi duyệt bảng điểm";
            public const string DuyetBangDiem = "Duyệt bảng điểm";
            public const string TraLaiBangDiem = "Trả lại bảng điểm";
            public const string CongBoBangDiem = "Công bố bảng điểm";
            public const string MoLaiBangDiem = "Mở lại bảng điểm";
            public const string GuiPhucKhao = "Gửi phúc khảo";
            public const string ChuyenPhucKhao = "Chuyển phúc khảo cho giảng viên";
            public const string TuChoiPhucKhao = "Từ chối phúc khảo";
            public const string ChamPhucKhao = "Chấm phúc khảo";
        }

        public static void Ghi(QuanLiSinhVien_SOVIAEntities db, string tenDangNhap, string hanhDong, string doiTuong, string chiTiet)
        {
            db.NhatKyHeThongs.Add(new NhatKyHeThong
            {
                ThoiGian = DateTime.Now,
                TenDangNhap = CatChuoi(tenDangNhap, 50),
                HanhDong = CatChuoi(hanhDong, 100),
                DoiTuong = CatChuoi(doiTuong, 100),
                ChiTiet = CatChuoi(chiTiet, 1000),
                DiaChiIP = CatChuoi(DiaChiIPHienTai(), 45)
            });
        }

        public static void GhiSuaDiem(QuanLiSinhVien_SOVIAEntities db, string maLHP, string maSV, string nguoiSua, string noiDung, string lyDo)
        {
            if (string.IsNullOrEmpty(noiDung)) return;
            db.LichSuSuaDiems.Add(new LichSuSuaDiem
            {
                MaLHP = maLHP,
                MaSV = maSV,
                ThoiGian = DateTime.Now,
                NguoiSua = CatChuoi(string.IsNullOrEmpty(nguoiSua) ? "(không rõ)" : nguoiSua, 50),
                NoiDung = CatChuoi(noiDung, 1000),
                LyDo = CatChuoi(lyDo, 200)
            });
        }

        private static string DiaChiIPHienTai()
        {
            var ctx = HttpContext.Current;
            if (ctx == null || ctx.Request == null) return null;
            return ctx.Request.UserHostAddress;
        }

        private static string CatChuoi(string s, int doDai)
        {
            if (s == null) return null;
            return s.Length <= doDai ? s : s.Substring(0, doDai);
        }
    }
}
