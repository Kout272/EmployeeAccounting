using System.Text.RegularExpressions;
using EmployeeAccounting.Application.Interfaces;
using Npgsql;

namespace EmployeeAccounting.Infrastructure.Persistence;

public sealed partial class DatabaseInitializer : IDatabaseInitializer
{
    private readonly DatabaseOptions _options;
    private readonly INpgsqlConnectionFactory _connectionFactory;

    [GeneratedRegex(@"^[A-Za-z0-9_]+$", RegexOptions.Compiled)]
    private static partial Regex DatabaseNameRegex();

    public DatabaseInitializer(
        DatabaseOptions options,
        INpgsqlConnectionFactory connectionFactory)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(connectionFactory);

        _options = options;
        _connectionFactory = connectionFactory;
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        await EnsureDatabaseExistsAsync(cancellationToken);

        await using NpgsqlConnection connection = await _connectionFactory.OpenConnectionAsync(cancellationToken);

        await CreateSchemaAsync(connection, cancellationToken);
        await SeedLookupsAsync(connection, cancellationToken);
    }

    private async Task EnsureDatabaseExistsAsync(CancellationToken cancellationToken)
    {
        NpgsqlConnectionStringBuilder targetBuilder = new(_options.ConnectionString);
        string? databaseName = targetBuilder.Database;

        if (string.IsNullOrWhiteSpace(databaseName))
        {
            throw new InvalidOperationException("В строке подключения не указано имя базы данных (Database).");
        }

        if (!DatabaseNameRegex().IsMatch(databaseName))
        {
            throw new InvalidOperationException(
                $"Недопустимое имя базы данных '{databaseName}'. Разрешены только латинские буквы, цифры и символ подчёркивания.");
        }

        NpgsqlConnectionStringBuilder maintenanceBuilder = new(_options.ConnectionString)
        {
            Database = "postgres"
        };

        await using NpgsqlConnection adminConnection = new(maintenanceBuilder.ConnectionString);
        await adminConnection.OpenAsync(cancellationToken);

        await using NpgsqlCommand checkCommand = new(
            "SELECT 1 FROM pg_database WHERE datname = @name;",
            adminConnection);
        checkCommand.Parameters.AddWithValue("name", databaseName);

        object? exists = await checkCommand.ExecuteScalarAsync(cancellationToken);
        if (exists is null)
        {
            await using NpgsqlCommand createCommand = new(
                $"CREATE DATABASE \"{databaseName}\";",
                adminConnection);
            await createCommand.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private static async Task CreateSchemaAsync(
        NpgsqlConnection connection,
        CancellationToken cancellationToken)
    {
        const string schemaSql = """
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
            """;

        await using NpgsqlCommand command = new(schemaSql, connection);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private async Task SeedLookupsAsync(
        NpgsqlConnection connection,
        CancellationToken cancellationToken)
    {
        string seedRoot = Path.IsPathRooted(_options.SeedDataDirectory)
            ? _options.SeedDataDirectory
            : Path.Combine(AppContext.BaseDirectory, _options.SeedDataDirectory);

        await using NpgsqlTransaction transaction = await connection.BeginTransactionAsync(cancellationToken);

        await SeedTableAsync(
            connection,
            transaction,
            "departments",
            Path.Combine(seedRoot, "departments.csv"),
            cancellationToken);

        await SeedTableAsync(
            connection,
            transaction,
            "positions",
            Path.Combine(seedRoot, "positions.csv"),
            cancellationToken);

        await SeedTableAsync(
            connection,
            transaction,
            "localities",
            Path.Combine(seedRoot, "localities.csv"),
            cancellationToken);

        await transaction.CommitAsync(cancellationToken);
    }

    private static async Task SeedTableAsync(
        NpgsqlConnection connection,
        NpgsqlTransaction transaction,
        string tableName,
        string csvPath,
        CancellationToken cancellationToken)
    {
        IReadOnlyList<string> names = await CsvLookupReader.ReadNamesAsync(csvPath, cancellationToken);

        string sql = $"INSERT INTO {tableName} (name) VALUES (@name) ON CONFLICT (name) DO NOTHING;";

        await using NpgsqlCommand command = new(sql, connection, transaction);
        NpgsqlParameter nameParam = command.Parameters.Add("name", NpgsqlTypes.NpgsqlDbType.Varchar);

        foreach (string name in names)
        {
            nameParam.Value = name;
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
}
