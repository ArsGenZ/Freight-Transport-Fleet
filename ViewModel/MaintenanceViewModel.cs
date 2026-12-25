using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using FreightTransportFleet.Domain.Entities;
using FreightTransportFleet.Domain.Repositories;
using FreightTransportFleet.ViewModel.Details;
using FreightTransportFleet.ViewModel.Services;
using Microsoft.EntityFrameworkCore;

namespace FreightTransportFleet.ViewModel;

/// <summary>
/// ViewModel для управления техническим обслуживанием и ремонтом.
/// Не знает о конкретных окнах (Window) — диалоги показываются через IDialogService.
/// </summary>
public class MaintenanceViewModel : BaseViewModel
{
    private readonly IUnitOfWork _uow;
    private readonly IDialogService _dialogService;
    private ObservableCollection<Maintenance> _items = new();
    private Maintenance? _selectedItem;
    private string? _searchText;
    private bool _isEditMode;
    private Maintenance? _editingItem;
    private int _selectedVehicleId;
    private string? _errorMessage;

    public ObservableCollection<Maintenance> Items
    {
        get => _items;
        set => Set(ref _items, value);
    }

    public Maintenance? SelectedItem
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

    /// <summary>
    /// Идентификатор транспортного средства, выбранного в диалоге обслуживания.
    /// Отдельное свойство используется привязкой ComboBox, чтобы не конфликтовать
    /// с двусторонней привязкой к SelectedItem.VehicleId.
    /// </summary>
    public int SelectedVehicleId
    {
        get => _selectedVehicleId;
        set
        {
            if (!Set(ref _selectedVehicleId, value)) return;
            if (SelectedItem != null)
                SelectedItem.VehicleId = value;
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
    /// Доступные типы технического обслуживания.
    /// </summary>
    public ObservableCollection<string> AvailableMaintenanceTypes { get; } = new()
    {
        "Maintenance",
        "Repair",
        "Inspection"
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

    public MaintenanceViewModel(IUnitOfWork uow, IDialogService dialogService)
    {
        _uow = uow;
        _dialogService = dialogService;

        RefreshCommand = new RelayCommand(async _ => await LoadDataAsync());
        AddCommand = new RelayCommand(async _ => await AddEditMaintenanceAsync(isNew: true));
        EditCommand = new RelayCommand(async _ => await AddEditMaintenanceAsync(isNew: false), _ => SelectedItem != null);
        DeleteCommand = new RelayCommand(async _ => await DeleteAsync(), _ => SelectedItem != null);
        SaveCommand = new RelayCommand(async _ => await SaveAsync());
        CancelCommand = new RelayCommand(_ => CancelEdit());
        DetailsCommand = new RelayCommand(async _ => await ShowDetailsAsync(), _ => SelectedItem != null);

        _ = LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        var list = await _uow.Maintenances.GetAllAsync(q => q.Include(m => m.Vehicle));
        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var search = SearchText.ToLower();
            list = list.Where(m =>
                m.Type.ToLower().Contains(search) ||
                (m.Description ?? string.Empty).ToLower().Contains(search));
        }
        Items = new ObservableCollection<Maintenance>(list.OrderByDescending(m => m.ServiceDate));
        SelectedItem = null;
    }

    private async Task AddEditMaintenanceAsync(bool isNew)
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
            await _uow.Maintenances.DeleteAsync(SelectedItem.Id);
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
        if (_editingItem.VehicleId == 0)
        {
            ErrorMessage = "Выберите транспорт";
            return;
        }

        if (string.IsNullOrWhiteSpace(_editingItem.Type))
        {
            ErrorMessage = "Укажите тип обслуживания";
            return;
        }

        if (_editingItem.Cost < 0)
        {
            ErrorMessage = "Стоимость не может быть отрицательной";
            return;
        }

        try
        {
            if (_editingItem.Id == 0)
            {
                await _uow.Maintenances.AddAsync(_editingItem);
            }
            else
            {
                await _uow.Maintenances.UpdateAsync(_editingItem);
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
        _editingItem = new Maintenance
        {
            Type = "Maintenance",
            ServiceDate = DateTime.Today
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