using System;
using System.Collections.Generic;

namespace HelloWorld
{
    public class Product
    {
        public string Name { get; set; }
        public int Price { get; set; }

        public Product(string name, int price)
        {
            Name = name;
            Price = price;
        }
    }

    public class ProductManager
    {
        private List<Product> allProducts = new List<Product>();

        public void Add(Product p)
        {
            allProducts.Add(p);
        }

        public void ShowAll()
        {
            foreach (Product p in allProducts)
            {
                Console.WriteLine($"Name: {p.Name}, Price: {p.Price}");
            }
        }

        public Product Search(string name)
        {
            foreach (Product p in allProducts)
            {
                if (p.Name == name)
                    return p;
            }
            return null;
        }

        public void Delete(string name)
        {
            allProducts.RemoveAll(p => p.Name == name);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            ProductManager manager = new ProductManager();

            manager.Add(new Product("T-shirt", 200));
            manager.Add(new Product("Socks", 30));
            manager.Add(new Product("Black Jacket", 500));

            Console.WriteLine("All Products:");
            manager.ShowAll();

            Console.WriteLine("\nSearch Result:");
            Product result = manager.Search("Black Jacket");

            if (result != null)
                Console.WriteLine($"Found -> Name: {result.Name}, Price: {result.Price}");
            else
                Console.WriteLine("Product not found");

            manager.Delete("Socks");

            Console.WriteLine("\nAfter Deletion:");
            manager.ShowAll();
        }
    }
}
