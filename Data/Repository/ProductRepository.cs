using Dapper;
using ECommerceDapperApp.Data;
using ECommerceDapperApp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IProductRepository
{
    Task<int> CreateProductAsync(Product product);
    Task<Product?> GetProductByIdAsync(int id);
    Task<IEnumerable<Product>> GetAllProductsAsync();
    Task UpdateStockAsync(int productId, int quantity);
}
public class ProductRepository : IProductRepository
{
    private readonly DbConnectionFactory _dbFactory;
    public ProductRepository(DbConnectionFactory dbFactory) => _dbFactory =
   dbFactory;
    public async Task<int> CreateProductAsync(Product product)
    {
        using var connection = _dbFactory.CreateConnection();
        const string sql = "INSERT INTO Products (Name, Price, Stock, CategoryId) VALUES(@Name, @Price, @Stock, @CategoryId); SELECT LAST_INSERT_ID(); ";
        return await connection.ExecuteScalarAsync<int>(sql, product);
    }
    public async Task<Product?> GetProductByIdAsync(int id)
    {
        using var connection = _dbFactory.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<Product>("SELECT * FROM Products WHERE Id = @Id", new { Id = id });
    }
    public async Task<IEnumerable<Product>> GetAllProductsAsync()
    {
        using var connection = _dbFactory.CreateConnection();
        return await connection.QueryAsync<Product>("SELECT * FROM Products");
    }
    public async Task UpdateStockAsync(int productId, int quantity)
    {
        using var connection = _dbFactory.CreateConnection();
        const string sql = "UPDATE Products SET Stock = Stock - @Quantity WHERE Id = @ProductId AND Stock >= @Quantity";
        await connection.ExecuteAsync(sql, new
        {
            ProductId = productId,
            Quantity =
    quantity
        });
    }
}