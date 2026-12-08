using System;
using System.Collections.Generic;

namespace FreightTransportFleet.Domain.Entities;

/// <summary>
/// Водители: документы, стаж, статус
/// </summary>
public partial class Driver
{
    public int Id { get; set; }

    public string LastName { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string? MiddleName { get; set; }

    public string LicenseNumber { get; set; } = null!;

    public DateOnly LicenseExpiryDate { get; set; }

    public DateOnly BirthDate { get; set; }

    public DateOnly HireDate { get; set; }

    public string Phone { get; set; } = null!;

    public string Status { get; set; } = null!;

    public virtual ICollection<FuelTransaction> FuelTransactions { get; set; } = new List<FuelTransaction>();

    public virtual ICollection<Trip> Trips { get; set; } = new List<Trip>();
}
