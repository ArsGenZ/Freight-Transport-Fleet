using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using FreightTransportFleet.Domain.Entities;
using FreightTransportFleet.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace FreightTransportFleet.ViewModel;

/// <summary>
/// ViewModel для учёта транзакций заправок / расхода топлива.
/// </summary>
public class FuelTransactionViewModel : BaseViewModel
{
    private readonly IUnitOfWork _uow;
    private ObservableCollection<FuelTransaction> _items = new();
    private FuelTransaction? _selectedItem;
    private string? _searchText;
    private bool _isEditMode;
    private FuelTransaction? _editingItem;

    public ObservableCollection<FuelTransaction> Items
    {
        get => _items;
        set => Set(ref _items, value);
    }

    public FuelTransaction? SelectedItem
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

    public ICommand RefreshCommand { get; }
    public ICommand AddCommand { get; }
    public ICommand EditCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }

    public FuelTransactionViewModel(IUnitOfWork uow)
    {
        _uow = uow;

        RefreshCommand = new RelayCommand(async _ => await LoadDataAsync());
        AddCommand = new RelayCommand(_ => StartAdd());
        EditCommand = new RelayCommand(_ => StartEdit(), _ => SelectedItem != null);
        DeleteCommand = new RelayCommand(async _ => await DeleteAsync(), _ => SelectedItem != null);
        SaveCommand = new RelayCommand(async _ => await SaveAsync());
        CancelCommand = new RelayCommand(_ => CancelEdit());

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

    public async Task DeleteAsync()
    {
        if (SelectedItem == null) return;
        await _uow.FuelTransactions.DeleteAsync(SelectedItem.Id);
        await _uow.SaveChangesAsync();
        await LoadDataAsync();
    }

    public async Task SaveAsync()
    {
        if (_editingItem == null) return;

        // Конвертируем DateTime в UTC для PostgreSQL
        if (_editingItem.FuelDate.Kind != DateTimeKind.Utc)
            _editingItem.FuelDate = DateTime.SpecifyKind(_editingItem.FuelDate, DateTimeKind.Utc);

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
    }

    private void CancelEdit()
    {
        IsEditMode = false;
        _editingItem = null;
    }
}
