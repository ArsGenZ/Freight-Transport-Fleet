using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using FreightTransportFleet.Domain.Entities;
using FreightTransportFleet.Domain.Repositories;

namespace FreightTransportFleet.ViewModel;

/// <summary>
/// ViewModel для управления техническим обслуживанием и ремонтом.
/// </summary>
public class MaintenanceViewModel : BaseViewModel
{
    private readonly IUnitOfWork _uow;
    private ObservableCollection<Maintenance> _items = new();
    private Maintenance? _selectedItem;
    private string? _searchText;
    private bool _isEditMode;
    private Maintenance? _editingItem;

    public ObservableCollection<Maintenance> Items
    {
        get => _items;
        set => Set(ref _items, value);
    }

    public Maintenance? SelectedItem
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

    public MaintenanceViewModel(IUnitOfWork uow)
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
        var list = await _uow.Maintenances.GetAllAsync();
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

    private void StartAdd()
    {
        _editingItem = new Maintenance();
        IsEditMode = true;
    }

    private void StartEdit()
    {
        if (SelectedItem == null) return;
        _editingItem = new Maintenance
        {
            Id = SelectedItem.Id,
            VehicleId = SelectedItem.VehicleId,
            Type = SelectedItem.Type,
            ServiceDate = SelectedItem.ServiceDate,
            MileageAtService = SelectedItem.MileageAtService,
            Description = SelectedItem.Description,
            Cost = SelectedItem.Cost,
            NextServiceDate = SelectedItem.NextServiceDate
        };
        IsEditMode = true;
    }

    private async Task DeleteAsync()
    {
        if (SelectedItem == null) return;
        await _uow.Maintenances.DeleteAsync(SelectedItem.Id);
        await _uow.SaveChangesAsync();
        await LoadDataAsync();
    }

    private async Task SaveAsync()
    {
        if (_editingItem == null) return;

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
    }

    private void CancelEdit()
    {
        IsEditMode = false;
        _editingItem = null;
    }
}
