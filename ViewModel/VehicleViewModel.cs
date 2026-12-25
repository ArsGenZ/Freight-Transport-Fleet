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
/// ViewModel для управления транспортными средствами.
/// Не знает о конкретных окнах (Window) — диалоги показываются через IDialogService.
/// </summary>
public class VehicleViewModel : BaseViewModel
{
    private readonly IUnitOfWork _uow;
    private readonly IDialogService _dialogService;
    private ObservableCollection<Vehicle> _items = new();
    private Vehicle? _selectedItem;
    private string? _searchText;
    private bool _isEditMode;
    private Vehicle? _editingItem;
    private string? _errorMessage;

    public ObservableCollection<Vehicle> Items
    {
        get => _items;
        set => Set(ref _items, value);
    }

    public Vehicle? SelectedItem
    {
        get => _selectedItem;
        set
        {
            if (Set(ref _selectedItem, value))
            {
                ((RelayCommand)EditCommand).RaiseCanExecuteChanged();
                ((RelayCommand)DeleteCommand).RaiseCanExecuteChanged();
                ((RelayCommand)DetailsCommand).RaiseCanExecuteChanged();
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
    /// Доступные типы транспортных средств.
    /// </summary>
    public ObservableCollection<string> AvailableVehicleTypes { get; } = new()
    {
        "Truck",
        "Semitrailer",
        "Trailer",
        "Van"
    };

    /// <summary>
    /// Доступные статусы транспортных средств.
    /// </summary>
    public ObservableCollection<string> AvailableVehicleStatuses { get; } = new()
    {
        "Active",
        "InMaintenance",
        "Decommissioned"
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

    public VehicleViewModel(IUnitOfWork uow, IDialogService dialogService)
    {
        _uow = uow;
        _dialogService = dialogService;

        RefreshCommand = new RelayCommand(async _ => await LoadDataAsync());
        AddCommand = new RelayCommand(async _ => await AddEditVehicleAsync(isNew: true));
        EditCommand = new RelayCommand(async _ => await AddEditVehicleAsync(isNew: false), _ => SelectedItem != null);
        DeleteCommand = new RelayCommand(async _ => await DeleteAsync(), _ => SelectedItem != null);
        SaveCommand = new RelayCommand(async _ => await SaveAsync());
        CancelCommand = new RelayCommand(_ => CancelEdit());
        DetailsCommand = new RelayCommand(async _ => await ShowDetailsAsync(), _ => SelectedItem != null);

        _ = LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        var list = await _uow.Vehicles.GetAllAsync();
        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var search = SearchText.ToLower();
            list = list.Where(v =>
                v.PlateNumber.ToLower().Contains(search) ||
                v.Brand.ToLower().Contains(search) ||
                v.Model.ToLower().Contains(search));
        }
        Items = new ObservableCollection<Vehicle>(list.OrderBy(v => v.PlateNumber));
        SelectedItem = null;
    }

    private async Task AddEditVehicleAsync(bool isNew)
    {
        ErrorMessage = null;

        if (isNew)
            StartAdd();
        else
            StartEdit();

        await _dialogService.ShowDialogAsync(this);
    }

    public async Task DeleteAsync()
    {
        if (SelectedItem == null) return;
        try
        {
            await _uow.Vehicles.DeleteAsync(SelectedItem.Id);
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

        // Валидация обязательных полей
        if (string.IsNullOrWhiteSpace(_editingItem.PlateNumber))
        {
            ErrorMessage = "Заполните государственный номер";
            return;
        }

        if (string.IsNullOrWhiteSpace(_editingItem.Brand))
        {
            ErrorMessage = "Заполните марку";
            return;
        }

        if (string.IsNullOrWhiteSpace(_editingItem.Model))
        {
            ErrorMessage = "Заполните модель";
            return;
        }

        try
        {
            if (_editingItem.Id == 0)
            {
                await _uow.Vehicles.AddAsync(_editingItem);
            }
            else
            {
                await _uow.Vehicles.UpdateAsync(_editingItem);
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

    public void StartAdd()
    {
        _editingItem = new Vehicle
        {
            Status = "Active",
            Type = "Truck"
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
}