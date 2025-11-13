using Microsoft.VisualStudio.TestTools.UnitTesting;
using ProductSortingApp.Services;
using ProductSortingApp.Models;

namespace ProductSortingApp.Tests.Services
{
    /// <summary>
    /// Unit tests for the ProductSortingService class
    /// </summary>
    [TestClass]
    public class ProductSortingServiceTests
    {
        private ProductSortingService _sortingService;
        private List<Product> _testProducts;

        [TestInitialize]
        public void TestInitialize()
        {
            _sortingService = new ProductSortingService();
            _testProducts = new List<Product>
            {
                new Product("Zebra Product", 30.00m, 50),
                new Product("Alpha Product", 10.00m, 100),
                new Product("Beta Product", 20.00m, 75),
                new Product("Widget A", 15.00m, 60),
                new Product("Widget B", 25.00m, 40),
                new Product("Gadget X", 35.00m, 30)
            };
        }

        [TestMethod]
        public void SortByPrice_ValidProducts_ShouldSortAscendingByPrice()
        {
            // Act
            var result = _sortingService.SortByPrice(_testProducts);

            // Assert
            Assert.AreEqual(6, result.Count);
            Assert.AreEqual(10.00m, result[0].Price);
            Assert.AreEqual(15.00m, result[1].Price);
            Assert.AreEqual(20.00m, result[2].Price);
            Assert.AreEqual(25.00m, result[3].Price);
            Assert.AreEqual(30.00m, result[4].Price);
            Assert.AreEqual(35.00m, result[5].Price);
        }

        [TestMethod]
        public void SortByPrice_EmptyList_ShouldReturnEmptyList()
        {
            // Act
            var result = _sortingService.SortByPrice(new List<Product>());

            // Assert
            Assert.AreEqual(0, result.Count);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void SortByPrice_NullList_ShouldThrowArgumentNullException()
        {
            // Act
            _sortingService.SortByPrice(null);
        }

        [TestMethod]
        public void SortByQuantity_ValidProducts_ShouldSortAscendingByQuantity()
        {
            // Act
            var result = _sortingService.SortByQuantity(_testProducts);

            // Assert
            Assert.AreEqual(6, result.Count);
            Assert.AreEqual(30, result[0].Quantity);
            Assert.AreEqual(40, result[1].Quantity);
            Assert.AreEqual(50, result[2].Quantity);
            Assert.AreEqual(60, result[3].Quantity);
            Assert.AreEqual(75, result[4].Quantity);
            Assert.AreEqual(100, result[5].Quantity);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void SortByQuantity_NullList_ShouldThrowArgumentNullException()
        {
            // Act
            _sortingService.SortByQuantity(null);
        }

        [TestMethod]
        public void SortByProductName_ValidProducts_ShouldSortAlphabetically()
        {
            // Act
            var result = _sortingService.SortByProductName(_testProducts);

            // Assert
            Assert.AreEqual(6, result.Count);
            Assert.AreEqual("Alpha Product", result[0].ProductName);
            Assert.AreEqual("Beta Product", result[1].ProductName);
            Assert.AreEqual("Gadget X", result[2].ProductName);
            Assert.AreEqual("Widget A", result[3].ProductName);
            Assert.AreEqual("Widget B", result[4].ProductName);
            Assert.AreEqual("Zebra Product", result[5].ProductName);
        }

        [TestMethod]
        public void SortByProductName_CaseInsensitive_ShouldSortCorrectly()
        {
            // Arrange
            var products = new List<Product>
            {
                new Product("zebra", 10.00m, 50),
                new Product("Alpha", 20.00m, 60),
                new Product("BETA", 30.00m, 70)
            };

            // Act
            var result = _sortingService.SortByProductName(products);

            // Assert
            Assert.AreEqual("Alpha", result[0].ProductName);
            Assert.AreEqual("BETA", result[1].ProductName);
            Assert.AreEqual("zebra", result[2].ProductName);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void SortByProductName_NullList_ShouldThrowArgumentNullException()
        {
            // Act
            _sortingService.SortByProductName(null);
        }

        [TestMethod]
        public void GroupByProductNameAndSortByPrice_ValidProducts_ShouldGroupAndSort()
        {
            // Act
            var result = _sortingService.GroupByProductNameAndSortByPrice(_testProducts);

            // Assert
            Assert.AreEqual(6, result.Count); // Each product has a unique name
            Assert.IsTrue(result.ContainsKey("Widget A"));
            Assert.IsTrue(result.ContainsKey("Widget B"));
        }

        [TestMethod]
        public void GroupByProductNameAndSortByPrice_SameProductNames_ShouldGroupCorrectly()
        {
            // Arrange
            var products = new List<Product>
            {
                new Product("Widget", 25.00m, 40),
                new Product("Widget", 15.00m, 60),
                new Product("Gadget", 35.00m, 30),
                new Product("Widget", 20.00m, 50)
            };

            // Act
            var result = _sortingService.GroupByProductNameAndSortByPrice(products);

            // Assert
            Assert.AreEqual(2, result.Count); // Widget and Gadget groups
            Assert.AreEqual(3, result["Widget"].Count); // 3 widgets
            Assert.AreEqual(1, result["Gadget"].Count); // 1 gadget
            
            // Check that widgets are sorted by price within the group
            Assert.AreEqual(15.00m, result["Widget"][0].Price);
            Assert.AreEqual(20.00m, result["Widget"][1].Price);
            Assert.AreEqual(25.00m, result["Widget"][2].Price);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void GroupByProductNameAndSortByPrice_NullList_ShouldThrowArgumentNullException()
        {
            // Act
            _sortingService.GroupByProductNameAndSortByPrice(null);
        }

        [TestMethod]
        public void GetBaseProductName_ValidName_ShouldReturnBaseName()
        {
            // Act & Assert
            Assert.AreEqual("Widget", _sortingService.GetBaseProductName("Widget A"));
            Assert.AreEqual("Gadget", _sortingService.GetBaseProductName("Gadget B"));
            Assert.AreEqual("SingleName", _sortingService.GetBaseProductName("SingleName"));
        }

        [TestMethod]
        public void GetBaseProductName_EmptyOrNull_ShouldReturnEmpty()
        {
            // Act & Assert
            Assert.AreEqual(string.Empty, _sortingService.GetBaseProductName(""));
            Assert.AreEqual(string.Empty, _sortingService.GetBaseProductName(null));
        }

        [TestMethod]
        public void GroupByBaseProductNameAndSortByPrice_SimilarProducts_ShouldGroupByBaseName()
        {
            // Arrange
            var products = new List<Product>
            {
                new Product("Widget A", 25.00m, 40),
                new Product("Widget B", 15.00m, 60),
                new Product("Gadget X", 35.00m, 30),
                new Product("Widget C", 20.00m, 50)
            };

            // Act
            var result = _sortingService.GroupByBaseProductNameAndSortByPrice(products);

            // Assert
            Assert.AreEqual(2, result.Count); // Widget and Gadget groups
            Assert.AreEqual(3, result["Widget"].Count); // 3 widgets (A, B, C)
            Assert.AreEqual(1, result["Gadget"].Count); // 1 gadget (X)
            
            // Check that widgets are sorted by price within the group
            Assert.AreEqual(15.00m, result["Widget"][0].Price); // Widget B
            Assert.AreEqual(20.00m, result["Widget"][1].Price); // Widget C
            Assert.AreEqual(25.00m, result["Widget"][2].Price); // Widget A
        }
    }
}