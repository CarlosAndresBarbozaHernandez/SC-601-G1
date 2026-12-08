using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using ProductDB.Mvc.Models;
using System;
using System.Configuration;
using System.Diagnostics;

namespace ProductDB.Mvc
{
    /// <summary>
    /// Roles de seguridad (ASP.NET Identity, tabla AspNetRoles de ProductDB).
    /// Al arrancar la app:
    ///   1. Crea los roles Administrator y Manager si no existen.
    ///   2. Le da el rol Administrator al correo configurado en Web.config (AdminEmail).
    /// </summary>
    public static class RoleConfig
    {
        public const string Administrator = "Administrator";
        public const string Manager = "Manager";

        /// <summary>Roles que pueden crear tareas (para [RoleAuthorize]).</summary>
        public const string TaskCreators = Administrator + "," + Manager;

        public static void Seed()
        {
            try
            {
                using (var context = new ApplicationDbContext())
                {
                    var roleManager = new RoleManager<IdentityRole>(new RoleStore<IdentityRole>(context));
                    foreach (var role in new[] { Administrator, Manager })
                    {
                        if (!roleManager.RoleExists(role))
                            roleManager.Create(new IdentityRole(role));
                    }

                    var adminEmail = ConfigurationManager.AppSettings["AdminEmail"];
                    if (string.IsNullOrWhiteSpace(adminEmail))
                        return;

                    var userManager = new UserManager<ApplicationUser>(new UserStore<ApplicationUser>(context));
                    // Los usuarios se llaman como su correo (tienen @ y .), hay que permitirlo
                    userManager.UserValidator = new UserValidator<ApplicationUser>(userManager)
                    {
                        AllowOnlyAlphanumericUserNames = false
                    };

                    var admin = userManager.FindByEmail(adminEmail.Trim());
                    if (admin != null && !userManager.IsInRole(admin.Id, Administrator))
                        userManager.AddToRole(admin.Id, Administrator);
                }
            }
            catch (Exception ex)
            {
                Trace.TraceError("No se pudieron crear los roles: " + ex);
            }
        }
    }
}
