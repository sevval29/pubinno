using Npgsql;
using System.Data;

namespace PubinnoApi.Data;

public class AppDbContext
{
    private readonly IConfiguration _config;

    public AppDbContext(IConfiguration config)
    {
        _config = config;
    }

    public IDbConnection CreateConnection()
    {
        return new NpgsqlConnection(_config.GetConnectionString("Default"));
    }
}