using ECommerceDapperApp.Data;
using ECommerceDapperApp.Data.Repository;
using ECommerceDapperApp.Services;
using ECommerceDapperApp.Utilities;
using Microsoft.Extensions.Configuration;

var builder = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
    
IConfiguration config = builder.Build();

var dbFactory = new DbConnectionFactory(config);

// Repositories
var userRepository = new UserRepository(dbFactory);

//Services
var userService = new UserService(userRepository);


bool exitApp = false;

while (!exitApp)
{
    Console.Clear();
    Console.WriteLine("========================================");
    Console.WriteLine("       E-COMMERCE MANAGEMENT APP        ");
    Console.WriteLine("========================================");
    Console.WriteLine("1. Manage Users");
    Console.WriteLine("2. Manage Categories");
    Console.WriteLine("3. Manage Products");
    Console.WriteLine("4. Place an Order");
    Console.WriteLine("5. Exit");
    Console.WriteLine("========================================");
    Console.Write("Select an option (1-5): ");

    string? choice = Console.ReadLine();
    Console.Clear();

    try
    {
        switch (choice)
        {
            case "1": 
                await ManageUsersAsync(); 
                break;

            case "5": 
                exitApp = true; Console.WriteLine("Goodbye!"); 
                break;
            default: 
                Console.WriteLine("Invalid option. Press any key to try again."); Console.ReadKey(); 
                break;
        }
    }
    catch (Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"\nError: {ex.Message}");
        Console.ResetColor();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }
}

// --- Sub-Menu Methods ---

async Task ManageUsersAsync()
{
    Console.WriteLine("--- Register New User ---");
    string username = ConsoleHelper.ReadString("Enter Username: ");
    string email = ConsoleHelper.ReadString("Enter Email: ");

    int id = await userService.RegisterUserAsync(username, email);
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"\nSuccess! User '{username}' created with ID: {id}");
    Console.ResetColor();
    Console.WriteLine("Press any key to return to main menu...");
    Console.ReadKey();
}