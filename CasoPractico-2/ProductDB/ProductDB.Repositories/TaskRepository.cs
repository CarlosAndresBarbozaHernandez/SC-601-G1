using ProductDB.DataAccess;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;

namespace ProductDB.Repositories
{
    public class TaskRepository : RepositoryBase<Task>
    {
        public TaskRepository()
        {
        }

        public TaskRepository(ProductDBEntities context)
            : base(context)
        {
        }

        /// <summary>
        /// Siguiente tarea pendiente en orden FIFO:
        /// solo estado "new", por fecha de creación ascendente y, si empatan, por Id.
        /// Se lee sin seguimiento (AsNoTracking) para ver siempre el dato real de la BD.
        /// </summary>
        public Task GetNextNew(string newStatus)
        {
            return _set.AsNoTracking()
                       .Where(t => t.Status == newStatus)
                       .OrderBy(t => t.CreatedAt)
                       .ThenBy(t => t.Id)
                       .FirstOrDefault();
        }

        /// <summary>
        /// Guarda varias tareas en el orden recibido, todas o ninguna (una transacción).
        /// Se guardan de a una para que los Id queden en ese mismo orden (desempate del FIFO).
        /// </summary>
        public void AddInOrder(IEnumerable<Task> tasks)
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                foreach (var task in tasks)
                {
                    _set.Add(task);
                    _context.SaveChanges();
                }
                transaction.Commit();
            }
        }

        /// <summary>true si la tarea todavía existe y tiene ese estado (lee directo de la BD).</summary>
        public bool HasStatus(int taskId, string status)
        {
            return _set.AsNoTracking().Any(t => t.Id == taskId && t.Status == status);
        }

        /// <summary>
        /// Cambia el estado SOLO si la tarea todavía tiene el estado esperado.
        /// Es un UPDATE atómico en SQL Server: si dos procesos intentan tomar la misma
        /// tarea, solo uno obtiene 1 fila afectada. Así una tarea nunca se ejecuta dos veces.
        /// </summary>
        public bool TryChangeStatus(int taskId, string expectedStatus, string newStatus)
        {
            int rows = _context.Database.ExecuteSqlCommand(
                "UPDATE dbo.Tasks SET Status = @nuevo, LastModified = GETDATE() WHERE Id = @id AND Status = @esperado",
                new SqlParameter("@nuevo", newStatus),
                new SqlParameter("@id", taskId),
                new SqlParameter("@esperado", expectedStatus));

            return rows == 1;
        }
    }
}
