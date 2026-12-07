using System;
using DATN_StudentMangement.Models;

namespace DATN_StudentMangement.Helpers
{
    /// <summary>
    /// Một nơi duy nhất tính điểm tổng kết và quy đổi điểm chữ (dùng cho nhập tay, import Excel, hiển thị và xuất Excel).
    /// </summary>
    public static class DiemHelper
    {
        public const double DiemToiThieu = 0;
        public const double DiemToiDa = 10;

        public static bool HopLe(double? diem)
        {
            return !diem.HasValue || (diem.Value >= DiemToiThieu && diem.Value <= DiemToiDa);
        }

        /// <summary>
        /// Điểm tổng kết = TX1×tỷ lệ TX1 + TX2×tỷ lệ TX2 + Thi×tỷ lệ Thi (tỷ lệ theo môn học, %),
        /// làm tròn 1 chữ số thập phân (theo quy chế đào tạo tín chỉ).
        /// Trả về null khi còn thiếu một trong ba đầu điểm ("chưa có điểm").
        /// </summary>
        public static double? TinhDiemTongKet(double? tx1, double? tx2, double? thi, Monhoc monHoc)
        {
            if (!tx1.HasValue || !tx2.HasValue || !thi.HasValue) return null;

            double t1 = monHoc != null && monHoc.TyLeTX1.HasValue ? monHoc.TyLeTX1.Value : HangSo.TyLeTX1MacDinh;
            double t2 = monHoc != null && monHoc.TyLeTX2.HasValue ? monHoc.TyLeTX2.Value : HangSo.TyLeTX2MacDinh;
            double tThi = monHoc != null && monHoc.TyLeThi.HasValue ? monHoc.TyLeThi.Value : HangSo.TyLeThiMacDinh;

            double tong = (tx1.Value * t1 + tx2.Value * t2 + thi.Value * tThi) / 100.0;
            return Math.Round(tong, 1, MidpointRounding.AwayFromZero);
        }

        /// <summary>Cập nhật lại điểm tổng kết của một bản ghi theo tỷ lệ của môn học.</summary>
        public static void CapNhatTongKet(ChiTietLopHP ct, Monhoc monHoc)
        {
            ct.DiemTongKet = TinhDiemTongKet(ct.DiemTX1, ct.DiemTX2, ct.DiemThi, monHoc);
        }

        /// <summary>Quy đổi điểm hệ 10 sang điểm chữ. Chưa có điểm → chuỗi rỗng.</summary>
        public static string DiemChu(double? diemTongKet)
        {
            if (!diemTongKet.HasValue) return "";
            double dt = diemTongKet.Value;
            if (dt >= 8.5) return "A";
            if (dt >= 8.0) return "B+";
            if (dt >= 7.0) return "B";
            if (dt >= 6.5) return "C+";
            if (dt >= 5.5) return "C";
            if (dt >= 5.0) return "D+";
            if (dt >= 4.0) return "D";
            return "F";
        }

        /// <summary>Hiển thị điểm (dấu chấm thập phân), chưa có điểm → chuỗi rỗng.</summary>
        public static string HienThi(double? diem)
        {
            return diem.HasValue ? diem.Value.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture) : "";
        }
    }
}
