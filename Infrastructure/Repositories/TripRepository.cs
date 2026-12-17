using FreightTransportFleet.Domain.Entities;
using FreightTransportFleet.Domain.Repositories;
using FreightTransportFleet.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FreightTransportFleet.Infrastructure.Repositories;

/// <summary>
/// Репозиторий рейсов с дополнительным поиском по статусу.
/// </summary>
public class TripRepository : Repository<Trip>, ITripRepository
{
    public TripRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<Trip>> GetByStatusAsync(string status)
    {
        try
        {
            return await _dbSet.AsNoTracking()
                .Where(t => t.Status == status)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            throw new RepositoryException($"Ошибка при поиске рейсов по статусу '{status}'", ex);
        }
    }
}
