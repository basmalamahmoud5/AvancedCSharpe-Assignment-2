using System;
using System.Collections.Generic;

namespace Advanced2
{
    public class Task01
    {
        // Func is used because the filter takes a Product and returns true or false
        public static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
        {
            List<Product> result = new List<Product>();
            foreach (Product product in products)
            {
                if (filter(product))
                    result.Add(product);
            }
            return result;
        }
        public static void Run()
        {
            List<Product> electronics = SearchProducts(
                ProductCatalog.Products,
                p => p.Category == "Electronics");
            foreach (Product product in electronics)
                Console.WriteLine(product.Name);
          Console.WriteLine("products cheaper than 50");
            List<Product> cheapProducts = SearchProducts(
                ProductCatalog.Products,
                p => p.Price < 50);
            foreach (Product product in cheapProducts)
                Console.WriteLine(product.Name);
            Console.WriteLine("products in stock:");
            List<Product> inStock = SearchProducts(ProductCatalog.Products,p => p.Stock > 0);
            foreach (Product product in inStock)
                Console.WriteLine(product.Name);
            Console.WriteLine("clothing products under 100");
            List<Product> clothingUnder100 = SearchProducts( ProductCatalog.Products, p => p.Category == "Clothing" && p.Price < 100);
            foreach (Product product in clothingUnder100)
                Console.WriteLine(product.Name);
        }
    }
}