using Npgsql;

namespace EmployeeAccounting.Infrastructure.Persistence;

public class NpgsqlConnectionFactory : INpgsqlConnectionFactory
{
    private readonly DatabaseOptions _options;

    public NpgsqlConnectionFactory(DatabaseOptions options)
    {
        _options = options;
    }

    public async Task<NpgsqlConnection> OpenConnectionAsync()
    {
        var connection = new NpgsqlConnection(_options.ConnectionString);
        await connection.OpenAsync();
        return connection;
    }
}
