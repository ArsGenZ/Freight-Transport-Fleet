using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using FreightTransportFleet.Domain.Entities;
using FreightTransportFleet.Domain.Repositories;

namespace FreightTransportFleet.ViewModel;

/// <summary>
/// ViewModel для управления заказчиками.
/// </summary>
public class CustomerViewModel : BaseViewModel
{
    private readonly IUnitOfWork _uow;
    private ObservableCollection<Customer> _items = new();
    private Customer? _selectedItem;
    private string? _searchText;
    private bool _isEditMode;
    private Customer? _editingItem;

    public ObservableCollection<Customer> Items
    {
        get => _items;
        set => Set(ref _items, value);
    }

    public Customer? SelectedItem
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

    public CustomerViewModel(IUnitOfWork uow)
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
        var list = await _uow.Customers.GetAllAsync();
        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var search = SearchText.ToLower();
            list = list.Where(c =>
                c.Name.ToLower().Contains(search) ||
                (c.Inn ?? string.Empty).ToLower().Contains(search));
        }
        Items = new ObservableCollection<Customer>(list.OrderBy(c => c.Name));
        SelectedItem = null;
    }

    private void StartAdd()
    {
        _editingItem = new Customer();
        IsEditMode = true;
    }

    private void StartEdit()
    {
        if (SelectedItem == null) return;
        _editingItem = new Customer
        {
            Id = SelectedItem.Id,
            Name = SelectedItem.Name,
            ContactPerson = SelectedItem.ContactPerson,
            Phone = SelectedItem.Phone,
            Email = SelectedItem.Email,
            Address = SelectedItem.Address,
            Inn = SelectedItem.Inn
        };
        IsEditMode = true;
    }

    private async Task DeleteAsync()
    {
        if (SelectedItem == null) return;
        await _uow.Customers.DeleteAsync(SelectedItem.Id);
        await _uow.SaveChangesAsync();
        await LoadDataAsync();
    }

    private async Task SaveAsync()
    {
        if (_editingItem == null) return;

        if (_editingItem.Id == 0)
        {
            await _uow.Customers.AddAsync(_editingItem);
        }
        else
        {
            await _uow.Customers.UpdateAsync(_editingItem);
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
