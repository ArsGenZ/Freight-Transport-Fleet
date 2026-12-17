namespace FreightTransportFleet.ViewModel;

/// <summary>
/// Главная ViewModel приложения. Координирует навигацию между разделами
/// и хранит ссылку на текущего авторизованного пользователя.
/// </summary>
public class MainViewModel : BaseViewModel
{
    private string? _currentUserName;
    private string? _currentUserRole;

    public string? CurrentUserName
    {
        get => _currentUserName;
        set => Set(ref _currentUserName, value);
    }

    public string? CurrentUserRole
    {
        get => _currentUserRole;
        set => Set(ref _currentUserRole, value);
    }

    public MainViewModel()
    {
        CurrentUserName = "Гость";
        CurrentUserRole = "Не авторизован";
    }
}
