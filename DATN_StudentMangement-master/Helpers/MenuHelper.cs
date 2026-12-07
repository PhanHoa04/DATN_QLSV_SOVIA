using System;
using System.Collections.Generic;
using System.Linq;

namespace DATN_StudentMangement.Helpers
{
    /// <summary>Một mục trên thanh menu bên trái.</summary>
    public class MucMenu
    {
        public string Ten { get; set; }
        public string BieuTuong { get; set; }
        public string Controller { get; set; }
        public string Action { get; set; }

        /// <summary>true: chỉ sáng khi đúng action này; false: sáng với mọi action của controller.</summary>
        public bool ChiSangDungAction { get; set; }

        public bool DangChon(string controller, string action)
        {
            if (!string.Equals(controller, Controller, StringComparison.OrdinalIgnoreCase)) return false;
            return !ChiSangDungAction || string.Equals(action, Action, StringComparison.OrdinalIgnoreCase);
        }
    }

    /// <summary>Nhóm mục menu, có thể có tiêu đề nhóm.</summary>
    public class NhomMenu
    {
        public string TieuDe { get; set; }
        public List<MucMenu> Muc { get; set; }
    }

    /// <summary>
    /// Menu theo tác nhân. Menu chỉ là lối tắt: quyền thật luôn được kiểm tra ở controller
    /// (thuộc tính YeuCauQuyen và các kiểm tra Trưởng khoa / Cố vấn trong CSDL).
    /// </summary>
    public static class MenuHelper
    {
        public static List<NhomMenu> TaoMenu(string quyen, bool laTruongKhoa, bool laCoVan)
        {
            var ds = new List<NhomMenu>();
            switch (quyen)
            {
                case HangSo.Quyen.Admin:
                    ds.Add(Nhom("Quản trị hệ thống",
                        Muc("Tài khoản", "fa-solid fa-user-shield", "TaiKhoan"),
                        Muc("Khoa", "fa-solid fa-building-columns", "Khoa"),
                        MucAction("Nhật ký hệ thống", "fa-solid fa-clock-rotate-left", "NhatKy", "Index"),
                        MucAction("Lịch sử sửa điểm", "fa-solid fa-pen-to-square", "NhatKy", "SuaDiem")));
                    break;

                case HangSo.Quyen.PhongDaoTao:
                    ds.Add(Nhom(null, Muc("Tổng quan", "fa-solid fa-chart-pie", "TongQuan")));
                    ds.Add(Nhom("Quản lý đào tạo",
                        Muc("Sinh viên", "fa-solid fa-users", "SinhVien"),
                        Muc("Lớp hành chính", "fa-solid fa-people-roof", "LopHanhChinh"),
                        Muc("Giảng viên", "fa-solid fa-user-tie", "GiangVien"),
                        Muc("Môn học", "fa-solid fa-book", "MonHoc"),
                        Muc("Lớp học phần", "fa-solid fa-layer-group", "LopHP")));
                    ds.Add(Nhom("Kết quả học tập",
                        Muc("Duyệt & công bố điểm", "fa-solid fa-clipboard-check", "BangDiem"),
                        Muc("Phúc khảo", "fa-solid fa-rotate", "PhucKhao"),
                        MucAction("SV không đạt / cấm thi", "fa-solid fa-user-xmark", "BaoCao", "KhongDat"),
                        MucAction("Phổ điểm & tỷ lệ đạt", "fa-solid fa-chart-column", "BaoCao", "PhoDiem"),
                        MucAction("Lịch sử sửa điểm", "fa-solid fa-pen-to-square", "NhatKy", "SuaDiem")));
                    break;

                case HangSo.Quyen.GiangVien:
                    ds.Add(Nhom("Giảng dạy",
                        Muc("Lớp học phần", "fa-solid fa-layer-group", "LopHP"),
                        Muc("Bảng điểm", "fa-solid fa-clipboard-check", "BangDiem"),
                        Muc("Phúc khảo", "fa-solid fa-rotate", "PhucKhao"),
                        MucAction("SV không đạt / cấm thi", "fa-solid fa-user-xmark", "BaoCao", "KhongDat"),
                        MucAction("Phổ điểm", "fa-solid fa-chart-column", "BaoCao", "PhoDiem")));
                    if (laCoVan)
                    {
                        ds.Add(Nhom("Cố vấn học tập",
                            Muc("Lớp cố vấn", "fa-solid fa-user-graduate", "CoVan")));
                    }
                    if (laTruongKhoa)
                    {
                        ds.Add(Nhom("Trưởng khoa",
                            MucAction("Tổng quan khoa", "fa-solid fa-building-columns", "TruongKhoa", "Index"),
                            MucAction("Phân công giảng dạy", "fa-solid fa-people-arrows", "TruongKhoa", "PhanCong")));
                    }
                    break;

                case HangSo.Quyen.SinhVien:
                    ds.Add(Nhom(null,
                        MucAction("Trang của tôi", "fa-solid fa-house-user", "CongSinhVien", "Index"),
                        MucAction("Kết quả học tập", "fa-solid fa-graduation-cap", "CongSinhVien", "KetQua"),
                        MucAction("Lịch học", "fa-solid fa-calendar-week", "CongSinhVien", "LichHoc"),
                        MucAction("Phúc khảo", "fa-solid fa-rotate", "CongSinhVien", "PhucKhao")));
                    break;

                case HangSo.Quyen.LanhDao:
                    ds.Add(Nhom(null, Muc("Tổng quan", "fa-solid fa-chart-pie", "TongQuan")));
                    ds.Add(Nhom("Báo cáo",
                        Muc("Bảng điểm", "fa-solid fa-clipboard-check", "BangDiem"),
                        MucAction("SV không đạt / cấm thi", "fa-solid fa-user-xmark", "BaoCao", "KhongDat"),
                        MucAction("Phổ điểm & tỷ lệ đạt", "fa-solid fa-chart-column", "BaoCao", "PhoDiem"),
                        Muc("Lớp hành chính", "fa-solid fa-people-roof", "LopHanhChinh")));
                    break;
            }
            return ds;
        }

        /// <summary>Tên vai trò hiển thị cạnh tên người dùng, kèm vai trò kiêm nhiệm của giảng viên.</summary>
        public static string MoTaVaiTro(string quyen, bool laTruongKhoa, bool laCoVan)
        {
            var phan = new List<string> { PhanQuyenHelper.TenQuyen(quyen) };
            if (laTruongKhoa) phan.Add("Trưởng khoa");
            if (laCoVan) phan.Add("Cố vấn học tập");
            return string.Join(" · ", phan.Where(p => !string.IsNullOrEmpty(p)));
        }

        private static NhomMenu Nhom(string tieuDe, params MucMenu[] muc)
        {
            return new NhomMenu { TieuDe = tieuDe, Muc = muc.ToList() };
        }

        /// <summary>Mục trỏ tới action Index, sáng với mọi trang của controller.</summary>
        private static MucMenu Muc(string ten, string bieuTuong, string controller)
        {
            return new MucMenu { Ten = ten, BieuTuong = bieuTuong, Controller = controller, Action = "Index" };
        }

        /// <summary>Mục trỏ tới một action cụ thể, chỉ sáng ở đúng action đó.</summary>
        private static MucMenu MucAction(string ten, string bieuTuong, string controller, string action)
        {
            return new MucMenu { Ten = ten, BieuTuong = bieuTuong, Controller = controller, Action = action, ChiSangDungAction = true };
        }
    }
}
