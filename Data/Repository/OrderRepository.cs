using Dapper;
using ECommerceDapperApp.Data;
using ECommerceDapperApp.Models;

public interface IOrderRepository
{
    Task<int> CreateOrderWithItemsAsync(Order order);
}
public class OrderRepository : IOrderRepository
{
    private readonly DbConnectionFactory _dbFactory;
    private readonly IProductRepository _productRepository;
    public OrderRepository(DbConnectionFactory dbFactory, IProductRepository
   productRepository)
    {
        _dbFactory = dbFactory;
        _productRepository = productRepository;
    }
    public async Task<int> CreateOrderWithItemsAsync(Order order)
    {
        using var connection = _dbFactory.CreateConnection();
        await connection.OpenAsync();
        using var transaction = await connection.BeginTransactionAsync();
        try
        {
            const string orderSql = @"
 INSERT INTO Orders (UserId, TotalAmount) VALUES (@UserId,
@TotalAmount); 
 SELECT LAST_INSERT_ID();";

            int orderId = await connection.ExecuteScalarAsync<int>(orderSql, new
            {
                order.UserId,
                order.TotalAmount
            }, transaction);
            order.Id = orderId;
            const string itemSql = "INSERT INTO OrderItems (OrderId, ProductId,Quantity, UnitPrice) VALUES(@OrderId, @ProductId, @Quantity, @UnitPrice)";


            foreach (var item in order.Items)
            {
                item.OrderId = orderId;
                await connection.ExecuteAsync(itemSql, item, transaction);
                await _productRepository.UpdateStockAsync(item.ProductId,
               item.Quantity);
            }
            await transaction.CommitAsync();
            return orderId;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}