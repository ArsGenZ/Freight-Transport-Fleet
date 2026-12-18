using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows;
using FreightTransportFleet.ViewModel.Details;

namespace FreightTransportFleet.WPF.Views.Dialogs;

/// <summary>
/// Универсальный диалог просмотра всей информации о выбранном объекте.
/// Отображает все публичные свойства через рефлексию, включая связанные сущности.
/// </summary>
public partial class DetailsDialog : Window
{
    public List<PropertyItem> Properties { get; } = new();

    public DetailsDialog(object obj)
    {
        InitializeComponent();

        if (obj == null)
        {
            MessageBox.Show("Объект не выбран", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            Close();
            return;
        }

        Title = $"Подробная информация — {obj.GetType().Name}";

        // Получаем все публичные свойства объекта через рефлексию
        var properties = obj.GetType()
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .OrderBy(p => p.Name)
            .Select(p => BuildPropertyItem(obj, p))
            .Where(pi => pi.Value != string.Empty) // пропускаем пустые/null навигационные свойства
            .ToList();

        Properties.AddRange(properties);
        DataContext = this;
    }

    private static PropertyItem BuildPropertyItem(object obj, PropertyInfo prop)
    {
        var value = prop.GetValue(obj);

        // Если это навигационное свойство (сложный объект, не строка и не примитив)
        if (IsNavigationProperty(prop.PropertyType) && value != null)
        {
            // Пытаемся получить понятное название связанной сущности
            var displayName = GetNavigationDisplayName(value);
            return new PropertyItem
            {
                Name = prop.Name,
                Value = displayName
            };
        }

        // Если навигационное свойство null — не отображаем (пустая строка)
        if (IsNavigationProperty(prop.PropertyType) && value == null)
        {
            return new PropertyItem { Name = prop.Name, Value = string.Empty };
        }

        // Обычные скалярные свойства (включая внешние ключи VehicleId, DriverId и т.д.)
        return new PropertyItem
        {
            Name = GetFriendlyName(prop.Name),
            Value = value?.ToString() ?? string.Empty
        };
    }

    /// <summary>
    /// Определяет, является ли свойство навигационным (сложный объект из домена).
    /// </summary>
    private static bool IsNavigationProperty(Type type)
    {
        var typeName = type.FullName ?? string.Empty;
        return typeName.StartsWith("FreightTransportFleet.Domain.Entities.")
               && type != typeof(string)
               && !type.IsPrimitive
               && !type.IsEnum
               && !type.IsValueType;
    }

    /// <summary>
    /// Пытается получить понятное отображаемое имя связанной сущности.
    /// </summary>
    private static string GetNavigationDisplayName(object value)
    {
        var type = value.GetType();
        var props = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);

        // Пытаемся найти свойство для отображения в порядке приоритета
        var displayProps = new[] { "PlateNumber", "LastName", "Name", "Username", "TripNumber", "Status" };

        foreach (var displayProp in displayProps)
        {
            var prop = props.FirstOrDefault(p => p.Name == displayProp);
            var val = prop?.GetValue(value)?.ToString();
            if (!string.IsNullOrWhiteSpace(val))
                return val;
        }

        // Если не нашли подходящее свойство, показываем ID если есть
        var idProp = props.FirstOrDefault(p => p.Name == "Id");
        var idVal = idProp?.GetValue(value)?.ToString();
        if (!string.IsNullOrWhiteSpace(idVal))
            return $"#{idVal}";

        return value.ToString() ?? string.Empty;
    }

    /// <summary>
    /// Добавляет понятную метку для свойств внешних ключей.
    /// </summary>
    private static string GetFriendlyName(string propName)
    {
        return propName switch
        {
            "VehicleId" => "Транспорт (ID)",
            "DriverId" => "Водитель (ID)",
            "CustomerId" => "Заказчик (ID)",
            "UserId" => "Пользователь (ID)",
            "EntityId" => "Объект (ID)",
            _ => propName
        };
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
