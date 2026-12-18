namespace FreightTransportFleet.ViewModel.Details;

/// <summary>
/// Пара "имя свойства — значение" для отображения в диалоге подробной информации.
/// </summary>
public class PropertyItem
{
    public string Name { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
}
