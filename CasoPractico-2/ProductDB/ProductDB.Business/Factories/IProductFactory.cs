using ProductDB.Models;

namespace ProductDB.Business.Factories
{
    /// <summary>
    /// Patrón Factory: contrato para crear un producto con todas sus dependencias.
    /// Quien lo usa (el procesador de tareas) no sabe CÓMO se crea el producto,
    /// solo pide "créame este producto".
    /// </summary>
    public interface IProductFactory
    {
        /// <summary>Crea el producto y sus dependencias. Devuelve el Id del producto creado.</summary>
        int CreateProduct(ProductTaskParameters parameters, string createdBy);
    }
}
