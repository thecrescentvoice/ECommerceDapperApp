using Microsoft.Extensions.Configuration;
using MySqlConnector;

namespace ECommerceDapperApp.Data;

public class DbConnectionFactory
{
    private readonly string _connectionString;

    public DbConnectionFactory(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string not found.");
    }

    public MySqlConnection CreateConnection() => new(_connectionString);
}
