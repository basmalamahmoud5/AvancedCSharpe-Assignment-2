using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanced2
{
    class Task03_2
    {
        // Func is used because it receives a Product and returns a new value
        public static List<T> TransformProducts<T>(List<Product> products, Func<Product, T> transform)
        {
            List<T> result = new List<T>();

            foreach (Product product in products)
            {
                result.Add(transform(product));
            }

            return result;
        }
        public static void Run()
        {
            Console.WriteLine("summary list:");

            List<string> summary = TransformProducts(
                ProductCatalog.Products,
                p => $"{p.Name} (${p.Price})");

            foreach (string item in summary)
                Console.WriteLine(item);
            Console.WriteLine();
            Console.WriteLine("price labels:");
            List<string> labels = TransformProducts(
                ProductCatalog.Products,
                p => p.Price > 100 ? "expensive!" : "affordable");

            for (int i = 0; i < ProductCatalog.Products.Count; i++)
            {
                Console.WriteLine($"{ProductCatalog.Products[i].Name}: {labels[i]}");
            }
        }
    }
}
