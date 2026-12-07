using System;
using System.Linq;
using System.Web.Mvc;
using System.Web.Routing;
using DATN_StudentMangement.Helpers;

namespace DATN_StudentMangement.Filters
{
    /// <summary>
    /// Bộ lọc phân quyền dùng chung thay cho các đoạn kiểm tra Session lặp lại ở từng action.
    /// - Chưa đăng nhập: trang thường → chuyển về trang đăng nhập; request AJAX/JSON → HTTP 401.
    /// - Đã đăng nhập nhưng sai quyền → HTTP 403, hiện bằng trang báo lỗi của hệ thống (<see cref="TrangLoiResult"/>).
    /// Không truyền quyền nào = chỉ yêu cầu đã đăng nhập.
    /// Ví dụ: [YeuCauQuyen(HangSo.Quyen.Admin)] hoặc [YeuCauQuyen(HangSo.Quyen.Admin, HangSo.Quyen.GiangVien)].
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public class YeuCauQuyenAttribute : FilterAttribute, IAuthorizationFilter
    {
        private readonly string[] _quyen;

        public YeuCauQuyenAttribute(params string[] quyen)
        {
            _quyen = quyen ?? new string[0];
        }

        public void OnAuthorization(AuthorizationContext filterContext)
        {
            if (filterContext == null) throw new ArgumentNullException("filterContext");

            // Action được đánh dấu [AllowAnonymous] thì bỏ qua (ví dụ endpoint công khai trong controller có quyền).
            if (filterContext.ActionDescriptor.IsDefined(typeof(AllowAnonymousAttribute), true)) return;

            var session = filterContext.HttpContext.Session;
            string quyen = session == null ? null : session[HangSo.SessionKey.Quyen] as string;

            bool hopLe = !string.IsNullOrEmpty(quyen);
            // Tài khoản giảng viên / sinh viên bắt buộc phải gắn với hồ sơ tương ứng.
            if (hopLe && quyen == HangSo.Quyen.GiangVien && session[HangSo.SessionKey.MaGV] == null) hopLe = false;
            if (hopLe && quyen == HangSo.Quyen.SinhVien && session[HangSo.SessionKey.MaSV] == null) hopLe = false;

            if (!hopLe)
            {
                if (session != null) session.Clear();
                if (LaRequestAjax(filterContext))
                {
                    filterContext.Result = new TrangLoiResult(401, "Phiên đăng nhập đã hết hạn.");
                }
                else
                {
                    filterContext.Result = new RedirectToRouteResult(
                        new RouteValueDictionary(new { controller = "HeThong", action = "DangNhap" }));
                }
                return;
            }

            // Tài khoản mới cấp / vừa được đặt lại mật khẩu: phải đổi mật khẩu trước khi dùng chức năng khác.
            if (session[HangSo.SessionKey.PhaiDoiMatKhau] as bool? == true && !LaTrangDoiMatKhau(filterContext))
            {
                if (LaRequestAjax(filterContext))
                {
                    filterContext.Result = new TrangLoiResult(403, "Bạn cần đổi mật khẩu trước khi tiếp tục.");
                }
                else
                {
                    filterContext.Result = new RedirectToRouteResult(
                        new RouteValueDictionary(new { controller = "HeThong", action = "DoiMatKhau" }));
                }
                return;
            }

            if (_quyen.Length > 0 && !_quyen.Contains(quyen))
            {
                filterContext.Result = new TrangLoiResult(403, "Bạn không có quyền thực hiện chức năng này.");
            }
        }

        private static bool LaTrangDoiMatKhau(AuthorizationContext ctx)
        {
            var action = ctx.ActionDescriptor;
            return string.Equals(action.ControllerDescriptor.ControllerName, "HeThong", StringComparison.OrdinalIgnoreCase)
                   && string.Equals(action.ActionName, "DoiMatKhau", StringComparison.OrdinalIgnoreCase);
        }

        private static bool LaRequestAjax(AuthorizationContext ctx)
        {
            var request = ctx.HttpContext.Request;
            if (request.IsAjaxRequest()) return true;
            string accept = request.Headers["Accept"] ?? "";
            return accept.IndexOf("application/json", StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
