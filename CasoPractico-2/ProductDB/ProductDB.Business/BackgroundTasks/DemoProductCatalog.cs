using ProductDB.Models;
using System.Collections.Generic;

namespace ProductDB.Business.BackgroundTasks
{
    /// <summary>
    /// Los 40 productos del script original (BaseDatos/01_productdb.sql), en el mismo orden.
    /// El script ya no los inserta: ahora se cargan creando una tarea por producto
    /// (botón "Generar tareas" de la pantalla de Tareas).
    ///
    /// Cada fila trae el producto con su categoría, proveedor e inventario, tal como estaban en el script.
    /// "Oreo Cookies" y "test" venían incompletos y se completaron para que las 40 tareas terminen bien.
    /// </summary>
    public static class DemoProductCatalog
    {
        public static IList<ProductTaskParameters> GetAll()
        {
            return new List<ProductTaskParameters>
            {
                //  Producto, descripción, calificación, categoría, descripción de la categoría,
                //  proveedor, contacto, teléfono, ciudad, país, precio, stock
                P("Apple iPhone 16 Pro", "Apple flagship smartphone.", 4.80m, "Beveragesop - v6", "Drinks like soda, water, and juice xx", "Acme Corp x", "John Smith X", "123-456-7890", "New York", "USA", 2.99m, 200),
                P("Samsung Galaxy S24 Ultra", "Samsung flagship smartphone.", 4.70m, "Beveragesop - v6", "Drinks like soda, water, and juice xx", "Global Supplies", "Jane Doe", "987-654-3210", "Los Angeles", "USA", 3.49m, 150),
                P("Pepsi v3", "Popular soda drinkClass B productClass B product x", 3.00m, "Beveragesop - v6", "Drinks like soda, water, and juice xx", "Global Supplies", "Jane Doe", "987-654-3210", "Los Angeles", "USA", 3.49m, 150),
                P("Oreo Cookies", "Chocolate sandwich cookies", null, "Snacks", "Snack items like chips and candy", "Prime Goods", "Alice White", "321-654-9870", "Chicago", "USA", 2.99m, 120),   // completado: en el script no tenía categoría, proveedor ni inventario
                P("Lays Chips", "Crunchy potato chipsClass B product", 4.40m, "Snacks", "Snack items like chips and candy", "Prime Goods", "Alice White", "321-654-9870", "Chicago", "USA", 2.99m, 200),
                P("Cheetos", "Spicy cheesy snacks", 4.50m, "Snacks", "Snack items like chips and candy", "Best Products", "Bob Green", "876-543-2109", "Houston", "USA", 2.49m, 180),
                P("Nestle Milk Chocolate", "Milk chocolate bar", 4.90m, "Snacks", "Snack items like chips and candy", "Quick Supplies", "Lily Adams", "123-789-4560", "Seattle", "USA", 3.49m, 200),
                P("Samsung TV", "High-definition TV", 4.50m, "Electronics", "Devices and gadgets", "Fresh Foods", "Eve Black", "234-567-8901", "Miami", "USA", 199.99m, 50),
                P("iPhone 13", "Latest model of iPhone", 4.90m, "Electronics", "Devices and gadgets", "Super Electronics", "Jack Hill", "345-678-9012", "Austin", "USA", 999.99m, 30),
                P("Dell Laptop", "Powerful laptop for work and play", 4.50m, "Electronics", "Devices and gadgets", "Luxury Living", "Rachel Scott", "456-789-0123", "Dallas", "USA", 799.99m, 40),
                P("Smart Watch", "Wearable fitness tracker", 4.40m, "Electronics", "Devices and gadgets", "Tech World", "Tom Lewis", "567-890-1234", "Boston", "USA", 149.99m, 60),
                P("test", "tests", 3.00m, "Beveragesop - v6", "Drinks like soda, water, and juice xx", "Acme Corp x", "John Smith X", "123-456-7890", "New York", "USA", 1.00m, 10),   // completado: en el script no tenía proveedor ni inventario
                P("Google Pixel 8 Pro", "Google AI smartphone.", 4.60m, "Beveragesop - v6", "Drinks like soda, water, and juice xx", "Tech Innovators", "Mike Johnson", "555-123-4567", "San Francisco", "USA", 5.99m, 100),
                P("OnePlus 12", "High performance Android phone.", 4.60m, "Beveragesop - v6", "Drinks like soda, water, and juice xx", "Prime Goods", "Alice White", "321-654-9870", "Chicago", "USA", 1.99m, 250),
                P("Sony Xperia 1 V", "Professional camera smartphone.", 4.50m, "Beveragesop - v6", "Drinks like soda, water, and juice xx", "Best Products", "Bob Green", "876-543-2109", "Houston", "USA", 2.49m, 180),
                P("Xiaomi 14 Pro", "Leica camera smartphone.", 4.50m, "Beveragesop - v6", "Drinks like soda, water, and juice xx", "Quick Supplies", "Lily Adams", "123-789-4560", "Seattle", "USA", 3.49m, 200),
                P("Huawei P60 Pro", "Premium Huawei phone.", 4.60m, "Beveragesop - v6", "Drinks like soda, water, and juice xx", "Fresh Foods", "Eve Black", "234-567-8901", "Miami", "USA", 199.99m, 50),
                P("Motorola Edge Plus", "Motorola flagship phone.", 4.40m, "Beveragesop - v6", "Drinks like soda, water, and juice xx", "Super Electronics", "Jack Hill", "345-678-9012", "Austin", "USA", 999.99m, 30),
                P("ASUS ROG Phone 8", "Gaming smartphone.", 4.70m, "Beveragesop - v6", "Drinks like soda, water, and juice xx", "Luxury Living", "Rachel Scott", "456-789-0123", "Dallas", "USA", 799.99m, 40),
                P("Nokia X30", "Durable smartphone.", 4.30m, "Beveragesop - v6", "Drinks like soda, water, and juice xx", "Tech World", "Tom Lewis", "567-890-1234", "Boston", "USA", 149.99m, 60),
                P("MacBook Pro M3", "Apple laptop.", 4.90m, "Food - v2", "All kinds of food items", "Acme Corp x", "John Smith X", "123-456-7890", "New York", "USA", 2.99m, 200),
                P("Dell XPS 15", "Dell premium laptop.", 4.70m, "Food - v2", "All kinds of food items", "Acme Corp x", "John Smith X", "123-456-7890", "New York", "USA", 3.49m, 150),
                P("HP Spectre x360", "Convertible laptop.", 4.60m, "Food - v2", "All kinds of food items", "Global Supplies", "Jane Doe", "987-654-3210", "Los Angeles", "USA", 5.99m, 100),
                P("Lenovo ThinkPad X1", "Business laptop.", 4.80m, "Food - v2", "All kinds of food items", "Tech Innovators", "Mike Johnson", "555-123-4567", "San Francisco", "USA", 1.99m, 250),
                P("ASUS ZenBook 14", "Light ultrabook.", 4.50m, "Food - v2", "All kinds of food items", "Super Electronics", "Jack Hill", "345-678-9012", "Austin", "USA", 2.49m, 180),
                P("Acer Swift 5", "Slim laptop.", 4.40m, "Food - v2", "All kinds of food items", "Prime Goods", "Alice White", "321-654-9870", "Chicago", "USA", 3.49m, 200),
                P("Microsoft Surface Laptop", "Microsoft laptop.", 4.60m, "Food - v2", "All kinds of food items", "Best Products", "Bob Green", "876-543-2109", "Houston", "USA", 199.99m, 50),
                P("Razer Blade 15", "Gaming laptop.", 4.70m, "Food - v2", "All kinds of food items", "Quick Supplies", "Lily Adams", "123-789-4560", "Seattle", "USA", 999.99m, 30),
                P("LG Gram 16", "Ultra light laptop.", 4.60m, "Food - v2", "All kinds of food items", "Fresh Foods", "Eve Black", "234-567-8901", "Miami", "USA", 799.99m, 40),
                P("Samsung Galaxy Book", "Samsung laptop.", 4.50m, "Food - v2", "All kinds of food items", "Global Supplies", "Jane Doe", "987-654-3210", "Los Angeles", "USA", 149.99m, 60),
                P("Sony WH-1000XM5", "Noise cancel headphones.", 4.80m, "Snacks", "Snack items like chips and candy", "Quick Supplies", "Lily Adams", "123-789-4560", "Seattle", "USA", 2.99m, 200),
                P("Bose QC45", "ANC headphones.", 4.70m, "Snacks", "Snack items like chips and candy", "Super Electronics", "Jack Hill", "345-678-9012", "Austin", "USA", 3.49m, 150),
                P("AirPods Pro 2", "Apple earbuds.", 4.80m, "Snacks", "Snack items like chips and candy", "Acme Corp x", "John Smith X", "123-456-7890", "New York", "USA", 5.99m, 100),
                P("Galaxy Buds 2 Pro", "Samsung earbuds.", 4.60m, "Snacks", "Snack items like chips and candy", "Global Supplies", "Jane Doe", "987-654-3210", "Los Angeles", "USA", 1.99m, 250),
                P("JBL Tune 760NC", "Wireless headphones.", 4.50m, "Snacks", "Snack items like chips and candy", "Luxury Living", "Rachel Scott", "456-789-0123", "Dallas", "USA", 2.49m, 180),
                P("Sennheiser Momentum 4", "Premium headphones.", 4.70m, "Snacks", "Snack items like chips and candy", "Global Supplies", "Jane Doe", "987-654-3210", "Los Angeles", "USA", 3.49m, 200),
                P("Beats Studio Pro", "Beats headphones.", 4.60m, "Snacks", "Snack items like chips and candy", "Acme Corp x", "John Smith X", "123-456-7890", "New York", "USA", 199.99m, 50),
                P("Anker Q45", "Budget ANC headphones.", 4.40m, "Snacks", "Snack items like chips and candy", "Global Supplies", "Jane Doe", "987-654-3210", "Los Angeles", "USA", 999.99m, 30),
                P("Sony WF-1000XM5", "Wireless earbuds.", 4.80m, "Snacks", "Snack items like chips and candy", "Quick Supplies", "Lily Adams", "123-789-4560", "Seattle", "USA", 799.99m, 40),
                P("Bose Ultra Earbuds", "Premium earbuds.", 4.70m, "Snacks", "Snack items like chips and candy", "Super Electronics", "Jack Hill", "345-678-9012", "Austin", "USA", 149.99m, 60),
            };
        }

        private static ProductTaskParameters P(string name, string description, decimal? rating,
                                               string category, string categoryDescription,
                                               string supplier, string contact, string phone, string city, string country,
                                               decimal? price, int? stock)
        {
            return new ProductTaskParameters
            {
                ProductName = name,
                ProductDescription = description,
                Rating = rating,
                CategoryName = category,
                CategoryDescription = categoryDescription,
                SupplierName = supplier,
                ContactName = contact,
                Phone = phone,
                City = city,
                Country = country,
                UnitPrice = price,
                UnitsInStock = stock
            };
        }
    }
}
