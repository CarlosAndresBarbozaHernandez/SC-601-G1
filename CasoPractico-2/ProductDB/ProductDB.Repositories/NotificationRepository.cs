using ProductDB.DataAccess;

namespace ProductDB.Repositories
{
    public class NotificationRepository : RepositoryBase<Notification>
    {
        public NotificationRepository()
        {
        }

        // Para compartir contexto (y transacción) con otros repositorios
        public NotificationRepository(ProductDBEntities context)
            : base(context)
        {
        }
    }
}
