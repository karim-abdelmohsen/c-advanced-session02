// Question(1) : Task 01 - Smart Product Search

using System;
using System.Collections.Generic;

namespace DelegatesAssignment
{
    public static class ProductSearch
    {
        #region Question(1)
        // Task 01: Write ONE method called SearchProducts that accepts the product list
        // and a Func<Product, bool> filter, and returns only the matching products.

        // Delegate used: Func<Product, bool>
        // Why: it takes a Product and returns true/false, so the caller can pass
        // any filter as a lambda without changing this method.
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
        #endregion
    }
}
