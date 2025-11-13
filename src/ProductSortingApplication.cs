using ProductSortingApp.Models;
using ProductSortingApp.Services;

namespace ProductSortingApp
{
    
    /// Main application class that handles the product sorting functionality
    public class ProductSortingApplication
    {
        private readonly CsvReaderService _CsvReaderService;
        private readonly ProductSortingService _sortingService;
        private readonly DisplayService _displayService;
        private List<Product> _products;

        
        /// Constructor that initializes the application services
        public ProductSortingApplication()
        {
            _CsvReaderService = new CsvReaderService();
            _sortingService = new ProductSortingService();
            _displayService = new DisplayService();
            _products = new List<Product>();
        }

        
        /// Main application entry point that starts the application flow
        public void Run()
        {
            try
            {
                _displayService.DisplayWelcomeMessage();
                
                if (LoadProductData())
                {
                    ShowMainMenu();
                }
            }
            catch (Exception ex)
            {
                _displayService.DisplayError($"An unexpected error occurred: {ex.Message}");
                _displayService.WaitForUserInput();
            }
        }

        
        /// Loads product data from CSV file
        /// <returns>True if data was loaded successfully, false otherwise</returns>
        private bool LoadProductData()
        {
            try
            {
                var csvFilePath = GetCsvFilePath();
                
                if (string.IsNullOrEmpty(csvFilePath))
                {
                    _displayService.DisplayError("No CSV file was selected or file does not exist.");
                    return false;
                }

                _products = _CsvReaderService.ReadProductsFromCsv(csvFilePath);
                _displayService.DisplaySuccess($"Successfully loaded {_products.Count} products from CSV file.");
                
                return true;
            }
            catch (FileNotFoundException ex)
            {
                _displayService.DisplayError($"File not found: {ex.Message}");
                return false;
            }
            catch (InvalidDataException ex)
            {
                _displayService.DisplayError($"Invalid CSV format: {ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                _displayService.DisplayError($"Error loading CSV file: {ex.Message}");
                return false;
            }
        }

        
        /// Gets the CSV file path from user input or uses a default file
        /// <returns>The path to the CSV file</returns>
        private string GetCsvFilePath()
        {
            while (true)
            {
                Console.WriteLine("Please specify the CSV file to load:");
                Console.WriteLine("1. Use ProductList.csv (default)");
                Console.WriteLine("2. Use ProductList_2.csv");
                Console.WriteLine("3. Enter custom file path");
                Console.Write("Enter your choice (1-3): ");

                var choice = Console.ReadLine()?.Trim();

                var filePath = choice switch
                {
                    "1" or "" => "data/ProductList.csv",
                    "2" => "data/ProductList_2.csv", 
                    "3" => GetCustomFilePath(),
                    _ => null
                };

                if (filePath != null)
                {
                    return filePath;
                }

                _displayService.DisplayError("Invalid choice. Please enter 1, 2, or 3.");
            }
        }

        
        /// Gets a custom file path from user input and validates it's a CSV file
        /// <returns>The custom file path entered by the user, or null if user wants to go back</returns>
        private string? GetCustomFilePath()
        {
            while (true)
            {
                Console.Write("Enter the path to your CSV file (or 'back' to return to menu): ");
                var filePath = Console.ReadLine()?.Trim() ?? string.Empty;

                if (filePath.Equals("back", StringComparison.OrdinalIgnoreCase))
                {
                    return null;
                }

                if (string.IsNullOrEmpty(filePath))
                {
                    _displayService.DisplayError("File path cannot be empty.");
                    continue;
                }

                if (!filePath.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
                {
                    _displayService.DisplayError("Invalid file type. Please provide a CSV file (.csv)");
                    continue;
                }

                return filePath;
            }
        }

        
        /// Displays the main menu and handles user choices
        private void ShowMainMenu()
        {
            bool continueRunning = true;

            while (continueRunning)
            {
                try
                {
                    _displayService.DisplayMenu();
                    var userChoice = Console.ReadLine()?.Trim();

                    switch (userChoice)
                    {
                        case "1":
                            SortByPrice();
                            break;
                        case "2":
                            SortByQuantity();
                            break;
                        case "3":
                            SortByProductName();
                            break;
                        case "4":
                            GroupByProductName();
                            break;
                        case "5":
                            if (LoadProductData())
                            {
                                _displayService.WaitForUserInput();
                            }
                            break;
                        case "6":
                            continueRunning = false;
                            Console.WriteLine("\nThank you for using the Product Sorting Application!");
                            break;
                        default:
                            _displayService.DisplayError("Invalid choice. Please enter a number between 1 and 6.");
                            break;
                    }

                    if (continueRunning && userChoice != "5" && userChoice != "6")
                    {
                        _displayService.WaitForUserInput();
                    }
                }
                catch (Exception ex)
                {
                    _displayService.DisplayError($"An error occurred while processing your request: {ex.Message}");
                    _displayService.WaitForUserInput();
                }
            }
        }

        
        /// Sorts products by price and displays the results
        private void SortByPrice()
        {
            try
            {
                var sortedProducts = _sortingService.SortByPrice(_products);
                _displayService.DisplayProducts(sortedProducts, "Products Sorted by Price (Ascending)");
            }
            catch (Exception ex)
            {
                _displayService.DisplayError($"Error sorting by price: {ex.Message}");
            }
        }

        
        /// Sorts products by quantity and displays the results
        private void SortByQuantity()
        {
            try
            {
                var sortedProducts = _sortingService.SortByQuantity(_products);
                _displayService.DisplayProducts(sortedProducts, "Products Sorted by Quantity (Ascending)");
            }
            catch (Exception ex)
            {
                _displayService.DisplayError($"Error sorting by quantity: {ex.Message}");
            }
        }

        
        /// Sorts products alphabetically by product name and displays the results
        private void SortByProductName()
        {
            try
            {
                var sortedProducts = _sortingService.SortByProductName(_products);
                _displayService.DisplayProducts(sortedProducts, "Products Sorted Alphabetically by Name (Ascending)");
            }
            catch (Exception ex)
            {
                _displayService.DisplayError($"Error sorting by product name: {ex.Message}");
            }
        }

        
        /// Groups products by product name, sorts each group by price, and displays the results
        private void GroupByProductName()
        {
            try
            {
                var groupedProducts = _sortingService.GroupByBaseProductNameAndSortByPrice(_products);
                _displayService.DisplayGroupedProducts(groupedProducts, "Products Grouped by Name and Sorted by Price (Ascending)");
            }
            catch (Exception ex)
            {
                _displayService.DisplayError($"Error grouping by product name: {ex.Message}");
            }
        }
    }
}