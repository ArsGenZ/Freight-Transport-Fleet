using System.Windows.Controls;

namespace FreightTransportFleet.WPF.Services;

/// <summary>
/// Сервис навигации между страницами приложения.
/// Управляет содержимым ContentControl в главном окне.
/// </summary>
public class NavigationService
{
    private readonly ContentControl _contentControl;

    public NavigationService(ContentControl contentControl)
    {
        _contentControl = contentControl;
    }

    /// <summary>
    /// Переключить отображаемую страницу.
    /// </summary>
    public void NavigateTo(object view)
    {
        _contentControl.Content = view;
    }
}
