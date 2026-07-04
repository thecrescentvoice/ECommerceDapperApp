using Dapper;
using ECommerceDapperApp.Data;
using ECommerceDapperApp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserRepository
{
    Task<int> CreateUserAsync(User user);
    Task<User?> GetUserByIdAsync(int id);
    Task<User?> GetUserByEmailAsync(string email);
}

public class UserRepository : IUserRepository
{
    private readonly DbConnectionFactory _dbFactory;
    public UserRepository(DbConnectionFactory dbFactory) => _dbFactory = dbFactory;

    public async Task<int> CreateUserAsync(User user)
    {
        using var connection = _dbFactory.CreateConnection();
        const string sql = "INSERT INTO Users (Username, Email) VALUES (@Username, @Email); SELECT LAST_INSERT_ID();";
        return await connection.ExecuteScalarAsync<int>(sql, user);
    }

    public async Task<User?> GetUserByIdAsync(int id)
    {
        using var connection = _dbFactory.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<User>("SELECT * FROM Users WHERE Id = @Id", new { Id = id });
    }

    public async Task<User?> GetUserByEmailAsync(string email)
    {
        using var connection = _dbFactory.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<User>("SELECT * FROM Users WHERE Email = @Email", new { Email = email });
    }
}