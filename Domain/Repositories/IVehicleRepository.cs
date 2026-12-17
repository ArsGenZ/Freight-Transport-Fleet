using FreightTransportFleet.Domain.Entities;

namespace FreightTransportFleet.Domain.Repositories;

/// <summary>
/// Репозиторий транспортных средств.
/// </summary>
public interface IVehicleRepository : IRepository<Vehicle>
{
    /// <summary>Найти транспорт по госномеру.</summary>
    Task<Vehicle?> GetByPlateNumberAsync(string plateNumber);
}
