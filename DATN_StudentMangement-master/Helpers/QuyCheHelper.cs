using System;
using System.Configuration;
using System.Globalization;
using DATN_StudentMangement.Models;

namespace DATN_StudentMangement.Helpers
{
    /// <summary>Kết quả một học phần của một sinh viên.</summary>
    public enum KetQuaHocPhan
    {
        ChuaCoDiem = 0,
        Dat = 1,
        KhongDat = 2,
        CamThi = 3
    }

    /// <summary>
    /// Các quy tắc đánh giá theo quy chế đào tạo tín chỉ (Thông tư 08/2021/TT-BGDĐT).
    /// Ngưỡng có thể chỉnh trong Web.config (appSettings) mà không phải sửa mã:
    ///   QuyChe:TyLeVangToiDa        – % số buổi vắng tối đa, vượt quá thì bị cấm thi (mặc định 20)
    ///   QuyChe:DiemThiToiThieu      – điểm thi kết thúc dưới mức này thì học phần không đạt (mặc định 0 = không áp dụng)
    ///   QuyChe:SoNgayPhucKhao       – số ngày kể từ khi công bố điểm được gửi phúc khảo (mặc định 15)
    ///   QuyChe:SoBuoiMoiTinChi      – số buổi học ứng với 1 tín chỉ khi lớp chưa khai báo số buổi (mặc định 5)
    /// </summary>
    public static class QuyCheHelper
    {
        public static double TyLeVangToiDa
        {
            get { return DocSo("QuyChe:TyLeVangToiDa", 20); }
        }

        public static double DiemThiToiThieu
        {
            get { return DocSo("QuyChe:DiemThiToiThieu", 0); }
        }

        public static int SoNgayPhucKhao
        {
            get { return (int)DocSo("QuyChe:SoNgayPhucKhao", 15); }
        }

        public static int SoBuoiMoiTinChi
        {
            get { return (int)DocSo("QuyChe:SoBuoiMoiTinChi", 5); }
        }

        /// <summary>Số buổi học của lớp: lấy theo khai báo của lớp, nếu chưa có thì = số tín chỉ × số buổi mỗi tín chỉ.</summary>
        public static int SoBuoiHoc(LopHP lhp)
        {
            if (lhp != null && lhp.SoBuoiHoc.HasValue && lhp.SoBuoiHoc.Value > 0) return lhp.SoBuoiHoc.Value;
            int soTinChi = lhp != null && lhp.Monhoc != null && lhp.Monhoc.SoTinChi > 0 ? lhp.Monhoc.SoTinChi : HangSo.SoTinChiMacDinh;
            return soTinChi * SoBuoiMoiTinChi;
        }

        /// <summary>Số buổi vắng tối đa còn được dự thi (vắng nhiều hơn số này thì bị cấm thi).</summary>
        public static int SoBuoiVangToiDa(LopHP lhp)
        {
            return (int)Math.Floor(SoBuoiHoc(lhp) * TyLeVangToiDa / 100.0 + 1e-9);
        }

        /// <summary>Vắng quá <see cref="TyLeVangToiDa"/>% số buổi học thì không được dự thi kết thúc học phần.</summary>
        public static bool BiCamThi(int? soBuoiVang, LopHP lhp)
        {
            if (!soBuoiVang.HasValue || soBuoiVang.Value <= 0) return false;
            return soBuoiVang.Value * 100.0 / SoBuoiHoc(lhp) > TyLeVangToiDa + 1e-9;
        }

        /// <summary>
        /// Đánh giá kết quả học phần: Cấm thi (vắng quá quy định) → Chưa có điểm → Không đạt (tổng kết &lt; 4.0,
        /// hoặc điểm thi dưới mức tối thiểu nếu có cấu hình) → Đạt.
        /// </summary>
        public static KetQuaHocPhan DanhGia(ChiTietLopHP ct, LopHP lhp)
        {
            if (ct == null) return KetQuaHocPhan.ChuaCoDiem;
            if (BiCamThi(ct.SoBuoiVang, lhp)) return KetQuaHocPhan.CamThi;
            if (!ct.DiemTongKet.HasValue) return KetQuaHocPhan.ChuaCoDiem;
            if (ct.DiemTongKet.Value < HangSo.DiemDat - 1e-9) return KetQuaHocPhan.KhongDat;
            double nguongThi = DiemThiToiThieu;
            if (nguongThi > 0 && ct.DiemThi.HasValue && ct.DiemThi.Value < nguongThi - 1e-9) return KetQuaHocPhan.KhongDat;
            return KetQuaHocPhan.Dat;
        }

        /// <summary>Không đạt hoặc bị cấm thi (đều phải học lại).</summary>
        public static bool LaKhongDat(KetQuaHocPhan kq)
        {
            return kq == KetQuaHocPhan.KhongDat || kq == KetQuaHocPhan.CamThi;
        }

        public static string TenKetQua(KetQuaHocPhan kq)
        {
            switch (kq)
            {
                case KetQuaHocPhan.Dat: return "Đạt";
                case KetQuaHocPhan.KhongDat: return "Không đạt";
                case KetQuaHocPhan.CamThi: return "Cấm thi";
                default: return "Chưa có điểm";
            }
        }

        /// <summary>Lớp CSS (Bootstrap) cho nhãn kết quả.</summary>
        public static string MauKetQua(KetQuaHocPhan kq)
        {
            switch (kq)
            {
                case KetQuaHocPhan.Dat: return "bg-success";
                case KetQuaHocPhan.KhongDat: return "bg-danger";
                case KetQuaHocPhan.CamThi: return "bg-dark";
                default: return "bg-secondary";
            }
        }

        /// <summary>
        /// Điểm chữ của kết quả: cấm thi → F; chưa có điểm → rỗng; còn lại theo thang chữ của <see cref="DiemHelper.DiemChu"/>.
        /// </summary>
        public static string DiemChu(ChiTietLopHP ct, LopHP lhp)
        {
            var kq = DanhGia(ct, lhp);
            if (kq == KetQuaHocPhan.CamThi) return "F";
            if (kq == KetQuaHocPhan.ChuaCoDiem) return "";
            if (kq == KetQuaHocPhan.KhongDat) return "F";
            return DiemHelper.DiemChu(ct.DiemTongKet);
        }

        /// <summary>Quy đổi điểm chữ sang thang 4: A=4; B+=3.5; B=3; C+=2.5; C=2; D+=1.5; D=1; F=0.</summary>
        public static double? Diem4(string diemChu)
        {
            switch (diemChu)
            {
                case "A": return 4.0;
                case "B+": return 3.5;
                case "B": return 3.0;
                case "C+": return 2.5;
                case "C": return 2.0;
                case "D+": return 1.5;
                case "D": return 1.0;
                case "F": return 0.0;
                default: return null;
            }
        }

        /// <summary>Xếp loại theo điểm trung bình tích lũy thang 4.</summary>
        public static string XepLoai(double? diemTB4)
        {
            if (!diemTB4.HasValue) return "";
            double d = diemTB4.Value;
            if (d >= 3.6) return "Xuất sắc";
            if (d >= 3.2) return "Giỏi";
            if (d >= 2.5) return "Khá";
            if (d >= 2.0) return "Trung bình";
            if (d >= 1.0) return "Yếu";
            return "Kém";
        }

        /// <summary>
        /// Ngưỡng điểm trung bình tích lũy (thang 4) dưới mức này thì bị cảnh báo, theo trình độ năm học:
        /// năm 1: 1.2; năm 2: 1.4; năm 3: 1.6; từ năm 4: 1.8 (Điều 11, Thông tư 08/2021/TT-BGDĐT).
        /// </summary>
        public static double NguongTichLuyCanhBao(int namThu)
        {
            if (namThu <= 1) return 1.2;
            if (namThu == 2) return 1.4;
            if (namThu == 3) return 1.6;
            return 1.8;
        }

        /// <summary>Điểm trung bình học kỳ dưới mức này thì bị cảnh báo: học kỳ đầu 0.8, các học kỳ sau 1.0.</summary>
        public static double NguongHocKyCanhBao(bool laHocKyDau)
        {
            return laHocKyDau ? 0.8 : 1.0;
        }

        /// <summary>Tổng số tín chỉ nợ đọng từ đầu khóa vượt quá mức này thì bị cảnh báo.</summary>
        public const int TinChiNoToiDa = 24;

        /// <summary>Số tín chỉ không đạt trong học kỳ vượt quá tỷ lệ này (%) so với số tín chỉ đăng ký thì bị cảnh báo.</summary>
        public const double TyLeTinChiKhongDatToiDa = 50;

        /// <summary>Còn trong thời hạn gửi phúc khảo kể từ ngày công bố điểm hay không.</summary>
        public static bool ConHanPhucKhao(LopHP lhp, DateTime homNay)
        {
            if (lhp == null || lhp.TrangThaiBangDiem != TrangThaiBangDiem.DaCongBo || !lhp.NgayCongBo.HasValue) return false;
            return homNay.Date <= lhp.NgayCongBo.Value.Date.AddDays(SoNgayPhucKhao);
        }

        public static DateTime? HanPhucKhao(LopHP lhp)
        {
            if (lhp == null || !lhp.NgayCongBo.HasValue) return null;
            return lhp.NgayCongBo.Value.Date.AddDays(SoNgayPhucKhao);
        }

        private static double DocSo(string khoa, double macDinh)
        {
            string s = ConfigurationManager.AppSettings[khoa];
            double v;
            if (!string.IsNullOrWhiteSpace(s)
                && double.TryParse(s.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out v)
                && v >= 0)
            {
                return v;
            }
            return macDinh;
        }
    }
}
