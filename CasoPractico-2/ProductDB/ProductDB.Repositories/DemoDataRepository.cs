using ProductDB.DataAccess;

namespace ProductDB.Repositories
{
    public class DemoDataRepository
    {
        public void ResetDemoData()
        {
            using (var context = new ProductDBEntities())
            using (var transaction = context.Database.BeginTransaction())
            {
                var db = context.Database;
                db.ExecuteSqlCommand("DELETE FROM dbo.Products");
                db.ExecuteSqlCommand("DELETE FROM dbo.Inventory");
                db.ExecuteSqlCommand("DELETE FROM dbo.Categories");
                db.ExecuteSqlCommand("DELETE FROM dbo.Tasks");
                db.ExecuteSqlCommand("DELETE FROM dbo.Notifications WHERE message LIKE '[[]Tarea #%'");
                transaction.Commit();
            }
        }
    }
}
