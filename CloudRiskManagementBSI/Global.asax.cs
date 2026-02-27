using System;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace CloudRiskManagementBSI
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            // Register MVC areas
            AreaRegistration.RegisterAllAreas();

            // Register global filters
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);

            // Register routes
            RouteConfig.RegisterRoutes(RouteTable.Routes);

            // Register bundles (CSS/JS)
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            // Optional: Database initialization if you add DB later
            /*
            using (var db = new AppDbContext())
            {
                if (!db.SecurityControls.Any())
                {
                    var controls = SeedData.GetSecurityControls();
                    db.SecurityControls.AddRange(controls);
                    db.SaveChanges();
                }
            }
            */
        }
    }
}
