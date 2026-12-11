using Npgsql;

namespace EmployeeAccounting.Infrastructure.Persistence;

public interface INpgsqlConnectionFactory
{
    Task<NpgsqlConnection> OpenConnectionAsync();
}
