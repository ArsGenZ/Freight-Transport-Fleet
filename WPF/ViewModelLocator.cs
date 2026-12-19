using FreightTransportFleet.ViewModel;
using Microsoft.Extensions.DependencyInjection;

namespace FreightTransportFleet.WPF;

/// <summary>
/// Локатор ViewModel —centralное место для получения всех ViewModel приложения.
/// ViewModel создаются через DI-контейнер (App.Services), поэтому у них есть доступ
/// к репозиториям и контексту базы данных.
/// Используется в XAML для привязки: {Binding Source={StaticResource Locator}, Path=Drivers}
/// </summary>
public class ViewModelLocator
{
    public static DriverViewModel Drivers => App.Services.GetRequiredService<DriverViewModel>();
    public static VehicleViewModel Vehicles => App.Services.GetRequiredService<VehicleViewModel>();
    public static CustomerViewModel Customers => App.Services.GetRequiredService<CustomerViewModel>();
    public static UserViewModel Users => App.Services.GetRequiredService<UserViewModel>();
    public static TripViewModel Trips => App.Services.GetRequiredService<TripViewModel>();
    public static MaintenanceViewModel Maintenance => App.Services.GetRequiredService<MaintenanceViewModel>();
    public static FuelTransactionViewModel FuelTransactions => App.Services.GetRequiredService<FuelTransactionViewModel>();
    public static AuditLogViewModel AuditLog => App.Services.GetRequiredService<AuditLogViewModel>();
    public static DashboardViewModel Dashboard => App.Services.GetRequiredService<DashboardViewModel>();
    public static MainViewModel Main => App.Services.GetRequiredService<MainViewModel>();
}
