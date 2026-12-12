using EmployeeAccounting.Application.DTOs;
using EmployeeAccounting.Application.Interfaces;
using EmployeeAccounting.Infrastructure.Persistence;
using Npgsql;

namespace EmployeeAccounting.Infrastructure.Repositories;

public class LookupRepository : ILookupRepository
{
    private readonly INpgsqlConnectionFactory _connectionFactory;

    public LookupRepository(INpgsqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public Task<List<LookupItemDto>> GetDepartmentsAsync()
        => GetItemsAsync("SELECT id, name FROM departments ORDER BY name;");

    public Task<List<LookupItemDto>> GetPositionsAsync()
        => GetItemsAsync("SELECT id, name FROM positions ORDER BY name;");

    public Task<List<LookupItemDto>> GetLocalitiesAsync()
        => GetItemsAsync("SELECT id, name FROM localities ORDER BY name;");

    // Возвращает существующий населенный пункт или добавляет новый в БД

    // Общий метод для чтения пар (id, name) из таблиц справочников
    private async Task<List<LookupItemDto>> GetItemsAsync(string sql)
    {
        using var connection = await _connectionFactory.OpenConnectionAsync();
        using var command = new NpgsqlCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync();

        var items = new List<LookupItemDto>();
        while (await reader.ReadAsync())
        {
            items.Add(new LookupItemDto(reader.GetInt32(0), reader.GetString(1)));
        }

        return items;
    }
}
