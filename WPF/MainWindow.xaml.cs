using System.Windows;
using System.Windows.Controls;
using FreightTransportFleet.WPF.Services;
using FreightTransportFleet.WPF.Views.Dialogs;
using FreightTransportFleet.WPF.Views.Pages;

namespace FreightTransportFleet.WPF;

/// <summary>
/// Главное окно приложения с навигацией между разделами.
/// </summary>
public partial class MainWindow : Window
{
    private readonly NavigationService _navigationService;

    public MainWindow()
    {
        InitializeComponent();
        _navigationService = new NavigationService(MainContent);
        _navigationService.NavigateTo(new UsersPage());
    }

    private void Users_Click(object sender, RoutedEventArgs e)
    {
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
