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

    /// Поднимает событие изменения свойства (имя берётся автоматически)
    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    /// Обновляет поле и уведомляет интерфейс, только если значение реально изменилось
    protected bool Set<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }
}
