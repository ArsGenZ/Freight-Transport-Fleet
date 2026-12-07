namespace FreightTransportFleet.Domain.Entities;

public class AuditLog
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Action { get; set; } = string.Empty; // Create / Update / Delete / Login
    public string EntityType { get; set; } = string.Empty; // Vehicle, Driver, Trip и т.д.
    public int EntityId { get; set; }
    public DateTime Timestamp { get; set; }
    public string? Details { get; set; }
}
