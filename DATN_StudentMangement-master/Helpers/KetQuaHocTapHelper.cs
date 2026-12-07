using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using DATN_StudentMangement.Models;

namespace DATN_StudentMangement.Helpers
{
    /// <summary>Một dòng trong bảng điểm cá nhân (một lần học một học phần).</summary>
    public class DongKetQua
    {
        public string MaLHP { get; set; }
        public string MaMH { get; set; }
        public string TenMH { get; set; }
        public int SoTinChi { get; set; }
        public string NamHoc { get; set; }
        public string HocKi { get; set; }
        public string TenGV { get; set; }
        public double? DiemTX1 { get; set; }
        public double? DiemTX2 { get; set; }
        public double? DiemThi { get; set; }
        public double? DiemTongKet { get; set; }
        public int? SoBuoiVang { get; set; }
        public int SoBuoiHoc { get; set; }
        public string DiemChu { get; set; }
        public double? Diem4 { get; set; }
        public KetQuaHocPhan KetQua { get; set; }
        public string TrangThaiBangDiem { get; set; }
        public DateTime? NgayCongBo { get; set; }
        public int ThuTuHocKy { get; set; }

        public bool CoKetQua
        {
            get { return Diem4.HasValue; }
        }
    }

    /// <summary>Kết quả một học kỳ của sinh viên (kèm số liệu tích lũy tính đến hết học kỳ đó).</summary>
    public class KetQuaHocKy
    {
        public KetQuaHocKy()
        {
            DanhSach = new List<DongKetQua>();
            CanhBao = new List<string>();
        }

        public string NamHoc { get; set; }
        public string HocKi { get; set; }
        public int ThuTu { get; set; }
        public List<DongKetQua> DanhSach { get; set; }

        public int TinChiDangKy { get; set; }
        public int TinChiDat { get; set; }
        public int TinChiKhongDat { get; set; }
        public double? DiemTB4 { get; set; }
        public double? DiemTB10 { get; set; }

        public double? DiemTBTichLuy4 { get; set; }
        public int TinChiTichLuy { get; set; }
        public int TinChiNo { get; set; }

        /// <summary>Lý do bị cảnh báo kết quả học tập ở học kỳ này (rỗng = không bị cảnh báo).</summary>
        public List<string> CanhBao { get; set; }

        public bool BiCanhBao
        {
            get { return CanhBao.Count > 0; }
        }

        public string TenHocKy
        {
            get { return HocKi + " – " + NamHoc; }
        }
    }

    /// <summary>Tổng hợp kết quả học tập của một sinh viên.</summary>
    public class TongKetHocTap
    {
        public TongKetHocTap()
        {
            HocKys = new List<KetQuaHocKy>();
            MonNo = new List<DongKetQua>();
        }

        public string MaSV { get; set; }
        public List<KetQuaHocKy> HocKys { get; set; }
        public double? DiemTBTichLuy4 { get; set; }
        public double? DiemTBTichLuy10 { get; set; }
        public int TinChiTichLuy { get; set; }
        public int TinChiNo { get; set; }

        /// <summary>Học phần chưa đạt (lần học tốt nhất vẫn không đạt / cấm thi).</summary>
        public List<DongKetQua> MonNo { get; set; }

        public string XepLoai
        {
            get { return QuyCheHelper.XepLoai(DiemTBTichLuy4); }
        }

        public KetQuaHocKy HocKyGanNhat
        {
            get { return HocKys.LastOrDefault(h => h.TinChiDangKy > 0); }
        }

        public List<string> CanhBao
        {
            get { return HocKyGanNhat != null ? HocKyGanNhat.CanhBao : new List<string>(); }
        }

        public bool BiCanhBao
        {
            get { return CanhBao.Count > 0; }
        }
    }

    /// <summary>
    /// Tính bảng điểm cá nhân, điểm trung bình (thang 4 và thang 10), tín chỉ tích lũy, học phần nợ
    /// và cảnh báo kết quả học tập theo Điều 11 Thông tư 08/2021/TT-BGDĐT:
    ///   a) số tín chỉ không đạt trong học kỳ &gt; 50% số tín chỉ đăng ký, hoặc tổng tín chỉ nợ đọng &gt; 24;
    ///   b) điểm TB học kỳ &lt; 0.8 (học kỳ đầu) / &lt; 1.0 (các học kỳ sau);
    ///   c) điểm TB tích lũy &lt; 1.2 / 1.4 / 1.6 / 1.8 theo năm thứ 1 / 2 / 3 / từ 4.
    /// Quy ước của hệ thống: học phần học nhiều lần lấy lần có điểm cao nhất để tính tích lũy;
    /// điểm TB tích lũy tính trên mọi học phần đã có kết quả (học phần chưa đạt tính 0);
    /// "năm thứ" tính theo năm nhập học của khóa. Mặc định chỉ dùng bảng điểm đã công bố.
    /// </summary>
    public static class KetQuaHocTapHelper
    {
        public static TongKetHocTap Tinh(QuanLiSinhVien_SOVIAEntities db, Sinhvien sv, bool chiDaCongBo = true)
        {
            if (sv == null) return new TongKetHocTap();
            var kq = TinhNhieu(db, new[] { sv }, chiDaCongBo);
            TongKetHocTap tk;
            return kq.TryGetValue(sv.MaSV, out tk) ? tk : new TongKetHocTap { MaSV = sv.MaSV };
        }

        /// <summary>Tính cho nhiều sinh viên với một lần truy vấn điểm (dùng cho danh sách lớp hành chính).</summary>
        public static Dictionary<string, TongKetHocTap> TinhNhieu(QuanLiSinhVien_SOVIAEntities db, IEnumerable<Sinhvien> dsSinhVien, bool chiDaCongBo = true)
        {
            var dsSV = dsSinhVien.Where(s => s != null).ToList();
            var dsMaSV = dsSV.Select(s => s.MaSV).Distinct().ToList();
            var ketQua = new Dictionary<string, TongKetHocTap>();
            if (dsMaSV.Count == 0) return ketQua;

            IQueryable<ChiTietLopHP> q = db.ChiTietLopHPs
                .Include(ct => ct.LopHP.Monhoc)
                .Include(ct => ct.LopHP.GiangVien)
                .Where(ct => dsMaSV.Contains(ct.MaSV));
            if (chiDaCongBo)
            {
                q = q.Where(ct => ct.LopHP.TrangThaiBangDiem == TrangThaiBangDiem.DaCongBo);
            }

            var theoSV = q.ToList().GroupBy(ct => ct.MaSV).ToDictionary(g => g.Key, g => g.ToList());

            foreach (var sv in dsSV)
            {
                List<ChiTietLopHP> dsDiem;
                if (!theoSV.TryGetValue(sv.MaSV, out dsDiem)) dsDiem = new List<ChiTietLopHP>();
                ketQua[sv.MaSV] = TinhTuDanhSach(sv, dsDiem);
            }
            return ketQua;
        }

        public static DongKetQua TaoDong(ChiTietLopHP ct)
        {
            var lhp = ct.LopHP;
            var mh = lhp != null ? lhp.Monhoc : null;
            var kq = QuyCheHelper.DanhGia(ct, lhp);
            string chu = QuyCheHelper.DiemChu(ct, lhp);
            return new DongKetQua
            {
                MaLHP = ct.MaLHP,
                MaMH = mh != null ? mh.MaMH : (lhp != null ? lhp.MaMH : null),
                TenMH = mh != null ? mh.TenMH : "",
                SoTinChi = mh != null && mh.SoTinChi > 0 ? mh.SoTinChi : HangSo.SoTinChiMacDinh,
                NamHoc = lhp != null ? lhp.NamHoc : "",
                HocKi = lhp != null ? lhp.HocKi : "",
                TenGV = lhp != null && lhp.GiangVien != null ? lhp.GiangVien.HoTen : "",
                DiemTX1 = ct.DiemTX1,
                DiemTX2 = ct.DiemTX2,
                DiemThi = ct.DiemThi,
                DiemTongKet = ct.DiemTongKet,
                SoBuoiVang = ct.SoBuoiVang,
                SoBuoiHoc = QuyCheHelper.SoBuoiHoc(lhp),
                DiemChu = chu,
                Diem4 = QuyCheHelper.Diem4(chu),
                KetQua = kq,
                TrangThaiBangDiem = lhp != null ? TrangThaiBangDiem.ChuanHoa(lhp.TrangThaiBangDiem) : "",
                NgayCongBo = lhp != null ? lhp.NgayCongBo : null,
                ThuTuHocKy = ThuTuHocKy(lhp != null ? lhp.NamHoc : null, lhp != null ? lhp.HocKi : null)
            };
        }

        /// <summary>Khóa sắp xếp học kỳ: năm bắt đầu × 10 + thứ tự học kỳ trong năm (Kỳ 1, Kỳ Xuân, Kỳ 2, Kỳ Hè).</summary>
        public static int ThuTuHocKy(string namHoc, string hocKi)
        {
            int namDau = 0;
            if (!string.IsNullOrEmpty(namHoc) && namHoc.Length >= 4) int.TryParse(namHoc.Substring(0, 4), out namDau);
            int viTri = hocKi == null ? -1 : HangSo.HocKy.TatCa.IndexOf(hocKi);
            if (viTri < 0) viTri = 9;
            return namDau * 10 + viTri;
        }

        private static TongKetHocTap TinhTuDanhSach(Sinhvien sv, List<ChiTietLopHP> dsDiem)
        {
            var tong = new TongKetHocTap { MaSV = sv.MaSV };
            var dsDong = dsDiem.Select(TaoDong).ToList();
            int? namNhapHoc = SinhMaHelper.NamNhapHoc(sv.KhoaNhapHoc);

            var nhomHocKy = dsDong.GroupBy(d => d.ThuTuHocKy).OrderBy(g => g.Key).ToList();
            bool daCoHocKyCoDiem = false;
            var tichLuy = new List<DongKetQua>();

            foreach (var g in nhomHocKy)
            {
                var dau = g.First();
                var hk = new KetQuaHocKy
                {
                    NamHoc = dau.NamHoc,
                    HocKi = dau.HocKi,
                    ThuTu = g.Key,
                    DanhSach = g.OrderBy(d => d.TenMH).ToList()
                };

                var coKetQua = hk.DanhSach.Where(d => d.CoKetQua).ToList();
                hk.TinChiDangKy = coKetQua.Sum(d => d.SoTinChi);
                hk.TinChiDat = coKetQua.Where(d => d.KetQua == KetQuaHocPhan.Dat).Sum(d => d.SoTinChi);
                hk.TinChiKhongDat = hk.TinChiDangKy - hk.TinChiDat;
                hk.DiemTB4 = TrungBinh(coKetQua, d => d.Diem4);
                hk.DiemTB10 = TrungBinh(coKetQua.Where(d => d.DiemTongKet.HasValue), d => d.DiemTongKet);

                tichLuy.AddRange(coKetQua);
                var totNhat = LanHocTotNhat(tichLuy);
                hk.DiemTBTichLuy4 = TrungBinh(totNhat, d => d.Diem4);
                hk.TinChiTichLuy = totNhat.Where(d => d.KetQua == KetQuaHocPhan.Dat).Sum(d => d.SoTinChi);
                hk.TinChiNo = totNhat.Where(d => d.KetQua != KetQuaHocPhan.Dat).Sum(d => d.SoTinChi);

                if (hk.TinChiDangKy > 0)
                {
                    XetCanhBao(hk, !daCoHocKyCoDiem, namNhapHoc);
                    daCoHocKyCoDiem = true;
                }
                tong.HocKys.Add(hk);
            }

            var cuoi = LanHocTotNhat(tichLuy);
            tong.DiemTBTichLuy4 = TrungBinh(cuoi, d => d.Diem4);
            tong.DiemTBTichLuy10 = TrungBinh(cuoi.Where(d => d.DiemTongKet.HasValue), d => d.DiemTongKet);
            tong.TinChiTichLuy = cuoi.Where(d => d.KetQua == KetQuaHocPhan.Dat).Sum(d => d.SoTinChi);
            tong.MonNo = cuoi.Where(d => d.KetQua != KetQuaHocPhan.Dat).OrderBy(d => d.ThuTuHocKy).ThenBy(d => d.TenMH).ToList();
            tong.TinChiNo = tong.MonNo.Sum(d => d.SoTinChi);
            return tong;
        }

        /// <summary>Mỗi môn học chỉ giữ lần học có điểm thang 4 cao nhất (bằng nhau thì lấy lần học sau).</summary>
        private static List<DongKetQua> LanHocTotNhat(IEnumerable<DongKetQua> ds)
        {
            return ds.Where(d => d.CoKetQua)
                     .GroupBy(d => d.MaMH ?? d.MaLHP)
                     .Select(g => g.OrderByDescending(d => d.Diem4)
                                   .ThenByDescending(d => d.DiemTongKet ?? -1)
                                   .ThenByDescending(d => d.ThuTuHocKy)
                                   .First())
                     .ToList();
        }

        private static double? TrungBinh(IEnumerable<DongKetQua> ds, Func<DongKetQua, double?> layDiem)
        {
            double tong = 0;
            int tongTinChi = 0;
            foreach (var d in ds)
            {
                var diem = layDiem(d);
                if (!diem.HasValue) continue;
                tong += diem.Value * d.SoTinChi;
                tongTinChi += d.SoTinChi;
            }
            if (tongTinChi == 0) return null;
            return Math.Round(tong / tongTinChi, 2, MidpointRounding.AwayFromZero);
        }

        private static void XetCanhBao(KetQuaHocKy hk, bool laHocKyDau, int? namNhapHoc)
        {
            if (hk.TinChiDangKy > 0 && hk.TinChiKhongDat * 100.0 / hk.TinChiDangKy > QuyCheHelper.TyLeTinChiKhongDatToiDa)
            {
                hk.CanhBao.Add("Số tín chỉ không đạt trong học kỳ (" + hk.TinChiKhongDat + "/" + hk.TinChiDangKy
                               + ") vượt quá " + QuyCheHelper.TyLeTinChiKhongDatToiDa + "%.");
            }
            if (hk.TinChiNo > QuyCheHelper.TinChiNoToiDa)
            {
                hk.CanhBao.Add("Tổng số tín chỉ nợ đọng (" + hk.TinChiNo + ") vượt quá " + QuyCheHelper.TinChiNoToiDa + ".");
            }

            double nguongHK = QuyCheHelper.NguongHocKyCanhBao(laHocKyDau);
            if (hk.DiemTB4.HasValue && hk.DiemTB4.Value < nguongHK)
            {
                hk.CanhBao.Add("Điểm trung bình học kỳ " + DiemHelper.HienThi(hk.DiemTB4) + " < " + DiemHelper.HienThi(nguongHK)
                               + (laHocKyDau ? " (học kỳ đầu)." : "."));
            }

            int namThu = 1;
            int namHocDau;
            if (namNhapHoc.HasValue && !string.IsNullOrEmpty(hk.NamHoc) && hk.NamHoc.Length >= 4
                && int.TryParse(hk.NamHoc.Substring(0, 4), out namHocDau))
            {
                namThu = Math.Max(1, namHocDau - namNhapHoc.Value + 1);
            }
            double nguongTL = QuyCheHelper.NguongTichLuyCanhBao(namThu);
            if (hk.DiemTBTichLuy4.HasValue && hk.DiemTBTichLuy4.Value < nguongTL)
            {
                hk.CanhBao.Add("Điểm trung bình tích lũy " + DiemHelper.HienThi(hk.DiemTBTichLuy4) + " < "
                               + DiemHelper.HienThi(nguongTL) + " (sinh viên năm thứ " + namThu + ").");
            }
        }

        /// <summary>Các lớp học phần sinh viên đang học trong một học kỳ (mọi trạng thái bảng điểm) – dùng cho lịch học.</summary>
        public static List<LopHP> LopTrongHocKy(QuanLiSinhVien_SOVIAEntities db, string maSV, string namHoc, string hocKi)
        {
            return db.ChiTietLopHPs
                .Where(ct => ct.MaSV == maSV && ct.LopHP.NamHoc == namHoc && ct.LopHP.HocKi == hocKi)
                .Select(ct => ct.LopHP)
                .Include(l => l.Monhoc)
                .Include(l => l.GiangVien)
                .ToList();
        }
    }
}
