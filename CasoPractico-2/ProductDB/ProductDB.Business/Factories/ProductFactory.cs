using ProductDB.DataAccess;
using ProductDB.Models;
using ProductDB.Repositories;
using System;
using System.Linq;

namespace ProductDB.Business.Factories
{
    /// <summary>
    /// Patrón Factory: CENTRALIZA la creación de un producto y sus dependencias.
    ///
    ///   1. Category  -> la busca por nombre; si no existe, la crea.
    ///   2. Supplier  -> lo busca por nombre; si no existe, lo crea.
    ///   3. Product   -> lo crea con los parámetros de la tarea.
    ///   4. Inventory -> crea el registro de inventario.
    ///   5. ProductId -> asigna el Id del producto nuevo al inventario.
    ///
    /// Todo ocurre dentro de UNA transacción: si un paso falla, se deshace todo
    /// (no quedan categorías o productos a medias). Eso garantiza la integridad de los datos.
    /// </summary>
    public class ProductFactory : IProductFactory
    {
        public int CreateProduct(ProductTaskParameters parameters, string createdBy)
        {
            Validate(parameters);

            var now = DateTime.Now;

            // Un solo contexto compartido por todos los repositorios = una sola transacción
            using (var context = new ProductDBEntities())
            using (var transaction = context.Database.BeginTransaction())
            {
                try
                {
                    var categories = new CategoryRepository(context);
                    var suppliers = new SupplierRepository(context);
                    var products = new ProductRepository(context);
                    var inventories = new InventoryRepository(context);

                    // Regla de negocio: no se repiten nombres de producto
                    var productName = parameters.ProductName.Trim();
                    if (products.Find(p => p.ProductName == productName).Any())
                        throw new InvalidOperationException("Ya existe un producto llamado '" + productName + "'.");

                    // 1. Category
                    var category = GetOrCreateCategory(categories, parameters, createdBy, now);

                    // 2. Supplier
                    var supplier = GetOrCreateSupplier(suppliers, parameters, createdBy, now);

                    // 3. Product
                    var product = new Product
                    {
                        ProductName = productName,
                        Description = Clean(parameters.ProductDescription),
                        Rating = parameters.Rating,
                        CategoryID = category.CategoryID,
                        SupplierID = supplier.SupplierID,
                        CreatedBy = createdBy,
                        ModifiedBy = createdBy,
                        LastModified = now
                    };
                    products.Add(product);              // después de guardar, product.ProductID ya tiene el Id generado

                    // 4 y 5. Inventory con el ProductId del producto recién creado
                    var inventory = new Inventory
                    {
                        ProductId = product.ProductID,
                        UnitPrice = parameters.UnitPrice,
                        UnitsInStock = parameters.UnitsInStock,
                        DateAdded = now,
                        LastUpdated = now,
                        ModifiedBy = createdBy
                    };
                    inventories.Add(inventory);

                    // El producto también queda apuntando a su inventario (FK Products.InventoryID)
                    product.InventoryID = inventory.InventoryID;
                    products.Update(product);

                    transaction.Commit();
                    return product.ProductID;
                }
                catch
                {
                    // Se deshace TODO lo que se haya creado.
                    // Si el rollback falla, no se debe tapar el error original.
                    try { transaction.Rollback(); } catch { }
                    throw;
                }
            }
        }

        private static Category GetOrCreateCategory(CategoryRepository repository, ProductTaskParameters p,
                                                    string createdBy, DateTime now)
        {
            var name = p.CategoryName.Trim();
            var existing = repository.Find(c => c.CategoryName == name).FirstOrDefault();
            if (existing != null)
                return existing;                 // ya existe: solo se asocia

            var category = new Category
            {
                CategoryName = name,
                Description = Clean(p.CategoryDescription),
                LastModified = now,
                ModifiedBy = createdBy
            };
            repository.Add(category);            // no existe: se crea
            return category;
        }

        private static Supplier GetOrCreateSupplier(SupplierRepository repository, ProductTaskParameters p,
                                                    string createdBy, DateTime now)
        {
            var name = p.SupplierName.Trim();
            var existing = repository.Find(s => s.SupplierName == name).FirstOrDefault();
            if (existing != null)
                return existing;                 // ya existe: solo se asocia

            var supplier = new Supplier
            {
                SupplierName = name,
                ContactName = Clean(p.ContactName),
                Phone = Clean(p.Phone),
                City = Clean(p.City),
                Country = Clean(p.Country),
                LastModified = now,
                ModifiedBy = createdBy
            };
            repository.Add(supplier);            // no existe: se crea
            return supplier;
        }

        private static void Validate(ProductTaskParameters p)
        {
            if (p == null)
                throw new ArgumentNullException("parameters", "La tarea no tiene parámetros.");
            if (string.IsNullOrWhiteSpace(p.ProductName))
                throw new InvalidOperationException("El nombre del producto es requerido.");
            if (string.IsNullOrWhiteSpace(p.CategoryName))
                throw new InvalidOperationException("La categoría es requerida.");
            if (string.IsNullOrWhiteSpace(p.SupplierName))
                throw new InvalidOperationException("El proveedor es requerido.");
            if (p.Rating < 0 || p.Rating > 5)
                throw new InvalidOperationException("La calificación debe estar entre 0 y 5.");
            if (p.UnitPrice < 0)
                throw new InvalidOperationException("El precio no puede ser negativo.");
            if (p.UnitsInStock < 0)
                throw new InvalidOperationException("Las unidades no pueden ser negativas.");
        }

        private static string Clean(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }
    }
}
