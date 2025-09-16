using System;
using System.Collections.Generic;
using Webbshop.ProductData;

namespace Webbshop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Product> inventory = new List<Product>()
            {
                new Book (name =PotatoTech Brand = "")
            };

            bool running = true;
            while (running)
            {
                Console.WriteLine("=== Abdullahs Webbshop Admin Panel===");
                Console.WriteLine("1) Lägg till produkt");
                Console.WriteLine("2) Lista Produkter");
                Console.WriteLine("3) Antal Produkter");
                Console.WriteLine("4) Totalt värde");
                Console.WriteLine("5) Ändra global rabatt");
                Console.WriteLine("6) Avsluta");

                int choice = int.Parse(Console.ReadLine());
                switch (choice)
                {
                    case 1:
                        AddProductMenu(inventory);
                        break;
                    case 2:
                        ListProducts(inventory);
                        break;
                    case 3:
                        Console.WriteLine("Du valde tre");
                        break;
                    case 4:
                        Console.WriteLine("The total value of your inventory is {CalculateDoubleValue}(inventory); ");
                        break;
                    case 5:
                        ChangeDiscount(inventory);
                        Console.WriteLine("discount was now added to product");
                        break;
                    case 6:
                    default:
                        Console.WriteLine("du valde sex");
                        running = false;
                        break;
                }
            }
        }

        static void AddProductMenu(List<Product> inventory)
        {
            Console.WriteLine("1) Book");
            Console.WriteLine("2) Electronics");
            Console.WriteLine("3) Clothing");

            int choice = int.Parse(Console.ReadLine());
            switch (choice)
            {
                case 1:
                    Book b = new Book();
                    FillCommonFields(b);
                    Console.Write("Author: ");
                    b.Author = Console.ReadLine();
                    inventory.Add(b);
                    break;
                case 2:
                    Electronics e = new Electronics();
                    FillCommonFields(e);
                    Console.Write("Warranty (years): ");
                    e.WarrantyYears = int.Parse(Console.ReadLine());
                    inventory.Add(e);
                    break;
                case 3:
                    Clothing c = new Clothing();
                    FillCommonFields(c);
                    Console.Write("Size: ");
                    c.Size = Console.ReadLine();
                    inventory.Add(c);
                    break;
            }
        }

        static void FillCommonFields(Product p)
        {
            Console.Write("Name: ");
            p.Name = Console.ReadLine();
            Console.Write("Brand: ");
            p.Brand = Console.ReadLine();
            Console.Write("Write Price: ");
            p.Price = double.Parse(Console.ReadLine());
        }

        static void ListProducts(List<Product> products)
        {
            foreach (Product p in products)
            {
                Console.WriteLine(p.ProductInformation());
            }
        }
    }

    class Book : Product
    {
        public string Author { get; set; }

        public override string ProductInformation()
        {
            return $"The book {Name} was written by {Author} and published by {Brand}. Price is {Price}";
        }
        
        static double CalculateDoubleValue (List<Product> products)
        {
            double sum = 0;
            foreach (Product p in products)
            {
                sum += p.Price;

            }
            return sum;

        }
        public double Discount()
        {
            double discountFactor;
            return Price = discountFactor = percent / 100;
        }

        static void ChangeDiscount()
        {
            Console.Write("New discount in % ");
            double percent = double.Parse(Console.ReadLine());
        }
    }
}
