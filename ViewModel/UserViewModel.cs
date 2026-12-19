using System.Collections.ObjectModel;
using System.Linq;
using System.Security.Cryptography;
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

    /// <summary>
    /// Доступные роли пользователей.
    /// </summary>
    public ObservableCollection<string> AvailableRoles { get; } = new()
    {
        "Admin",
        "Operator",
        "Dispatcher"
    };

    /// <summary>
    /// Пароль для нового пользователя (хэшируется перед сохранением).
    /// </summary>
    public string? NewPassword { get; set; }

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

    /// Загружает пользователей с учётом поиска по логину, ФИО или роли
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

    /// Новый пользователь создаётся с ролью Operator по умолчанию
    public void StartAdd()
    {
        _editingItem = new User
        {
            Role = "Operator"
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
        await _uow.Users.DeleteAsync(SelectedItem.Id);
        await _uow.SaveChangesAsync();
        await LoadDataAsync();
    }

    /// Сохраняет пользователя; для нового обязательно задаётся пароль
    public async Task SaveAsync()
    {
        if (_editingItem == null) return;

        // Для нового пользователя хэшируем пароль
        if (_editingItem.Id == 0)
        {
            if (string.IsNullOrWhiteSpace(NewPassword))
            {
                // Пароль обязателен для нового пользователя
                return;
            }
            _editingItem.PasswordHash = HashPassword(NewPassword);
            NewPassword = null;
        }

        if (_editingItem.Id == 0)
        {
            // Id == 0 означает новую запись — Id назначит база при вставке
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

    /// <summary>
    /// Хэширует пароль алгоритмом PBKDF2 с солью и возвращает Base64-строку.
    /// </summary>
    private static string HashPassword(string password)
    {
        var salt = new byte[] { 0x11, 0x22, 0x33, 0x44, 0x55, 0x66, 0x77, 0x88, 0x99, 0xAA, 0xBB, 0xCC, 0xDD, 0xEE, 0xFF, 0x00 };
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 100000, HashAlgorithmName.SHA256, 32);
        return Convert.ToBase64String(hash);
    }

    private void CancelEdit()
    {
        IsEditMode = false;
        _editingItem = null;
    }
}
