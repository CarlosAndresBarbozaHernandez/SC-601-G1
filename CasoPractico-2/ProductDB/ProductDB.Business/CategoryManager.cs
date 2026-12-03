using ProductDB.DataAccess;
using ProductDB.Models;
using ProductDB.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ProductDB.Business
{
    /// <summary>
    /// Lógica de categorías. Recibe y devuelve DTOs: convierte Entidad &lt;-&gt; DTO
    /// para que la capa MVC nunca use las entidades del .edmx.
    /// </summary>
    public class CategoryManager
    {
        private readonly CategoryRepository _repository;

        public CategoryManager()
        {
            _repository = new CategoryRepository();
        }

        public IEnumerable<CategoryDto> GetAll()
        {
            var list = _repository.GetAll().Select(ToDto).ToList();
            return list;
        }

        public CategoryDto GetById(int id)
        {
            var entity = _repository.GetById(id);
            if (entity == null) return null;
            return ToDto(entity);
        }

        public void Add(CategoryDto dto)
        {
            var entity = new Category();
            CopyToEntity(dto, entity);
            entity.LastModified = DateTime.Now;
            _repository.Add(entity);
        }

        public void Update(CategoryDto dto)
        {
            // Se carga el registro y solo se cambian los campos del formulario,
            // así no se borran los demás datos.
            var entity = _repository.GetById(dto.CategoryID);
            if (entity == null) return;
            CopyToEntity(dto, entity);
            entity.LastModified = DateTime.Now;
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
                .Select(x => new ItemDto { Value = x.CategoryID.ToString(), Text = x.CategoryName })
                .ToList();
        }

        // ---------- Conversión Entidad <-> DTO ----------

        private static CategoryDto ToDto(Category x)
        {
            return new CategoryDto
            {
                CategoryID = x.CategoryID,
                CategoryName = x.CategoryName,
                Description = x.Description,
                LastModified = x.LastModified,
                ModifiedBy = x.ModifiedBy
            };
        }

        private static void CopyToEntity(CategoryDto dto, Category entity)
        {
            entity.CategoryName = dto.CategoryName;
            entity.Description = dto.Description;
        }
    }
}
