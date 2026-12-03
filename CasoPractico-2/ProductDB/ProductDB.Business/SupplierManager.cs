using ProductDB.DataAccess;
using ProductDB.Models;
using ProductDB.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ProductDB.Business
{
    /// <summary>
    /// Lógica de proveedores. Recibe y devuelve DTOs: convierte Entidad &lt;-&gt; DTO
    /// para que la capa MVC nunca use las entidades del .edmx.
    /// </summary>
    public class SupplierManager
    {
        private readonly SupplierRepository _repository;

        public SupplierManager()
        {
            _repository = new SupplierRepository();
        }

        public IEnumerable<SupplierDto> GetAll()
        {
            var list = _repository.GetAll().Select(ToDto).ToList();
            return list;
        }

        public SupplierDto GetById(int id)
        {
            var entity = _repository.GetById(id);
            if (entity == null) return null;
            return ToDto(entity);
        }

        public void Add(SupplierDto dto)
        {
            var entity = new Supplier();
            CopyToEntity(dto, entity);
            entity.LastModified = DateTime.Now;
            _repository.Add(entity);
        }

        public void Update(SupplierDto dto)
        {
            // Se carga el registro y solo se cambian los campos del formulario,
            // así no se borran los demás datos.
            var entity = _repository.GetById(dto.SupplierID);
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
                .Select(x => new ItemDto { Value = x.SupplierID.ToString(), Text = x.SupplierName })
                .ToList();
        }

        // ---------- Conversión Entidad <-> DTO ----------

        private static SupplierDto ToDto(Supplier x)
        {
            return new SupplierDto
            {
                SupplierID = x.SupplierID,
                SupplierName = x.SupplierName,
                ContactName = x.ContactName,
                ContactTitle = x.ContactTitle,
                Phone = x.Phone,
                Address = x.Address,
                City = x.City,
                Country = x.Country,
                LastModified = x.LastModified,
                ModifiedBy = x.ModifiedBy
            };
        }

        private static void CopyToEntity(SupplierDto dto, Supplier entity)
        {
            entity.SupplierName = dto.SupplierName;
            entity.ContactName = dto.ContactName;
            entity.ContactTitle = dto.ContactTitle;
            entity.Phone = dto.Phone;
            entity.Address = dto.Address;
            entity.City = dto.City;
            entity.Country = dto.Country;
        }
    }
}
