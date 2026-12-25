using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace FreightTransportFleet.WPF.Converters;

/// <summary>
/// Преобразует <see cref="bool"/> в <see cref="Visibility"/> для WPF-биндингов.
/// </summary>
public sealed class BoolToVisibleConverter : IValueConverter
{
    public static readonly BoolToVisibleConverter Instance = new();

    /// <summary>
    /// Возвращает <see cref="Visibility.Visible"/> для <c>true</c>
    /// и <see cref="Visibility.Collapsed"/> для <c>false</c>.
    /// </summary>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return (bool?)value == true ? Visibility.Visible : Visibility.Collapsed;
    }

    /// <summary>
    /// Однонаправленный конвертер; обратное преобразование не поддерживается.
    /// </summary>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}