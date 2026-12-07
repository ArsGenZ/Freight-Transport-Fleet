namespace FreightTransportFleet.Domain.Entities;

public class Vehicle
{
    public int Id { get; set; }
    public string PlateNumber { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    public string Type { get; set; } = "Truck"; // Truck / Semitrailer / Trailer / Van
    public double CapacityKg { get; set; }
    public int Mileage { get; set; }
    public string? Vin { get; set; }
    public string Status { get; set; } = "Active"; // Active / InMaintenance / Decommissioned
}
