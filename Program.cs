// Question(1) + Question(3) : Main program

using System;
using System.Collections.Generic;

namespace DelegatesAssignment
{
    internal class Program
    {
        static void Main()
        {
            List<Product> catalog = new()
            {
                new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 1200, Stock = 10 },
                new Product { Id = 2, Name = "Phone", Category = "Electronics", Price = 800, Stock = 25 },
                new Product { Id = 3, Name = "T-Shirt", Category = "Clothing", Price = 30, Stock = 100 },
                new Product { Id = 4, Name = "Jeans", Category = "Clothing", Price = 60, Stock = 50 },
                new Product { Id = 5, Name = "Chocolate", Category = "Food", Price = 5, Stock = 200 },
                new Product { Id = 6, Name = "Coffee Beans", Category = "Food", Price = 15, Stock = 80 },
                new Product { Id = 7, Name = "C# Book", Category = "Books", Price = 45, Stock = 30 },
                new Product { Id = 8, Name = "Novel", Category = "Books", Price = 20, Stock = 60 },
                new Product { Id = 9, Name = "Headphones", Category = "Electronics", Price = 150, Stock = 40 },
                new Product { Id = 10, Name = "Jacket", Category = "Clothing", Price = 120, Stock = 15 }
            };

            #region Question(1)
            // Task 01: Call SearchProducts four times with different lambda expressions:
            // 1) All Electronics  2) Cheaper than $50  3) In stock  4) Clothing under $100

            // Action<Product>: used to print each product (no return value)
            Action<Product> printWithStock = p => Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");

            Console.WriteLine("--- Electronics ---");
            ProductSearch.SearchProducts(catalog, p => p.Category == "Electronics").ForEach(printWithStock);

            Console.WriteLine("\n--- Under $50 ---");
            ProductSearch.SearchProducts(catalog, p => p.Price < 50).ForEach(printWithStock);

            Console.WriteLine("\n--- In Stock ---");
            ProductSearch.SearchProducts(catalog, p => p.Stock > 0).ForEach(printWithStock);

            Console.WriteLine("\n--- Clothing Under $100 ---");
            ProductSearch.SearchProducts(catalog, p => p.Category == "Clothing" && p.Price < 100).ForEach(printWithStock);
            #endregion

            #region Question(3)
            // Task 03: Custom Report Generator

            // Scenario 1: Short Report -> Name - $Price   (Action<Product>)
            Console.WriteLine("\n--- Short Report ---");
            ReportGenerator.PrintReport(catalog, p => Console.WriteLine($"{p.Name} - ${p.Price}"));

            // Scenario 2: Detailed Report -> [Category] Name | Price: $X | Stock: Y   (Action<Product>)
            Console.WriteLine("\n--- Detailed Report ---");
            ReportGenerator.PrintReport(catalog, p =>
                Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));

            // Scenario 3: Summary List -> Name ($Price)   (Func<Product, string>)
            Console.WriteLine("\n--- Summary List ---");
            ReportGenerator.TransformProducts(catalog, p => $"{p.Name} (${p.Price})")
                           .ForEach(line => Console.WriteLine(line));

            // Scenario 4: Price Labels -> Name: Label   (Func<Product, string>)
            Console.WriteLine("\n--- Price Labels ---");
            ReportGenerator.TransformProducts(catalog, p => $"{p.Name}: {(p.Price > 100 ? "Expensive!" : "Affordable")}")
                           .ForEach(line => Console.WriteLine(line));

            // Scenario 5: Low-Stock Alert, Stock < 20   (Predicate<Product>)
            Console.WriteLine("\n--- Low-Stock Alert ---");
            ReportGenerator.FilterProducts(catalog, p => p.Stock < 20)
                           .ForEach(p => Console.WriteLine($"[LOW STOCK] {p.Name}: only {p.Stock} left!"));
            #endregion
        }
    }
}
