namespace FreightTransportFleet.Domain.Entities;

public partial class Maintenance
{
    /// <summary>
    /// Отображаемое имя транспортного средства: госномер марка модель
    /// </summary>
    public string TransportDisplay
    {
        get
        {
            var v = Vehicle;
            if (v == null) return string.Empty;
            return $"{v.PlateNumber} {v.Brand} {v.Model}";
        }
    }
}
