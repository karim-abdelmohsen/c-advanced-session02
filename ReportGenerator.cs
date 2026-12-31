// Question(3) : Task 03 - Custom Report Generator

using System;
using System.Collections.Generic;

namespace DelegatesAssignment
{
    public static class ReportGenerator
    { 
        #region
         //Question(3)
        // Task 03: Build one reporting engine where the caller controls the format,
        // using the built-in delegates.

        // 3.1 PrintReport
        // Delegate used: Action<Product>
        // Why: it receives a Product and returns nothing; we only need to do something (print).
        public static void PrintReport(List<Product> products, Action<Product> action)
        {
            foreach (Product product in products)
                action(product);
        }

        // 3.2 TransformProducts
        // Delegate used: Func<Product, string>
        // Why: it receives a Product and returns a new value (the text we want).
        public static List<string> TransformProducts(List<Product> products, Func<Product, string> transform)
        {
            List<string> result = new List<string>();

            foreach (Product product in products)
                result.Add(transform(product));

            return result;
        }

        // 3.3 FilterProducts
        // Delegate used: Predicate<Product>
        // Why: it is the built-in delegate for testing a condition (returns bool).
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
       #endregion
    }
}
