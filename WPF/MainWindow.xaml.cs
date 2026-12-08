using System.Windows;
using FreightTransportFleet.Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;

namespace FreightTransportFleet.WPF;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        using var scope = App.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var usersCount = db.Users.Count();
        var driversCount = db.Drivers.Count();
        var vehiclesCount = db.Vehicles.Count();

        System.Diagnostics.Debug.WriteLine($"Users: {usersCount}, Drivers: {driversCount}, Vehicles: {vehiclesCount}");
    }
}
