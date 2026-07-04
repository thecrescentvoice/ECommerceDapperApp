using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ECommerceDapperApp.Models;
public interface IProductService
{
 Task<int> CreateProductAsync(string name, decimal price, int stock, int
categoryId);
 Task<IEnumerable<Product>> GetAllProductsAsync();
}
public class ProductService : IProductService
{
 private readonly IProductRepository _productRepository;
 private readonly ICategoryRepository _categoryRepository;
 public ProductService(IProductRepository productRepository,
ICategoryRepository categoryRepository)
 {
 _productRepository = productRepository;
 _categoryRepository = categoryRepository;
 }
 public async Task<int> CreateProductAsync(string name, decimal price, int
stock, int categoryId)
 {
 if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Productname is required.");
 if (price <= 0) throw new ArgumentException("Price must be greater than zero.");
 if (stock < 0) throw new ArgumentException("Stock cannot be negative.");
 var category = await _categoryRepository.GetCategoryByIdAsync(categoryId);
 if (category == null) throw new ArgumentException("Invalid Category ID.");
 return await _productRepository.CreateProductAsync(new Product 
 { 
 Name = name, Price = price, Stock = stock, CategoryId = categoryId 
 });
 }
 public async Task<IEnumerable<Product>> GetAllProductsAsync() => await
_productRepository.GetAllProductsAsync();
}