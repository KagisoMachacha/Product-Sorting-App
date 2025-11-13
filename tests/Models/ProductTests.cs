using Microsoft.VisualStudio.TestTools.UnitTesting;
using ProductSortingApp.Models;

namespace ProductSortingApp.Tests.Models
{
    
    /// Unit tests for the Product model class
    [TestClass]
    public class ProductTests
    {
        [TestMethod]
        public void Constructor_WithValidParameters_ShouldCreateProduct()
        {
            // Arrange
            var productName = "Test Widget";
            var price = 15.99m;
            var quantity = 100;

            // Act
            var product = new Product(productName, price, quantity);

            // Assert
            Assert.AreEqual(productName, product.ProductName);
            Assert.AreEqual(price, product.Price);
            Assert.AreEqual(quantity, product.Quantity);
        }

        [TestMethod]
        public void ToString_ShouldReturnFormattedString()
        {
            // Arrange
            var product = new Product("Test Product", 25.50m, 75);

            // Act
            var result = product.ToString();

            // Assert
            Assert.IsTrue(result.Contains("Test Product"));
            Assert.IsTrue(result.Contains("75")); // Quantity
        }
    }
}