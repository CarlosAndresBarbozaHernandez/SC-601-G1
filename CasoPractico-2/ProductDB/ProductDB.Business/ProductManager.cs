using ProductDB.DataAccess;
using ProductDB.Models;
using ProductDB.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ProductDB.Business
{
    /// <summary>
    /// Lógica de productos. Recibe y devuelve DTOs: convierte Entidad &lt;-&gt; DTO
    /// para que la capa MVC nunca use las entidades del .edmx.
    /// </summary>
    public class ProductManager
    {
        private readonly ProductRepository _repository;

        public ProductManager()
        {
            _repository = new ProductRepository();
        }

        public IEnumerable<ProductDto> GetAll()
        {
            var list = _repository.GetAll().Select(ToDto).ToList();
            LlenarNombres(list);
            return list;
        }

        public ProductDto GetById(int id)
        {
            var entity = _repository.GetById(id);
            if (entity == null) return null;
            var list = new List<ProductDto> { ToDto(entity) };
            LlenarNombres(list);
            return list[0];
        }

        public void Add(ProductDto dto)
        {
            var entity = new Product();
            CopyToEntity(dto, entity);
            entity.LastModified = DateTime.Now;
            _repository.Add(entity);
        }

        public void Update(ProductDto dto)
        {
            // Se carga el registro y solo se cambian los campos del formulario,
            // así no se borran los demás datos.
            var entity = _repository.GetById(dto.ProductID);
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
                .Select(x => new ItemDto { Value = x.ProductID.ToString(), Text = x.ProductName })
                .ToList();
        }

        // ---------- Conversión Entidad <-> DTO ----------

        private static ProductDto ToDto(Product x)
        {
            return new ProductDto
            {
                ProductID = x.ProductID,
                ProductName = x.ProductName,
                Description = x.Description,
                Rating = x.Rating,
                CategoryID = x.CategoryID,
                SupplierID = x.SupplierID,
                InventoryID = x.InventoryID,
                LastModified = x.LastModified,
                ModifiedBy = x.ModifiedBy,
                CreatedBy = x.CreatedBy
            };
        }

        private static void CopyToEntity(ProductDto dto, Product entity)
        {
            entity.ProductName = dto.ProductName;
            entity.Description = dto.Description;
            entity.Rating = dto.Rating;
            entity.CategoryID = dto.CategoryID;
            entity.SupplierID = dto.SupplierID;
            entity.InventoryID = dto.InventoryID;
        }

        /// <summary>Pone el nombre en lugar del número en las llaves foráneas (para mostrar en la tabla).</summary>
        private void LlenarNombres(List<ProductDto> list)
        {
            var listaCategory = new CategoryManager().GetItems();
            foreach (var item in list)
            {
                var encontrado = listaCategory.FirstOrDefault(i => item.CategoryID.HasValue && i.Value == item.CategoryID.Value.ToString());
                item.CategoryName = encontrado != null ? encontrado.Text : null;
            }

            var listaSupplier = new SupplierManager().GetItems();
            foreach (var item in list)
            {
                var encontrado = listaSupplier.FirstOrDefault(i => item.SupplierID.HasValue && i.Value == item.SupplierID.Value.ToString());
                item.SupplierName = encontrado != null ? encontrado.Text : null;
            }

            var listaInventory = new InventoryManager().GetItems();
            foreach (var item in list)
            {
                var encontrado = listaInventory.FirstOrDefault(i => item.InventoryID.HasValue && i.Value == item.InventoryID.Value.ToString());
                item.InventoryName = encontrado != null ? encontrado.Text : null;
            }
        }
    }
}
