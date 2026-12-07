using System;
using System.Collections.Generic;
using System.Linq;
using DATN_StudentMangement.Models;

namespace DATN_StudentMangement.Helpers
{
    /// <summary>
    /// Trạng thái bảng điểm của một lớp học phần (cột LopHP.TrangThaiBangDiem).
    /// Đang nhập → (giảng viên gửi) → Chờ duyệt → (Trưởng khoa duyệt) → Đã duyệt → (Phòng Đào tạo công bố) → Đã công bố.
    /// Trưởng khoa / Phòng Đào tạo có thể trả lại (về Đang nhập, kèm lý do).
    /// </summary>
    public static class TrangThaiBangDiem
    {
        public const string DangNhap = "Đang nhập";
        public const string ChoDuyet = "Chờ duyệt";
        public const string DaDuyet = "Đã duyệt";
        public const string DaCongBo = "Đã công bố";

        public static readonly IList<string> TatCa = new[] { DangNhap, ChoDuyet, DaDuyet, DaCongBo };

        /// <summary>Giá trị trống (dữ liệu cũ) được coi là Đang nhập.</summary>
        public static string ChuanHoa(string trangThai)
        {
            return string.IsNullOrEmpty(trangThai) ? DangNhap : trangThai;
        }

        public static string Mau(string trangThai)
        {
            switch (ChuanHoa(trangThai))
            {
                case ChoDuyet: return "bg-warning text-dark";
                case DaDuyet: return "bg-info text-dark";
                case DaCongBo: return "bg-success";
                default: return "bg-secondary";
            }
        }

        public static string BieuTuong(string trangThai)
        {
            switch (ChuanHoa(trangThai))
            {
                case ChoDuyet: return "fa-hourglass-half";
                case DaDuyet: return "fa-circle-check";
                case DaCongBo: return "fa-bullhorn";
                default: return "fa-pen-to-square";
            }
        }
    }

    /// <summary>Thống kê nhanh của một bảng điểm.</summary>
    public class ThongKeBangDiem
    {
        public int SiSo { get; set; }
        public int Dat { get; set; }
        public int KhongDat { get; set; }
        public int CamThi { get; set; }
        public int ChuaCoDiem { get; set; }
        public double? DiemTrungBinh { get; set; }

        /// <summary>Số lượng theo điểm chữ A, B+, B, C+, C, D+, D, F.</summary>
        public IDictionary<string, int> PhoDiem { get; set; }

        public double TyLeDat
        {
            get
            {
                int coKetQua = Dat + KhongDat + CamThi;
                return coKetQua == 0 ? 0 : Math.Round(Dat * 100.0 / coKetQua, 1);
            }
        }
    }

    /// <summary>Quy tắc chuyển trạng thái bảng điểm và các phép tính dùng chung cho bảng điểm.</summary>
    public static class BangDiemHelper
    {
        public static readonly string[] ThuTuDiemChu = { "A", "B+", "B", "C+", "C", "D+", "D", "F" };

        public static bool DangNhap(LopHP lhp)
        {
            return lhp != null && TrangThaiBangDiem.ChuanHoa(lhp.TrangThaiBangDiem) == TrangThaiBangDiem.DangNhap;
        }

        /// <summary>Giảng viên chỉ được nhập/sửa điểm khi bảng điểm đang ở trạng thái "Đang nhập".</summary>
        public static bool ChoPhepSuaDiem(LopHP lhp)
        {
            return DangNhap(lhp);
        }

        /// <summary>
        /// Sửa thông tin lớp, thêm / bớt sinh viên: chỉ khi bảng điểm còn "Đang nhập"
        /// (bảng điểm đã gửi duyệt hoặc đã công bố thì danh sách lớp phải giữ nguyên).
        /// </summary>
        public static bool ChoPhepSuaLop(LopHP lhp)
        {
            return DangNhap(lhp);
        }

        public static bool DaCongBo(LopHP lhp)
        {
            return lhp != null && lhp.TrangThaiBangDiem == TrangThaiBangDiem.DaCongBo;
        }

        /// <summary>Bị trả lại = đang nhập nhưng còn lưu lý do trả lại của lần duyệt trước.</summary>
        public static bool BiTraLai(LopHP lhp)
        {
            return DangNhap(lhp) && !string.IsNullOrEmpty(lhp.LyDoTraLai);
        }

        /// <summary>
        /// Lấy danh sách bảng điểm (một dòng / lớp học phần) từ truy vấn lớp học phần – phép chiếu chạy trong CSDL;
        /// sắp xếp học kỳ mới nhất trước.
        /// </summary>
        public static List<BangDiemDong> LayDanhSach(IQueryable<LopHP> q)
        {
            var ds = q.Select(l => new BangDiemDong
                {
                    MaLHP = l.MaLHP,
                    MaMH = l.MaMH,
                    TenMH = l.Monhoc.TenMH,
                    MaGV = l.MaGV,
                    TenGV = l.GiangVien.HoTen,
                    MaKhoa = l.Monhoc.MaKhoa,
                    NamHoc = l.NamHoc,
                    HocKi = l.HocKi,
                    TrangThaiBangDiem = l.TrangThaiBangDiem,
                    LyDoTraLai = l.LyDoTraLai,
                    NgayGui = l.NgayGui,
                    NgayDuyet = l.NgayDuyet,
                    NgayCongBo = l.NgayCongBo,
                    SiSo = l.ChiTietLopHPs.Count()
                })
                .ToList();
            foreach (var x in ds) x.TrangThaiBangDiem = TrangThaiBangDiem.ChuanHoa(x.TrangThaiBangDiem);
            return ds.OrderByDescending(x => KetQuaHocTapHelper.ThuTuHocKy(x.NamHoc, x.HocKi))
                     .ThenBy(x => x.MaLHP)
                     .ToList();
        }

        public static ThongKeBangDiem ThongKe(LopHP lhp, IEnumerable<ChiTietLopHP> dsDiem)
        {
            var tk = new ThongKeBangDiem { PhoDiem = ThuTuDiemChu.ToDictionary(c => c, c => 0) };
            var dsTongKet = new List<double>();
            foreach (var ct in dsDiem)
            {
                tk.SiSo++;
                var kq = QuyCheHelper.DanhGia(ct, lhp);
                switch (kq)
                {
                    case KetQuaHocPhan.Dat: tk.Dat++; break;
                    case KetQuaHocPhan.KhongDat: tk.KhongDat++; break;
                    case KetQuaHocPhan.CamThi: tk.CamThi++; break;
                    default: tk.ChuaCoDiem++; break;
                }
                string chu = QuyCheHelper.DiemChu(ct, lhp);
                if (chu.Length > 0 && tk.PhoDiem.ContainsKey(chu)) tk.PhoDiem[chu]++;
                if (ct.DiemTongKet.HasValue && kq != KetQuaHocPhan.CamThi) dsTongKet.Add(ct.DiemTongKet.Value);
            }
            tk.DiemTrungBinh = dsTongKet.Count == 0 ? (double?)null : Math.Round(dsTongKet.Average(), 2);
            return tk;
        }

        /// <summary>
        /// Kiểm tra trước khi giảng viên gửi duyệt: lớp phải đang ở "Đang nhập", có sinh viên,
        /// và mọi sinh viên (trừ sinh viên bị cấm thi) đã có đủ điểm. Trả về danh sách lỗi (rỗng = hợp lệ).
        /// </summary>
        public static List<string> KiemTraGuiDuyet(LopHP lhp, IList<ChiTietLopHP> dsDiem)
        {
            var loi = new List<string>();
            if (!DangNhap(lhp))
            {
                loi.Add("Bảng điểm đang ở trạng thái \"" + lhp.TrangThaiBangDiem + "\", không thể gửi duyệt.");
                return loi;
            }
            if (dsDiem == null || dsDiem.Count == 0)
            {
                loi.Add("Lớp chưa có sinh viên nào.");
                return loi;
            }

            var thieuDiem = dsDiem
                .Where(ct => !QuyCheHelper.BiCamThi(ct.SoBuoiVang, lhp)
                             && (!ct.DiemTX1.HasValue || !ct.DiemTX2.HasValue || !ct.DiemThi.HasValue))
                .Select(ct => ct.MaSV)
                .ToList();
            if (thieuDiem.Count > 0)
            {
                loi.Add("Còn " + thieuDiem.Count + " sinh viên chưa đủ điểm: "
                        + string.Join(", ", thieuDiem.Take(10)) + (thieuDiem.Count > 10 ? "…" : "") + ".");
            }
            return loi;
        }

        /// <summary>
        /// Sinh viên bị cấm thi nhận điểm thi 0 (bài thi không được dự). Điền tự động khi gửi duyệt,
        /// trả về danh sách mã SV đã điền để ghi lịch sử.
        /// </summary>
        public static List<ChiTietLopHP> DienDiemThiCamThi(LopHP lhp, IEnumerable<ChiTietLopHP> dsDiem, Monhoc monHoc)
        {
            var daSua = new List<ChiTietLopHP>();
            foreach (var ct in dsDiem)
            {
                if (!QuyCheHelper.BiCamThi(ct.SoBuoiVang, lhp)) continue;
                if (ct.DiemThi.HasValue && ct.DiemThi.Value == 0 && ct.DiemTX1.HasValue && ct.DiemTX2.HasValue) continue;

                ct.DiemThi = 0;
                if (!ct.DiemTX1.HasValue) ct.DiemTX1 = 0;
                if (!ct.DiemTX2.HasValue) ct.DiemTX2 = 0;
                DiemHelper.CapNhatTongKet(ct, monHoc);
                daSua.Add(ct);
            }
            return daSua;
        }

        /// <summary>Mô tả thay đổi điểm cho lịch sử sửa điểm, ví dụ "TX1: 6 → 7; Thi: trống → 5". Không đổi gì → null.</summary>
        public static string MoTaThayDoi(double? tx1Cu, double? tx2Cu, double? thiCu, int? vangCu, double? tkCu, ChiTietLopHP moi)
        {
            var phan = new List<string>();
            ThemThayDoi(phan, "TX1", tx1Cu, moi.DiemTX1);
            ThemThayDoi(phan, "TX2", tx2Cu, moi.DiemTX2);
            ThemThayDoi(phan, "Thi", thiCu, moi.DiemThi);
            if (vangCu != moi.SoBuoiVang)
            {
                phan.Add("Vắng: " + (vangCu.HasValue ? vangCu.Value.ToString() : "trống") + " → "
                         + (moi.SoBuoiVang.HasValue ? moi.SoBuoiVang.Value.ToString() : "trống"));
            }
            if (phan.Count == 0) return null;
            ThemThayDoi(phan, "Tổng kết", tkCu, moi.DiemTongKet);
            return string.Join("; ", phan);
        }

        /// <summary>Mô tả khi chỉ điểm tổng kết đổi (do đổi tỷ lệ điểm / đổi môn của lớp). Không đổi → null.</summary>
        public static string MoTaDoiTongKet(double? tkCu, double? tkMoi)
        {
            var phan = new List<string>();
            ThemThayDoi(phan, "Tổng kết", tkCu, tkMoi);
            return phan.Count == 0 ? null : phan[0];
        }

        private static void ThemThayDoi(List<string> phan, string ten, double? cu, double? moi)
        {
            bool giongNhau = cu.HasValue == moi.HasValue && (!cu.HasValue || Math.Abs(cu.Value - moi.Value) < 1e-9);
            if (giongNhau) return;
            phan.Add(ten + ": " + (cu.HasValue ? DiemHelper.HienThi(cu) : "trống") + " → " + (moi.HasValue ? DiemHelper.HienThi(moi) : "trống"));
        }
    }
}
