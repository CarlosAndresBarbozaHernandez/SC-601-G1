using System.Web.Mvc;

namespace ProductDB.Mvc
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());

            // SEGURIDAD: toda la aplicación exige iniciar sesión.
            // Solo Login y Registro tienen [AllowAnonymous] (AccountController).
            filters.Add(new AuthorizeAttribute());
        }
    }
}
