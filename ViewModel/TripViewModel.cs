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

    private void StartAdd()
    {
        _editingItem = new Trip();
        IsEditMode = true;
    }

    private void StartEdit()
    {
        if (SelectedItem == null) return;
        _editingItem = new Trip
        {
            Id = SelectedItem.Id,
            TripNumber = SelectedItem.TripNumber,
            DepartureDate = SelectedItem.DepartureDate,
            ArrivalDate = SelectedItem.ArrivalDate,
            Status = SelectedItem.Status,
            VehicleId = SelectedItem.VehicleId,
            DriverId = SelectedItem.DriverId,
            CustomerId = SelectedItem.CustomerId,
            OriginCity = SelectedItem.OriginCity,
            DestinationCity = SelectedItem.DestinationCity,
            DistanceKm = SelectedItem.DistanceKm,
            Cost = SelectedItem.Cost,
            Notes = SelectedItem.Notes
        };
        IsEditMode = true;
    }

    private async Task DeleteAsync()
    {
        if (SelectedItem == null) return;
        await _uow.Trips.DeleteAsync(SelectedItem.Id);
        await _uow.SaveChangesAsync();
        await LoadDataAsync();
    }

    private async Task SaveAsync()
    {
        if (_editingItem == null) return;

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
}
