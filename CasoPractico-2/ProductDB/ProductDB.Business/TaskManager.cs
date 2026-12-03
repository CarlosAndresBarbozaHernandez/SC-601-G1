using ProductDB.DataAccess;
using ProductDB.Models;
using ProductDB.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ProductDB.Business
{
    /// <summary>
    /// Lógica de tareas. Recibe y devuelve DTOs: convierte Entidad &lt;-&gt; DTO
    /// para que la capa MVC nunca use las entidades del .edmx.
    /// </summary>
    public class TaskManager
    {
        private readonly TaskRepository _repository;

        public TaskManager()
        {
            _repository = new TaskRepository();
        }

        public IEnumerable<TaskDto> GetAll()
        {
            var list = _repository.GetAll().Select(ToDto).ToList();
            return list;
        }

        public TaskDto GetById(int id)
        {
            var entity = _repository.GetById(id);
            if (entity == null) return null;
            return ToDto(entity);
        }

        public void Add(TaskDto dto)
        {
            var entity = new Task();
            CopyToEntity(dto, entity);
            entity.CreatedAt = DateTime.Now;
            entity.LastModified = DateTime.Now;
            _repository.Add(entity);
        }

        public void Update(TaskDto dto)
        {
            // Se carga el registro y solo se cambian los campos del formulario,
            // así no se borran los demás datos.
            var entity = _repository.GetById(dto.Id);
            if (entity == null) return;
            CopyToEntity(dto, entity);
            entity.LastModified = DateTime.Now;
            _repository.Update(entity);
        }

        public void Delete(int id)
        {
            _repository.Delete(id);
        }

        // ---------- Conversión Entidad <-> DTO ----------

        private static TaskDto ToDto(Task x)
        {
            return new TaskDto
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                Status = x.Status,
                DueDate = x.DueDate,
                CreatedAt = x.CreatedAt,
                LastModified = x.LastModified,
                ModifiedBy = x.ModifiedBy
            };
        }

        private static void CopyToEntity(TaskDto dto, Task entity)
        {
            entity.Name = dto.Name;
            entity.Description = dto.Description;
            entity.Status = dto.Status;
            entity.DueDate = dto.DueDate;
        }
    }
}
