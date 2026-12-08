using ProductDB.DataAccess;

namespace ProductDB.Repositories
{
    public class ProductRepository : RepositoryBase<Product>
    {
        public ProductRepository()
        {
        }

        // Para compartir contexto (y transacción) con otros repositorios
        public ProductRepository(ProductDBEntities context)
            : base(context)
        {
        }
    }
}
