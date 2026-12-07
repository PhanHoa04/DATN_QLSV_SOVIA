using System.Collections.Generic;
using System.Linq;
using DATN_StudentMangement.Models;

namespace DATN_StudentMangement.Helpers
{
    /// <summary>Địa chỉ một trang (action + controller).</summary>
    public class DiaChiTrang
    {
        public string Action { get; set; }
        public string Controller { get; set; }
    }

    /// <summary>
    /// Phân quyền theo tác nhân.
    /// Quyền gốc lưu ở TaiKhoan.Quyen: Admin (Quản trị hệ thống), PhongDaoTao, GiangVien, SinhVien, LanhDao.
    /// Trưởng khoa và Cố vấn học tập là giảng viên được gán thêm vai trò qua dữ liệu
    /// (Khoa.MaTruongKhoa, LopHanhChinh.MaGVCoVan), nên luôn kiểm tra lại trong CSDL khi thực hiện thao tác.
    /// </summary>
    public static class PhanQuyenHelper
    {
        public static string TenQuyen(string quyen)
        {
            switch (quyen)
            {
                case HangSo.Quyen.Admin: return "Quản trị hệ thống";
                case HangSo.Quyen.PhongDaoTao: return "Phòng Đào tạo";
                case HangSo.Quyen.GiangVien: return "Giảng viên";
                case HangSo.Quyen.SinhVien: return "Sinh viên";
                case HangSo.Quyen.LanhDao: return "Lãnh đạo trường";
                default: return quyen ?? "";
            }
        }

        public static string MauQuyen(string quyen)
        {
            switch (quyen)
            {
                case HangSo.Quyen.Admin: return "bg-danger";
                case HangSo.Quyen.PhongDaoTao: return "bg-primary";
                case HangSo.Quyen.GiangVien: return "bg-success";
                case HangSo.Quyen.SinhVien: return "bg-info text-dark";
                case HangSo.Quyen.LanhDao: return "bg-warning text-dark";
                default: return "bg-secondary";
            }
        }

        /// <summary>Trang đầu tiên của từng tác nhân sau khi đăng nhập.</summary>
        public static DiaChiTrang TrangChu(string quyen)
        {
            switch (quyen)
            {
                case HangSo.Quyen.Admin: return new DiaChiTrang { Action = "Index", Controller = "TaiKhoan" };
                case HangSo.Quyen.PhongDaoTao:
                case HangSo.Quyen.LanhDao: return new DiaChiTrang { Action = "Index", Controller = "TongQuan" };
                case HangSo.Quyen.SinhVien: return new DiaChiTrang { Action = "Index", Controller = "CongSinhVien" };
                default: return new DiaChiTrang { Action = "Index", Controller = "LopHP" };
            }
        }

        /// <summary>Mã khoa mà giảng viên đang là Trưởng khoa; null nếu không phải Trưởng khoa.</summary>
        public static string KhoaLamTruong(QuanLiSinhVien_SOVIAEntities db, string maGV)
        {
            if (string.IsNullOrEmpty(maGV)) return null;
            return db.Khoas.Where(k => k.MaTruongKhoa == maGV).OrderBy(k => k.MaKhoa).Select(k => k.MaKhoa).FirstOrDefault();
        }

        /// <summary>Danh sách mã lớp hành chính mà giảng viên làm cố vấn học tập.</summary>
        public static List<string> LopCoVan(QuanLiSinhVien_SOVIAEntities db, string maGV)
        {
            if (string.IsNullOrEmpty(maGV)) return new List<string>();
            return db.LopHanhChinhs.Where(l => l.MaGVCoVan == maGV).OrderBy(l => l.MaLop).Select(l => l.MaLop).ToList();
        }

        /// <summary>Khoa quản lý lớp học phần = khoa quản lý môn học của lớp.</summary>
        public static string KhoaCuaLop(LopHP lhp)
        {
            return lhp != null && lhp.Monhoc != null ? lhp.Monhoc.MaKhoa : null;
        }

        /// <summary>
        /// Được xem bảng điểm của lớp: Phòng Đào tạo, Lãnh đạo; giảng viên dạy lớp; Trưởng khoa của khoa quản lý môn.
        /// </summary>
        public static bool CoTheXemLop(LopHP lhp, string quyen, string maGV, string maKhoaTruongKhoa)
        {
            if (lhp == null) return false;
            if (quyen == HangSo.Quyen.PhongDaoTao || quyen == HangSo.Quyen.LanhDao) return true;
            if (quyen != HangSo.Quyen.GiangVien || string.IsNullOrEmpty(maGV)) return false;
            if (lhp.MaGV == maGV) return true;
            return !string.IsNullOrEmpty(maKhoaTruongKhoa) && KhoaCuaLop(lhp) == maKhoaTruongKhoa;
        }

        /// <summary>Chỉ giảng viên dạy lớp mới được nhập điểm, và chỉ khi bảng điểm đang ở trạng thái "Đang nhập".</summary>
        public static bool CoTheNhapDiem(LopHP lhp, string quyen, string maGV)
        {
            return lhp != null && quyen == HangSo.Quyen.GiangVien && !string.IsNullOrEmpty(maGV)
                   && lhp.MaGV == maGV && BangDiemHelper.ChoPhepSuaDiem(lhp);
        }

        /// <summary>Trưởng khoa duyệt / trả lại bảng điểm các lớp thuộc khoa mình khi bảng điểm đang chờ duyệt.</summary>
        public static bool CoTheDuyet(LopHP lhp, string quyen, string maKhoaTruongKhoa)
        {
            return lhp != null && quyen == HangSo.Quyen.GiangVien && !string.IsNullOrEmpty(maKhoaTruongKhoa)
                   && KhoaCuaLop(lhp) == maKhoaTruongKhoa && lhp.TrangThaiBangDiem == TrangThaiBangDiem.ChoDuyet;
        }
    }
}
