using System.Text;
using EmployeeAccounting.Application.DTOs;
using EmployeeAccounting.Application.Interfaces;
using EmployeeAccounting.Domain;
using EmployeeAccounting.Infrastructure.Persistence;
using Npgsql;
using NpgsqlTypes;

namespace EmployeeAccounting.Infrastructure.Repositories;

public sealed class EmployeeRepository : IEmployeeRepository
{
    private readonly INpgsqlConnectionFactory _connectionFactory;

    public EmployeeRepository(INpgsqlConnectionFactory connectionFactory)
    {
        ArgumentNullException.ThrowIfNull(connectionFactory);
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<EmployeeListItemDto>> SearchAsync(
        EmployeeSearchFilter filter,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(filter);

        StringBuilder sql = new("""
            SELECT
                e.id,
                e.last_name,
                e.first_name,
                e.patronymic,
                e.birth_date,
                l.name AS locality_name,
                d.name AS department_name,
                p.name AS position_name,
                e.phone,
                e.email,
                e.salary
            FROM employees e
            INNER JOIN localities l ON l.id = e.locality_id
            LEFT JOIN departments d ON d.id = e.department_id
            LEFT JOIN positions p ON p.id = e.position_id
            WHERE 1 = 1
            """);

        await using NpgsqlConnection connection = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        await using NpgsqlCommand command = new() { Connection = connection };

        if (!string.IsNullOrWhiteSpace(filter.FullName))
        {
            sql.AppendLine(" AND (e.last_name || ' ' || e.first_name || ' ' || e.patronymic) ILIKE @fullName");
            command.Parameters.AddWithValue("fullName", NpgsqlDbType.Varchar, $"%{filter.FullName.Trim()}%");
        }

        if (filter.DepartmentId is > 0)
        {
            sql.AppendLine(" AND e.department_id = @departmentId");
            command.Parameters.AddWithValue("departmentId", NpgsqlDbType.Integer, filter.DepartmentId.Value);
        }

        if (filter.BirthDateFrom.HasValue)
        {
            sql.AppendLine(" AND e.birth_date >= @birthDateFrom");
            command.Parameters.AddWithValue("birthDateFrom", NpgsqlDbType.Date, filter.BirthDateFrom.Value.Date);
        }

        if (filter.BirthDateTo.HasValue)
        {
            sql.AppendLine(" AND e.birth_date <= @birthDateTo");
            command.Parameters.AddWithValue("birthDateTo", NpgsqlDbType.Date, filter.BirthDateTo.Value.Date);
        }

        sql.AppendLine(" ORDER BY e.last_name, e.first_name, e.patronymic, e.id;");
        command.CommandText = sql.ToString();

        await using NpgsqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);

        List<EmployeeListItemDto> result = [];
        while (await reader.ReadAsync(cancellationToken))
        {
            result.Add(new EmployeeListItemDto
            {
                Id = reader.GetInt32(0),
                LastName = reader.GetString(1),
                FirstName = reader.GetString(2),
                Patronymic = reader.GetString(3),
                BirthDate = reader.GetDateTime(4),
                LocalityName = reader.GetString(5),
                DepartmentName = reader.IsDBNull(6) ? null : reader.GetString(6),
                PositionName = reader.IsDBNull(7) ? null : reader.GetString(7),
                Phone = reader.GetString(8),
                Email = reader.GetString(9),
                Salary = reader.GetDecimal(10)
            });
        }

        return result;
    }

    public async Task<Employee?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                id,
                last_name,
                first_name,
                patronymic,
                birth_date,
                locality_id,
                phone,
                email,
                address,
                position_id,
                department_id,
                salary,
                note,
                photo
            FROM employees
            WHERE id = @id;
            """;

        await using NpgsqlConnection connection = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        await using NpgsqlCommand command = new(sql, connection);
        command.Parameters.AddWithValue("id", NpgsqlDbType.Integer, id);

        await using NpgsqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        return new Employee
        {
            Id = reader.GetInt32(0),
            LastName = reader.GetString(1),
            FirstName = reader.GetString(2),
            Patronymic = reader.GetString(3),
            BirthDate = reader.GetDateTime(4),
            LocalityId = reader.GetInt32(5),
            Phone = reader.GetString(6),
            Email = reader.GetString(7),
            Address = reader.GetString(8),
            PositionId = reader.IsDBNull(9) ? null : reader.GetInt32(9),
            DepartmentId = reader.IsDBNull(10) ? null : reader.GetInt32(10),
            Salary = reader.GetDecimal(11),
            Note = reader.GetString(12),
            Photo = reader.IsDBNull(13) ? null : reader.GetFieldValue<byte[]>(13)
        };
    }

    public async Task<int> CreateAsync(Employee employee, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(employee);

        const string sql = """
            INSERT INTO employees (
                last_name,
                first_name,
                patronymic,
                birth_date,
                locality_id,
                phone,
                email,
                address,
                position_id,
                department_id,
                salary,
                note,
                photo
            )
            VALUES (
                @lastName,
                @firstName,
                @patronymic,
                @birthDate,
                @localityId,
                @phone,
                @email,
                @address,
                @positionId,
                @departmentId,
                @salary,
                @note,
                @photo
            )
            RETURNING id;
            """;

        await using NpgsqlConnection connection = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        await using NpgsqlCommand command = new(sql, connection);
        AddEmployeeParameters(command, employee);

        object? scalar = await command.ExecuteScalarAsync(cancellationToken);
        return Convert.ToInt32(scalar);
    }

    public async Task UpdateAsync(Employee employee, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(employee);

        const string sql = """
            UPDATE employees
            SET
                last_name = @lastName,
                first_name = @firstName,
                patronymic = @patronymic,
                birth_date = @birthDate,
                locality_id = @localityId,
                phone = @phone,
                email = @email,
                address = @address,
                position_id = @positionId,
                department_id = @departmentId,
                salary = @salary,
                note = @note,
                photo = @photo
            WHERE id = @id;
            """;

        await using NpgsqlConnection connection = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        await using NpgsqlCommand command = new(sql, connection);
        command.Parameters.AddWithValue("id", NpgsqlDbType.Integer, employee.Id);
        AddEmployeeParameters(command, employee);

        int affected = await command.ExecuteNonQueryAsync(cancellationToken);
        if (affected == 0)
        {
            throw new KeyNotFoundException($"Сотрудник с Id={employee.Id} не найден.");
        }
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        const string sql = "DELETE FROM employees WHERE id = @id;";

        await using NpgsqlConnection connection = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        await using NpgsqlCommand command = new(sql, connection);
        command.Parameters.AddWithValue("id", NpgsqlDbType.Integer, id);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static void AddEmployeeParameters(NpgsqlCommand command, Employee employee)
    {
        command.Parameters.AddWithValue("lastName", NpgsqlDbType.Varchar, employee.LastName);
        command.Parameters.AddWithValue("firstName", NpgsqlDbType.Varchar, employee.FirstName);
        command.Parameters.AddWithValue("patronymic", NpgsqlDbType.Varchar, employee.Patronymic);
        command.Parameters.AddWithValue("birthDate", NpgsqlDbType.Date, employee.BirthDate.Date);
        command.Parameters.AddWithValue("localityId", NpgsqlDbType.Integer, employee.LocalityId);
        command.Parameters.AddWithValue("phone", NpgsqlDbType.Varchar, employee.Phone);
        command.Parameters.AddWithValue("email", NpgsqlDbType.Varchar, employee.Email);
        command.Parameters.AddWithValue("address", NpgsqlDbType.Varchar, employee.Address);
        command.Parameters.AddWithValue("positionId", NpgsqlDbType.Integer, (object?)employee.PositionId ?? DBNull.Value);
        command.Parameters.AddWithValue("departmentId", NpgsqlDbType.Integer, (object?)employee.DepartmentId ?? DBNull.Value);
        command.Parameters.AddWithValue("salary", NpgsqlDbType.Numeric, employee.Salary);
        command.Parameters.AddWithValue("note", NpgsqlDbType.Text, employee.Note);
        command.Parameters.AddWithValue("photo", NpgsqlDbType.Bytea, (object?)employee.Photo ?? DBNull.Value);
    }
}
