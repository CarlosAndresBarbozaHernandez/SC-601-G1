using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ProductDB.Mvc.Controllers
{
    /// <summary>
    /// Asignar roles de seguridad (Administrator / Manager) a los usuarios de login.
    /// Solo el Administrator puede entrar.
    /// </summary>
    [RoleAuthorize(Roles = RoleConfig.Administrator)]
    public class SecurityController : Controller
    {
        private ApplicationUserManager UserManager
        {
            get { return HttpContext.GetOwinContext().GetUserManager<ApplicationUserManager>(); }
        }

        // GET: Security
        public ActionResult Index()
        {
            var rows = new List<UserRolesRow>();
            foreach (var user in UserManager.Users.OrderBy(u => u.Email).ToList())
            {
                rows.Add(new UserRolesRow
                {
                    UserId = user.Id,
                    Email = user.Email,
                    IsAdministrator = UserManager.IsInRole(user.Id, RoleConfig.Administrator),
                    IsManager = UserManager.IsInRole(user.Id, RoleConfig.Manager)
                });
            }
            return View(rows);
        }

        // POST: Security/SetRole
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SetRole(string userId, string role, bool add)
        {
            if (role != RoleConfig.Administrator && role != RoleConfig.Manager)
                return new HttpStatusCodeResult(400, "Rol inválido");

            // Para no quedarse sin administrador: nadie se quita a sí mismo el rol Administrator
            if (!add && role == RoleConfig.Administrator && userId == User.Identity.GetUserId())
            {
                TempData["Error"] = "No puede quitarse a sí mismo el rol Administrator.";
                return RedirectToAction("Index");
            }

            var result = add ? UserManager.AddToRole(userId, role) : UserManager.RemoveFromRole(userId, role);
            if (result.Succeeded)
                TempData["Success"] = "Rol actualizado. El usuario debe cerrar sesión y volver a entrar para que se aplique.";
            else
                TempData["Error"] = string.Join(" ", result.Errors);

            return RedirectToAction("Index");
        }

        public class UserRolesRow
        {
            public string UserId { get; set; }
            public string Email { get; set; }
            public bool IsAdministrator { get; set; }
            public bool IsManager { get; set; }
        }
    }
}
