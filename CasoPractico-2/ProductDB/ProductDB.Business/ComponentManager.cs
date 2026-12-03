using ProductDB.DataAccess;
using ProductDB.Models;
using ProductDB.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ProductDB.Business
{
    /// <summary>
    /// Lógica de componentes. Recibe y devuelve DTOs: convierte Entidad &lt;-&gt; DTO
    /// para que la capa MVC nunca use las entidades del .edmx.
    /// </summary>
    public class ComponentManager
    {
        private readonly ComponentRepository _repository;

        public ComponentManager()
        {
            _repository = new ComponentRepository();
        }

        public IEnumerable<ComponentDto> GetAll()
        {
            var list = _repository.GetAll().Select(ToDto).ToList();
            return list;
        }

        public ComponentDto GetById(decimal id)
        {
            var entity = _repository.GetById(id);
            if (entity == null) return null;
            return ToDto(entity);
        }

        public void Add(ComponentDto dto)
        {
            var entity = new Component();
            CopyToEntity(dto, entity);
            _repository.Add(entity);
        }

        public void Update(ComponentDto dto)
        {
            // Se carga el registro y solo se cambian los campos del formulario,
            // así no se borran los demás datos.
            var entity = _repository.GetById(dto.ID);
            if (entity == null) return;
            CopyToEntity(dto, entity);
            _repository.Update(entity);
        }

        public void Delete(decimal id)
        {
            _repository.Delete(id);
        }

        // ---------- Conversión Entidad <-> DTO ----------

        private static ComponentDto ToDto(Component x)
        {
            return new ComponentDto
            {
                ID = x.ID,
                Name = x.name,
                Content = x.content
            };
        }

        private static void CopyToEntity(ComponentDto dto, Component entity)
        {
            entity.name = dto.Name;
            entity.content = dto.Content;
        }
    }
}
