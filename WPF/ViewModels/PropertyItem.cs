namespace FreightTransportFleet.WPF.ViewModels;

/// <summary>
/// Пара «имя свойства — значение» для диалога подробной информации.
/// </summary>
public class PropertyItem
{
    /// <summary>Понятное имя свойства.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Отображаемое значение свойства.</summary>
    public string Value { get; set; } = string.Empty;
}