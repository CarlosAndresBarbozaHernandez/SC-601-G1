using System;

namespace ProductDB.Models
{
    /// <summary>
    /// DTO de Productos: es lo que viaja entre Business y la vista.
    /// La vista nunca recibe la entidad del .edmx.
    /// </summary>
    public class ProductDto
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public string Description { get; set; }
        public decimal? Rating { get; set; }
        public int? CategoryID { get; set; }
        public string CategoryName { get; set; }
        public int? SupplierID { get; set; }
        public string SupplierName { get; set; }
        public int? InventoryID { get; set; }
        public string InventoryName { get; set; }
        public DateTime? LastModified { get; set; }
        public string ModifiedBy { get; set; }
        public string CreatedBy { get; set; }
    }
}
