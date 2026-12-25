using System;
using System.IO;
using System.Windows;
using System.Windows.Threading;
using FreightTransportFleet.Domain.Repositories;
using FreightTransportFleet.Infrastructure.Data;
using FreightTransportFleet.Infrastructure.Repositories;
using FreightTransportFleet.ViewModel;
using FreightTransportFleet.ViewModel.Services;
using FreightTransportFleet.WPF.Services;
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
    private static readonly string LogPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "FreightTransportFleet", "app.log");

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
            Log("=== Приложение запускается ===");

            // 1. Загружаем конфигурацию из appsettings.json
            var baseDir = AppContext.BaseDirectory;
            Log($"BaseDir: {baseDir}");
            var config = new ConfigurationBuilder()
                .SetBasePath(baseDir)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();
            Configuration = config;
            Log("Конфигурация загружена");

            // 2. Настраиваем DI-контейнер
            var services = new ServiceCollection();

            var connectionString = config.GetConnectionString("DefaultConnection");
            Log($"ConnectionString: {connectionString}");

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
            services.AddScoped<IDialogService, DialogService>();

            Services = services.BuildServiceProvider();
            Log("DI-контейнер собран");

            // 3. Заполняем базу стартовыми данными, если таблицы пустые
            try
            {
                using (var scope = Services.CreateScope())
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                    Log("Вызов DbInitializer.Initialize");
                    DbInitializer.Initialize(dbContext);
                    Log("DbInitializer.Initialize выполнен");
                }
            }
            catch (Exception ex)
            {
                Log($"DbInitializer warning: {ex}");
            }

            base.OnStartup(e);

            // 4. Устанавливаем окно входа как главное окно приложения
            // и показываем его. При закрытии главного окна приложение завершится.
            ShutdownMode = ShutdownMode.OnMainWindowClose;
            Log("ShutdownMode = OnMainWindowClose");

            Log("Создание LoginWindow");
            var loginWindow = new LoginWindow();
            Current.MainWindow = loginWindow;
            Log("Показ LoginWindow");
            loginWindow.Show();
            Log("LoginWindow показан");
        }
        catch (Exception ex)
        {
            Log($"КРИТИЧЕСКАЯ ОШИБКА запуска: {ex}");
            try
            {
                MessageBox.Show($"Критическая ошибка запуска:\n{ex}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch { }
            Current.Shutdown(1);
        }
    }

    /// <summary>
    /// Вызывается из LoginWindow после успешной авторизации.
    /// Показывает главное окно и скрывает окно входа.
    /// </summary>
    public static void OnLoginSucceeded(string userName, string userRole)
    {
        try
        {
            Log("=== OnLoginSucceeded ===");

            // Сначала устанавливаем роль и имя пользователя на MainViewModel,
            // чтобы MainWindow при создании видел корректную роль
            var mainViewModel = Services.GetRequiredService<MainViewModel>();
            mainViewModel.CurrentUserName = userName;
            mainViewModel.CurrentUserRole = userRole;
            Log($"Пользователь установлен: {userName}, роль: {userRole}");

            // Теперь создаём главное окно — роль уже установлена
            var mainWindow = new MainWindow();
            Current.MainWindow = mainWindow;

            mainWindow.WindowState = WindowState.Normal;
            mainWindow.Topmost = true;
            mainWindow.Show();
            mainWindow.Activate();
            mainWindow.Topmost = false;
            Log("MainWindow показан");
        }
        catch (Exception ex)
        {
            Log($"Ошибка открытия главного окна: {ex}");
            try
            {
                MessageBox.Show($"Ошибка открытия главного окна:\n{ex}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch { }
            Current.Shutdown(1);
        }
    }

    /// <summary>
    /// Вызывается из LoginWindow при нажатии "Отмена" — завершает приложение.
    /// </summary>
    public static void OnLoginCancelled()
    {
        Log("=== OnLoginCancelled ===");
        Current.Shutdown();
    }

    private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        Log($"НЕОБРАБОТАННОЕ ИСКЛЮЧЕНИЕ: {e.Exception}");
        try
        {
            MessageBox.Show($"Необработанное исключение:\n{e.Exception}", "Ошибка приложения",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
        catch { }
        e.Handled = true;
    }

    private static void Log(string message)
    {
        try
        {
            var dir = Path.GetDirectoryName(LogPath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);
            File.AppendAllText(LogPath, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}");
        }
        catch { }
    }
}