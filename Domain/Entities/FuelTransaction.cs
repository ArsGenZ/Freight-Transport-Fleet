namespace FreightTransportFleet.Domain.Entities;

public class FuelTransaction
{
    public int Id { get; set; }
    public int VehicleId { get; set; }
    public int DriverId { get; set; }
    public DateTime Date { get; set; }
    public string FuelType { get; set; } = "Diesel"; // Diesel / AI-92 / AI-95 / Gas
    public double QuantityLiters { get; set; }
    public decimal PricePerLiter { get; set; }
    public decimal TotalCost { get; set; }
    public int OdometerKm { get; set; }
    public string? Notes { get; set; }

    public virtual Vehicle Vehicle { get; set; } = null!;
    public virtual Driver Driver { get; set; } = null!;
}
