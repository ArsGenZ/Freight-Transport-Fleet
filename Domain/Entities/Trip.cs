namespace FreightTransportFleet.Domain.Entities;

public class Trip
{
    public int Id { get; set; }
    public string TripNumber { get; set; } = string.Empty;
    public DateTime DepartureDate { get; set; }
    public DateTime? ArrivalDate { get; set; }
    public string Status { get; set; } = "Planned"; // Planned / InProgress / Completed / Cancelled
    public int VehicleId { get; set; }
    public int DriverId { get; set; }
    public int CustomerId { get; set; }
    public string OriginCity { get; set; } = string.Empty;
    public string DestinationCity { get; set; } = string.Empty;
    public double DistanceKm { get; set; }
    public decimal Cost { get; set; }
    public string? Notes { get; set; }

    public virtual Vehicle Vehicle { get; set; } = null!;
    public virtual Driver Driver { get; set; } = null!;
    public virtual Customer Customer { get; set; } = null!;
}
