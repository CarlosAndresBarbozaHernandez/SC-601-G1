using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace ProductDB.Mvc
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            // Caso Práctico 2
            BackgroundTaskScheduler.Start();    // procesador de tareas cada 10 segundos
        }
    }
}
