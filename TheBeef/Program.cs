using System.Diagnostics;
using TheBeef.Entities;
using TheBeef.Interfaces;
using TheBeef.Repositories;
using TheBeef.Services;

namespace TheBeef;

public class Program
{
    private static void RunRestaurantServiceTests(RestaurantService restaurantService, UserRepository userRepository)
    {
        try
        {
            Console.WriteLine("\n=== Starting Restaurant Service Tests ===\n");
            
            // Test 1: Try to seat customers
            var userName = "Jane Smith";            
            
            var userService = new UserService(userRepository);
            var testUser = userService.LoginUser(userName);
            if (testUser == null)
            {
                Console.WriteLine("No users found in the system. Please add users first.");
                return;
            }

            var customers = new List<User> { testUser };
            bool isSeated = restaurantService.ProcessSeating(customers);
            Console.WriteLine($"Test 1 - Process Seating: {(isSeated ? "✅ Success" : "❌ Failed")}");

            if (isSeated)
            {
                // Test 2: Try to process an order
                try
                {
                    var order = restaurantService.ProcessOrder(new List<string> { "Classic Burger" }, testUser);
                    Console.WriteLine($"Test 2 - Process Order: ✅ Success (Total: {order.Total:C})");

                    // Test 3: Try to process payment
                    bool paymentProcessed = restaurantService.ProcessPayment(order);
                    Console.WriteLine($"Test 3 - Process Payment: {(paymentProcessed ? "✅ Success" : "❌ Failed")}");
                    
                    // Test 4: Try to print receipt
                    if (paymentProcessed)
                    {
                        restaurantService.PrintReceipt(order);
                        Console.WriteLine("Test 4 - Print Receipt: ✅ Success");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Error during order processing: {ex.Message}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Test failed: {ex.Message}");
        }
        
        Console.WriteLine("\n=== Test Completed ===\n");
    }

    public static void Main()
    {
        Console.WriteLine("=== The Beef Restaurant Management System ===\n");

            // Initialize services with JSON files from Data directory
            var projectDir = Directory.GetParent(Environment.CurrentDirectory)?.Parent?.Parent?.FullName;
            if (projectDir == null)
            {
                throw new DirectoryNotFoundException("Could not find project directory");
            }
            
            var dataPath = Path.Combine(projectDir, "Data");
            Console.WriteLine($"Looking for data files in: {dataPath}");
            
            var tableService = new TableService(new TableRepository(Path.Combine(dataPath, "tables.json")));
            var userRepository = new UserRepository(Path.Combine(dataPath, "users.json"));
            var transactionService = new TransactionService(userRepository);
            var receiptService = new ReceiptService(new OrderCalulationsService(), new ConsoleReceiptPrinter());
            var dishRepository = new DishRepository(Path.Combine(dataPath, "dishes.json"));
            var restaurantService = new RestaurantService(tableService, transactionService, receiptService, dishRepository);

            // Run the test scenario
            RunRestaurantServiceTests(restaurantService, userRepository);

        
        Console.WriteLine("\nGoodbye, Thanks for coming to The Beef...");
        Console.ReadKey();
    }
}