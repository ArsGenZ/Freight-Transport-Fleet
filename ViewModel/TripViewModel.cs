using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using FreightTransportFleet.Domain.Entities;
using FreightTransportFleet.Domain.Repositories;
using FreightTransportFleet.ViewModel.Details;
using FreightTransportFleet.ViewModel.Services;

namespace FreightTransportFleet.ViewModel;

/// <summary>
/// ViewModel для управления рейсами (перевозками).
/// Не знает о конкретных окнах (Window) — диалоги показываются через IDialogService.
/// </summary>
public class TripViewModel : BaseViewModel
{
    private readonly IUnitOfWork _uow;
    private readonly IDialogService _dialogService;
    private ObservableCollection<Trip> _items = new();
    private Trip? _selectedItem;
    private string? _searchText;
    private bool _isEditMode;
    private Trip? _editingItem;
    private string? _errorMessage;

    public ObservableCollection<Trip> Items
    {
        get => _items;
        set => Set(ref _items, value);
    }

    public Trip? SelectedItem
    {
        get => _selectedItem;
        set
        {
            if (Set(ref _selectedItem, value))
            {
                ((RelayCommand)EditCommand).RaiseCanExecuteChanged();
                ((RelayCommand)DeleteCommand).RaiseCanExecuteChanged();
                ((RelayCommand)DetailsCommand).RaiseCanExecuteChanged();
                ((RelayCommand)ChangeStatusCommand).RaiseCanExecuteChanged();
            }
        }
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

    /// <summary>
    /// Сообщение об ошибке валидации (отображается в View).
    /// </summary>
    public string? ErrorMessage
    {
        get => _errorMessage;
        set => Set(ref _errorMessage, value);
    }

    public ICommand RefreshCommand { get; }
    public ICommand AddCommand { get; }
    public ICommand EditCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }
    public ICommand DetailsCommand { get; }
    public ICommand ChangeStatusCommand { get; }

    public TripViewModel(IUnitOfWork uow, IDialogService dialogService)
    {
        _uow = uow;
        _dialogService = dialogService;

        RefreshCommand = new RelayCommand(async _ => await LoadDataAsync());
        AddCommand = new RelayCommand(async _ => await AddEditTripAsync(isNew: true));
        EditCommand = new RelayCommand(async _ => await AddEditTripAsync(isNew: false), _ => SelectedItem != null);
        DeleteCommand = new RelayCommand(async _ => await DeleteAsync(), _ => SelectedItem != null);
        SaveCommand = new RelayCommand(async _ => await SaveAsync());
        CancelCommand = new RelayCommand(_ => CancelEdit());
        DetailsCommand = new RelayCommand(async _ => await ShowDetailsAsync(), _ => SelectedItem != null);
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

    private async Task AddEditTripAsync(bool isNew)
    {
        ErrorMessage = null;

        if (isNew)
            StartAdd();
        else
            StartEdit();

        await _dialogService.ShowDialogAsync(this);
    }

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

    public void StartEdit()
    {
        if (SelectedItem == null) return;
        _editingItem = SelectedItem;
        IsEditMode = true;
    }

    public async Task DeleteAsync()
    {
        if (SelectedItem == null) return;
        try
        {
            await _uow.Trips.DeleteAsync(SelectedItem.Id);
            await _uow.SaveChangesAsync();
            await LoadDataAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Ошибка удаления: {ex.Message}";
        }
    }

    public async Task SaveAsync()
    {
        ErrorMessage = null;

        if (_editingItem == null) return;

        // Конвертируем DateTime в UTC для PostgreSQL (требует Kind = Utc)
        if (_editingItem.DepartureDate.Kind != DateTimeKind.Utc)
            _editingItem.DepartureDate = DateTime.SpecifyKind(_editingItem.DepartureDate, DateTimeKind.Utc);
        if (_editingItem.ArrivalDate.HasValue && _editingItem.ArrivalDate.Value.Kind != DateTimeKind.Utc)
            _editingItem.ArrivalDate = DateTime.SpecifyKind(_editingItem.ArrivalDate.Value, DateTimeKind.Utc);

        // Валидация обязательных полей
        if (string.IsNullOrWhiteSpace(_editingItem.TripNumber))
        {
            ErrorMessage = "Заполните номер рейса";
            return;
        }

        if (string.IsNullOrWhiteSpace(_editingItem.OriginCity))
        {
            ErrorMessage = "Заполните пункт отправления";
            return;
        }

        if (string.IsNullOrWhiteSpace(_editingItem.DestinationCity))
        {
            ErrorMessage = "Заполните пункт назначения";
            return;
        }

        // Проверка доступности водителя и машины
        if (!IsDriverAndVehicleAvailable(_editingItem))
        {
            ErrorMessage = "Водитель или машина уже задействованы в другом активном рейсе";
            return;
        }

        try
        {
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

            OnRequestClose(true);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Ошибка сохранения: {ex.Message}";
        }
    }

    private void CancelEdit()
    {
        ErrorMessage = null;
        IsEditMode = false;
        _editingItem = null;
        OnRequestClose(false);
    }

    private async Task ShowDetailsAsync()
    {
        if (SelectedItem == null) return;
        var detailsVm = new DetailsViewModel(SelectedItem);
        await _dialogService.ShowDialogAsync(detailsVm);
    }

    /// <summary>
    /// Проверяет, не занят ли выбранный водитель или машина другим активным рейсом.
    /// Активные статусы: Planned, InProgress.
    /// </summary>
    public bool IsDriverAndVehicleAvailable(Trip trip)
    {
        if (trip.DriverId == 0 || trip.VehicleId == 0)
            return true;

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