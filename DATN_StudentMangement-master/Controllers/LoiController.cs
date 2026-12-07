using System.Web.Mvc;

namespace DATN_StudentMangement.Controllers
{
    /// <summary>
    /// Trang "Không tìm thấy trang" (404) cho đường dẫn không có trong hệ thống:
    /// - tên controller không tồn tại (<see cref="Helpers.SoviaControllerFactory"/> chuyển về đây);
    /// - đường dẫn không khớp route nào (route "KhongTimThay" trong RouteConfig);
    /// - lỗi 404 do IIS trả, ví dụ tệp không có (khai báo httpErrors trong Web.config).
    /// Không gắn [YeuCauQuyen] vì vai trò nào cũng có thể gõ sai đường dẫn; chưa đăng nhập thì về trang đăng nhập.
    /// </summary>
    public class LoiController : BaseController
    {
        public ActionResult KhongTimThay()
        {
            return KhongTimThayTrang();
        }
    }
}
