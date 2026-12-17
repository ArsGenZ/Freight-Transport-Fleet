using System.Linq.Expressions;
using FreightTransportFleet.Domain.Entities;
using FreightTransportFleet.Domain.Repositories;
using FreightTransportFleet.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FreightTransportFleet.Infrastructure.Repositories;

/// <summary>
/// Универсальная реализация репозитория с базовыми операциями CRUD.
/// Все методы обрабатывают исключения EF Core и оборачивают их в RepositoryException.
/// </summary>
/// <typeparam name="T">Тип сущности.</typeparam>
public class Repository<T> : IRepository<T> where T : class
{
    private readonly AppDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public Repository(AppDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        try
        {
            return await _dbSet.AsNoTracking().ToListAsync();
        }
        catch (Exception ex)
        {
            throw new RepositoryException($"Ошибка при получении всех записей {typeof(T).Name}", ex);
        }
    }

    public async Task<T?> GetByIdAsync(int id)
    {
        try
        {
            return await _dbSet.AsNoTracking().FirstOrDefaultAsync(e => EF.Property<int>(e, "Id") == id);
        }
        catch (Exception ex)
        {
            throw new RepositoryException($"Ошибка при получении записи {typeof(T).Name} с Id={id}", ex);
        }
    }

    public async Task<IEnumerable<T>> FindAsync(System.Linq.Expressions.Expression<Func<T, bool>> predicate)
    {
        try
        {
            return await _dbSet.AsNoTracking().Where(predicate).ToListAsync();
        }
        catch (Exception ex)
        {
            throw new RepositoryException($"Ошибка при поиске записей {typeof(T).Name}", ex);
        }
    }

    public async Task AddAsync(T entity)
    {
        try
        {
            await _dbSet.AddAsync(entity);
        }
        catch (Exception ex)
        {
            throw new RepositoryException($"Ошибка при добавлении записи {typeof(T).Name}", ex);
        }
    }

    public async Task UpdateAsync(T entity)
    {
        try
        {
            _dbSet.Update(entity);
            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            throw new RepositoryException($"Ошибка при обновлении записи {typeof(T).Name}", ex);
        }
    }

    public async Task DeleteAsync(int id)
    {
        try
        {
            var entity = await _dbSet.FindAsync(id);
            if (entity == null)
            {
                throw new RepositoryException($"Запись {typeof(T).Name} с Id={id} не найдена");
            }
            _dbSet.Remove(entity);
        }
        catch (RepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new RepositoryException($"Ошибка при удалении записи {typeof(T).Name} с Id={id}", ex);
        }
    }

    public async Task<bool> ExistsAsync(int id)
    {
        try
        {
            return await _dbSet.AnyAsync(e => EF.Property<int>(e, "Id") == id);
        }
        catch (Exception ex)
        {
            throw new RepositoryException($"Ошибка при проверке существования записи {typeof(T).Name} с Id={id}", ex);
        }
    }
}
