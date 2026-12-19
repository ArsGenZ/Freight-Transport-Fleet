using System;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using FreightTransportFleet.Domain.Entities;
using FreightTransportFleet.Domain.Repositories;

namespace FreightTransportFleet.ViewModel;

/// <summary>
/// ViewModel для дашборда — общая статистика автопарка.
/// </summary>
public class DashboardViewModel : BaseViewModel
{
    private readonly IUnitOfWork _uow;

    private int _vehicleCount;
    private int _driverCount;
    private int _customerCount;
    private int _activeTripsCount;
    private int _completedTripsCount;
    private decimal _fuelCostMonth;
    private int _fuelTransactionsCount;
    private int _maintenanceCount;

    /// Количество транспортных средств
    public int VehicleCount
    {
        get => _vehicleCount;
        set => Set(ref _vehicleCount, value);
    }

    /// Количество водителей
    public int DriverCount
    {
        get => _driverCount;
        set => Set(ref _driverCount, value);
    }

    /// Количество заказчиков
    public int CustomerCount
    {
        get => _customerCount;
        set => Set(ref _customerCount, value);
    }

    /// Число рейсов в пути
    public int ActiveTripsCount
    {
        get => _activeTripsCount;
        set => Set(ref _activeTripsCount, value);
    }

    /// Число завершённых рейсов
    public int CompletedTripsCount
    {
        get => _completedTripsCount;
        set => Set(ref _completedTripsCount, value);
    }

    /// Сумма затрат на топливо за текущий месяц
    public decimal FuelCostMonth
    {
        get => _fuelCostMonth;
        set => Set(ref _fuelCostMonth, value);
    }

    /// Количество заправок за текущий месяц
    public int FuelTransactionsCount
    {
        get => _fuelTransactionsCount;
        set => Set(ref _fuelTransactionsCount, value);
    }

    /// Количество записей о ТО
    public int MaintenanceCount
    {
        get => _maintenanceCount;
        set => Set(ref _maintenanceCount, value);
    }

    public ICommand RefreshCommand { get; }

    public DashboardViewModel(IUnitOfWork uow)
    {
        _uow = uow;
        RefreshCommand = new RelayCommand(async _ => await LoadStatisticsAsync());
        _ = LoadStatisticsAsync();
    }

    /// Считает все показатели дашборда через репозитории UnitOfWork
    private async Task LoadStatisticsAsync()
    {
        // Количество транспортных средств
        var vehicles = await _uow.Vehicles.GetAllAsync();
        VehicleCount = vehicles.Count();

        // Количество водителей
        var drivers = await _uow.Drivers.GetAllAsync();
        DriverCount = drivers.Count();

        // Количество заказчиков
        var customers = await _uow.Customers.GetAllAsync();
        CustomerCount = customers.Count();

        // Активные рейсы (статус InProgress)
        var activeTrips = await _uow.Trips.FindAsync(t => t.Status == "InProgress");
        ActiveTripsCount = activeTrips.Count();

        // Завершённые рейсы
        var completedTrips = await _uow.Trips.FindAsync(t => t.Status == "Completed");
        CompletedTripsCount = completedTrips.Count();

        // Заправки за текущий месяц
        var now = DateTime.UtcNow;
        var startOfMonth = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var fuelTransactions = await _uow.FuelTransactions.GetAllAsync(q =>
            q.Where(ft => ft.FuelDate >= startOfMonth));
        FuelTransactionsCount = fuelTransactions.Count();
        FuelCostMonth = fuelTransactions.Sum(ft => ft.TotalCost);

        // Количество записей ТО
        var maintenances = await _uow.Maintenances.GetAllAsync();
        MaintenanceCount = maintenances.Count();
    }
}
