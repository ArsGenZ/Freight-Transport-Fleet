using FreightTransportFleet.Domain.Entities;
using FreightTransportFleet.Domain.Repositories;
using FreightTransportFleet.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FreightTransportFleet.Infrastructure.Repositories;

/// <summary>
/// Репозиторий транспортных средств с дополнительным поиском по госномеру.
/// </summary>
public class VehicleRepository : Repository<Vehicle>, IVehicleRepository
{
    public VehicleRepository(AppDbContext context) : base(context) { }

    public async Task<Vehicle?> GetByPlateNumberAsync(string plateNumber)
    {
        try
        {
            return await _dbSet.AsNoTracking()
                .FirstOrDefaultAsync(v => v.PlateNumber == plateNumber);
        }
        catch (Exception ex)
        {
            throw new RepositoryException($"Ошибка при поиске транспорта по госномеру '{plateNumber}'", ex);
        }
    }
}
