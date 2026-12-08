using ProductDB.Business.BackgroundTasks;
using ProductDB.DataAccess;
using ProductDB.Models;
using ProductDB.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ProductDB.Business
{
    /// <summary>
    /// Lógica de la pantalla de tareas (Background Tasks).
    /// Recibe y devuelve DTOs; nunca expone las entidades del .edmx.
    /// </summary>
    public class TaskManager
    {
        private const string TaskNamePrefix = "Crear producto: ";

        private readonly TaskRepository _repository;
        private readonly NotificationRepository _notifications;

        public TaskManager()
        {
            _repository = new TaskRepository();
            _notifications = new NotificationRepository();
        }

        /// <summary>Prefijo con el que se guardan los errores de una tarea en Notifications.</summary>
        public static string ErrorPrefix(int taskId)
        {
            return "[Tarea #" + taskId + "] ";
        }

        /// <summary>Todas las tareas, las más recientes primero.</summary>
        public IEnumerable<TaskDto> GetAll()
        {
            var list = _repository.GetAll()
                .OrderByDescending(t => t.CreatedAt)
                .ThenByDescending(t => t.Id)
                .Select(ToDto)
                .ToList();

            // Mensajes de error de las tareas que fallaron (tabla Notifications)
            if (list.Any(t => t.Status == TaskStatuses.Error))
            {
                var errors = _notifications.Find(n => n.message.StartsWith("[Tarea #")).ToList();
                foreach (var task in list.Where(t => t.Status == TaskStatuses.Error))
                {
                    var prefix = ErrorPrefix(task.Id);
                    var notification = errors.Where(n => n.message.StartsWith(prefix))
                                             .OrderByDescending(n => n.id)
                                             .FirstOrDefault();
                    task.ErrorMessage = notification != null
                        ? notification.message.Substring(prefix.Length)
                        : "Error sin detalle registrado.";
                }
            }

            return list;
        }

        /// <summary>
        /// Crea una tarea nueva con estado "new" y TODOS los parámetros del producto (en JSON).
        /// La tarea NO crea el producto: lo hará el procesador en segundo plano.
        /// </summary>
        public int CreateProductTask(ProductTaskParameters parameters, string createdBy)
        {
            if (parameters == null)
                throw new ArgumentNullException("parameters");

            var json = TaskParametersSerializer.Serialize(parameters);
            if (json.Length > TaskParametersSerializer.MaxLength)
                throw new InvalidOperationException("Los datos son demasiado largos para guardarse en la tarea. Acorte las descripciones.");

            var name = TaskNamePrefix + parameters.ProductName.Trim();
            if (name.Length > 255)
                name = name.Substring(0, 255);

            var now = DateTime.Now;
            var task = new Task
            {
                Name = name,
                Description = json,
                Status = TaskStatuses.New,
                CreatedAt = now,
                LastModified = now,
                ModifiedBy = createdBy
            };

            _repository.Add(task);
            return task.Id;
        }

        private static TaskDto ToDto(Task x)
        {
            var parameters = TaskParametersSerializer.TryDeserialize(x.Description);

            return new TaskDto
            {
                Id = x.Id,
                Name = x.Name,
                Status = x.Status,
                CreatedAt = x.CreatedAt,
                LastModified = x.LastModified,
                CreatedBy = x.ModifiedBy,
                Parameters = parameters,
                IsBackgroundTask = parameters != null,
                Description = parameters == null ? x.Description : null
            };
        }
    }
}
