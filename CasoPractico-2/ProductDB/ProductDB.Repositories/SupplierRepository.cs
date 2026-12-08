using ProductDB.DataAccess;

namespace ProductDB.Repositories
{
    public class SupplierRepository : RepositoryBase<Supplier>
    {
        public SupplierRepository()
        {
        }

        // Para compartir contexto (y transacción) con otros repositorios
        public SupplierRepository(ProductDBEntities context)
            : base(context)
        {
        }
    }
}
