using FreightTransportFleet.Domain.Entities;

namespace FreightTransportFleet.Domain.Repositories;

/// <summary>
/// Репозиторий рейсов.
/// </summary>
public interface ITripRepository : IRepository<Trip>
{
    /// <summary>Найти рейсы по статусу.</summary>
    Task<IEnumerable<Trip>> GetByStatusAsync(string status);
}
