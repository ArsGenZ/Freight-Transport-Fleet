namespace FreightTransportFleet.Domain.Entities;

public partial class FuelTransaction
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

    /// <summary>
    /// Отображаемое имя водителя: ФИО
    /// </summary>
    public string DriverDisplay
    {
        get
        {
            var d = Driver;
            if (d == null) return string.Empty;
            return $"{d.LastName} {d.FirstName} {d.MiddleName}".Trim();
        }
    }
}
