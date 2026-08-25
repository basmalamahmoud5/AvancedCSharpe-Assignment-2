using System.Collections.Generic;

namespace Advanced2
{
    public static class ProductCatalog
    {
        public static List<Product> Products = new List<Product>
        {
            new Product { Name = "Laptop", Category = "Electronics", Price = 1200, Stock = 10 },
            new Product { Name = "Mouse", Category = "Electronics", Price = 25, Stock = 50 },
            new Product { Name = "Keyboard", Category = "Electronics", Price = 75, Stock = 15 },
            new Product { Name = "T-Shirt", Category = "Clothing", Price = 30, Stock = 40 },
            new Product { Name = "Jacket", Category = "Clothing", Price = 90, Stock = 5 },
            new Product { Name = "Shoes", Category = "Clothing", Price = 120, Stock = 0 }
        };
    }
}