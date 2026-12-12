using EmployeeAccounting.Application.Interfaces;
using EmployeeAccounting.Application.Services;
using EmployeeAccounting.Application.Validation;
using EmployeeAccounting.Infrastructure.Persistence;
using EmployeeAccounting.Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EmployeeAccounting.WinForms;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Загружаем строку подключения из локального файла appsettings.json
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

        using var serviceProvider = BuildServiceProvider(connectionString, seedDirectory);

        // Перед открытием окна проверяем подключение и инициализируем БД и справочники
        try
        {
            var databaseInitializer = serviceProvider.GetRequiredService<IDatabaseInitializer>();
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

        var mainForm = serviceProvider.GetRequiredService<EmployeeListForm>();
        System.Windows.Forms.Application.Run(mainForm);
    }

    // Регистрируем зависимости в DI-контейнере
    private static ServiceProvider BuildServiceProvider(string connectionString, string seedDirectory)
    {
        var services = new ServiceCollection();

        services.AddSingleton(new DatabaseOptions(connectionString, seedDirectory));
        services.AddSingleton<INpgsqlConnectionFactory, NpgsqlConnectionFactory>();
        services.AddTransient<IDatabaseInitializer, DatabaseInitializer>();
        services.AddTransient<ILookupRepository, LookupRepository>();
        services.AddTransient<IEmployeeRepository, EmployeeRepository>();

        services.AddSingleton<IEmployeeValidator, EmployeeValidator>();
        services.AddTransient<IEmployeeService, EmployeeService>();

        services.AddTransient<EmployeeListForm>();

        return services.BuildServiceProvider();
    }
}
