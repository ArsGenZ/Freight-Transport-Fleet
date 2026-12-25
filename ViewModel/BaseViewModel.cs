using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace FreightTransportFleet.ViewModel;

/// <summary>
/// Базовый класс для всех ViewModel. Реализует INotifyPropertyChanged,
/// чтобы изменения свойств автоматически отображались в WPF-интерфейсе.
/// </summary>
public class BaseViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// Событие запроса закрытия диалога. Подписывается на него DialogService,
    /// который устанавливает DialogResult и закрывает окно.
    /// ViewModel не знает о конкретном типе окна (Window).
    /// </summary>
    public event EventHandler<bool?>? RequestClose;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    protected bool Set<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    /// <summary>
    /// Сообщает DialogService о необходимости закрыть диалог с указанным результатом.
    /// </summary>
    protected void OnRequestClose(bool? dialogResult)
    {
        RequestClose?.Invoke(this, dialogResult);
    }
}