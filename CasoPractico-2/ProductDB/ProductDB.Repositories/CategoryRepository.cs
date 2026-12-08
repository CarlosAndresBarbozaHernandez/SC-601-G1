using ProductDB.DataAccess;

namespace ProductDB.Repositories
{
    public class CategoryRepository : RepositoryBase<Category>
    {
        public CategoryRepository()
        {
        }

        // Para compartir contexto (y transacción) con otros repositorios
        public CategoryRepository(ProductDBEntities context)
            : base(context)
        {
        }
    }
}
