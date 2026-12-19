using FreightTransportFleet.Domain.Entities;

namespace FreightTransportFleet.Domain.Repositories;

/// <summary>
/// Репозиторий технического обслуживания.
/// </summary>
public interface IMaintenanceRepository : IRepository<Maintenance>
{
    /// <summary>Получить все записи ТО вместе с транспортными средствами.</summary>
    Task<IEnumerable<Maintenance>> GetAllWithVehicleAsync();
}
