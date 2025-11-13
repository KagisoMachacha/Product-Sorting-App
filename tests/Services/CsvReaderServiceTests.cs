using Microsoft.VisualStudio.TestTools.UnitTesting;
using ProductSortingApp.Services;
using ProductSortingApp.Models;

namespace ProductSortingApp.Tests.Services
{
    
    /// Unit tests for the CsvReaderService class
    [TestClass]
    public class CsvReaderServiceTests
    {
        private CsvReaderService _CsvReaderService;
        private string _testFilePath;

        [TestInitialize]
        public void TestInitialize()
        {
            _CsvReaderService = new CsvReaderService();
            _testFilePath = Path.GetTempFileName();
        }

        [TestCleanup]
        public void TestCleanup()
        {
            if (File.Exists(_testFilePath))
            {
                File.Delete(_testFilePath);
            }
        }

        [TestMethod]
        public void ReadProductsFromCsv_ValidFile_ShouldReturnProducts()
        {
            // Arrange
            var csvContent = "Product Name,Price (ZAR),Quantity\nWidget A,10.99,100\nGadget B,24.95,50";
            File.WriteAllText(_testFilePath, csvContent);

            // Act
            var products = _CsvReaderService.ReadProductsFromCsv(_testFilePath);

            // Assert
            Assert.AreEqual(2, products.Count);
            Assert.AreEqual("Widget A", products[0].ProductName);
            Assert.AreEqual(10.99m, products[0].Price);
            Assert.AreEqual(100, products[0].Quantity);
            Assert.AreEqual("Gadget B", products[1].ProductName);
            Assert.AreEqual(24.95m, products[1].Price);
            Assert.AreEqual(50, products[1].Quantity);
        }

        [TestMethod]
        public void ReadProductsFromCsv_ValidFileWithCategory_ShouldReturnProducts()
        {
            // Arrange
            var csvContent = "Product Name,Category,Price (ZAR),Quantity\nWidget,A,10.99,100\nGadget,B,24.95,50";
            File.WriteAllText(_testFilePath, csvContent);

            // Act
            var products = _CsvReaderService.ReadProductsFromCsv(_testFilePath);

            // Assert
            Assert.AreEqual(2, products.Count);
            Assert.AreEqual("Widget", products[0].ProductName);
            Assert.AreEqual(10.99m, products[0].Price);
            Assert.AreEqual(100, products[0].Quantity);
        }

        [TestMethod]
        [ExpectedException(typeof(FileNotFoundException))]
        public void ReadProductsFromCsv_NonExistentFile_ShouldThrowFileNotFoundException()
        {
            // Act
            _CsvReaderService.ReadProductsFromCsv("nonexistent.csv");
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidDataException))]
        public void ReadProductsFromCsv_EmptyFile_ShouldThrowInvalidDataException()
        {
            // Arrange
            File.WriteAllText(_testFilePath, string.Empty);

            // Act
            _CsvReaderService.ReadProductsFromCsv(_testFilePath);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidDataException))]
        public void ReadProductsFromCsv_InvalidHeader_ShouldThrowInvalidDataException()
        {
            // Arrange
            var csvContent = "Invalid,Headers\nWidget A,10.99,100";
            File.WriteAllText(_testFilePath, csvContent);

            // Act
            _CsvReaderService.ReadProductsFromCsv(_testFilePath);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidDataException))]
        public void ReadProductsFromCsv_InvalidPriceFormat_ShouldThrowInvalidDataException()
        {
            // Arrange
            var csvContent = "Product Name,Price (ZAR),Quantity\nWidget A,invalid_price,100";
            File.WriteAllText(_testFilePath, csvContent);

            // Act
            _CsvReaderService.ReadProductsFromCsv(_testFilePath);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidDataException))]
        public void ReadProductsFromCsv_InvalidQuantityFormat_ShouldThrowInvalidDataException()
        {
            // Arrange
            var csvContent = "Product Name,Price (ZAR),Quantity\nWidget A,10.99,invalid_quantity";
            File.WriteAllText(_testFilePath, csvContent);

            // Act
            _CsvReaderService.ReadProductsFromCsv(_testFilePath);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidDataException))]
        public void ReadProductsFromCsv_NegativePrice_ShouldThrowInvalidDataException()
        {
            // Arrange
            var csvContent = "Product Name,Price (ZAR),Quantity\nWidget A,-10.99,100";
            File.WriteAllText(_testFilePath, csvContent);

            // Act
            _CsvReaderService.ReadProductsFromCsv(_testFilePath);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidDataException))]
        public void ReadProductsFromCsv_NegativeQuantity_ShouldThrowInvalidDataException()
        {
            // Arrange
            var csvContent = "Product Name,Price (ZAR),Quantity\nWidget A,10.99,-100";
            File.WriteAllText(_testFilePath, csvContent);

            // Act
            _CsvReaderService.ReadProductsFromCsv(_testFilePath);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidDataException))]
        public void ReadProductsFromCsv_EmptyProductName_ShouldThrowInvalidDataException()
        {
            // Arrange
            var csvContent = "Product Name,Price (ZAR),Quantity\n,10.99,100";
            File.WriteAllText(_testFilePath, csvContent);

            // Act
            _CsvReaderService.ReadProductsFromCsv(_testFilePath);
        }

        [TestMethod]
        public void ReadProductsFromCsv_SkipsEmptyLines_ShouldReturnValidProducts()
        {
            // Arrange
            var csvContent = "Product Name,Price (ZAR),Quantity\n\nWidget A,10.99,100\n\nGadget B,24.95,50\n";
            File.WriteAllText(_testFilePath, csvContent);

            // Act
            var products = _CsvReaderService.ReadProductsFromCsv(_testFilePath);

            // Assert
            Assert.AreEqual(2, products.Count);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidDataException))]
        public void ReadProductsFromCsv_InsufficientColumns_ShouldThrowInvalidDataException()
        {
            // Arrange
            var csvContent = "Product Name,Price (ZAR),Quantity\nWidget A,10.99";
            File.WriteAllText(_testFilePath, csvContent);

            // Act
            _CsvReaderService.ReadProductsFromCsv(_testFilePath);
        }
    }
}