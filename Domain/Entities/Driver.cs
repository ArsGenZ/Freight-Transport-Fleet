namespace FreightTransportFleet.Domain.Entities;

public class Driver
{
    public int Id { get; set; }
    public string LastName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string? MiddleName { get; set; }
    public string LicenseNumber { get; set; } = string.Empty;
    public DateTime LicenseExpiryDate { get; set; }
    public DateTime BirthDate { get; set; }
    public DateTime HireDate { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string Status { get; set; } = "Active"; // Active / OnVacation / Dismissed
}
