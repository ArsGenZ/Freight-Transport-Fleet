using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using FreightTransportFleet.Domain.Entities;
using FreightTransportFleet.Domain.Repositories;

namespace FreightTransportFleet.ViewModel;

/// <summary>
/// ViewModel для управления рейсами (перевозками).
/// </summary>
public class TripViewModel : BaseViewModel
{
    private readonly IUnitOfWork _uow;
    private ObservableCollection<Trip> _items = new();
    private Trip? _selectedItem;
    private string? _searchText;
    private bool _isEditMode;
    private Trip? _editingItem;

    /// Список рейсов, отображаемый в таблице
    public ObservableCollection<Trip> Items
    {
        get => _items;
        set => Set(ref _items, value);
    }

    public Trip? SelectedItem
    {
        get => _selectedItem;
        set => Set(ref _selectedItem, value);
    }

    public string? SearchText
    {
        get => _searchText;
        set
        {
            if (Set(ref _searchText, value))
                _ = LoadDataAsync();
        }
    }

    /// <summary>
    /// Доступные статусы рейса для выпадающего списка.
    /// </summary>
    public ObservableCollection<string> AvailableStatuses { get; } = new()
    {
        "Planned",
        "InProgress",
        "Completed",
        "Cancelled"
    };

    public bool IsEditMode
    {
        get => _isEditMode;
        set => Set(ref _isEditMode, value);
    }

    public ICommand RefreshCommand { get; }
    public ICommand AddCommand { get; }
    public ICommand EditCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }
    public ICommand ChangeStatusCommand { get; }

    public TripViewModel(IUnitOfWork uow)
    {
        _uow = uow;

        RefreshCommand = new RelayCommand(async _ => await LoadDataAsync());
        AddCommand = new RelayCommand(_ => StartAdd());
        EditCommand = new RelayCommand(_ => StartEdit(), _ => SelectedItem != null);
        DeleteCommand = new RelayCommand(async _ => await DeleteAsync(), _ => SelectedItem != null);
        SaveCommand = new RelayCommand(async _ => await SaveAsync());
        CancelCommand = new RelayCommand(_ => CancelEdit());
        ChangeStatusCommand = new RelayCommand(async parameter =>
        {
            if (parameter is string newStatus && SelectedItem != null)
            {
                SelectedItem.Status = newStatus;
                await _uow.Trips.UpdateAsync(SelectedItem);
                await _uow.SaveChangesAsync();
                await LoadDataAsync();
            }
        }, _ => SelectedItem != null);

        _ = LoadDataAsync();
    }

    /// Загружает рейсы из БД с учётом строки поиска, сортирует по дате отправления
    private async Task LoadDataAsync()
    {
        var list = await _uow.Trips.GetAllAsync();
        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var search = SearchText.ToLower();
            list = list.Where(t =>
                t.TripNumber.ToLower().Contains(search) ||
                t.OriginCity.ToLower().Contains(search) ||
                t.DestinationCity.ToLower().Contains(search));
        }
        Items = new ObservableCollection<Trip>(list.OrderByDescending(t => t.DepartureDate));
        SelectedItem = null;
    }

    /// Начало создания нового рейса: статус по умолчанию — Planned
    public void StartAdd()
    {
        _editingItem = new Trip
        {
                    Status = "Planned",
                    DepartureDate = DateTime.Today
                            };
        SelectedItem = _editingItem;
        IsEditMode = true;
    }

    /// Переход в режим редактирования выбранного рейса
    public void StartEdit()
    {
        if (SelectedItem == null) return;
        _editingItem = SelectedItem;
        IsEditMode = true;
    }

    /// Удаляет выбранный рейс и перечитывает список
    public async Task DeleteAsync()
    {
        if (SelectedItem == null) return;
        await _uow.Trips.DeleteAsync(SelectedItem.Id);
        await _uow.SaveChangesAsync();
        await LoadDataAsync();
    }

    /// Сохраняет рейс: новый добавляется, существующий обновляется
    public async Task SaveAsync()
    {
        if (_editingItem == null) return;

        // Конвертируем DateTime в UTC для PostgreSQL (требует Kind = Utc)
        if (_editingItem.DepartureDate.Kind != DateTimeKind.Utc)
            _editingItem.DepartureDate = DateTime.SpecifyKind(_editingItem.DepartureDate, DateTimeKind.Utc);
        if (_editingItem.ArrivalDate.HasValue && _editingItem.ArrivalDate.Value.Kind != DateTimeKind.Utc)
            _editingItem.ArrivalDate = DateTime.SpecifyKind(_editingItem.ArrivalDate.Value, DateTimeKind.Utc);

        if (_editingItem.Id == 0)
        {
            await _uow.Trips.AddAsync(_editingItem);
        }
        else
        {
            await _uow.Trips.UpdateAsync(_editingItem);
        }

        await _uow.SaveChangesAsync();
        IsEditMode = false;
        _editingItem = null;
        await LoadDataAsync();
    }

    private void CancelEdit()
    {
        IsEditMode = false;
        _editingItem = null;
    }

    /// <summary>
    /// Проверяет, не занят ли выбранный водитель или машина другим активным рейсом.
    /// Активные статусы: Planned, InProgress.
    /// </summary>
    public bool IsDriverAndVehicleAvailable(Trip trip)
    {
        if (trip.DriverId == 0 || trip.VehicleId == 0)
            return true;

        // Статусы, которые «держат» за собой водителя и машину
        var activeStatuses = new[] { "Planned", "InProgress" };

        foreach (var existing in Items)
        {
            // Пропускаем сам редактируемый рейс
            if (existing.Id == trip.Id)
                continue;

            if (!activeStatuses.Contains(existing.Status))
                continue;

            // Конфликт по водителю
            if (existing.DriverId == trip.DriverId)
                return false;

            // Конфликт по машине
            if (existing.VehicleId == trip.VehicleId)
                return false;
        }

        return true;
    }
}
