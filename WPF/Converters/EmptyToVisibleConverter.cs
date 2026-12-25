using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace FreightTransportFleet.WPF.Converters;

/// <summary>
/// Отображает ошибку: пустая строка скрывает элемент, непустая — показывает.
/// </summary>
public sealed class EmptyToVisibleConverter : IValueConverter
{
    public static readonly EmptyToVisibleConverter Instance = new();

    /// <summary>
    /// Возвращает <see cref="Visibility.Visible"/> для непустой строки
    /// и <see cref="Visibility.Collapsed"/> для пустой.
    /// </summary>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var text = value as string ?? string.Empty;
        return string.IsNullOrWhiteSpace(text) ? Visibility.Collapsed : Visibility.Visible;
    }

    /// <summary>
    /// Однонаправленный конвертер; обратное преобразование не поддерживается.
    /// </summary>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}