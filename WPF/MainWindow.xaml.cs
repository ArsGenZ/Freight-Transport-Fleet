using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using FreightTransportFleet.ViewModel;
using FreightTransportFleet.WPF.Services;
using FreightTransportFleet.WPF.Views.Dialogs;
using FreightTransportFleet.WPF.Views.Pages;
using Microsoft.Extensions.DependencyInjection;

namespace FreightTransportFleet.WPF;

/// <summary>
/// Главное окно приложения с навигацией между разделами.
/// </summary>
public partial class MainWindow : Window
{
    /// Общий файл журнала приложения
    private static readonly string LogPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "FreightTransportFleet", "app.log");

    /// Сервис, подменяющий содержимое области MainContent
    private readonly NavigationService _navigationService;

    public MainWindow()
    {
        try
        {
            Log("MainWindow constructor started");
            InitializeComponent();
            Log("InitializeComponent done");
            _navigationService = new NavigationService(MainContent);
            Log("NavigationService created");

            // Настройка видимости навигации по ролям
            ApplyRolePermissions();

            // Начинаем со страницы, доступной для текущей роли
            var role = FreightTransportFleet.WPF.App.Services.GetRequiredService<MainViewModel>().CurrentUserRole;
            if (role == "Admin")
                _navigationService.NavigateTo(new UsersPage());
            else
                _navigationService.NavigateTo(new DriversPage());
            Log("Initial page navigated");
        }
        catch (Exception ex)
        {
            Log($"EXCEPTION in MainWindow constructor: {ex}");
            throw;
        }
    }

    private void ApplyRolePermissions()
    {
        var role = FreightTransportFleet.WPF.App.Services.GetRequiredService<MainViewModel>().CurrentUserRole;

        // Скрыть раздел "Пользователи" для Dispatcher и Operator
        BtnUsers.Visibility = Services.RolePermissionService.CanViewUsers(role)
            ? System.Windows.Visibility.Visible
            : System.Windows.Visibility.Collapsed;
    }

    private static void Log(string message)
    {
        try
        {
            var dir = Path.GetDirectoryName(LogPath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);
            File.AppendAllText(LogPath, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] MainWindow: {message}{Environment.NewLine}");
        }
        catch { }
    }

    /// Переход к разделу пользователей с повторной проверкой прав (кнопка скрыта
    /// для не-админов, но защита нужна на случай прямого вызова)
    private void Users_Click(object sender, RoutedEventArgs e)
        {
            var role = FreightTransportFleet.WPF.App.Services.GetRequiredService<MainViewModel>().CurrentUserRole;
            if (!Services.RolePermissionService.CanViewUsers(role))
            {
                MessageBox.Show("Раздел «Пользователи» доступен только администратору.", "Доступ",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            _navigationService.NavigateTo(new UsersPage());
        }

    private void Drivers_Click(object sender, RoutedEventArgs e)
    {
        _navigationService.NavigateTo(new DriversPage());
    }

    private void Vehicles_Click(object sender, RoutedEventArgs e)
    {
        _navigationService.NavigateTo(new VehiclesPage());
    }

    private void Customers_Click(object sender, RoutedEventArgs e)
    {
        _navigationService.NavigateTo(new CustomersPage());
    }

    private void Trips_Click(object sender, RoutedEventArgs e)
    {
        _navigationService.NavigateTo(new TripsPage());
    }

    private void FuelTransactions_Click(object sender, RoutedEventArgs e)
    {
        _navigationService.NavigateTo(new FuelTransactionsPage());
    }

    private void Maintenance_Click(object sender, RoutedEventArgs e)
    {
        _navigationService.NavigateTo(new MaintenancePage());
    }

    private void Dashboard_Click(object sender, RoutedEventArgs e)
    {
        _navigationService.NavigateTo(new DashboardPage());
    }
}
