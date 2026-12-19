using System;
using System.Windows;
using System.Windows.Threading;
using FreightTransportFleet.Domain.Repositories;
using FreightTransportFleet.Infrastructure.Data;
using FreightTransportFleet.Infrastructure.Repositories;
using FreightTransportFleet.ViewModel;
using FreightTransportFleet.WPF.Views;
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
        // Обработчик необработанных исключений в UI-потоке
        DispatcherUnhandledException += OnDispatcherUnhandledException;

        try
        {
            // 1. Загружаем конфигурацию из appsettings.json
            var baseDir = AppContext.BaseDirectory;
            var config = new ConfigurationBuilder()
                .SetBasePath(baseDir)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();
            Configuration = config;

            // 2. Настраиваем DI-контейнер
            var services = new ServiceCollection();

            var connectionString = config.GetConnectionString("DefaultConnection");

            services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(connectionString));

            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped(sp => sp.GetRequiredService<IUnitOfWork>().Users);
            services.AddScoped(sp => sp.GetRequiredService<IUnitOfWork>().Drivers);
            services.AddScoped(sp => sp.GetRequiredService<IUnitOfWork>().Vehicles);
            services.AddScoped(sp => sp.GetRequiredService<IUnitOfWork>().Customers);
            services.AddScoped(sp => sp.GetRequiredService<IUnitOfWork>().Trips);
            services.AddScoped(sp => sp.GetRequiredService<IUnitOfWork>().Maintenances);
            services.AddScoped(sp => sp.GetRequiredService<IUnitOfWork>().FuelTransactions);
            services.AddScoped(sp => sp.GetRequiredService<IUnitOfWork>().AuditLogs);

            services.AddScoped<MainViewModel>();
            services.AddScoped<DriverViewModel>();
            services.AddScoped<VehicleViewModel>();
            services.AddScoped<CustomerViewModel>();
            services.AddScoped<UserViewModel>();
            services.AddScoped<TripViewModel>();
            services.AddScoped<MaintenanceViewModel>();
            services.AddScoped<FuelTransactionViewModel>();
            services.AddScoped<AuditLogViewModel>();
            services.AddScoped<DashboardViewModel>();
            services.AddScoped<LoginViewModel>(sp => new LoginViewModel(
                sp.GetRequiredService<IUnitOfWork>(),
                sp
            ));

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
                System.Diagnostics.Debug.WriteLine($"DbInitializer warning: {ex.Message}");
            }

            base.OnStartup(e);

            // 4. Запрещаем автоматическое завершение при закрытии любого окна
            // — будем завершать приложение явно после закрытия главного окна
            ShutdownMode = ShutdownMode.OnExplicitShutdown;

            // 5. Показываем окно входа как обычное окно (не модальное диалоговое)
            var loginWindow = new LoginWindow();
            loginWindow.Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Критическая ошибка запуска:\n{ex}", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
            Current.Shutdown();
        }
    }

    /// <summary>
    /// Вызывается из LoginWindow после успешной авторизации.
    /// Скрывает окно входа и показывает главное окно.
    /// </summary>
    public static void OnLoginSucceeded()
    {
        try
        {
            var mainWindow = new MainWindow();
            Current.MainWindow = mainWindow;
            mainWindow.WindowState = WindowState.Normal;
            mainWindow.Topmost = true;
            mainWindow.Show();
            mainWindow.Activate();
            mainWindow.Topmost = false;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка открытия главного окна:\n{ex}", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
            Current.Shutdown();
        }
    }

    /// <summary>
    /// Вызывается из LoginWindow при нажатии "Отмена" — завершает приложение.
    /// </summary>
    public static void OnLoginCancelled()
    {
        Current.Shutdown();
    }

    private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        MessageBox.Show($"Необработанное исключение:\n{e.Exception}", "Ошибка приложения",
            MessageBoxButton.OK, MessageBoxImage.Error);
        e.Handled = true;
    }
}