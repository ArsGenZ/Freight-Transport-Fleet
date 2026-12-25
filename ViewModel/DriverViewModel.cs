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
/// ViewModel для управления водителями (справочник).
/// Не знает о конкретных окнах (Window) — диалоги показываются через IDialogService.
/// </summary>
public class DriverViewModel : BaseViewModel
{
    private readonly IUnitOfWork _uow;
    private readonly IDialogService _dialogService;
    private ObservableCollection<Driver> _items = new();
    private Driver? _selectedItem;
    private string? _searchText;
    private bool _isEditMode;
    private Driver? _editingItem;
    private string? _errorMessage;

    public ObservableCollection<Driver> Items
    {
        get => _items;
        set => Set(ref _items, value);
    }

    public Driver? SelectedItem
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
    /// Доступные статусы водителей.
    /// </summary>
    public ObservableCollection<string> AvailableDriverStatuses { get; } = new()
    {
        "Active",
        "OnVacation",
        "Dismissed"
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

    public DriverViewModel(IUnitOfWork uow, IDialogService dialogService)
    {
        _uow = uow;
        _dialogService = dialogService;

        RefreshCommand = new RelayCommand(async _ => await LoadDataAsync());
        AddCommand = new RelayCommand(async _ => await AddEditDriverAsync(isNew: true));
        EditCommand = new RelayCommand(async _ => await AddEditDriverAsync(isNew: false), _ => SelectedItem != null);
        DeleteCommand = new RelayCommand(async _ => await DeleteAsync(), _ => SelectedItem != null);
        SaveCommand = new RelayCommand(async _ => await SaveAsync());
        CancelCommand = new RelayCommand(_ => CancelEdit());
        DetailsCommand = new RelayCommand(async _ => await ShowDetailsAsync(), _ => SelectedItem != null);

        _ = LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        var list = await _uow.Drivers.GetAllAsync();
        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var search = SearchText.ToLower();
            list = list.Where(d =>
                (d.LastName + " " + d.FirstName).ToLower().Contains(search) ||
                d.LicenseNumber.ToLower().Contains(search));
        }
        Items = new ObservableCollection<Driver>(list.OrderBy(d => d.LastName));
        SelectedItem = null;
    }

    private async Task AddEditDriverAsync(bool isNew)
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
            await _uow.Drivers.DeleteAsync(SelectedItem.Id);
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
        if (string.IsNullOrWhiteSpace(_editingItem.LastName))
        {
            ErrorMessage = "Заполните фамилию";
            return;
        }

        if (string.IsNullOrWhiteSpace(_editingItem.FirstName))
        {
            ErrorMessage = "Заполните имя";
            return;
        }

        if (string.IsNullOrWhiteSpace(_editingItem.LicenseNumber))
        {
            ErrorMessage = "Заполните номер ВУ";
            return;
        }

        if (_editingItem.LicenseExpiryDate == DateOnly.MinValue)
        {
            ErrorMessage = "Укажите срок действия водительского удостоверения";
            return;
        }

        if (_editingItem.BirthDate == DateOnly.MinValue)
        {
            ErrorMessage = "Укажите дату рождения";
            return;
        }

        if (_editingItem.HireDate == DateOnly.MinValue)
        {
            ErrorMessage = "Укажите дату приёма на работу";
            return;
        }

        try
        {
            if (_editingItem.Id == 0)
            {
                await _uow.Drivers.AddAsync(_editingItem);
            }
            else
            {
                await _uow.Drivers.UpdateAsync(_editingItem);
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
        _editingItem = new Driver
        {
            Status = "Active",
            HireDate = DateOnly.FromDateTime(DateTime.Today)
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