using ProductSortingApp.Models;

namespace ProductSortingApp.Services
{

    /// Service class responsible for displaying product data in the console
    public class DisplayService
    {
        
        /// Displays a list of products in a formatted table
        /// <param name="products">List of products to display</param>
        /// <param name="title">Title to display above the table</param>
        public void DisplayProducts(List<Product> products, string title)
        {
            if (products == null || products.Count == 0)
            {
                Console.WriteLine("\nNo products to display.");
                return;
            }

            Console.WriteLine($"\n{title}");
            Console.WriteLine(new string('=', title.Length));
            Console.WriteLine();

            // Display header
            Console.WriteLine($"{"Product Name",-25} | {"Price (ZAR)",10} | {"Quantity",8}");
            Console.WriteLine(new string('-', 50));

            // Display products
            foreach (var product in products)
            {
                Console.WriteLine(product.ToString());
            }

            Console.WriteLine();
            Console.WriteLine($"Total products displayed: {products.Count}");
        }

        
        /// Displays grouped products in a formatted manner
        /// <param name="groupedProducts">Dictionary of grouped products</param>
        /// <param name="title">Title to display above the groups</param>
        public void DisplayGroupedProducts(Dictionary<string, List<Product>> groupedProducts, string title)
        {
            if (groupedProducts == null || groupedProducts.Count == 0)
            {
                Console.WriteLine("\nNo products to display.");
                return;
            }

            Console.WriteLine($"\n{title}");
            Console.WriteLine(new string('=', title.Length));

            int totalProducts = 0;

            foreach (var group in groupedProducts)
            {
                Console.WriteLine($"\nProduct Group: {group.Key}");
                Console.WriteLine(new string('-', $"Product Group: {group.Key}".Length));

                if (group.Value.Count > 0)
                {
                    // Display header for each group
                    Console.WriteLine($"{"Product Name",-25} | {"Price (ZAR)",10} | {"Quantity",8}");
                    Console.WriteLine(new string('-', 50));

                    foreach (var product in group.Value)
                    {
                        Console.WriteLine(product.ToString());
                    }

                    Console.WriteLine($"Products in this group: {group.Value.Count}");
                    totalProducts += group.Value.Count;
                }
                else
                {
                    Console.WriteLine("No products in this group.");
                }
            }

            Console.WriteLine($"\nTotal groups: {groupedProducts.Count}");
            Console.WriteLine($"Total products: {totalProducts}");
        }

        
        /// Displays the main menu options
        public void DisplayMenu()
        {
            Console.WriteLine("\n" + new string('-', 50));
            Console.WriteLine("          PRODUCT SORTING MENU");
            Console.WriteLine(new string('-', 50));
            Console.WriteLine("Please choose a sorting option:");
            Console.WriteLine();
            Console.WriteLine("1. Sort by Price (ascending)");
            Console.WriteLine("2. Sort by Quantity (ascending)");
            Console.WriteLine("3. Sort alphabetically by Product Name (ascending)");
            Console.WriteLine("4. Group by Product Name and sort each group by Price (ascending)");
            Console.WriteLine("5. Load Different File");
            Console.WriteLine("6. Exit");
            Console.WriteLine();
            Console.Write("Enter your choice (1-6): ");
        }

        
        /// Displays a welcome message
        
        public void DisplayWelcomeMessage()
        {
            try
            {
                Console.Clear();
            }
            catch (IOException)
            {
            
            }
            Console.WriteLine("WELCOME TO PRODUCT SORTING APPLICATION");
            Console.WriteLine();
            Console.WriteLine("This application reads product data from a CSV file and");
            Console.WriteLine("provides various sorting options to view the data.");
            Console.WriteLine();
        }

        
        /// Displays an error message in a formatted manner
        /// <param name="message">The error message to display</param>
        public void DisplayError(string message)
        {
            Console.WriteLine();
            Console.WriteLine($"ERROR: {message}");
            Console.WriteLine();
        }

        
        /// Displays a success message
        /// <param name="message">The success message to display</param>
        public void DisplaySuccess(string message)
        {
            Console.WriteLine();
            Console.WriteLine($"{message}");
            Console.WriteLine();
        }

        
        /// Prompts the user to continue and waits for input
        public void WaitForUserInput()
        {
            Console.WriteLine("\nPress any key to continue...");
            try
            {
                Console.ReadKey();
            }
            catch (InvalidOperationException)
            {
                Console.ReadLine();
            }
        }
    }
}