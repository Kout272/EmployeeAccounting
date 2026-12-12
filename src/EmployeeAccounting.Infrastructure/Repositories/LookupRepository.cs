using EmployeeAccounting.Application.DTOs;
using EmployeeAccounting.Application.Interfaces;
using EmployeeAccounting.Infrastructure.Persistence;
using Npgsql;

namespace EmployeeAccounting.Infrastructure.Repositories;

public sealed class LookupRepository : ILookupRepository
{
    private readonly INpgsqlConnectionFactory _connectionFactory;

    public LookupRepository(INpgsqlConnectionFactory connectionFactory)
    {
        ArgumentNullException.ThrowIfNull(connectionFactory);
        _connectionFactory = connectionFactory;
    }

    public Task<IReadOnlyList<LookupItemDto>> GetDepartmentsAsync(CancellationToken cancellationToken = default)
        => GetItemsAsync("SELECT id, name FROM departments ORDER BY name;", cancellationToken);

    public Task<IReadOnlyList<LookupItemDto>> GetPositionsAsync(CancellationToken cancellationToken = default)
        => GetItemsAsync("SELECT id, name FROM positions ORDER BY name;", cancellationToken);

    public Task<IReadOnlyList<LookupItemDto>> GetLocalitiesAsync(CancellationToken cancellationToken = default)
        => GetItemsAsync("SELECT id, name FROM localities ORDER BY name;", cancellationToken);

    private async Task<IReadOnlyList<LookupItemDto>> GetItemsAsync(
        string sql,
        CancellationToken cancellationToken)
    {
        await using NpgsqlConnection connection = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        await using NpgsqlCommand command = new(sql, connection);
        await using NpgsqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);

        List<LookupItemDto> items = [];
        while (await reader.ReadAsync(cancellationToken))
        {
            items.Add(new LookupItemDto(
                reader.GetInt32(0),
                reader.GetString(1)));
        }

        return items;
    }
}
