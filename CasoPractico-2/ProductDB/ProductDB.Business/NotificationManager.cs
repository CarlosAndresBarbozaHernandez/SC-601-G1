using ProductDB.DataAccess;
using ProductDB.Models;
using ProductDB.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ProductDB.Business
{
    /// <summary>
    /// Lógica de notificaciones. Recibe y devuelve DTOs: convierte Entidad &lt;-&gt; DTO
    /// para que la capa MVC nunca use las entidades del .edmx.
    /// </summary>
    public class NotificationManager
    {
        private readonly NotificationRepository _repository;

        public NotificationManager()
        {
            _repository = new NotificationRepository();
        }

        public IEnumerable<NotificationDto> GetAll()
        {
            var list = _repository.GetAll().Select(ToDto).ToList();
            return list;
        }

        /// <summary>Prefijo con el que el procesador guarda los errores de tareas.</summary>
        public const string TaskErrorPrefix = "[Tarea #";

        /// <summary>
        /// Una página de notificaciones, las más recientes primero.
        /// Con onlyTaskErrors = true devuelve solo los errores de Background Tasks.
        /// </summary>
        public NotificationPageDto GetPage(bool onlyTaskErrors, int page, int pageSize)
        {
            var all = _repository.GetAll()
                .OrderByDescending(n => n.id)
                .Select(ToDto)
                .ToList();

            var taskErrors = all.Where(IsTaskError).ToList();
            var source = onlyTaskErrors ? taskErrors : all;

            int totalPages = Math.Max(1, (int)Math.Ceiling(source.Count / (double)pageSize));
            if (page < 1) page = 1;
            if (page > totalPages) page = totalPages;

            return new NotificationPageDto
            {
                Items = source.Skip((page - 1) * pageSize).Take(pageSize).ToList(),
                OnlyTaskErrors = onlyTaskErrors,
                Page = page,
                TotalPages = totalPages,
                TaskErrorCount = taskErrors.Count,
                TotalCount = all.Count
            };
        }

        /// <summary>true si la notificación es un error registrado por el procesador de tareas.</summary>
        public static bool IsTaskError(NotificationDto n)
        {
            return n.Message != null && n.Message.StartsWith(TaskErrorPrefix);
        }

        public NotificationDto GetById(int id)
        {
            var entity = _repository.GetById(id);
            if (entity == null) return null;
            return ToDto(entity);
        }

        public void Add(NotificationDto dto)
        {
            var entity = new Notification();
            CopyToEntity(dto, entity);
            entity.created_at = DateTime.Now;
            _repository.Add(entity);
        }

        public void Update(NotificationDto dto)
        {
            // Se carga el registro y solo se cambian los campos del formulario,
            // así no se borran los demás datos.
            var entity = _repository.GetById(dto.Id);
            if (entity == null) return;
            CopyToEntity(dto, entity);
            _repository.Update(entity);
        }

        public void Delete(int id)
        {
            _repository.Delete(id);
        }

        // ---------- Conversión Entidad <-> DTO ----------

        private static NotificationDto ToDto(Notification x)
        {
            return new NotificationDto
            {
                Id = x.id,
                UserId = x.user_id,
                Message = x.message,
                IsRead = x.is_read ?? false,
                CreatedAt = x.created_at
            };
        }

        private static void CopyToEntity(NotificationDto dto, Notification entity)
        {
            entity.user_id = dto.UserId;
            entity.message = dto.Message;
            entity.is_read = dto.IsRead;
        }
    }
}
