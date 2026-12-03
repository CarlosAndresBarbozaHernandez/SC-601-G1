using ProductDB.DataAccess;
using System.Collections.Generic;
using System.Linq;

namespace ProductDB.Repositories
{
    /// <summary>
    /// dbo.UserRoles no tiene llave primaria, por eso no está en el .edmx.
    /// Se lee con SQL directo usando el mismo contexto. Solo lectura.
    /// </summary>
    public class UserRoleRepository
    {
        public IEnumerable<UserRole> GetAll()
        {
            using (var context = new ProductDBEntities())
            {
                return context.Database.SqlQuery<UserRole>("SELECT Id, RoldID, UserID FROM dbo.UserRoles").ToList();
            }
        }
    }
}
