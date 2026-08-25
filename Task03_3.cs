using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanced2
{
    class Task03_3
    {
        // predicate is used because it checks a condition and returns true or false
        public static List<Product> FilterProducts(List<Product> products, Predicate<Product> condition)
        {
            List<Product> result = new List<Product>();

            foreach (Product product in products)
            {
                if (condition(product))
                    result.Add(product);
            }

            return result;
        }

        public static void Run()
        {
            Console.WriteLine("low stock alert");

            List<Product> lowStock = FilterProducts(
                ProductCatalog.Products,
                p => p.Stock < 20);

            foreach (Product product in lowStock)
            {
                Console.WriteLine($"[LOW STOCK] {product.Name}: only {product.Stock} left");
            }
        }
    }
}
