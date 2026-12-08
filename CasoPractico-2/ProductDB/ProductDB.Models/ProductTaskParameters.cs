using System.ComponentModel.DataAnnotations;

namespace ProductDB.Models
{
    /// <summary>
    /// Todos los datos necesarios para crear un producto y sus dependencias.
    /// Es lo que llena el formulario y lo que se guarda (en JSON) dentro de cada tarea.
    /// Los largos máximos son los de las columnas de ProductDB.
    /// </summary>
    public class ProductTaskParameters
    {
        // ---------- Product ----------
        [Required(ErrorMessage = "El nombre del producto es requerido.")]
        [StringLength(100, ErrorMessage = "Máximo {1} caracteres.")]
        [Display(Name = "Nombre del producto")]
        public string ProductName { get; set; }

        [StringLength(150, ErrorMessage = "Máximo {1} caracteres.")]
        [Display(Name = "Descripción del producto")]
        public string ProductDescription { get; set; }

        [Range(0, 5, ErrorMessage = "La calificación debe estar entre 0 y 5.")]
        [Display(Name = "Calificación (0 a 5)")]
        public decimal? Rating { get; set; }

        // ---------- Category (se busca por nombre; si no existe se crea) ----------
        [Required(ErrorMessage = "La categoría es requerida.")]
        [StringLength(100, ErrorMessage = "Máximo {1} caracteres.")]
        [Display(Name = "Categoría")]
        public string CategoryName { get; set; }

        [StringLength(100, ErrorMessage = "Máximo {1} caracteres.")]
        [Display(Name = "Descripción de la categoría (si es nueva)")]
        public string CategoryDescription { get; set; }

        // ---------- Supplier (se busca por nombre; si no existe se crea) ----------
        [Required(ErrorMessage = "El proveedor es requerido.")]
        [StringLength(100, ErrorMessage = "Máximo {1} caracteres.")]
        [Display(Name = "Proveedor")]
        public string SupplierName { get; set; }

        [StringLength(60, ErrorMessage = "Máximo {1} caracteres.")]
        [Display(Name = "Contacto")]
        public string ContactName { get; set; }

        [StringLength(40, ErrorMessage = "Máximo {1} caracteres.")]
        [Display(Name = "Teléfono")]
        public string Phone { get; set; }

        [StringLength(40, ErrorMessage = "Máximo {1} caracteres.")]
        [Display(Name = "Ciudad")]
        public string City { get; set; }

        [StringLength(40, ErrorMessage = "Máximo {1} caracteres.")]
        [Display(Name = "País")]
        public string Country { get; set; }

        // ---------- Inventory ----------
        [Required(ErrorMessage = "El precio es requerido.")]
        [Range(0, 99999999, ErrorMessage = "El precio no puede ser negativo.")]
        [Display(Name = "Precio unitario")]
        public decimal? UnitPrice { get; set; }

        [Required(ErrorMessage = "Las unidades son requeridas.")]
        [Range(0, int.MaxValue, ErrorMessage = "Las unidades no pueden ser negativas.")]
        [Display(Name = "Unidades en stock")]
        public int? UnitsInStock { get; set; }
    }
}
