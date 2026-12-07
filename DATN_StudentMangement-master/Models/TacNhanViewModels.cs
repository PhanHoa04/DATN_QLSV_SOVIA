using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using DATN_StudentMangement.Helpers;

namespace DATN_StudentMangement.Models
{
    // ViewModel cho các chức năng của các tác nhân mở rộng:
    // Quản trị hệ thống, Phòng Đào tạo, Trưởng khoa, Cố vấn học tập, Sinh viên, Lãnh đạo.

    // ------------------------------------------------------------------ Quản trị hệ thống

    public class TaiKhoanDong
    {
        public int Id { get; set; }
        public string TenDangNhap { get; set; }
        public string HoTen { get; set; }
        public string Quyen { get; set; }
        public string GanVoi { get; set; }
        public bool HoatDong { get; set; }
        public bool PhaiDoiMatKhau { get; set; }
        public DateTime? LanDangNhapCuoi { get; set; }
    }

    public class TaiKhoanForm
    {
        [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Tên đăng nhập phải có từ 3 đến 50 ký tự.")]
        [RegularExpression(@"^[A-Za-z0-9_.\-]+$", ErrorMessage = "Tên đăng nhập chỉ gồm chữ không dấu, số và các ký tự . _ -")]
        public string TenDangNhap { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ tên.")]
        [StringLength(100, ErrorMessage = "Họ tên tối đa 100 ký tự.")]
        public string HoTen { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn quyền.")]
        public string Quyen { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu ban đầu.")]
        [StringLength(100, MinimumLength = HangSo.DoDaiMatKhauToiThieu, ErrorMessage = "Mật khẩu phải có từ 6 đến 100 ký tự.")]
        [DataType(DataType.Password)]
        public string MatKhau { get; set; }

        public bool PhaiDoiMatKhau { get; set; }
    }

    public class KhoaDong
    {
        public string MaKhoa { get; set; }
        public string TenKhoa { get; set; }
        public string MaTruongKhoa { get; set; }
        public string TenTruongKhoa { get; set; }
        public int SoGiangVien { get; set; }
        public int SoMonHoc { get; set; }
        public int SoLopHanhChinh { get; set; }
    }

    public class KhoaForm
    {
        public string CheDo { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mã khoa.")]
        [StringLength(20, ErrorMessage = "Mã khoa tối đa 20 ký tự.")]
        [RegularExpression(@"^[A-Za-z0-9_\-]+$", ErrorMessage = "Mã khoa chỉ gồm chữ không dấu, số và các ký tự _ -")]
        public string MaKhoa { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên khoa.")]
        [StringLength(100, ErrorMessage = "Tên khoa tối đa 100 ký tự.")]
        public string TenKhoa { get; set; }

        [StringLength(50)]
        public string MaTruongKhoa { get; set; }
    }

    // ------------------------------------------------------------------ Lớp hành chính / Cố vấn học tập

    public class LopHanhChinhDong
    {
        public string MaLop { get; set; }
        public string TenLop { get; set; }
        public string MaKhoa { get; set; }
        public string TenKhoa { get; set; }
        public string KhoaHoc { get; set; }
        public string NganhHoc { get; set; }
        public string MaGVCoVan { get; set; }
        public string TenCoVan { get; set; }
        public int SiSo { get; set; }
    }

    public class LopHanhChinhForm
    {
        public string CheDo { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mã lớp.")]
        [StringLength(20, ErrorMessage = "Mã lớp tối đa 20 ký tự.")]
        [RegularExpression(@"^[A-Za-z0-9_\-]+$", ErrorMessage = "Mã lớp chỉ gồm chữ không dấu, số và các ký tự _ -")]
        public string MaLop { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên lớp.")]
        [StringLength(100, ErrorMessage = "Tên lớp tối đa 100 ký tự.")]
        public string TenLop { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn khoa.")]
        [StringLength(20)]
        public string MaKhoa { get; set; }

        [StringLength(20)]
        public string KhoaHoc { get; set; }

        [StringLength(100)]
        public string NganhHoc { get; set; }

        [StringLength(50)]
        public string MaGVCoVan { get; set; }
    }

    /// <summary>Một sinh viên kèm tổng hợp kết quả học tập (dùng cho danh sách lớp hành chính).</summary>
    public class SinhVienTongKet
    {
        public Sinhvien SinhVien { get; set; }
        public TongKetHocTap TongKet { get; set; }
    }

    public class LopHanhChinhChiTiet
    {
        public LopHanhChinh Lop { get; set; }
        public string TenKhoa { get; set; }
        public string TenCoVan { get; set; }
        public string EmailCoVan { get; set; }
        public List<SinhVienTongKet> DanhSach { get; set; }

        // Số liệu của cả lớp (trước khi áp bộ lọc "có nợ" / "bị cảnh báo").
        public int SiSo { get; set; }
        public int SoCoHocPhanNo { get; set; }
        public int SoBiCanhBao { get; set; }
        public double? DiemTBTichLuyLop { get; set; }

        /// <summary>Tên action/controller để mở hồ sơ học tập một sinh viên (khác nhau giữa PĐT và cố vấn).</summary>
        public string ActionHoSo { get; set; }
        public string ControllerHoSo { get; set; }
    }

    /// <summary>Hồ sơ học tập của một sinh viên: thông tin chung + bảng điểm theo học kỳ.</summary>
    public class HoSoHocTap
    {
        public Sinhvien SinhVien { get; set; }
        public LopHanhChinh Lop { get; set; }
        public string TenKhoa { get; set; }
        public GiangVien CoVan { get; set; }
        public TongKetHocTap TongKet { get; set; }
    }

    // ------------------------------------------------------------------ Bảng điểm (quy trình duyệt)

    public class BangDiemDong
    {
        public string MaLHP { get; set; }
        public string MaMH { get; set; }
        public string TenMH { get; set; }
        public string MaGV { get; set; }
        public string TenGV { get; set; }
        public string MaKhoa { get; set; }
        public string NamHoc { get; set; }
        public string HocKi { get; set; }
        public string TrangThaiBangDiem { get; set; }
        public string LyDoTraLai { get; set; }
        public DateTime? NgayGui { get; set; }
        public DateTime? NgayDuyet { get; set; }
        public DateTime? NgayCongBo { get; set; }
        public int SiSo { get; set; }
    }

    public class DongDiemSinhVien
    {
        public ChiTietLopHP Diem { get; set; }
        public string HoTen { get; set; }
        public string MaLop { get; set; }
        public KetQuaHocPhan KetQua { get; set; }
        public string DiemChu { get; set; }
        public bool CoPhucKhao { get; set; }
    }

    public class BangDiemChiTiet
    {
        public LopHP Lop { get; set; }
        public string TenMH { get; set; }
        public int SoTinChi { get; set; }
        public string TenGV { get; set; }
        public string TenKhoa { get; set; }
        public int SoBuoiHoc { get; set; }
        public int SoBuoiVangToiDa { get; set; }
        public List<DongDiemSinhVien> DanhSach { get; set; }
        public ThongKeBangDiem ThongKe { get; set; }
        public List<NhatKyHeThong> QuaTrinh { get; set; }
        public List<LichSuSuaDiem> LichSuSuaDiem { get; set; }

        public bool CoTheNhapDiem { get; set; }
        public bool CoTheGuiDuyet { get; set; }
        public bool CoTheDuyet { get; set; }
        public bool CoTheTraLai { get; set; }
        public bool CoTheCongBo { get; set; }
        public bool CoTheMoLai { get; set; }
    }

    // ------------------------------------------------------------------ Trưởng khoa

    public class TruongKhoaTongQuan
    {
        public Khoa Khoa { get; set; }
        public string NamHoc { get; set; }
        public string HocKi { get; set; }
        public int SoGiangVien { get; set; }
        public int SoLopHocPhan { get; set; }
        public int SoLopChuaPhanCong { get; set; }
        public IDictionary<string, int> TheoTrangThai { get; set; }
        public List<BangDiemDong> ChoDuyet { get; set; }
        public List<BangDiemDong> ChuaPhanCong { get; set; }
    }

    public class PhanCongDong
    {
        public string MaLHP { get; set; }
        public string TenMH { get; set; }
        public string Thu { get; set; }
        public string Buoi { get; set; }
        public string MaGV { get; set; }
        public string TenGV { get; set; }
        public string TrangThaiBangDiem { get; set; }
        public int SiSo { get; set; }
    }

    // ------------------------------------------------------------------ Báo cáo

    public class DongKhongDat
    {
        public string MaSV { get; set; }
        public string HoTen { get; set; }
        public string MaLop { get; set; }
        public string MaLHP { get; set; }
        public string MaMH { get; set; }
        public string TenMH { get; set; }
        public string TenGV { get; set; }
        public string NamHoc { get; set; }
        public string HocKi { get; set; }
        public double? DiemTX1 { get; set; }
        public double? DiemTX2 { get; set; }
        public double? DiemThi { get; set; }
        public double? DiemTongKet { get; set; }
        public int? SoBuoiVang { get; set; }
        public int SoBuoiHoc { get; set; }
        public KetQuaHocPhan KetQua { get; set; }
        public string TrangThaiBangDiem { get; set; }
    }

    public class BoLocBaoCao
    {
        public string NamHoc { get; set; }
        public string HocKi { get; set; }
        public string MaKhoa { get; set; }
        public string MaMH { get; set; }
        public string MaLHP { get; set; }
        public string MaLop { get; set; }

        /// <summary>"" = không đạt + cấm thi; "khongdat" = chỉ không đạt do điểm; "camthi" = chỉ cấm thi (vắng quá quy định).</summary>
        public string Loai { get; set; }

        /// <summary>"congbo" (mặc định) = chỉ bảng điểm đã công bố; "tatca" = mọi trạng thái (kể cả đang nhập).</summary>
        public string PhamVi { get; set; }

        public bool ChiDaCongBo
        {
            get { return PhamVi != "tatca"; }
        }
    }

    public class ThongKeNhom
    {
        public string Ma { get; set; }
        public string Ten { get; set; }
        public int SoLop { get; set; }
        public int SoLuot { get; set; }
        public int Dat { get; set; }
        public int KhongDat { get; set; }
        public int CamThi { get; set; }
        public double? DiemTrungBinh { get; set; }

        public double TyLeDat
        {
            get
            {
                int tong = Dat + KhongDat + CamThi;
                return tong == 0 ? 0 : Math.Round(Dat * 100.0 / tong, 1);
            }
        }
    }

    public class PhoDiemViewModel
    {
        public BoLocBaoCao BoLoc { get; set; }
        public IDictionary<string, int> PhoDiem { get; set; }
        public int TongLuot { get; set; }
        public int TongDat { get; set; }
        public int TongKhongDat { get; set; }
        public int TongCamThi { get; set; }
        public List<ThongKeNhom> TheoMon { get; set; }
        public List<ThongKeNhom> TheoGiangVien { get; set; }
        public List<ThongKeNhom> TheoLop { get; set; }
    }

    // ------------------------------------------------------------------ Phúc khảo

    public class PhucKhaoDong
    {
        public PhucKhao PhucKhao { get; set; }
        public string HoTenSV { get; set; }
        public string TenMH { get; set; }
        public string MaGV { get; set; }
        public string TenGV { get; set; }
        public string NamHoc { get; set; }
        public string HocKi { get; set; }
        public double? DiemTongKet { get; set; }
    }

    /// <summary>Một học phần đã công bố mà sinh viên có thể gửi phúc khảo.</summary>
    public class HocPhanPhucKhao
    {
        public string MaLHP { get; set; }
        public string TenMH { get; set; }
        public string NamHoc { get; set; }
        public string HocKi { get; set; }
        public double? DiemThi { get; set; }
        public double? DiemTongKet { get; set; }
        public DateTime? HanPhucKhao { get; set; }
    }
}
