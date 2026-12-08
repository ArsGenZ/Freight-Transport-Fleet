using System;
using System.Collections.Generic;

namespace FreightTransportFleet.Domain.Entities;

/// <summary>
/// Рейсы: заявка + путевой лист
/// </summary>
public partial class Trip
{
    public int Id { get; set; }

    public string TripNumber { get; set; } = null!;

    public DateTime DepartureDate { get; set; }

    /// <summary>
    /// NULL, если рейс ещё в пути
    /// </summary>
    public DateTime? ArrivalDate { get; set; }

    public string Status { get; set; } = null!;

    public int VehicleId { get; set; }

    public int DriverId { get; set; }

    public int CustomerId { get; set; }

    public string OriginCity { get; set; } = null!;

    public string DestinationCity { get; set; } = null!;

    public double DistanceKm { get; set; }

    public decimal Cost { get; set; }

    public string? Notes { get; set; }

    public virtual Customer Customer { get; set; } = null!;

    public virtual Driver Driver { get; set; } = null!;

    public virtual Vehicle Vehicle { get; set; } = null!;
}
