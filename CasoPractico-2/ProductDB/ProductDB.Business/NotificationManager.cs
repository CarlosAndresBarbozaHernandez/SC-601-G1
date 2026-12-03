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
