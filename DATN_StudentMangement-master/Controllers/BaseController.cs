using System.Linq;
using System.Web.Mvc;
using DATN_StudentMangement.Helpers;
using DATN_StudentMangement.Models;

namespace DATN_StudentMangement.Controllers
{
    /// <summary>
    /// Lớp cha của mọi controller: giữ DbContext (và giải phóng nó khi request kết thúc),
    /// cùng các hàm tiện ích đọc thông tin người dùng đang đăng nhập.
    /// Việc kiểm tra đăng nhập/phân quyền do <see cref="Filters.YeuCauQuyenAttribute"/> đảm nhiệm.
    /// </summary>
    public abstract class BaseController : Controller
    {
        protected readonly QuanLiSinhVien_SOVIAEntities db = new QuanLiSinhVien_SOVIAEntities();

        protected string QuyenHienTai
        {
            get { return Session[HangSo.SessionKey.Quyen] as string; }
        }

        protected bool LaAdmin
        {
            get { return QuyenHienTai == HangSo.Quyen.Admin; }
        }

        protected bool LaGiangVien
        {
            get { return QuyenHienTai == HangSo.Quyen.GiangVien; }
        }

        protected bool LaPhongDaoTao
        {
            get { return QuyenHienTai == HangSo.Quyen.PhongDaoTao; }
        }

        protected bool LaSinhVien
        {
            get { return QuyenHienTai == HangSo.Quyen.SinhVien; }
        }

        protected bool LaLanhDao
        {
            get { return QuyenHienTai == HangSo.Quyen.LanhDao; }
        }

        protected string MaGVHienTai
        {
            get { return Session[HangSo.SessionKey.MaGV] as string; }
        }

        protected string MaSVHienTai
        {
            get { return Session[HangSo.SessionKey.MaSV] as string; }
        }

        protected string TenDangNhapHienTai
        {
            get { return Session[HangSo.SessionKey.TenDangNhap] as string; }
        }

        protected int? MaTKHienTai
        {
            get { return Session[HangSo.SessionKey.MaTK] as int?; }
        }

        private bool _daTimKhoaTruongKhoa;
        private string _maKhoaTruongKhoa;

        /// <summary>
        /// Mã khoa mà giảng viên đang đăng nhập làm Trưởng khoa; null nếu không phải.
        /// Đọc từ CSDL (một lần mỗi request) chứ không tin cờ trong Session, vì Phòng Đào tạo/Quản trị có thể đổi Trưởng khoa bất kỳ lúc nào.
        /// </summary>
        protected string MaKhoaTruongKhoa
        {
            get
            {
                if (!_daTimKhoaTruongKhoa)
                {
                    _maKhoaTruongKhoa = LaGiangVien ? PhanQuyenHelper.KhoaLamTruong(db, MaGVHienTai) : null;
                    _daTimKhoaTruongKhoa = true;
                }
                return _maKhoaTruongKhoa;
            }
        }

        /// <summary>Phòng Đào tạo, hoặc giảng viên đang phụ trách lớp này (quản lý danh sách sinh viên của lớp).</summary>
        protected bool CoQuyenVoiLop(LopHP lhp)
        {
            if (lhp == null) return false;
            if (LaPhongDaoTao) return true;
            return LaGiangVien && MaGVHienTai != null && lhp.MaGV == MaGVHienTai;
        }

        /// <summary>Được xem lớp và bảng điểm: Phòng Đào tạo, Lãnh đạo, giảng viên dạy lớp, Trưởng khoa quản lý môn.</summary>
        protected bool CoTheXemLop(LopHP lhp)
        {
            return PhanQuyenHelper.CoTheXemLop(lhp, QuyenHienTai, MaGVHienTai, MaKhoaTruongKhoa);
        }

        /// <summary>Thêm một dòng nhật ký hệ thống (lưu cùng lần SaveChanges của thao tác chính).</summary>
        protected void GhiNhatKy(string hanhDong, string doiTuong, string chiTiet)
        {
            NhatKyHelper.Ghi(db, TenDangNhapHienTai, hanhDong, doiTuong, chiTiet);
        }

        /// <summary>Gộp các lỗi kiểm tra hợp lệ thành một chuỗi để hiển thị qua TempData.</summary>
        protected string LoiModelState()
        {
            var loi = ModelState.Values.SelectMany(v => v.Errors)
                .Select(e => string.IsNullOrEmpty(e.ErrorMessage) ? "Dữ liệu nhập không hợp lệ." : e.ErrorMessage)
                .Distinct()
                .ToList();
            return string.Join(" ", loi);
        }

        protected void ThongBao(string noiDung)
        {
            TempData["ThongBao"] = noiDung;
        }

        protected void BaoLoi(string noiDung)
        {
            TempData["Error"] = noiDung;
        }

        /// <summary>
        /// Từ chối thao tác (HTTP 403) kèm lý do, hiện bằng trang báo lỗi của hệ thống
        /// (request AJAX nhận JSON) thay cho trang lỗi mặc định của IIS.
        /// </summary>
        protected TrangLoiResult KhongCoQuyen(string lyDo)
        {
            return new TrangLoiResult(403, lyDo);
        }

        /// <summary>
        /// Đường dẫn không có trong hệ thống (gõ sai tên trang hoặc tên chức năng).
        /// Đã đăng nhập: trang "Không tìm thấy trang" (404) trong khung giao diện chung.
        /// Chưa đăng nhập: về trang đăng nhập như mọi trang khác; request AJAX nhận JSON 404.
        /// </summary>
        protected ActionResult KhongTimThayTrang()
        {
            bool daDangNhap = Session != null && !string.IsNullOrEmpty(QuyenHienTai);
            if (!daDangNhap && !TrangLoiResult.LaRequestAjax(Request))
            {
                return RedirectToAction("DangNhap", "HeThong");
            }
            return new TrangLoiResult(404, "Trang bạn yêu cầu không có trong hệ thống. Hãy kiểm tra lại đường dẫn hoặc chọn chức năng trên menu.")
            {
                TieuDe = "Không tìm thấy trang"
            };
        }

        /// <summary>
        /// Có controller nhưng không có action khớp đường dẫn (kể cả mở bằng GET một action chỉ nhận POST):
        /// hiện trang 404 của hệ thống thay cho trang lỗi tiếng Anh mặc định của ASP.NET.
        /// </summary>
        protected override void HandleUnknownAction(string actionName)
        {
            KhongTimThayTrang().ExecuteResult(ControllerContext);
        }

        /// <summary>HttpNotFound() của mọi controller cũng hiện bằng trang báo lỗi của hệ thống.</summary>
        protected override HttpNotFoundResult HttpNotFound(string statusDescription)
        {
            return new KhongTimThayResult(statusDescription);
        }

        private sealed class KhongTimThayResult : HttpNotFoundResult
        {
            public KhongTimThayResult(string thongBao) : base(thongBao)
            {
            }

            public override void ExecuteResult(ControllerContext context)
            {
                string thongBao = string.IsNullOrEmpty(StatusDescription)
                    ? "Không tìm thấy dữ liệu bạn yêu cầu. Có thể dữ liệu đã bị xóa hoặc đường dẫn không đúng."
                    : StatusDescription;
                new TrangLoiResult(404, thongBao).ExecuteResult(context);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
