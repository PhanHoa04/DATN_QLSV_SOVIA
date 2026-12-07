using System.Collections.Generic;

namespace DATN_StudentMangement.Helpers
{
    /// <summary>
    /// Gom các chuỗi/giá trị "cứng" dùng chung trong toàn hệ thống vào một chỗ.
    /// </summary>
    public static class HangSo
    {
        /// <summary>
        /// Quyền gốc lưu ở cột TaiKhoan.Quyen. Trưởng khoa và Cố vấn học tập không phải quyền riêng:
        /// đó là giảng viên được gán thêm vai trò qua dữ liệu (Khoa.MaTruongKhoa, LopHanhChinh.MaGVCoVan).
        /// </summary>
        public static class Quyen
        {
            /// <summary>Quản trị hệ thống: tài khoản, danh mục khoa, nhật ký hệ thống.</summary>
            public const string Admin = "Admin";
            /// <summary>Phòng Đào tạo: hồ sơ sinh viên/giảng viên, môn học, lớp, công bố điểm, phúc khảo.</summary>
            public const string PhongDaoTao = "PhongDaoTao";
            public const string GiangVien = "GiangVien";
            public const string SinhVien = "SinhVien";
            /// <summary>Lãnh đạo trường: chỉ xem tổng quan và báo cáo.</summary>
            public const string LanhDao = "LanhDao";

            public static readonly IList<string> TatCa = new[] { Admin, PhongDaoTao, GiangVien, SinhVien, LanhDao };
        }

        public static class SessionKey
        {
            public const string Quyen = "Quyen";
            public const string TenDangNhap = "TenDangNhap";
            public const string MaTK = "MaTK";
            public const string MaGV = "MaGV";
            public const string HoTen = "HoTen";
            public const string MaSV = "MaSV";
            /// <summary>true: tài khoản phải đổi mật khẩu trước khi dùng các chức năng khác.</summary>
            public const string PhaiDoiMatKhau = "PhaiDoiMatKhau";
            /// <summary>Cờ hiển thị menu (tính lúc đăng nhập); các thao tác vẫn kiểm tra lại trong CSDL.</summary>
            public const string LaTruongKhoa = "LaTruongKhoa";
            public const string LaCoVan = "LaCoVan";
        }

        public static class TrangThaiLop
        {
            public const string MoDangKy = "Mở đăng ký";
            public const string DaKhoa = "Đã khóa";
        }

        public static class TrangThaiSV
        {
            public const string DangHoc = "Đang học";
            public const string DaTotNghiep = "Đã tốt nghiệp";
            public const string BaoLuu = "Bảo lưu";
            public const string DinhChi = "Đình chỉ";

            public static readonly IList<string> TatCa = new[] { DangHoc, DaTotNghiep, BaoLuu, DinhChi };
        }

        public static class HocKy
        {
            public const string Ky1 = "Kỳ 1";
            public const string KyXuan = "Kỳ Xuân";
            public const string Ky2 = "Kỳ 2";
            public const string KyHe = "Kỳ Hè";

            /// <summary>Thứ tự các học kỳ trong một năm học.</summary>
            public static readonly IList<string> TatCa = new[] { Ky1, KyXuan, Ky2, KyHe };
        }

        public static readonly IList<string> DanhSachThu = new[] { "Thứ 2", "Thứ 3", "Thứ 4", "Thứ 5", "Thứ 6", "Thứ 7", "Chủ nhật" };
        public static readonly IList<string> DanhSachBuoi = new[] { "Sáng", "Chiều", "Tối" };
        public static readonly IList<string> DanhSachGioiTinh = new[] { "Nam", "Nữ" };

        /// <summary>Tỷ lệ mặc định (%) khi môn học chưa khai báo tỷ lệ.</summary>
        public const int TyLeTX1MacDinh = 15;
        public const int TyLeTX2MacDinh = 15;
        public const int TyLeThiMacDinh = 70;

        public const int SoTinChiMacDinh = 3;
        public const int SiSoMacDinh = 50;

        /// <summary>Số ngày sau khi kết thúc học kỳ mà giảng viên vẫn được nhập điểm (hạn nộp điểm).</summary>
        public const int SoNgayHanNhapDiem = 30;

        /// <summary>Điểm tổng kết tối thiểu để đạt học phần.</summary>
        public const double DiemDat = 4.0;

        public const int DoDaiMatKhauToiThieu = 6;

        /// <summary>Đăng nhập sai liên tiếp quá số lần này thì tạm khóa tài khoản.</summary>
        public const int SoLanDangNhapSaiToiDa = 5;
        public const int SoPhutKhoaDangNhap = 5;

        public const int KichThuocAnhToiDaKB = 2048;
        public const int KichThuocExcelToiDaKB = 5120;
    }
}
