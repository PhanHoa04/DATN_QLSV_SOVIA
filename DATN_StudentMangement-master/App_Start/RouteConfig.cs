using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace DATN_StudentMangement
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapRoute(
                name: "AdminRedirect",
                url: "Admin/{action}/{id}",
                defaults: new { controller = "HeThong", action = "DangNhap", id = UrlParameter.Optional }
            );

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "HeThong", action = "DangNhap", id = UrlParameter.Optional }
            );

            // Đường dẫn không khớp hai route trên (ví dụ có quá nhiều đoạn): hiện trang "Không tìm thấy trang" của hệ thống.
            routes.MapRoute(
                name: "KhongTimThay",
                url: "{*duongDan}",
                defaults: new { controller = "Loi", action = "KhongTimThay" }
            );
        }
    }
}
