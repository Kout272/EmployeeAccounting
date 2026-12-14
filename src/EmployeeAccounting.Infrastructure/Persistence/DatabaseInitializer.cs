using System.Text.RegularExpressions;
using EmployeeAccounting.Application.Interfaces;
using Npgsql;

namespace EmployeeAccounting.Infrastructure.Persistence;

public class DatabaseInitializer : IDatabaseInitializer
{
    private static readonly Regex DatabaseNameRegex = new Regex(@"^[A-Za-z0-9_]+$");

    private readonly DatabaseOptions _options;
    private readonly INpgsqlConnectionFactory _connectionFactory;

    public DatabaseInitializer(DatabaseOptions options, INpgsqlConnectionFactory connectionFactory)
    {
        _options = options;
        _connectionFactory = connectionFactory;
    }

    // Главный метод инициализации: создает БД, таблицы и заполняет справочники
    public async Task InitializeAsync()
    {
        await EnsureDatabaseExistsAsync();

        using var connection = await _connectionFactory.OpenConnectionAsync();

        await CreateSchemaAsync(connection);
        await SeedLookupsAsync(connection);
    }

    private async Task EnsureDatabaseExistsAsync()
    {
        var targetBuilder = new NpgsqlConnectionStringBuilder(_options.ConnectionString);
        var databaseName = targetBuilder.Database;

        if (string.IsNullOrWhiteSpace(databaseName))
            throw new InvalidOperationException("В строке подключения не указано имя базы данных (Database).");

        // Проверяем имя базы, т.к. его нельзя передать через SQL-параметр
        if (!DatabaseNameRegex.IsMatch(databaseName))
            throw new InvalidOperationException($"Недопустимое имя базы данных '{databaseName}'.");

        // Подключаемся к системной базе postgres, чтобы создать нашу БД если ее нет
        var maintenanceBuilder = new NpgsqlConnectionStringBuilder(_options.ConnectionString);
        maintenanceBuilder.Database = "postgres";

        using var adminConnection = new NpgsqlConnection(maintenanceBuilder.ConnectionString);
        await adminConnection.OpenAsync();

        using var checkCommand = new NpgsqlCommand("SELECT 1 FROM pg_database WHERE datname = @name;", adminConnection);
        checkCommand.Parameters.AddWithValue("@name", databaseName);

        var exists = await checkCommand.ExecuteScalarAsync();
        if (exists == null)
        {
            using var createCommand = new NpgsqlCommand($"CREATE DATABASE \"{databaseName}\";", adminConnection);
            await createCommand.ExecuteNonQueryAsync();
        }
    }

    // Создаем справочники, таблицу employees и индексы для быстрого поиска
    private static async Task CreateSchemaAsync(NpgsqlConnection connection)
    {
        var schemaSql = @"
            CREATE TABLE IF NOT EXISTS localities (
                id SERIAL PRIMARY KEY,
                name VARCHAR(200) NOT NULL UNIQUE
            );

            CREATE TABLE IF NOT EXISTS departments (
                id SERIAL PRIMARY KEY,
                name VARCHAR(200) NOT NULL UNIQUE
            );

            CREATE TABLE IF NOT EXISTS positions (
                id SERIAL PRIMARY KEY,
                name VARCHAR(200) NOT NULL UNIQUE
            );

            CREATE TABLE IF NOT EXISTS employees (
                id SERIAL PRIMARY KEY,
                last_name VARCHAR(100) NOT NULL,
                first_name VARCHAR(100) NOT NULL,
                patronymic VARCHAR(100) NOT NULL,
                birth_date DATE NOT NULL,
                locality_id INTEGER NOT NULL REFERENCES localities(id) ON DELETE RESTRICT,
                phone VARCHAR(30) NOT NULL DEFAULT '',
                email VARCHAR(150) NOT NULL DEFAULT '',
                address VARCHAR(300) NOT NULL DEFAULT '',
                position_id INTEGER NULL REFERENCES positions(id) ON DELETE SET NULL,
                department_id INTEGER NULL REFERENCES departments(id) ON DELETE SET NULL,
                salary NUMERIC(12, 2) NOT NULL DEFAULT 0 CHECK (salary >= 0),
                note TEXT NOT NULL DEFAULT '',
                photo BYTEA NULL
            );

            CREATE INDEX IF NOT EXISTS idx_employees_department_id ON employees(department_id);
            CREATE INDEX IF NOT EXISTS idx_employees_birth_date ON employees(birth_date);
            CREATE INDEX IF NOT EXISTS idx_employees_last_name ON employees(last_name);
        ";

        using var command = new NpgsqlCommand(schemaSql, connection);
        await command.ExecuteNonQueryAsync();
    }

    private async Task SeedLookupsAsync(NpgsqlConnection connection)
    {
        var seedRoot = Path.IsPathRooted(_options.SeedDataDirectory)
            ? _options.SeedDataDirectory
            : Path.Combine(AppContext.BaseDirectory, _options.SeedDataDirectory);

        // Загружаем справочники в одной транзакции, чтобы не было дублей при повторном запуске
        using var transaction = connection.BeginTransaction();

        await SeedTableAsync(connection, transaction, "departments", Path.Combine(seedRoot, "departments.csv"));
        await SeedTableAsync(connection, transaction, "positions", Path.Combine(seedRoot, "positions.csv"));
        await SeedTableAsync(connection, transaction, "localities", Path.Combine(seedRoot, "localities.csv"));
        await NormalizeDuplicateLocalitiesAsync(connection, transaction);

        await transaction.CommitAsync();
    }

    private static async Task NormalizeDuplicateLocalitiesAsync(NpgsqlConnection connection, NpgsqlTransaction transaction)
    {
        // Переносим ссылки со старых названий без "г. " и чистим дубли
        var sql = @"
            UPDATE employees e
            SET locality_id = prefixed.id
            FROM localities plain
            INNER JOIN localities prefixed ON prefixed.name = 'г. ' || plain.name
            WHERE e.locality_id = plain.id;

            DELETE FROM localities plain
            USING localities prefixed
            WHERE prefixed.name = 'г. ' || plain.name
              AND NOT EXISTS (SELECT 1 FROM employees e WHERE e.locality_id = plain.id);
        ";

        using var command = new NpgsqlCommand(sql, connection, transaction);
        await command.ExecuteNonQueryAsync();
    }

    // Идемпотентная загрузка одного справочника из CSV-файла
    private static async Task SeedTableAsync(
        NpgsqlConnection connection,
        NpgsqlTransaction transaction,
        string tableName,
        string csvPath)
    {
        var names = await CsvLookupReader.ReadNamesAsync(csvPath);
        var sql = $"INSERT INTO {tableName} (name) VALUES (@name) ON CONFLICT (name) DO NOTHING;";

        using var command = new NpgsqlCommand(sql, connection, transaction);
        var nameParam = command.Parameters.Add("@name", NpgsqlTypes.NpgsqlDbType.Varchar);

        foreach (var name in names)
        {
            nameParam.Value = name;
            await command.ExecuteNonQueryAsync();
        }
    }
}
