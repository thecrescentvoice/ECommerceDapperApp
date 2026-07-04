using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ECommerceDapperApp.Models;
public class OrderRequestItem
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}
public interface IOrderService
{
    Task<int> PlaceOrderAsync(int userId, List<OrderRequestItem> items);
}
public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IUserRepository _userRepository;
    private readonly IProductRepository _productRepository;
    public OrderService(IOrderRepository orderRepository, IUserRepository
   userRepository, IProductRepository productRepository)
    {
        _orderRepository = orderRepository;
        _userRepository = userRepository;
        _productRepository = productRepository;
    }
    public async Task<int> PlaceOrderAsync(int userId, List<OrderRequestItem>
   items)
    {
        if (items == null || !items.Any()) throw new ArgumentException("Order must contain at least one item.");
        var user = await _userRepository.GetUserByIdAsync(userId);
        if (user == null) throw new ArgumentException("Invalid User ID.");
        decimal totalAmount = 0;
        var orderItems = new List<OrderItem>();
        foreach (var req in items)
        {
            if (req.Quantity <= 0) throw new ArgumentException("Quantity must be greater than zero.");
            var product = await
           _productRepository.GetProductByIdAsync(req.ProductId);
            if (product == null) throw new ArgumentException($"Product ID  {req.ProductId} not found.");
            if (product.Stock < req.Quantity) throw new InvalidOperationException($"Insufficient stock for '{product.Name}'. Available:  {product.Stock}");
            orderItems.Add(new OrderItem { ProductId = product.Id, Quantity = req.Quantity, UnitPrice = product.Price });
            totalAmount += product.Price * req.Quantity;
        }
        var order = new Order
        {
            UserId = userId,
            TotalAmount = totalAmount,
            Items
       = orderItems
        };
        return await _orderRepository.CreateOrderWithItemsAsync(order);
    }
}