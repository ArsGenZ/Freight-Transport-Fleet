using System.Collections.ObjectModel;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Windows.Input;
using FreightTransportFleet.Domain.Entities;
using FreightTransportFleet.Domain.Repositories;
using FreightTransportFleet.ViewModel.Details;
using FreightTransportFleet.ViewModel.Services;

namespace FreightTransportFleet.ViewModel;

/// <summary>
/// ViewModel для управления пользователями системы (вход, роли).
/// Не знает о конкретных окнах (Window) — диалоги показываются через IDialogService.
/// </summary>
public class UserViewModel : BaseViewModel
{
    private readonly IUnitOfWork _uow;
    private readonly IDialogService _dialogService;
    private ObservableCollection<User> _items = new();
    private User? _selectedItem;
    private string? _searchText;
    private bool _isEditMode;
    private User? _editingItem;
    private string? _errorMessage;

    public ObservableCollection<User> Items
    {
        get => _items;
        set => Set(ref _items, value);
    }

    public User? SelectedItem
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
    /// Доступные роли пользователей.
    /// </summary>
    public ObservableCollection<string> AvailableRoles { get; } = new()
    {
        "Admin",
        "Operator",
        "Dispatcher"
    };

    /// <summary>
    /// Пароль для пользователя (хэшируется перед сохранением).
    /// Устанавливается из диалога (View) перед сохранением.
    /// </summary>
    public string? NewPassword { get; set; }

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

    public UserViewModel(IUnitOfWork uow, IDialogService dialogService)
    {
        _uow = uow;
        _dialogService = dialogService;

        RefreshCommand = new RelayCommand(async _ => await LoadDataAsync());
        AddCommand = new RelayCommand(async _ => await AddEditUserAsync(isNew: true));
        EditCommand = new RelayCommand(async _ => await AddEditUserAsync(isNew: false), _ => SelectedItem != null);
        DeleteCommand = new RelayCommand(async _ => await DeleteAsync(), _ => SelectedItem != null);
        SaveCommand = new RelayCommand(async _ => await SaveAsync());
        CancelCommand = new RelayCommand(_ => CancelEdit());
        DetailsCommand = new RelayCommand(async _ => await ShowDetailsAsync(), _ => SelectedItem != null);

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

    /// <summary>
    /// Показывает диалог добавления/редактирования пользователя через сервис диалогов.
    /// ViewModel не знает о конкретном типе окна (Window).
    /// </summary>
    private async Task AddEditUserAsync(bool isNew)
    {
        ErrorMessage = null;

        if (isNew)
            StartAdd();
        else
            StartEdit();

        // Показываем диалог — ViewModel не знает, какое окно будет показано
        await _dialogService.ShowDialogAsync(this);
    }

    public async Task DeleteAsync()
    {
        if (SelectedItem == null) return;
        try
        {
            await _uow.Users.DeleteAsync(SelectedItem.Id);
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

        // Хэшируем пароль, если он был введён (для нового пользователя — обязательно,
        // для существующего — только если ввели новый пароль)
        if (!string.IsNullOrWhiteSpace(NewPassword))
        {
            _editingItem.PasswordHash = HashPassword(NewPassword);
            NewPassword = null;
        }
        else if (_editingItem.Id == 0)
        {
            // Для нового пользователя пароль обязателен
            ErrorMessage = "Пароль обязателен для нового пользователя";
            return;
        }

        // Валидация обязательных полей
        if (string.IsNullOrWhiteSpace(_editingItem.Username))
        {
            ErrorMessage = "Заполните логин";
            return;
        }

        if (string.IsNullOrWhiteSpace(_editingItem.FullName))
        {
            ErrorMessage = "Заполните ФИО";
            return;
        }

        try
        {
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

            // Сохранение успешно — закрываем диалог
            OnRequestClose(true);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Ошибка сохранения: {ex.Message}";
        }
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

    private void CancelEdit()
    {
        ErrorMessage = null;
        IsEditMode = false;
        _editingItem = null;
        // Закрываем диалог без сохранения
        OnRequestClose(false);
    }

    private async Task ShowDetailsAsync()
    {
        if (SelectedItem == null) return;
        var detailsVm = new DetailsViewModel(SelectedItem);
        await _dialogService.ShowDialogAsync(detailsVm);
    }
}