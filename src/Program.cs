using ProductSortingApp;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            var app = new ProductSortingApplication();
            app.Run();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"A critical error occurred: {ex.Message}");
            Console.WriteLine("Press any key to exit...");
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