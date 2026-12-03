using ProductDB.DataAccess;
using ProductDB.Models;
using ProductDB.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ProductDB.Business
{
    /// <summary>
    /// Lógica de inventario. Recibe y devuelve DTOs: convierte Entidad &lt;-&gt; DTO
    /// para que la capa MVC nunca use las entidades del .edmx.
    /// </summary>
    public class InventoryManager
    {
        private readonly InventoryRepository _repository;

        public InventoryManager()
        {
            _repository = new InventoryRepository();
        }

        public IEnumerable<InventoryDto> GetAll()
        {
            var list = _repository.GetAll().Select(ToDto).ToList();
            LlenarNombres(list);
            return list;
        }

        public InventoryDto GetById(int id)
        {
            var entity = _repository.GetById(id);
            if (entity == null) return null;
            var list = new List<InventoryDto> { ToDto(entity) };
            LlenarNombres(list);
            return list[0];
        }

        public void Add(InventoryDto dto)
        {
            var entity = new Inventory();
            CopyToEntity(dto, entity);
            entity.DateAdded = DateTime.Now;
            entity.LastUpdated = DateTime.Now;
            _repository.Add(entity);
        }

        public void Update(InventoryDto dto)
        {
            // Se carga el registro y solo se cambian los campos del formulario,
            // así no se borran los demás datos.
            var entity = _repository.GetById(dto.InventoryID);
            if (entity == null) return;
            CopyToEntity(dto, entity);
            entity.LastUpdated = DateTime.Now;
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
                .Select(x => new ItemDto { Value = x.InventoryID.ToString(), Text = "#" + x.InventoryID + (x.UnitPrice.HasValue ? " - $" + x.UnitPrice.Value.ToString("0.00") : "") })
                .ToList();
        }

        // ---------- Conversión Entidad <-> DTO ----------

        private static InventoryDto ToDto(Inventory x)
        {
            return new InventoryDto
            {
                InventoryID = x.InventoryID,
                ProductId = x.ProductId,
                UnitPrice = x.UnitPrice,
                UnitsInStock = x.UnitsInStock,
                DateAdded = x.DateAdded,
                LastUpdated = x.LastUpdated,
                ModifiedBy = x.ModifiedBy
            };
        }

        private static void CopyToEntity(InventoryDto dto, Inventory entity)
        {
            entity.ProductId = dto.ProductId;
            entity.UnitPrice = dto.UnitPrice;
            entity.UnitsInStock = dto.UnitsInStock;
        }

        /// <summary>Pone el nombre en lugar del número en las llaves foráneas (para mostrar en la tabla).</summary>
        private void LlenarNombres(List<InventoryDto> list)
        {
            var listaProduct = new ProductManager().GetItems();
            foreach (var item in list)
            {
                var encontrado = listaProduct.FirstOrDefault(i => item.ProductId.HasValue && i.Value == item.ProductId.Value.ToString());
                item.ProductName = encontrado != null ? encontrado.Text : null;
            }
        }
    }
}
