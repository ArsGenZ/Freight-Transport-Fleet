using System;
using System.Globalization;
using System.Windows.Data;

namespace FreightTransportFleet.WPF;

/// <summary>
/// Переключает DateOnly/DateTime с DatePicker.
/// Значение MinValue трактуется как "не задано" и отображается как пустое поле.
/// </summary>
public sealed class DateOnlyToDateTimeConverter : IValueConverter
{
    /// DateTime (модель) -> DateOnly (форма)
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        switch (value)
        {
            case null:
                return null!;
            case DateOnly date when date != DateOnly.MinValue:
                return date.ToDateTime(TimeOnly.MinValue);
            case DateTime date when date != DateTime.MinValue:
                return date;
            default:
                return null!;
        }
    }

    /// DateOnly (форма) -> DateTime (модель)
    public object ConvertBack(object value, Type sourceType, object parameter, CultureInfo culture)
    {
        if (value is null)
            return IsDateOnly(sourceType) ? (object)DateOnly.MinValue : DateTime.MinValue;

        switch (value)
        {
            case DateOnly date:
                return date;
            case DateTime date:
                return IsDateOnly(sourceType) ? DateOnly.FromDateTime(date) : date;
            default:
                return value;
        }
    }

    private static bool IsDateOnly(Type sourceType)
        => sourceType == typeof(DateOnly) || Nullable.GetUnderlyingType(sourceType) == typeof(DateOnly);
}