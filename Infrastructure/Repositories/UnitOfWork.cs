using FreightTransportFleet.Domain.Entities;
using FreightTransportFleet.Domain.Repositories;
using FreightTransportFleet.Infrastructure.Data;
using Npgsql;

namespace FreightTransportFleet.Infrastructure.Repositories;

/// <summary>
/// Единица работы — координирует все репозитории и сохраняет изменения в БД одной транзакцией.
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    /// Репозитории доступа к данным (создаются один раз в конструкторе)
    public IUserRepository Users { get; }
    public IRepository<Driver> Drivers { get; }
    public IVehicleRepository Vehicles { get; }
    public IRepository<Customer> Customers { get; }
    public ITripRepository Trips { get; }
    public IRepository<Maintenance> Maintenances { get; }
    public IRepository<FuelTransaction> FuelTransactions { get; }
    public IRepository<AuditLog> AuditLogs { get; }

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        Users = new UserRepository(context);
        Drivers = new Repository<Driver>(context);
        Vehicles = new VehicleRepository(context);
        Customers = new Repository<Customer>(context);
        Trips = new TripRepository(context);
        Maintenances = new Repository<Maintenance>(context);
        FuelTransactions = new Repository<FuelTransaction>(context);
        AuditLogs = new Repository<AuditLog>(context);
    }

    /// <summary>
    /// Сохраняет все изменения в базе данных.
    /// Обрабатывает конфликты и ошибки соединения с PostgreSQL.
    /// </summary>
    public async Task<int> SaveChangesAsync()
    {
        try
        {
            return await _context.SaveChangesAsync();
        }
        catch (Microsoft.EntityFrameworkCore.DbUpdateConcurrencyException ex)
        {
            throw new RepositoryException("Конфликт обновления: запись была изменена другим пользователем", ex);
        }
        catch (Microsoft.EntityFrameworkCore.DbUpdateException ex)
        {
            throw new RepositoryException("Ошибка сохранения в базе данных: нарушение ограничений или связей", ex);
        }
        catch (Npgsql.PostgresException ex)
        {
            throw new RepositoryException($"Ошибка PostgreSQL (код {ex.SqlState}): {ex.Message}", ex);
        }
        catch (Exception ex)
        {
            throw new RepositoryException("Неизвестная ошибка при сохранении изменений", ex);
        }
    }

    /// Освобождает контекст БД
    public void Dispose()
    {
        _context.Dispose();
        GC.SuppressFinalize(this);
    }
}
