using ProductDB.DataAccess;
using ProductDB.Models;
using ProductDB.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ProductDB.Business
{
    /// <summary>
    /// Lógica de usuarios. Recibe y devuelve DTOs: convierte Entidad &lt;-&gt; DTO
    /// para que la capa MVC nunca use las entidades del .edmx.
    /// </summary>
    public class UserManager
    {
        private readonly UserRepository _repository;

        public UserManager()
        {
            _repository = new UserRepository();
        }

        public IEnumerable<UserDto> GetAll()
        {
            var list = _repository.GetAll().Select(ToDto).ToList();
            LlenarNombres(list);
            return list;
        }

        public UserDto GetById(int id)
        {
            var entity = _repository.GetById(id);
            if (entity == null) return null;
            var list = new List<UserDto> { ToDto(entity) };
            LlenarNombres(list);
            return list[0];
        }

        public void Add(UserDto dto)
        {
            var entity = new User();
            CopyToEntity(dto, entity);
            entity.CreatedAt = DateTime.Now;
            entity.LastModified = DateTime.Now;
            entity.PasswordHash = PasswordHelper.Hash(dto.Password ?? "");
            _repository.Add(entity);
        }

        public void Update(UserDto dto)
        {
            // Se carga el registro y solo se cambian los campos del formulario,
            // así no se borran los demás datos.
            var entity = _repository.GetById(dto.UserID);
            if (entity == null) return;
            CopyToEntity(dto, entity);
            entity.LastModified = DateTime.Now;
            if (!string.IsNullOrWhiteSpace(dto.Password))
                entity.PasswordHash = PasswordHelper.Hash(dto.Password);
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
                .Select(x => new ItemDto { Value = x.UserID.ToString(), Text = x.Username })
                .ToList();
        }

        // ---------- Conversión Entidad <-> DTO ----------

        private static UserDto ToDto(User x)
        {
            return new UserDto
            {
                UserID = x.UserID,
                Username = x.Username,
                Email = x.Email,
                RoleID = x.RoleID,
                IsActive = x.IsActive ?? false,
                CreatedAt = x.CreatedAt,
                LastModified = x.LastModified,
                ModifiedBy = x.ModifiedBy
            };
        }

        private static void CopyToEntity(UserDto dto, User entity)
        {
            entity.Username = dto.Username;
            entity.Email = dto.Email;
            entity.RoleID = dto.RoleID;
            entity.IsActive = dto.IsActive;
        }

        /// <summary>Pone el nombre en lugar del número en las llaves foráneas (para mostrar en la tabla).</summary>
        private void LlenarNombres(List<UserDto> list)
        {
            var listaRole = new RoleManager().GetItems();
            foreach (var item in list)
            {
                var encontrado = listaRole.FirstOrDefault(i => item.RoleID.HasValue && i.Value == item.RoleID.Value.ToString());
                item.RoleName = encontrado != null ? encontrado.Text : null;
            }
        }
    }
}
