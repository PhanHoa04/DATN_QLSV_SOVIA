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

        protected string MaGVHienTai
        {
            get { return Session[HangSo.SessionKey.MaGV] as string; }
        }

        /// <summary>Admin, hoặc giảng viên đang phụ trách lớp này.</summary>
        protected bool CoQuyenVoiLop(LopHP lhp)
        {
            if (lhp == null) return false;
            if (LaAdmin) return true;
            return LaGiangVien && MaGVHienTai != null && lhp.MaGV == MaGVHienTai;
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
