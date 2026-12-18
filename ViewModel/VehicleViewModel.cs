using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using FreightTransportFleet.Domain.Entities;
using FreightTransportFleet.Domain.Repositories;

namespace FreightTransportFleet.ViewModel;

/// <summary>
/// ViewModel для управления транспортными средствами.
/// </summary>
public class VehicleViewModel : BaseViewModel
{
    private readonly IUnitOfWork _uow;
    private ObservableCollection<Vehicle> _items = new();
    private Vehicle? _selectedItem;
    private string? _searchText;
    private bool _isEditMode;
    private Vehicle? _editingItem;

    public ObservableCollection<Vehicle> Items
    {
        get => _items;
        set => Set(ref _items, value);
    }

    public Vehicle? SelectedItem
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

    public ICommand RefreshCommand { get; }
    public ICommand AddCommand { get; }
    public ICommand EditCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }

    public VehicleViewModel(IUnitOfWork uow)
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

    public async Task DeleteAsync()
    {
        if (SelectedItem == null) return;
        await _uow.Vehicles.DeleteAsync(SelectedItem.Id);
        await _uow.SaveChangesAsync();
        await LoadDataAsync();
    }

    public async Task SaveAsync()
    {
        if (_editingItem == null) return;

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
    }

    private void CancelEdit()
    {
        IsEditMode = false;
        _editingItem = null;
    }
}
