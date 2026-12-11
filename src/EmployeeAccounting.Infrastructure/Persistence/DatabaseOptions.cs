namespace EmployeeAccounting.Infrastructure.Persistence;

public sealed class DatabaseOptions
{
    public string ConnectionString { get; }

    public string SeedDataDirectory { get; }

    public DatabaseOptions(string connectionString, string seedDataDirectory = "Data")
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new ArgumentException("Строка подключения к БД не может быть пустой.", nameof(connectionString));
        }

        ConnectionString = connectionString;
        SeedDataDirectory = string.IsNullOrWhiteSpace(seedDataDirectory) ? "Data" : seedDataDirectory;
    }
}
