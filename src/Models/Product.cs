using System.Globalization;

namespace ProductSortingApp.Models
{
    /// Represents a product with name, price, and quantity information
    public class Product
    {
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        
        /// Constructor for Product with all properties
        /// <param name="productName">The name of the product</param>
        /// <param name="price">The price in ZAR</param>
        /// <param name="quantity">The quantity available</param>
        public Product(string productName, decimal price, int quantity)
        {
            ProductName = productName;
            Price = price;
            Quantity = quantity;
        }
        
        /// Returns a formatted string representation of the product
        /// <returns>String containing product information</returns>
        public override string ToString()
        {
            return $"{ProductName,-25} | {Price.ToString("C", new CultureInfo("en-ZA")),10} | Qty: {Quantity,6}";
        }
    }
}