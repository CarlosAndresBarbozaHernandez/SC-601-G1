using ProductDB.Business.Factories;
using ProductDB.DataAccess;
using ProductDB.Repositories;
using System;
using System.Linq;
using System.Threading;

namespace ProductDB.Business.BackgroundTasks
{
    /// <summary>
    /// Procesador de tareas en segundo plano.
    /// Lo llama el temporizador cada 10 segundos (BackgroundTaskScheduler en ProductDB.Mvc).
    ///
    /// Reglas:
    ///  - Solo procesa tareas con estado "new".
    ///  - FIFO: por CreatedAt ascendente y, si empatan, por Id.
    ///  - Una a la vez (secuencial).
    ///  - Estados: new -> in progress -> completed | error.
    ///  - Si una tarea falla, se registra en Notifications y se sigue con la siguiente.
    ///
    /// El procesador NO sabe crear productos: eso lo hace el Factory.
    /// </summary>
    public class BackgroundTaskProcessor
    {
        private readonly IProductFactory _factory;
        private readonly TimeSpan _delayPerTask;

        public BackgroundTaskProcessor()
            : this(new ProductFactory(), TimeSpan.Zero)
        {
        }

        public BackgroundTaskProcessor(TimeSpan delayPerTask)
            : this(new ProductFactory(), delayPerTask)
        {
        }

        public BackgroundTaskProcessor(IProductFactory factory)
            : this(factory, TimeSpan.Zero)
        {
        }

        /// <param name="delayPerTask">
        /// Espera de cada tarea en "in progress" antes de crear el producto, para que en la pantalla
        /// se vea cómo avanza la fila FIFO (BackgroundTasks:DelayPerTaskSeconds en Web.config).
        /// </param>
        public BackgroundTaskProcessor(IProductFactory factory, TimeSpan delayPerTask)
        {
            _factory = factory;
            _delayPerTask = delayPerTask;
        }

        /// <summary>Procesa todas las tareas pendientes, una por una. Devuelve cuántas procesó.</summary>
        public int ProcessPendingTasks()
        {
            int processed = 0;

            while (true)
            {
                // Repositorio nuevo en cada vuelta para leer siempre el estado real de la BD
                var tasks = new TaskRepository();

                var task = tasks.GetNextNew(TaskStatuses.New);
                if (task == null)
                    break;                                      // no hay más pendientes

                // "Reclamar" la tarea: new -> in progress (UPDATE atómico).
                // Si otro proceso ya la tomó, se salta y se busca la siguiente.
                if (!tasks.TryChangeStatus(task.Id, TaskStatuses.New, TaskStatuses.InProgress))
                    continue;

                if (_delayPerTask > TimeSpan.Zero)
                {
                    Thread.Sleep(_delayPerTask);

                    // Si durante la espera se presionó "Resetear", la tarea ya no existe: no se crea nada
                    if (!new TaskRepository().HasStatus(task.Id, TaskStatuses.InProgress))
                        continue;
                }

                try
                {
                    var parameters = TaskParametersSerializer.Deserialize(task.Description);

                    // Patrón Factory: el procesador solo delega la creación
                    _factory.CreateProduct(parameters, task.ModifiedBy);

                    tasks.TryChangeStatus(task.Id, TaskStatuses.InProgress, TaskStatuses.Completed);
                }
                catch (Exception ex)
                {
                    tasks.TryChangeStatus(task.Id, TaskStatuses.InProgress, TaskStatuses.Error);
                    LogError(task, ex);
                }

                processed++;
            }

            return processed;
        }

        /// <summary>Registra el error en la tabla Notifications (requisito del caso).</summary>
        private static void LogError(Task task, Exception ex)
        {
            try
            {
                var message = TaskManager.ErrorPrefix(task.Id) + GetInnermostMessage(ex);
                if (message.Length > 255)
                    message = message.Substring(0, 255);    // tamaño de Notifications.message

                new NotificationRepository().Add(new Notification
                {
                    user_id = FindUserId(task.ModifiedBy),
                    message = message,
                    is_read = false,
                    created_at = DateTime.Now
                });
            }
            catch (Exception)
            {
                // Si ni siquiera se puede registrar el error, no se detiene el procesamiento
                // de las demás tareas (la tarea ya quedó en estado "error").
            }
        }

        /// <summary>Busca el UserID (tabla dbo.Users) por correo; si no existe, usa 0.</summary>
        private static int FindUserId(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return 0;

            var user = new UserRepository().Find(u => u.Email == email).FirstOrDefault();
            return user != null ? user.UserID : 0;
        }

        private static string GetInnermostMessage(Exception ex)
        {
            while (ex.InnerException != null)
                ex = ex.InnerException;
            return ex.Message;
        }
    }
}
