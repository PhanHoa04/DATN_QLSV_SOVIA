using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using DATN_StudentMangement.Helpers;

namespace DATN_StudentMangement.Models
{
    // ViewModel cho các form. Không bind thẳng vào entity của EF (tránh gán dư thuộc tính như AnhDaiDien, TrangThai…)
    // và để kiểm tra hợp lệ ở phía server bằng DataAnnotations (ModelState.IsValid).

    public static class CheDoForm
    {
        public const string Them = "them";
        public const string Sua = "sua";
    }

    public class SinhVienForm
    {
        /// <summary>"them" hoặc "sua" – quyết định thêm mới hay cập nhật, không suy ra từ việc mã đã tồn tại hay chưa.</summary>
        public string CheDo { get; set; }

        [StringLength(50)]
        public string MaSV { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ tên.")]
        [StringLength(100, ErrorMessage = "Họ tên tối đa 100 ký tự.")]
        public string HoTen { get; set; }

        [StringLength(10)]
        public string GioiTinh { get; set; }

        [DataType(DataType.Date)]
        public DateTime? NgaySinh { get; set; }

        [StringLength(15, ErrorMessage = "Số điện thoại tối đa 15 ký tự.")]
        [RegularExpression(@"^[0-9+\-\s]*$", ErrorMessage = "Số điện thoại chỉ gồm chữ số.")]
        public string SoDT { get; set; }

        [StringLength(100)]
        [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập khóa nhập học (ví dụ K17).")]
        [StringLength(20)]
        public string KhoaNhapHoc { get; set; }

        [StringLength(100)]
        public string NganhHoc { get; set; }

        [StringLength(50)]
        public string TrangThaiHocTap { get; set; }

        /// <summary>Lớp hành chính (lớp sinh hoạt); để trống = chưa xếp lớp.</summary>
        [StringLength(20)]
        public string MaLop { get; set; }
    }

    public class GiangVienForm
    {
        public string CheDo { get; set; }

        [StringLength(50)]
        public string MaGV { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ tên.")]
        [StringLength(100, ErrorMessage = "Họ tên tối đa 100 ký tự.")]
        public string HoTen { get; set; }

        [StringLength(10)]
        public string GioiTinh { get; set; }

        [DataType(DataType.Date)]
        public DateTime? NgaySinh { get; set; }

        [StringLength(15, ErrorMessage = "Số điện thoại tối đa 15 ký tự.")]
        [RegularExpression(@"^[0-9+\-\s]*$", ErrorMessage = "Số điện thoại chỉ gồm chữ số.")]
        public string SoDT { get; set; }

        [StringLength(100)]
        [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
        public string Email { get; set; }

        [StringLength(50)]
        public string HocHam { get; set; }

        [StringLength(50)]
        public string HocVi { get; set; }

        [StringLength(100)]
        public string ChuyenNganh { get; set; }

        /// <summary>Khoa công tác; để trống = chưa thuộc khoa nào.</summary>
        [StringLength(20)]
        public string MaKhoa { get; set; }

        /// <summary>Bắt buộc khi thêm mới; khi sửa để trống = giữ mật khẩu cũ.</summary>
        [StringLength(100, MinimumLength = HangSo.DoDaiMatKhauToiThieu, ErrorMessage = "Mật khẩu phải có từ 6 đến 100 ký tự.")]
        [DataType(DataType.Password)]
        public string MatKhau { get; set; }
    }

    public class MonHocForm : IValidatableObject
    {
        public string CheDo { get; set; }

        [StringLength(50)]
        public string MaMH { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên môn học.")]
        [StringLength(100, ErrorMessage = "Tên môn học tối đa 100 ký tự.")]
        public string TenMH { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số tín chỉ.")]
        [Range(1, 10, ErrorMessage = "Số tín chỉ phải từ 1 đến 10.")]
        public int? SoTinChi { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tỷ lệ TX1.")]
        [Range(0, 100, ErrorMessage = "Tỷ lệ TX1 phải từ 0 đến 100.")]
        public int? TyLeTX1 { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tỷ lệ TX2.")]
        [Range(0, 100, ErrorMessage = "Tỷ lệ TX2 phải từ 0 đến 100.")]
        public int? TyLeTX2 { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tỷ lệ thi.")]
        [Range(0, 100, ErrorMessage = "Tỷ lệ thi phải từ 0 đến 100.")]
        public int? TyLeThi { get; set; }

        /// <summary>Khoa quản lý môn (Trưởng khoa này duyệt bảng điểm các lớp của môn).</summary>
        [StringLength(20)]
        public string MaKhoa { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (TyLeTX1.HasValue && TyLeTX2.HasValue && TyLeThi.HasValue
                && TyLeTX1.Value + TyLeTX2.Value + TyLeThi.Value != 100)
            {
                yield return new ValidationResult("Tổng tỷ lệ TX1 + TX2 + Thi phải bằng 100%.",
                    new[] { "TyLeTX1", "TyLeTX2", "TyLeThi" });
            }
        }
    }

    public class LopHPForm
    {
        public string CheDo { get; set; }

        [StringLength(50)]
        public string MaLHP { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn môn học.")]
        [StringLength(50)]
        public string MaMH { get; set; }

        [StringLength(50)]
        public string MaGV { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn năm học.")]
        [RegularExpression(@"^\d{4}-\d{4}$", ErrorMessage = "Năm học phải có dạng 2025-2026.")]
        public string NamHoc { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn học kỳ.")]
        public string HocKi { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn thứ.")]
        public string Thu { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn buổi học.")]
        public string Buoi { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập sĩ số tối đa.")]
        [Range(1, 500, ErrorMessage = "Sĩ số tối đa phải từ 1 đến 500.")]
        public int? SiSoToiDa { get; set; }

        /// <summary>Số buổi học của lớp (căn cứ xét cấm thi); để trống = tính theo số tín chỉ của môn.</summary>
        [Range(1, 200, ErrorMessage = "Số buổi học phải từ 1 đến 200.")]
        public int? SoBuoiHoc { get; set; }
    }

    public class CapNhatDiemForm
    {
        [Required]
        public string MaLHP { get; set; }

        [Required]
        public string MaSV { get; set; }

        [Range(0.0, 10.0, ErrorMessage = "Điểm TX1 phải từ 0 đến 10.")]
        public double? DiemTX1 { get; set; }

        [Range(0.0, 10.0, ErrorMessage = "Điểm TX2 phải từ 0 đến 10.")]
        public double? DiemTX2 { get; set; }

        [Range(0.0, 10.0, ErrorMessage = "Điểm thi phải từ 0 đến 10.")]
        public double? DiemThi { get; set; }

        [Range(0, 200, ErrorMessage = "Số buổi vắng phải từ 0 trở lên.")]
        public int? SoBuoiVang { get; set; }
    }

    public class DoiMatKhauForm
    {
        [Required(ErrorMessage = "Vui lòng nhập mật khẩu hiện tại.")]
        public string MatKhauCu { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu mới.")]
        [StringLength(100, MinimumLength = HangSo.DoDaiMatKhauToiThieu, ErrorMessage = "Mật khẩu mới phải có từ 6 đến 100 ký tự.")]
        public string MatKhauMoi { get; set; }

        [Required(ErrorMessage = "Vui lòng xác nhận mật khẩu mới.")]
        [Compare("MatKhauMoi", ErrorMessage = "Xác nhận mật khẩu mới không khớp.")]
        public string XacNhanMatKhau { get; set; }
    }
}
