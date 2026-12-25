using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Windows.Input;

namespace FreightTransportFleet.ViewModel.Details;

/// <summary>
/// ViewModel для универсального просмотра свойств любого объекта через рефлексию.
/// Используется DetailsDialog для отображения подробной информации о выбранной сущности.
/// </summary>
public class DetailsViewModel : BaseViewModel
{
    public object Item { get; }
    public ObservableCollection<PropertyItem> Properties { get; } = new();

    public ICommand CloseCommand { get; }

    public DetailsViewModel(object obj)
    {
        Item = obj ?? throw new ArgumentNullException(nameof(obj));

        CloseCommand = new RelayCommand(_ => OnRequestClose(false));

        if (obj == null) return;

        var properties = obj.GetType()
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .OrderBy(p => p.Name)
            .Select(p => BuildPropertyItem(obj, p))
            .Where(pi => pi.Value != string.Empty)
            .ToList();

        foreach (var pi in properties)
            Properties.Add(pi);
    }

    private static PropertyItem BuildPropertyItem(object obj, PropertyInfo prop)
    {
        var value = prop.GetValue(obj);

        if (IsNavigationProperty(prop.PropertyType) && value != null)
        {
            var displayName = GetNavigationDisplayName(value);
            return new PropertyItem { Name = prop.Name, Value = displayName };
        }

        if (IsNavigationProperty(prop.PropertyType) && value == null)
        {
            return new PropertyItem { Name = prop.Name, Value = string.Empty };
        }

        return new PropertyItem
        {
            Name = GetFriendlyName(prop.Name),
            Value = value?.ToString() ?? string.Empty
        };
    }

    private static bool IsNavigationProperty(Type type)
    {
        var typeName = type.FullName ?? string.Empty;
        return typeName.StartsWith("FreightTransportFleet.Domain.Entities.")
               && type != typeof(string)
               && !type.IsPrimitive
               && !type.IsEnum
               && !type.IsValueType;
    }

    private static string GetNavigationDisplayName(object value)
    {
        var type = value.GetType();
        var props = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);

        var displayProps = new[] { "PlateNumber", "LastName", "Name", "Username", "TripNumber", "Status" };

        foreach (var displayProp in displayProps)
        {
            var prop = props.FirstOrDefault(p => p.Name == displayProp);
            var val = prop?.GetValue(value)?.ToString();
            if (!string.IsNullOrWhiteSpace(val))
                return val;
        }

        var idProp = props.FirstOrDefault(p => p.Name == "Id");
        var idVal = idProp?.GetValue(value)?.ToString();
        if (!string.IsNullOrWhiteSpace(idVal))
            return $"#{idVal}";

        return value.ToString() ?? string.Empty;
    }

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
}