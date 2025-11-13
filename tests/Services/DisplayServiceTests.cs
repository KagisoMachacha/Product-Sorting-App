using Microsoft.VisualStudio.TestTools.UnitTesting;
using ProductSortingApp.Services;
using ProductSortingApp.Models;

namespace ProductSortingApp.Tests.Services
{
    /// Unit tests for the DisplayService class
    [TestClass]
    public class DisplayServiceTests
    {
        private DisplayService _displayService;
        private StringWriter _stringWriter;
        private TextWriter _originalConsoleOut;

        [TestInitialize]
        public void TestInitialize()
        {
            _displayService = new DisplayService();
            _stringWriter = new StringWriter();
            _originalConsoleOut = Console.Out;
            Console.SetOut(_stringWriter);
        }

        [TestCleanup]
        public void TestCleanup()
        {
            Console.SetOut(_originalConsoleOut);
            _stringWriter.Dispose();
        }

        [TestMethod]
        public void DisplayProducts_ValidProducts_ShouldDisplayFormattedOutput()
        {
            // Arrange
            var products = new List<Product>
            {
                new Product("Widget A", 10.99m, 100),
                new Product("Gadget B", 24.95m, 50)
            };
            var title = "Test Products";

            // Act
            _displayService.DisplayProducts(products, title);

            // Assert
            var output = _stringWriter.ToString();
            Assert.IsTrue(output.Contains(title));
            Assert.IsTrue(output.Contains("Widget A"));
            Assert.IsTrue(output.Contains("Gadget B"));
            Assert.IsTrue(output.Contains("100")); // Quantity
            Assert.IsTrue(output.Contains("50")); // Quantity
            Assert.IsTrue(output.Contains("Total products displayed: 2"));
        }

        [TestMethod]
        public void DisplayProducts_EmptyList_ShouldDisplayNoProductsMessage()
        {
            // Arrange
            var products = new List<Product>();
            var title = "Empty List";

            // Act
            _displayService.DisplayProducts(products, title);

            // Assert
            var output = _stringWriter.ToString();
            Assert.IsTrue(output.Contains("No products to display"));
        }

        [TestMethod]
        public void DisplayProducts_NullList_ShouldDisplayNoProductsMessage()
        {
            // Arrange
            var title = "Null List";

            // Act
            _displayService.DisplayProducts(null, title);

            // Assert
            var output = _stringWriter.ToString();
            Assert.IsTrue(output.Contains("No products to display"));
        }

        [TestMethod]
        public void DisplayGroupedProducts_ValidGroups_ShouldDisplayFormattedOutput()
        {
            // Arrange
            var groupedProducts = new Dictionary<string, List<Product>>
            {
                {
                    "Widget",
                    new List<Product>
                    {
                        new Product("Widget A", 10.99m, 100),
                        new Product("Widget B", 15.99m, 75)
                    }
                },
                {
                    "Gadget",
                    new List<Product>
                    {
                        new Product("Gadget X", 24.95m, 50)
                    }
                }
            };
            var title = "Test Grouped Products";

            // Act
            _displayService.DisplayGroupedProducts(groupedProducts, title);

            // Assert
            var output = _stringWriter.ToString();
            Assert.IsTrue(output.Contains(title));
            Assert.IsTrue(output.Contains("Product Group: Widget"));
            Assert.IsTrue(output.Contains("Product Group: Gadget"));
            Assert.IsTrue(output.Contains("Widget A"));
            Assert.IsTrue(output.Contains("Widget B"));
            Assert.IsTrue(output.Contains("Gadget X"));
            Assert.IsTrue(output.Contains("Total groups: 2"));
            Assert.IsTrue(output.Contains("Total products: 3"));
        }

        [TestMethod]
        public void DisplayGroupedProducts_EmptyGroups_ShouldDisplayNoProductsMessage()
        {
            // Arrange
            var groupedProducts = new Dictionary<string, List<Product>>();
            var title = "Empty Groups";

            // Act
            _displayService.DisplayGroupedProducts(groupedProducts, title);

            // Assert
            var output = _stringWriter.ToString();
            Assert.IsTrue(output.Contains("No products to display"));
        }

        [TestMethod]
        public void DisplayGroupedProducts_NullGroups_ShouldDisplayNoProductsMessage()
        {
            // Arrange
            var title = "Null Groups";

            // Act
            _displayService.DisplayGroupedProducts(null, title);

            // Assert
            var output = _stringWriter.ToString();
            Assert.IsTrue(output.Contains("No products to display"));
        }

        [TestMethod]
        public void DisplayMenu_ShouldDisplayAllMenuOptions()
        {
            // Act
            _displayService.DisplayMenu();

            // Assert
            var output = _stringWriter.ToString();
            Assert.IsTrue(output.Contains("PRODUCT SORTING MENU"));
            Assert.IsTrue(output.Contains("1. Sort by Price (ascending)"));
            Assert.IsTrue(output.Contains("2. Sort by Quantity (ascending)"));
            Assert.IsTrue(output.Contains("3. Sort alphabetically by Product Name (ascending)"));
            Assert.IsTrue(output.Contains("4. Group by Product Name and sort each group by Price (ascending)"));
            Assert.IsTrue(output.Contains("5. Load Different File"));
            Assert.IsTrue(output.Contains("6. Exit"));
            Assert.IsTrue(output.Contains("Enter your choice (1-6):"));
        }

        [TestMethod]
        public void DisplayWelcomeMessage_ShouldDisplayWelcomeText()
        {
            // Act
            _displayService.DisplayWelcomeMessage();

            // Assert
            var output = _stringWriter.ToString();
            Assert.IsTrue(output.Contains("WELCOME TO PRODUCT SORTING APPLICATION"));
            Assert.IsTrue(output.Contains("This application reads product data from a CSV file"));
        }
    }
}