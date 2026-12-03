using ProductDB.DataAccess;
using ProductDB.Models;
using ProductDB.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ProductDB.Business
{
    /// <summary>
    /// Lógica de roles. Recibe y devuelve DTOs: convierte Entidad &lt;-&gt; DTO
    /// para que la capa MVC nunca use las entidades del .edmx.
    /// </summary>
    public class RoleManager
    {
        private readonly RoleRepository _repository;

        public RoleManager()
        {
            _repository = new RoleRepository();
        }

        public IEnumerable<RoleDto> GetAll()
        {
            var list = _repository.GetAll().Select(ToDto).ToList();
            return list;
        }

        public RoleDto GetById(int id)
        {
            var entity = _repository.GetById(id);
            if (entity == null) return null;
            return ToDto(entity);
        }

        public void Add(RoleDto dto)
        {
            var entity = new Role();
            CopyToEntity(dto, entity);
            _repository.Add(entity);
        }

        public void Update(RoleDto dto)
        {
            // Se carga el registro y solo se cambian los campos del formulario,
            // así no se borran los demás datos.
            var entity = _repository.GetById(dto.RoleID);
            if (entity == null) return;
            CopyToEntity(dto, entity);
            _repository.Update(entity);
        }

        public void Delete(int id)
        {
            _repository.Delete(id);
        }

        /// <summary>Lista valor/texto para los combos de otras pantallas.</summary>
        public List<ItemDto> GetItems()
        {
            return _repository.GetAll()
                .Select(x => new ItemDto { Value = x.RoleID.ToString(), Text = x.RoleName })
                .ToList();
        }

        // ---------- Conversión Entidad <-> DTO ----------

        private static RoleDto ToDto(Role x)
        {
            return new RoleDto
            {
                RoleID = x.RoleID,
                RoleName = x.RoleName
            };
        }

        private static void CopyToEntity(RoleDto dto, Role entity)
        {
            entity.RoleName = dto.RoleName;
        }
    }
}
