using Npgsql;

namespace EmployeeAccounting.Infrastructure.Persistence;

public sealed class NpgsqlConnectionFactory : INpgsqlConnectionFactory
{
    private readonly DatabaseOptions _options;

    public NpgsqlConnectionFactory(DatabaseOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        _options = options;
    }

    public async Task<NpgsqlConnection> OpenConnectionAsync(CancellationToken cancellationToken = default)
    {
        NpgsqlConnection connection = new(_options.ConnectionString);
        await connection.OpenAsync(cancellationToken);
        return connection;
    }
}
