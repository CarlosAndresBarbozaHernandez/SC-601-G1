using ProductDB.Repositories;
using System;
using System.Linq;

namespace ProductDB.Business.Security
{
    /// <summary>
    /// Decide quién puede crear tareas, usando las tablas del script: dbo.Users y dbo.Roles.
    ///
    ///  1. Busca en dbo.Users la fila con el MISMO correo con el que se inició sesión.
    ///  2. El usuario debe estar activo y tener un RoleID.
    ///  3. Ese rol (dbo.Roles) debe ser Administrator (cualquier nombre que empiece con "Admin",
    ///     por ejemplo "Admin v1") o Manager.
    ///
    /// Los roles se asignan desde la pantalla Administración -> Usuarios.
    /// </summary>
    public class TaskPermissionManager
    {
        public bool CanCreateTasks(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            var user = new UserRepository().Find(u => u.Email == email).FirstOrDefault();
            if (user == null || user.IsActive == false || !user.RoleID.HasValue)
                return false;

            var role = new RoleRepository().GetById(user.RoleID.Value);
            if (role == null || string.IsNullOrWhiteSpace(role.RoleName))
                return false;

            var roleName = role.RoleName.Trim();
            return roleName.StartsWith("Admin", StringComparison.OrdinalIgnoreCase)
                || roleName.Equals("Manager", StringComparison.OrdinalIgnoreCase);
        }
    }
}
