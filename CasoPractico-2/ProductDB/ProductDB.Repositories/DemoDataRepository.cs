using ProductDB.DataAccess;
using ProductDB.Models;

namespace ProductDB.Repositories
{
    /// <summary>
    /// Borrado de los datos de la demo de Background Tasks (botón "Resetear").
    /// Deja vacíos Products, Inventory, Categories y Tasks, y quita los errores de tareas
    /// guardados en Notifications. Proveedores, usuarios y roles no se tocan.
    /// </summary>
    public class DemoDataRepository
    {
        public DemoResetResultDto ResetDemoData()
        {
            using (var context = new ProductDBEntities())
            using (var transaction = context.Database.BeginTransaction())
            {
                var db = context.Database;
                var result = new DemoResetResultDto();

                // Orden: primero Products (apunta a Inventory y Categories), después lo demás
                result.Products = db.ExecuteSqlCommand("DELETE FROM dbo.Products");
                result.Inventories = db.ExecuteSqlCommand("DELETE FROM dbo.Inventory");
                result.Categories = db.ExecuteSqlCommand("DELETE FROM dbo.Categories");
                result.Tasks = db.ExecuteSqlCommand("DELETE FROM dbo.Tasks");

                // Errores de tareas (se guardan con el prefijo "[Tarea #"); en LIKE el "[" se escribe "[[]"
                db.ExecuteSqlCommand("DELETE FROM dbo.Notifications WHERE message LIKE '[[]Tarea #%'");

                transaction.Commit();
                return result;
            }
        }
    }
}
