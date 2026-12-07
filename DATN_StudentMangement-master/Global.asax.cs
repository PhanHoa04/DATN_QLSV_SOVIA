using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace DATN_StudentMangement
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            // Đường dẫn có tên controller không tồn tại: hiện trang "Không tìm thấy trang" của hệ thống.
            ControllerBuilder.Current.SetControllerFactory(new Helpers.SoviaControllerFactory());

            // Không gửi header X-AspNetMvc-Version (giảm lộ thông tin phiên bản).
            MvcHandler.DisableMvcResponseHeader = true;

            // EPPlus 8 yêu cầu khai báo giấy phép một lần khi khởi động (trước đây lặp lại ở từng action Excel).
            OfficeOpenXml.ExcelPackage.License.SetNonCommercialPersonal("DATN_SOVIA");
        }
    }
}
