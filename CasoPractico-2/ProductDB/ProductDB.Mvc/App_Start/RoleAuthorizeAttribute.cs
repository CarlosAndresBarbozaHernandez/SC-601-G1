using System.Net;
using System.Web.Mvc;

namespace ProductDB.Mvc
{
    /// <summary>
    /// Igual que [Authorize(Roles = ...)], pero si el usuario SÍ inició sesión y no tiene el rol,
    /// muestra "Acceso denegado" (403) en vez de mandarlo otra vez al login.
    /// Es el control de acceso del BACKEND.
    /// </summary>
    public class RoleAuthorizeAttribute : AuthorizeAttribute
    {
        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            if (filterContext.HttpContext.User.Identity.IsAuthenticated)
            {
                filterContext.HttpContext.Response.TrySkipIisCustomErrors = true;
                filterContext.HttpContext.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                filterContext.Result = new ViewResult { ViewName = "~/Views/Shared/AccessDenied.cshtml" };
                return;
            }

            base.HandleUnauthorizedRequest(filterContext);
        }
    }
}
