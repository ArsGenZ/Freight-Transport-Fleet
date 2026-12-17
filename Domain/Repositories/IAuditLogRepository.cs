using FreightTransportFleet.Domain.Entities;

namespace FreightTransportFleet.Domain.Repositories;

/// <summary>
/// Репозиторий журнала аудита.
/// </summary>
public interface IAuditLogRepository : IRepository<AuditLog>
{
}
