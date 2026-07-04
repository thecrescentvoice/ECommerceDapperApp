using Dapper;
using ECommerceDapperApp.Data;
using ECommerceDapperApp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
public interface ICategoryRepository
{
 Task<int> CreateCategoryAsync(Category category);
 Task<IEnumerable<Category>> GetAllCategoriesAsync();
 Task<Category?> GetCategoryByIdAsync(int id);
}
public class CategoryRepository : ICategoryRepository
{
 private readonly DbConnectionFactory _dbFactory;
 public CategoryRepository(DbConnectionFactory dbFactory) => _dbFactory =
dbFactory;

    public object Description { get; private set; }
    public object Name { get; private set; }

    public async Task<int> CreateCategoryAsync(Category category)
 {
 using var connection = _dbFactory.CreateConnection();
 const string sql = "INSERT INTO Categories (Name, Description) VALUES (@Name, @Description); SELECT LAST_INSERT_ID();";
 return await connection.ExecuteScalarAsync<int>(sql, category);
 }
 public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
 {
 using var connection = _dbFactory.CreateConnection();
 return await connection.QueryAsync<Category>("SELECT * FROM Categories");
 }
 public async Task<Category?> GetCategoryByIdAsync(int id)
 {
 using var connection = _dbFactory.CreateConnection();
 return await connection.QueryFirstOrDefaultAsync<Category>("SELECT * FROM Categories WHERE Id = @Id", new { Id = id });
 }
}