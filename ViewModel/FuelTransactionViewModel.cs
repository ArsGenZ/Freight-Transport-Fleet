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
/// ViewModel для учёта транзакций заправок / расхода топлива.
/// Не знает о конкретных окнах (Window) — диалоги показываются через IDialogService.
/// </summary>
public class FuelTransactionViewModel : BaseViewModel
{
    private readonly IUnitOfWork _uow;
    private readonly IDialogService _dialogService;
    private ObservableCollection<FuelTransaction> _items = new();
    private FuelTransaction? _selectedItem;
    private string? _searchText;
    private bool _isEditMode;
    private FuelTransaction? _editingItem;
    private string? _errorMessage;

    public ObservableCollection<FuelTransaction> Items
    {
        get => _items;
        set => Set(ref _items, value);
    }

    public FuelTransaction? SelectedItem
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
    /// Доступные типы топлива.
    /// </summary>
    public ObservableCollection<string> AvailableFuelTypes { get; } = new()
    {
        "Diesel",
        "AI92",
        "AI95",
        "Gas"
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

    public FuelTransactionViewModel(IUnitOfWork uow, IDialogService dialogService)
    {
        _uow = uow;
        _dialogService = dialogService;

        RefreshCommand = new RelayCommand(async _ => await LoadDataAsync());
        AddCommand = new RelayCommand(async _ => await AddEditFuelTransactionAsync(isNew: true));
        EditCommand = new RelayCommand(async _ => await AddEditFuelTransactionAsync(isNew: false), _ => SelectedItem != null);
        DeleteCommand = new RelayCommand(async _ => await DeleteAsync(), _ => SelectedItem != null);
        SaveCommand = new RelayCommand(async _ => await SaveAsync());
        CancelCommand = new RelayCommand(_ => CancelEdit());
        DetailsCommand = new RelayCommand(async _ => await ShowDetailsAsync(), _ => SelectedItem != null);

        _ = LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        var list = await _uow.FuelTransactions.GetAllAsync(q => q
            .Include(ft => ft.Vehicle)
            .Include(ft => ft.Driver));
        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var search = SearchText.ToLower();
            list = list.Where(f =>
                f.FuelType.ToLower().Contains(search) ||
                f.Notes?.ToLower().Contains(search) == true);
        }
        Items = new ObservableCollection<FuelTransaction>(list.OrderByDescending(f => f.FuelDate));
        SelectedItem = null;
    }

    private async Task AddEditFuelTransactionAsync(bool isNew)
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
            await _uow.FuelTransactions.DeleteAsync(SelectedItem.Id);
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

        if (_editingItem.DriverId == 0)
        {
            ErrorMessage = "Выберите водителя";
            return;
        }

        if (_editingItem.QuantityLiters <= 0)
        {
            ErrorMessage = "Количество топлива должно быть больше нуля";
            return;
        }

        if (_editingItem.PricePerLiter <= 0)
        {
            ErrorMessage = "Цена за литр должна быть больше нуля";
            return;
        }

        try
        {
            if (_editingItem.Id == 0)
            {
                await _uow.FuelTransactions.AddAsync(_editingItem);
            }
            else
            {
                await _uow.FuelTransactions.UpdateAsync(_editingItem);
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
        _editingItem = new FuelTransaction
        {
            FuelType = "Diesel",
            FuelDate = DateTime.Today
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