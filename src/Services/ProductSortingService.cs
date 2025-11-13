using ProductSortingApp.Models;

namespace ProductSortingApp.Services
{
    
    /// Service class responsible for sorting product data based on different criteria
    public class ProductSortingService
    {
        
        /// Sorts products by price in ascending order
        /// <param name="products">List of products to sort</param>
        /// <returns>Products sorted by price (ascending)</returns>
        public List<Product> SortByPrice(List<Product> products)
        {
            if (products == null)
                throw new ArgumentNullException(nameof(products));

            return products.OrderBy(p => p.Price).ToList();
        }

        
        /// Sorts products by quantity in ascending order
        /// <param name="products">List of products to sort</param>
        /// <returns>Products sorted by quantity (ascending)</returns>
        public List<Product> SortByQuantity(List<Product> products)
        {
            if (products == null)
                throw new ArgumentNullException(nameof(products));

            return products.OrderBy(p => p.Quantity).ToList();
        }

        
        /// Sorts products alphabetically by product name in ascending order
        /// <param name="products">List of products to sort</param>
        /// <returns>Products sorted alphabetically by name (ascending)</returns>
        public List<Product> SortByProductName(List<Product> products)
        {
            if (products == null)
                throw new ArgumentNullException(nameof(products));

            return products.OrderBy(p => p.ProductName, StringComparer.OrdinalIgnoreCase).ToList();
        }

        
        /// Groups products by product name and sorts each group by price in ascending order
        /// <param name="products">List of products to group and sort</param>
        /// <returns>Dictionary where keys are product names and values are lists of products sorted by price</returns>
        public Dictionary<string, List<Product>> GroupByProductNameAndSortByPrice(List<Product> products)
        {
            if (products == null)
                throw new ArgumentNullException(nameof(products));

            return products
                .GroupBy(p => p.ProductName, StringComparer.OrdinalIgnoreCase)
                .OrderBy(g => g.Key) // Sort groups by product name
                .ToDictionary(
                    g => g.Key,
                    g => g.OrderBy(p => p.Price).ToList() // Sort products within each group by price
                );
        }

        /// Gets the base product name by removing common suffixes/variations
        /// This helps group similar products together (e.g., "Widget A", "Widget B" -> "Widget")
        /// <param name="productName">The full product name</param>
        /// <returns>The base product name</returns>
        public string GetBaseProductName(string productName)
        {
            if (string.IsNullOrEmpty(productName))
                return string.Empty;

            // Split by space and take the first part as the base name
            var parts = productName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return parts.Length > 0 ? parts[0] : productName;
        }

        
        /// Groups products by base product name (e.g., all "Widget" variants together)
        /// and sorts each group by price in ascending order
        /// <param name="products">List of products to group and sort</param>
        /// <returns>Dictionary where keys are base product names and values are lists of products sorted by price</returns>
        public Dictionary<string, List<Product>> GroupByBaseProductNameAndSortByPrice(List<Product> products)
        {
            if (products == null)
                throw new ArgumentNullException(nameof(products));

            return products
                .GroupBy(p => GetBaseProductName(p.ProductName), StringComparer.OrdinalIgnoreCase)
                .OrderBy(g => g.Key) // Sort groups by base product name
                .ToDictionary(
                    g => g.Key,
                    g => g.OrderBy(p => p.Price).ToList() // Sort products within each group by price
                );
        }
    }
}