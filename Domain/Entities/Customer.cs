using System;
using System.Collections.Generic;

namespace FreightTransportFleet.Domain.Entities;

/// <summary>
/// Заказчики перевозок
/// </summary>
public partial class Customer
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? ContactPerson { get; set; }

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public string? Address { get; set; }

    public string? Inn { get; set; }

    public virtual ICollection<Trip> Trips { get; set; } = new List<Trip>();
}
