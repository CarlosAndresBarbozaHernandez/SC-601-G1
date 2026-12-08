using ProductDB.DataAccess;

namespace ProductDB.Repositories
{
    public class UserRepository : RepositoryBase<User>
    {
        public UserRepository()
        {
        }

        // Para compartir contexto (y transacción) con otros repositorios
        public UserRepository(ProductDBEntities context)
            : base(context)
        {
        }
    }
}
