using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using FreightTransportFleet.Domain.Entities;
using FreightTransportFleet.Domain.Repositories;

namespace FreightTransportFleet.ViewModel;

/// <summary>
/// ViewModel для управления пользователями системы (вход, роли).
/// </summary>
public class UserViewModel : BaseViewModel
{
    private readonly IUnitOfWork _uow;
    private ObservableCollection<User> _items = new();
    private User? _selectedItem;
    private string? _searchText;
    private bool _isEditMode;
    private User? _editingItem;

    public ObservableCollection<User> Items
    {
        get => _items;
        set => Set(ref _items, value);
    }

    public User? SelectedItem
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

    public UserViewModel(IUnitOfWork uow)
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
        var list = await _uow.Users.GetAllAsync();
        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var search = SearchText.ToLower();
            list = list.Where(u =>
                u.Username.ToLower().Contains(search) ||
                u.FullName.ToLower().Contains(search) ||
                u.Role.ToLower().Contains(search));
        }
        Items = new ObservableCollection<User>(list.OrderBy(u => u.Username));
        SelectedItem = null;
    }

    private void StartAdd()
    {
        _editingItem = new User();
        IsEditMode = true;
    }

    private void StartEdit()
    {
        if (SelectedItem == null) return;
        _editingItem = new User
        {
            Id = SelectedItem.Id,
            Username = SelectedItem.Username,
            PasswordHash = SelectedItem.PasswordHash,
            FullName = SelectedItem.FullName,
            Role = SelectedItem.Role
        };
        IsEditMode = true;
    }

    private async Task DeleteAsync()
    {
        if (SelectedItem == null) return;
        await _uow.Users.DeleteAsync(SelectedItem.Id);
        await _uow.SaveChangesAsync();
        await LoadDataAsync();
    }

    private async Task SaveAsync()
    {
        if (_editingItem == null) return;

        if (_editingItem.Id == 0)
        {
            await _uow.Users.AddAsync(_editingItem);
        }
        else
        {
            await _uow.Users.UpdateAsync(_editingItem);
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
