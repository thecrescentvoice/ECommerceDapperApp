using ECommerceDapperApp.Data;
using ECommerceDapperApp.Models;
using ECommerceDapperApp.Services;
using ECommerceDapperApp.Utilities;
using Microsoft.Extensions.Configuration;

var builder = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

IConfiguration config = builder.Build();
Console.WriteLine(config.GetConnectionString("DefaultConnection"));

var dbFactory = new DbConnectionFactory(config);

// Repositories
var userRepository = new UserRepository(dbFactory);
var categoryRepository = new CategoryRepository(dbFactory);
var productRepository = new ProductRepository(dbFactory);
var orderRepository = new OrderRepository(dbFactory, productRepository);

//Services
var userService = new UserService(userRepository);
var categoryService = new CategoryService(categoryRepository);
var productService = new ProductService(productRepository, categoryRepository);
var orderService = new OrderService(orderRepository, userRepository, productRepository);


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
            case "1": await ManageUsersAsync(); break;
            case "2": await ManageCategoriesAsync(); break;
            case "3": await ManageProductsAsync(); break;
            case "4": await PlaceOrderAsync(); break;
            case "5": exitApp = true; Console.WriteLine("Goodbye!"); break;
            default: Console.WriteLine("Invalid option. Press any key to try again."); Console.ReadKey(); break;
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

async Task ManageCategoriesAsync()
{
    Console.WriteLine("--- Create New Category ---");
    string name = ConsoleHelper.ReadString("Enter Category Name: ");
    string desc = ConsoleHelper.ReadString("Enter Description (optional): ", allowEmpty: true);
    int id = await categoryService.CreateCategoryAsync(name, desc);
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"\nSuccess! Category '{name}' created with ID: {id}");
    Console.ResetColor();

    Console.WriteLine("\n--- All Categories ---");
    var categories = await categoryService.GetAllCategoriesAsync();
    foreach (var c in categories) Console.WriteLine($"[{c.Id}] {c.Name} -  {c.Description}");
    Console.WriteLine("\nPress any key to return...");
    Console.ReadKey();
}
async Task ManageProductsAsync()
{
    Console.WriteLine("--- Available Categories ---");
    var categories = await categoryService.GetAllCategoriesAsync();
    if (!categories.Any())
    {
        Console.WriteLine("No categories found. Please create a category first.");
        Console.ReadKey(); return;
    }
    foreach (var c in categories) Console.WriteLine($"[{c.Id}] {c.Name}");
    Console.WriteLine("\n--- Create New Product ---");
    string name = ConsoleHelper.ReadString("Enter Product Name: ");
    decimal price = ConsoleHelper.ReadDecimal("Enter Price: ");
    int stock = ConsoleHelper.ReadInt("Enter Initial Stock: ");
    int categoryId = ConsoleHelper.ReadInt("Enter Category ID: ");
    int id = await productService.CreateProductAsync(name, price, stock, categoryId);
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"\nSuccess! Product '{name}' created with ID: {id}");
    Console.ResetColor();
    Console.WriteLine("Press any key to return...");
    Console.ReadKey();
}
async Task PlaceOrderAsync()
{
    Console.WriteLine("--- Place an Order ---");

    int userId = ConsoleHelper.ReadInt("Enter User ID: ");
    var user = await userRepository.GetUserByIdAsync(userId);
    if (user == null) throw new Exception("User not found.");
    Console.WriteLine($"Ordering for: {user.Username} ({user.Email})\n");
    var products = await productService.GetAllProductsAsync();
    if (!products.Any()) throw new Exception("No products available.");

    Console.WriteLine("--- Available Products ---");
    foreach (var p in products) Console.WriteLine($"[{p.Id}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}");
    List<OrderRequestItem> orderItems = new();
    bool addMore = true;
    while (addMore)
    {
        int prodId = ConsoleHelper.ReadInt("\nEnter Product ID to add: ");
        int qty = ConsoleHelper.ReadInt("Enter Quantity: ");
        orderItems.Add(new OrderRequestItem
        {
            ProductId = prodId,
            Quantity = qty
        });
        Console.Write("Add another item? (y/n): ");
        addMore = Console.ReadLine()?.Trim().ToLower() == "y";
    }
    int orderId = await orderService.PlaceOrderAsync(userId, orderItems);

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"\n========================================");
    Console.WriteLine($"Order Placed Successfully! Order ID: {orderId}");
    Console.WriteLine("========================================");
    Console.ResetColor();

    Console.WriteLine("Press any key to return...");
    Console.ReadKey();
}