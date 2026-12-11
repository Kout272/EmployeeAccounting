using EmployeeAccounting.Application.Interfaces;
using EmployeeAccounting.Infrastructure.Persistence;
using Microsoft.Extensions.Configuration;

namespace EmployeeAccounting.WinForms;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false)
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            MessageBox.Show(
                "Не найдена строка подключения ConnectionStrings:DefaultConnection.\n\n" +
                "Создайте файл appsettings.json на основе appsettings.Example.json и укажите параметры подключения к PostgreSQL.",
                "Ошибка конфигурации",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        var seedDirectory = configuration["SeedData:Directory"] ?? "Data";
        var dbOptions = new DatabaseOptions(connectionString, seedDirectory);
        var connectionFactory = new NpgsqlConnectionFactory(dbOptions);
        var databaseInitializer = new DatabaseInitializer(dbOptions, connectionFactory);

        try
        {
            databaseInitializer.InitializeAsync().GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Не удалось инициализировать базу данных PostgreSQL:\n{ex.Message}\n\n" +
                "Проверьте, что сервер PostgreSQL запущен и в appsettings.json указаны верные данные подключения.",
                "Ошибка подключения к БД",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        System.Windows.Forms.Application.Run(new EmployeeListForm());
    }
}