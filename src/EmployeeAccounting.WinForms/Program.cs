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
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        IConfiguration configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false)
            .Build();

        string? connectionString = configuration.GetConnectionString("DefaultConnection");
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

        string seedDirectory = configuration["SeedData:Directory"] ?? "Data";

        using ServiceProvider serviceProvider = BuildServiceProvider(connectionString, seedDirectory);

        try
        {
            IDatabaseInitializer databaseInitializer = serviceProvider.GetRequiredService<IDatabaseInitializer>();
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

        EmployeeListForm mainForm = serviceProvider.GetRequiredService<EmployeeListForm>();
        System.Windows.Forms.Application.Run(mainForm);
    }

    private static ServiceProvider BuildServiceProvider(string connectionString, string seedDirectory)
    {
        ServiceCollection services = new();

        // Инфраструктура и доступ к данным (PostgreSQL / Npgsql)
        services.AddSingleton(new DatabaseOptions(connectionString, seedDirectory));
        services.AddSingleton<INpgsqlConnectionFactory, NpgsqlConnectionFactory>();
        services.AddTransient<IDatabaseInitializer, DatabaseInitializer>();
        services.AddTransient<ILookupRepository, LookupRepository>();
        services.AddTransient<IEmployeeRepository, EmployeeRepository>();

        // Бизнес-логика и валидация (Application)
        services.AddSingleton<IEmployeeValidator, EmployeeValidator>();
        services.AddTransient<IEmployeeService, EmployeeService>();

        // Формы (WinForms)
        services.AddTransient<EmployeeListForm>();

        return services.BuildServiceProvider();
    }
}
