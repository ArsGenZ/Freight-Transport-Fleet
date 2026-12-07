namespace FreightTransportFleet.Domain.Entities;

public class Maintenance
{
    public int Id { get; set; }
    public int VehicleId { get; set; }
    public string Type { get; set; } = "Maintenance"; // Maintenance / Repair / Inspection
    public DateTime Date { get; set; }
    public int MileageAtService { get; set; }
    public string? Description { get; set; }
    public decimal Cost { get; set; }
    public DateTime? NextServiceDate { get; set; }

    public virtual Vehicle Vehicle { get; set; } = null!;
}
