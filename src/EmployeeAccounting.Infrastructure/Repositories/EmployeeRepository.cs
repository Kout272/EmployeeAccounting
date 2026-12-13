using System.Text;
using EmployeeAccounting.Application.DTOs;
using EmployeeAccounting.Application.Interfaces;
using EmployeeAccounting.Domain;
using EmployeeAccounting.Infrastructure.Persistence;
using Npgsql;
using NpgsqlTypes;

namespace EmployeeAccounting.Infrastructure.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly INpgsqlConnectionFactory _connectionFactory;

    public EmployeeRepository(INpgsqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<List<EmployeeListItemDto>> SearchAsync(EmployeeSearchFilter filter)
    {
        if (filter == null)
            throw new ArgumentNullException(nameof(filter));

        // LEFT JOIN для отдела и должности, т.к. они могут быть null
        var sql = new StringBuilder(@"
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
        ");

        using var connection = await _connectionFactory.OpenConnectionAsync();
        using var command = new NpgsqlCommand();
        command.Connection = connection;

        // Динамически добавляем условия WHERE только по заполненным полям фильтра
        if (!string.IsNullOrWhiteSpace(filter.FullName))
        {
            // Убираем лишние пробелы, чтобы поиск по ФИО работал стабильнее
            var normalizedFullName = string.Join(" ", filter.FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries));
            sql.AppendLine(" AND (e.last_name || ' ' || e.first_name || ' ' || e.patronymic) ILIKE @fullName");
            command.Parameters.AddWithValue("@fullName", $"%{normalizedFullName}%");
        }

        if (filter.DepartmentId.HasValue && filter.DepartmentId.Value > 0)
        {
            sql.AppendLine(" AND e.department_id = @departmentId");
            command.Parameters.AddWithValue("@departmentId", filter.DepartmentId.Value);
        }

        // Период даты рождения: можно указать только 'С', только 'ПО' или оба сразу
        if (filter.BirthDateFrom.HasValue)
        {
            sql.AppendLine(" AND e.birth_date >= @birthDateFrom");
            command.Parameters.AddWithValue("@birthDateFrom", NpgsqlDbType.Date, filter.BirthDateFrom.Value.Date);
        }

        if (filter.BirthDateTo.HasValue)
        {
            sql.AppendLine(" AND e.birth_date <= @birthDateTo");
            command.Parameters.AddWithValue("@birthDateTo", NpgsqlDbType.Date, filter.BirthDateTo.Value.Date);
        }

        sql.AppendLine(" ORDER BY e.last_name, e.first_name, e.patronymic, e.id;");
        command.CommandText = sql.ToString();

        using var reader = await command.ExecuteReaderAsync();
        var result = new List<EmployeeListItemDto>();

        while (await reader.ReadAsync())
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

    // Загружаем все поля сотрудника вместе с бинарной фотографией
    public async Task<Employee?> GetByIdAsync(int id)
    {
        var sql = @"
            SELECT
                id, last_name, first_name, patronymic, birth_date, locality_id,
                phone, email, address, position_id, department_id, salary, note, photo
            FROM employees
            WHERE id = @id;
        ";

        using var connection = await _connectionFactory.OpenConnectionAsync();
        using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);

        using var reader = await command.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
            return null;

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

    // Добавляем нового работника и сразу возвращаем сгенерированный id
    public async Task<int> CreateAsync(Employee employee)
    {
        if (employee == null)
            throw new ArgumentNullException(nameof(employee));

        var sql = @"
            INSERT INTO employees (
                last_name, first_name, patronymic, birth_date, locality_id,
                phone, email, address, position_id, department_id, salary, note, photo
            )
            VALUES (
                @lastName, @firstName, @patronymic, @birthDate, @localityId,
                @phone, @email, @address, @positionId, @departmentId, @salary, @note, @photo
            )
            RETURNING id;
        ";

        using var connection = await _connectionFactory.OpenConnectionAsync();
        using var command = new NpgsqlCommand(sql, connection);
        AddEmployeeParameters(command, employee);

        var scalar = await command.ExecuteScalarAsync();
        return Convert.ToInt32(scalar);
    }

    // Обновляем все поля карточки работника по id
    public async Task UpdateAsync(Employee employee)
    {
        if (employee == null)
            throw new ArgumentNullException(nameof(employee));

        var sql = @"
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
        ";

        using var connection = await _connectionFactory.OpenConnectionAsync();
        using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", employee.Id);
        AddEmployeeParameters(command, employee);

        var affected = await command.ExecuteNonQueryAsync();
        if (affected == 0)
            throw new KeyNotFoundException($"Сотрудник с Id={employee.Id} не найден.");
    }

    // Удаляем запись из таблицы employees
    public async Task DeleteAsync(int id)
    {
        using var connection = await _connectionFactory.OpenConnectionAsync();
        using var command = new NpgsqlCommand("DELETE FROM employees WHERE id = @id;", connection);
        command.Parameters.AddWithValue("@id", id);

        await command.ExecuteNonQueryAsync();
    }

    // Вынесли заполнение параметров в общий метод для Create и Update
    private static void AddEmployeeParameters(NpgsqlCommand command, Employee employee)
    {
        command.Parameters.AddWithValue("@lastName", employee.LastName);
        command.Parameters.AddWithValue("@firstName", employee.FirstName);
        command.Parameters.AddWithValue("@patronymic", employee.Patronymic);
        command.Parameters.AddWithValue("@birthDate", NpgsqlDbType.Date, employee.BirthDate.Date);
        command.Parameters.AddWithValue("@localityId", employee.LocalityId);
        command.Parameters.AddWithValue("@phone", employee.Phone);
        command.Parameters.AddWithValue("@email", employee.Email);
        command.Parameters.AddWithValue("@address", employee.Address);
        command.Parameters.AddWithValue("@positionId", NpgsqlDbType.Integer, (object?)employee.PositionId ?? DBNull.Value);
        command.Parameters.AddWithValue("@departmentId", NpgsqlDbType.Integer, (object?)employee.DepartmentId ?? DBNull.Value);
        command.Parameters.AddWithValue("@salary", employee.Salary);
        command.Parameters.AddWithValue("@note", employee.Note);
        command.Parameters.AddWithValue("@photo", NpgsqlDbType.Bytea, (object?)employee.Photo ?? DBNull.Value);
    }
}
