using System;

namespace ProductDB.Models
{
    /// <summary>
    /// DTO de Inventario: es lo que viaja entre Business y la vista.
    /// La vista nunca recibe la entidad del .edmx.
    /// </summary>
    public class InventoryDto
    {
        public int InventoryID { get; set; }
        public int? ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal? UnitPrice { get; set; }
        public int? UnitsInStock { get; set; }
        public DateTime? DateAdded { get; set; }
        public DateTime? LastUpdated { get; set; }
        public string ModifiedBy { get; set; }
    }
}
