using ProductSortingApp.Models;
using System.Globalization;

namespace ProductSortingApp.Services
{
    /// Service class responsible for reading and parsing CSV files containing product data
    public class CsvReaderService
    {
        
        /// Reads product data from a CSV file
        /// <param name="filePath">The path to the CSV file</param>
        /// <returns>List of Product objects parsed from the CSV file</returns>
        /// <exception cref="FileNotFoundException">Thrown when the CSV file is not found</exception>
        /// <exception cref="InvalidDataException">Thrown when the CSV format is invalid</exception>
        public List<Product> ReadProductsFromCsv(string filePath)
        {
            // Validate file existence
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"CSV file not found at path: {filePath}");
            }

            var products = new List<Product>();
            var lines = File.ReadAllLines(filePath);

            // Validate file has content
            if (lines.Length == 0)
            {
                throw new InvalidDataException("CSV file is empty");
            }

            // Skip header row and process data rows
            bool isFirstRow = true;
            for (int i = 0; i < lines.Length; i++)
            {
                var line = lines[i].Trim();
                
                // Skip empty lines
                if (string.IsNullOrEmpty(line))
                    continue;

                // Skip header row
                if (isFirstRow)
                {
                    isFirstRow = false;
                    ValidateHeader(line);
                    continue;
                }

                try
                {
                    var product = ParseProductFromCsvLine(line, i + 1);
                    products.Add(product);
                }
                catch (Exception ex)
                {
                    throw new InvalidDataException($"Error parsing line {i + 1}: {ex.Message}");
                }
            }

            if (products.Count == 0)
            {
                throw new InvalidDataException("No valid product data found in CSV file");
            }

            return products;
        }

        
        /// Validates the CSV header to ensure it contains required columns
        /// <param name="headerLine">The header line from the CSV file</param>
        /// <exception cref="InvalidDataException">Thrown when header format is invalid</exception>
        private void ValidateHeader(string headerLine)
        {
            var columns = headerLine.Split(',');
            
            if (columns.Length < 3)
            {
                throw new InvalidDataException("CSV file must contain at least 3 columns: Product Name, Price, Quantity");
            }

            // Check for required columns (case-insensitive)
            var headers = columns.Select(h => h.Trim().ToLower()).ToList();
            
            bool hasProductName = headers.Any(h => h.Contains("product") && h.Contains("name"));
            bool hasPrice = headers.Any(h => h.Contains("price"));
            bool hasQuantity = headers.Any(h => h.Contains("quantity"));

            if (!hasProductName || !hasPrice || !hasQuantity)
            {
                throw new InvalidDataException("CSV file must contain columns for Product Name, Price, and Quantity");
            }
        }

        /// Parses a single CSV line into a Product object
        /// <param name="line">The CSV line to parse</param>
        /// <param name="lineNumber">The line number for error reporting</param>
        /// <returns>Product object parsed from the CSV line</returns>
        /// <exception cref="InvalidDataException">Thrown when line format is invalid</exception>
        private Product ParseProductFromCsvLine(string line, int lineNumber)
        {
            var columns = line.Split(',');

            if (columns.Length < 3)
            {
                throw new InvalidDataException($"Line {lineNumber} does not have enough columns");
            }

            try
            {
                var productName = columns[0].Trim();
                
                // Handle the case where there might be a category column (ProductList_2.csv)
                var priceIndex = columns.Length == 4 ? 2 : 1; // If 4 columns, price is at index 2, otherwise at index 1
                var quantityIndex = columns.Length == 4 ? 3 : 2; // If 4 columns, quantity is at index 3, otherwise at index 2

                var priceText = columns[priceIndex].Trim();
                var quantityText = columns[quantityIndex].Trim();

                // Validate product name
                if (string.IsNullOrEmpty(productName))
                {
                    throw new InvalidDataException($"Product name cannot be empty on line {lineNumber}");
                }

                // Parse price
                if (!decimal.TryParse(priceText, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal price))
                {
                    throw new InvalidDataException($"Invalid price format '{priceText}' on line {lineNumber}");
                }

                if (price < 0)
                {
                    throw new InvalidDataException($"Price cannot be negative on line {lineNumber}");
                }

                // Parse quantity
                if (!int.TryParse(quantityText, out int quantity))
                {
                    throw new InvalidDataException($"Invalid quantity format '{quantityText}' on line {lineNumber}");
                }

                if (quantity < 0)
                {
                    throw new InvalidDataException($"Quantity cannot be negative on line {lineNumber}");
                }

                return new Product(productName, price, quantity);
            }
            catch (Exception ex) when (!(ex is InvalidDataException))
            {
                throw new InvalidDataException($"Unexpected error parsing line {lineNumber}: {ex.Message}");
            }
        }
    }
}