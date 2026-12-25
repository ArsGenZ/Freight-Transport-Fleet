using FreightTransportFleet.ViewModel;
using Microsoft.Extensions.DependencyInjection;

namespace FreightTransportFleet.WPF;

/// <summary>
/// Локатор ViewModel —центное место для получения всех ViewModel приложения.
/// ViewModel создаются через DI-контейнер (App.Services), поэтому у них есть доступ
// к репозиториям и контексту базы данных.
/// Используется в XAML для привязки: {Binding Source={StaticResource Locator}, Path=Drivers}
/// </summary>
public class ViewModelLocator
{
    // Кэшируем экземпляры ViewModel, чтобы состояние не терялось между страницами
    private static DriverViewModel? _drivers;
    private static VehicleViewModel? _vehicles;
    private static CustomerViewModel? _customers;
    private static UserViewModel? _users;
    private static TripViewModel? _trips;
    private static MaintenanceViewModel? _maintenance;
    private static FuelTransactionViewModel? _fuelTransactions;
    private static AuditLogViewModel? _auditLog;
    private static DashboardViewModel? _dashboard;
    private static MainViewModel? _main;

    public static DriverViewModel Drivers => _drivers ??= App.Services.GetRequiredService<DriverViewModel>();
    public static VehicleViewModel Vehicles => _vehicles ??= App.Services.GetRequiredService<VehicleViewModel>();
    public static CustomerViewModel Customers => _customers ??= App.Services.GetRequiredService<CustomerViewModel>();
    public static UserViewModel Users => _users ??= App.Services.GetRequiredService<UserViewModel>();
    public static TripViewModel Trips => _trips ??= App.Services.GetRequiredService<TripViewModel>();
    public static MaintenanceViewModel Maintenance => _maintenance ??= App.Services.GetRequiredService<MaintenanceViewModel>();
    public static FuelTransactionViewModel FuelTransactions => _fuelTransactions ??= App.Services.GetRequiredService<FuelTransactionViewModel>();
    public static AuditLogViewModel AuditLog => _auditLog ??= App.Services.GetRequiredService<AuditLogViewModel>();
    public static DashboardViewModel Dashboard => _dashboard ??= App.Services.GetRequiredService<DashboardViewModel>();
    public static MainViewModel Main => _main ??= App.Services.GetRequiredService<MainViewModel>();
}