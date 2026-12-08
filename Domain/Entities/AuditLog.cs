using System;
using System.Collections.Generic;

namespace FreightTransportFleet.Domain.Entities;

/// <summary>
/// Журнал действий пользователей
/// </summary>
public partial class AuditLog
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string Action { get; set; } = null!;

    public string EntityType { get; set; } = null!;

    public int EntityId { get; set; }

    public DateTime CreatedAt { get; set; }

    public string? Details { get; set; }

    public virtual User User { get; set; } = null!;
}
