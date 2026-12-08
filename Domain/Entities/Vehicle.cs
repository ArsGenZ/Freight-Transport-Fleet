using System;
using System.Collections.Generic;

namespace FreightTransportFleet.Domain.Entities;

/// <summary>
/// Автопарк: характеристики и состояние ТС
/// </summary>
public partial class Vehicle
{
    public int Id { get; set; }

    public string PlateNumber { get; set; } = null!;

    public string Brand { get; set; } = null!;

    public string Model { get; set; } = null!;

    public short Year { get; set; }

    public string Type { get; set; } = null!;

    public double CapacityKg { get; set; }

    public int Mileage { get; set; }

    public string? Vin { get; set; }

    public string Status { get; set; } = null!;

    public virtual ICollection<FuelTransaction> FuelTransactions { get; set; } = new List<FuelTransaction>();

    public virtual ICollection<Maintenance> Maintenances { get; set; } = new List<Maintenance>();

    public virtual ICollection<Trip> Trips { get; set; } = new List<Trip>();
}
