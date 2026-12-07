using System.Collections.Generic;

namespace DATN_StudentMangement.Helpers
{
    /// <summary>
    /// Trạng thái đơn phúc khảo:
    /// Chờ tiếp nhận (SV gửi) → Đã chuyển GV (Phòng Đào tạo chuyển cho giảng viên) → Đã có kết quả (giảng viên chấm lại);
    /// hoặc Phòng Đào tạo từ chối (kèm lý do).
    /// </summary>
    public static class TrangThaiPhucKhao
    {
        public const string ChoTiepNhan = "Chờ tiếp nhận";
        public const string DaChuyenGV = "Đã chuyển GV";
        public const string DaCoKetQua = "Đã có kết quả";
        public const string TuChoi = "Từ chối";

        public static readonly IList<string> TatCa = new[] { ChoTiepNhan, DaChuyenGV, DaCoKetQua, TuChoi };

        public static string Mau(string trangThai)
        {
            switch (trangThai)
            {
                case ChoTiepNhan: return "bg-warning text-dark";
                case DaChuyenGV: return "bg-info text-dark";
                case DaCoKetQua: return "bg-success";
                case TuChoi: return "bg-secondary";
                default: return "bg-light text-dark";
            }
        }

        /// <summary>Đơn còn hiệu lực (chưa bị từ chối) – mỗi học phần chỉ có một đơn còn hiệu lực.</summary>
        public static bool ConHieuLuc(string trangThai)
        {
            return trangThai != TuChoi;
        }
    }
}
