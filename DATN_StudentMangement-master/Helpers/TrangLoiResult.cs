using System;
using System.Web;
using System.Web.Mvc;

namespace DATN_StudentMangement.Helpers
{
    /// <summary>
    /// Trả mã lỗi HTTP (401, 403, 404…) kèm lời giải thích tiếng Việt bằng giao diện của hệ thống.
    /// Không trả <see cref="HttpStatusCodeResult"/> trần, vì khi đó IIS thay nội dung bằng trang lỗi mặc định của nó:
    /// lời giải thích nằm ở dòng trạng thái HTTP nên mất dấu tiếng Việt, và khi mở trên máy chủ còn lộ đường dẫn thư mục.
    /// - Trang thường: hiện view <see cref="TenView"/> trong khung giao diện chung (vẫn có menu theo vai trò).
    /// - Request AJAX / JSON: trả JSON <c>{ thongBao }</c>.
    /// Cả hai trường hợp giữ nguyên mã trạng thái HTTP.
    /// </summary>
    public class TrangLoiResult : HttpStatusCodeResult
    {
        public const string TenView = "~/Views/Shared/TrangLoi.cshtml";

        public string ThongBao { get; private set; }

        /// <summary>Tiêu đề trang, không bắt buộc. Bỏ trống thì lấy theo mã lỗi.</summary>
        public string TieuDe { get; set; }

        public TrangLoiResult(int maTrangThai, string thongBao) : base(maTrangThai)
        {
            ThongBao = thongBao;
        }

        public override void ExecuteResult(ControllerContext context)
        {
            if (context == null) throw new ArgumentNullException("context");
            var response = context.HttpContext.Response;
            response.StatusCode = StatusCode;
            // Báo IIS giữ nguyên nội dung ứng dụng trả về, không thay bằng trang lỗi của IIS.
            response.TrySkipIisCustomErrors = true;

            if (LaRequestAjax(context.HttpContext.Request))
            {
                new JsonResult
                {
                    Data = new { thongBao = ThongBao },
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
                }.ExecuteResult(context);
                return;
            }

            var viewData = new ViewDataDictionary();
            viewData["MaTrangThai"] = StatusCode;
            viewData["ThongBao"] = ThongBao;
            viewData["TieuDe"] = TieuDe;
            new ViewResult { ViewName = TenView, ViewData = viewData }.ExecuteResult(context);
        }

        /// <summary>Request gọi bằng AJAX hoặc chỉ nhận JSON.</summary>
        public static bool LaRequestAjax(HttpRequestBase request)
        {
            if (request == null) return false;
            if (request.IsAjaxRequest()) return true;
            string accept = request.Headers["Accept"] ?? "";
            return accept.IndexOf("application/json", StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
