using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanced2
{
    internal class Task03_1
    {
        // action is used because it receives a Product and does not return a value
        public static void PrintReport(List<Product> products, Action<Product> action)
        {
            foreach (Product product in products)
            {
                action(product);
            }
        }
        public static void Run()
        {
            Console.WriteLine("short report:");

            PrintReport(ProductCatalog.Products, p =>
            {
                Console.WriteLine($"{p.Name} - ${p.Price}");
            });
            Console.WriteLine("detailed report");
            PrintReport(ProductCatalog.Products, p =>
            {
                Console.WriteLine($"[{p.Category}] {p.Name} | price: ${p.Price} | stock: {p.Stock}");
            });
        }
    }
}
