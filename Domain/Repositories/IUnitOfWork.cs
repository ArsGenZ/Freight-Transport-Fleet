using FreightTransportFleet.Domain.Entities;
using System.Threading.Tasks;

namespace FreightTransportFleet.Domain.Repositories;

/// <summary>
/// Единица работы — координирует репозитории и сохранение изменений в БД.
/// </summary>
public interface IUnitOfWork : IDisposable
{
    IUserRepository Users { get; }
    IRepository<Driver> Drivers { get; }
    IVehicleRepository Vehicles { get; }
    IRepository<Customer> Customers { get; }
    ITripRepository Trips { get; }
    IRepository<Maintenance> Maintenances { get; }
    IRepository<FuelTransaction> FuelTransactions { get; }
    IRepository<AuditLog> AuditLogs { get; }

    /// <summary>Сохранить все изменения в базе данных.</summary>
    Task<int> SaveChangesAsync();
}
