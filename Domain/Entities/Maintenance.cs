using System;
using System.Collections.Generic;

namespace FreightTransportFleet.Domain.Entities;

/// <summary>
/// ∆урнал технического обслуживани€ и ремонтов
/// </summary>
public partial class Maintenance
{
    public int Id { get; set; }

    public int VehicleId { get; set; }

    public string Type { get; set; } = null!;

    public DateTime ServiceDate { get; set; }

    public int MileageAtService { get; set; }

    public string? Description { get; set; }

    public decimal Cost { get; set; }

    public DateOnly? NextServiceDate { get; set; }

    public virtual Vehicle Vehicle { get; set; } = null!;
}
