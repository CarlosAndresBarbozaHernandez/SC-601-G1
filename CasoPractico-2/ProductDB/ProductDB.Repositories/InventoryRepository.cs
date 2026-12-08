using ProductDB.DataAccess;

namespace ProductDB.Repositories
{
    public class InventoryRepository : RepositoryBase<Inventory>
    {
        public InventoryRepository()
        {
        }

        // Para compartir contexto (y transacción) con otros repositorios
        public InventoryRepository(ProductDBEntities context)
            : base(context)
        {
        }
    }
}
