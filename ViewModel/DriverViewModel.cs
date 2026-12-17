using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using FreightTransportFleet.Domain.Entities;
using FreightTransportFleet.Domain.Repositories;

namespace FreightTransportFleet.ViewModel;

/// <summary>
/// ViewModel для управления водителями (справочник).
/// </summary>
public class DriverViewModel : BaseViewModel
{
    private readonly IUnitOfWork _uow;
    private ObservableCollection<Driver> _items = new();
    private Driver? _selectedItem;
    private string? _searchText;
    private bool _isEditMode;
    private Driver? _editingItem;

    public ObservableCollection<Driver> Items
    {
        get => _items;
        set => Set(ref _items, value);
    }

    public Driver? SelectedItem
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

    public DriverViewModel(IUnitOfWork uow)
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

    private void StartAdd()
    {
        _editingItem = new Driver();
        IsEditMode = true;
    }

    private void StartEdit()
    {
        if (SelectedItem == null) return;
        _editingItem = new Driver
        {
            Id = SelectedItem.Id,
            LastName = SelectedItem.LastName,
            FirstName = SelectedItem.FirstName,
            MiddleName = SelectedItem.MiddleName,
            LicenseNumber = SelectedItem.LicenseNumber,
            LicenseExpiryDate = SelectedItem.LicenseExpiryDate,
            BirthDate = SelectedItem.BirthDate,
            HireDate = SelectedItem.HireDate,
            Phone = SelectedItem.Phone,
            Status = SelectedItem.Status
        };
        IsEditMode = true;
    }

    private async Task DeleteAsync()
    {
        if (SelectedItem == null) return;
        await _uow.Drivers.DeleteAsync(SelectedItem.Id);
        await _uow.SaveChangesAsync();
        await LoadDataAsync();
    }

    private async Task SaveAsync()
    {
        if (_editingItem == null) return;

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
    }

    private void CancelEdit()
    {
        IsEditMode = false;
        _editingItem = null;
    }
}
