using System;
using System.Web.Mvc;
using System.Web.Routing;
using DATN_StudentMangement.Controllers;

namespace DATN_StudentMangement.Helpers
{
    /// <summary>
    /// Tạo controller như mặc định. Riêng đường dẫn có tên controller không tồn tại (ví dụ /KhongCo/Trang)
    /// thì giao cho <see cref="LoiController"/> để hiện trang "Không tìm thấy trang" của hệ thống,
    /// thay cho trang lỗi tiếng Anh mặc định của ASP.NET. Đăng ký trong Global.asax.
    /// </summary>
    public class SoviaControllerFactory : DefaultControllerFactory
    {
        protected override IController GetControllerInstance(RequestContext requestContext, Type controllerType)
        {
            if (controllerType == null)
            {
                requestContext.RouteData.Values["controller"] = "Loi";
                requestContext.RouteData.Values["action"] = "KhongTimThay";
                controllerType = typeof(LoiController);
            }
            return base.GetControllerInstance(requestContext, controllerType);
        }
    }
}
