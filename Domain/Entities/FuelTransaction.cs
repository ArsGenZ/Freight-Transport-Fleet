using System;
using System.Collections.Generic;

namespace FreightTransportFleet.Domain.Entities;

/// <summary>
/// Заправки: топливо, объём, стоимость, одометр
/// </summary>
public partial class FuelTransaction
{
    public int Id { get; set; }

    public int VehicleId { get; set; }

    public int DriverId { get; set; }

    public DateTime FuelDate { get; set; }

    /// <summary>
    /// Diesel=Дизель, AI92=АИ-92, AI95=АИ-95, Gas=Газ
    /// </summary>
    public string FuelType { get; set; } = null!;

    public double QuantityLiters { get; set; }

    public decimal PricePerLiter { get; set; }

    public decimal TotalCost { get; set; }

    public int OdometerKm { get; set; }

    public string? Notes { get; set; }

    public virtual Driver Driver { get; set; } = null!;

    public virtual Vehicle Vehicle { get; set; } = null!;
}
