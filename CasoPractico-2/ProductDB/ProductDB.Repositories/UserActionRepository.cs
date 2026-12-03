using ProductDB.DataAccess;
using System.Collections.Generic;
using System.Linq;

namespace ProductDB.Repositories
{
    /// <summary>
    /// dbo.UserActions no tiene llave primaria, por eso no está en el .edmx.
    /// Se lee con SQL directo usando el mismo contexto. Solo lectura.
    /// </summary>
    public class UserActionRepository
    {
        public IEnumerable<UserAction> GetAll()
        {
            using (var context = new ProductDBEntities())
            {
                return context.Database.SqlQuery<UserAction>("SELECT Id, Name, Description FROM dbo.UserActions").ToList();
            }
        }
    }
}
