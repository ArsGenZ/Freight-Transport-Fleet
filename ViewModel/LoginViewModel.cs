using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Windows.Input;
using FreightTransportFleet.Domain.Entities;
using FreightTransportFleet.Domain.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace FreightTransportFleet.ViewModel;

/// <summary>
/// ViewModel для окна входа с валидацией и аутентификацией через БД.
/// </summary>
public class LoginViewModel : BaseViewModel
{
    /// Путь к файлу журнала (LocalApplicationData/FreightTransportFleet/app.log)
    private static readonly string LogPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "FreightTransportFleet", "app.log");

    private readonly IUnitOfWork _uow;
    private readonly IServiceProvider _serviceProvider;
    private string _username = string.Empty;
    private string _password = string.Empty;
    private string _errorMessage = string.Empty;
    private bool _isBusy;

    /// Логин пользователя, введённый в форме
    public string Username
    {
        get => _username;
        set => Set(ref _username, value);
    }

    /// Пароль пользователя (в открытом виде до проверки)
    public string Password
    {
        get => _password;
        set => Set(ref _password, value);
    }

    /// Текст ошибки входа, отображается под формой
    public string ErrorMessage
    {
        get => _errorMessage;
        set => Set(ref _errorMessage, value);
    }

    /// Флаг «идёт проверка» — блокирует повторные нажатия кнопки
    public bool IsBusy
    {
        get => _isBusy;
        set => Set(ref _isBusy, value);
    }

    /// Команда входа доступна, только если заполнены оба поля и проверка не идёт
    public bool CanLogin => !string.IsNullOrWhiteSpace(Username) && !string.IsNullOrWhiteSpace(Password) && !IsBusy;

    /// Команды, привязанные к кнопкам окна входа
    public ICommand LoginCommand { get; }
    public ICommand CancelCommand { get; }

    /// Конструктор: внедряет единицу работы и DI-контейнер для получения MainViewModel
    public LoginViewModel(IUnitOfWork uow, IServiceProvider serviceProvider)
    {
        _uow = uow;
        _serviceProvider = serviceProvider;
        LoginCommand = new RelayCommand(async _ => await LoginAsync(), _ => CanLogin);
        CancelCommand = new RelayCommand(_ => CancelLogin());
        Log("LoginViewModel created");
    }

    /// Основная процедура входа: поиск пользователя, проверка хэша пароля,
    /// запись в журнал аудита и открытие главного окна
    private async Task LoginAsync()
    {
        ErrorMessage = string.Empty;

        // Валидация ввода
        if (string.IsNullOrWhiteSpace(Username))
        {
            ErrorMessage = "Введите логин";
            return;
        }

        if (string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Введите пароль";
            return;
        }

        IsBusy = true;
        Log($"LoginAsync started for user: {Username}");

        try
        {
            // Регистронезависимый поиск обеспечивает тип citext в PostgreSQL
            // Ищем пользователя по логину
            var users = await _uow.Users.FindAsync(u => u.Username == Username);
            var user = users.FirstOrDefault();
            Log($"Users found: {users.Count()}, user null: {user == null}");

            if (user == null)
            {
                ErrorMessage = "Пользователь не найден";
                return;
            }

            // Проверяем хеш пароля
            var passwordHash = HashPassword(Password);
            Log($"Password hash computed, match: {user.PasswordHash == passwordHash}");
            if (user.PasswordHash != passwordHash)
            {
                ErrorMessage = "Неверный пароль";
                return;
            }

            // Успешный вход — сохраняем текущего пользователя в сессию
            Log("Getting MainViewModel from service provider");
            var mainViewModel = _serviceProvider.GetRequiredService<MainViewModel>();
            Log($"MainViewModel obtained, setting user: {user.FullName}, role: {user.Role}");
            mainViewModel.CurrentUserName = user.FullName;
            mainViewModel.CurrentUserRole = user.Role;

            // Записываем в аудит
            var auditLog = new AuditLog
            {
                UserId = user.Id,
                Action = "Login",
                EntityType = "User",
                EntityId = user.Id,
                CreatedAt = DateTime.UtcNow,
                Details = $"Пользователь {user.Username} вошёл в систему"
            };
            Log("Adding audit log and saving changes");
            await _uow.AuditLogs.AddAsync(auditLog);
            await _uow.SaveChangesAsync();
            Log("Audit log saved");

            // Закрываем окно входа и открываем главное
            Log("Raising LoginSucceeded event");
            LoginSucceeded?.Invoke(this, EventArgs.Empty);
            Log("LoginSucceeded event raised");
        }
        catch (Exception ex)
        {
            Log($"EXCEPTION in LoginAsync: {ex}");
            ErrorMessage = $"Ошибка входа: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// Отмена входа — уведомляет окно, что нужно закрыться
    private void CancelLogin()
    {
        Log("CancelLogin");
        CancelRequested?.Invoke(this, EventArgs.Empty);
    }

    /// Хэширование пароля: PBKDF2-SHA256, 100000 итераций, фиксированная соль.
    /// Должно совпадать с алгоритмом в DbInitializer, иначе хэши seed-данных не сойдутся
    private static string HashPassword(string password)
    {
        var salt = new byte[] { 0x11, 0x22, 0x33, 0x44, 0x55, 0x66, 0x77, 0x88, 0x99, 0xAA, 0xBB, 0xCC, 0xDD, 0xEE, 0xFF, 0x00 };
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 100000, HashAlgorithmName.SHA256, 32);
        return Convert.ToBase64String(hash);
    }

    /// События для окна: успешный вход / запрос на отмену
    public event EventHandler? LoginSucceeded;
    public event EventHandler? CancelRequested;

    /// Добавляет строку в файл журнала; ошибки записи игнорируются
    private static void Log(string message)
    {
        try
        {
            var dir = Path.GetDirectoryName(LogPath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);
            File.AppendAllText(LogPath, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] LoginVM: {message}{Environment.NewLine}");
        }
        catch { }
    }
}