using System.Windows;
using FreightTransportFleet.Domain.Repositories;
using FreightTransportFleet.Infrastructure.Data;
using FreightTransportFleet.Infrastructure.Repositories;
using FreightTransportFleet.ViewModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FreightTransportFleet.WPF;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    /// <summary>
    /// Конфигурация приложения (чтение из appsettings.json)
    /// </summary>
    public static IConfiguration Configuration { get; private set; } = null!;

    /// <summary>
    /// DI-контейнер с зарегистрированными сервисами
    /// </summary>
    public static IServiceProvider Services { get; private set; } = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        // 1. Загружаем конфигурацию из appsettings.json
        // AppContext.BaseDirectory — папка со собранной сборкой, там лежит скопированный appsettings.json
        var baseDir = AppContext.BaseDirectory;
        var config = new ConfigurationBuilder()
            .SetBasePath(baseDir)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();
        Configuration = config;

        // 2. Настраиваем DI-контейнер
        var services = new ServiceCollection();

        // Читаем строку подключения из appsettings.json (не из кода!)
        var connectionString = config.GetConnectionString("DefaultConnection");

        // Регистрируем AppDbContext с провайдером Npgsql
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString));

        // Регистрируем Unit of Work и все репозитории (Scoped — на время жизни запроса/окна)
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped(sp => sp.GetRequiredService<IUnitOfWork>().Users);
        services.AddScoped(sp => sp.GetRequiredService<IUnitOfWork>().Drivers);
        services.AddScoped(sp => sp.GetRequiredService<IUnitOfWork>().Vehicles);
        services.AddScoped(sp => sp.GetRequiredService<IUnitOfWork>().Customers);
        services.AddScoped(sp => sp.GetRequiredService<IUnitOfWork>().Trips);
        services.AddScoped(sp => sp.GetRequiredService<IUnitOfWork>().Maintenances);
        services.AddScoped(sp => sp.GetRequiredService<IUnitOfWork>().FuelTransactions);
        services.AddScoped(sp => sp.GetRequiredService<IUnitOfWork>().AuditLogs);

        // Регистрируем все ViewModel (Scoped — новые экземпляры для каждого окна)
        services.AddScoped<MainViewModel>();
        services.AddScoped<DriverViewModel>();
        services.AddScoped<VehicleViewModel>();
        services.AddScoped<CustomerViewModel>();
        services.AddScoped<UserViewModel>();
        services.AddScoped<TripViewModel>();
        services.AddScoped<MaintenanceViewModel>();
        services.AddScoped<FuelTransactionViewModel>();
        services.AddScoped<AuditLogViewModel>();

        Services = services.BuildServiceProvider();

        // 3. Заполняем базу стартовыми данными, если таблицы пустые
        try
        {
            using (var scope = Services.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                DbInitializer.Initialize(dbContext);
            }
        }
        catch (Exception ex)
        {
            // Стартовые данные не критичны — приложение должно запуститься даже если сидер не отработал
            System.Diagnostics.Debug.WriteLine($"DbInitializer warning: {ex.Message}");
        }

        base.OnStartup(e);
    }
}
