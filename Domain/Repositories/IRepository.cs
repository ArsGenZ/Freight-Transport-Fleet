using System.Linq;
using System.Linq.Expressions;

namespace FreightTransportFleet.Domain.Repositories;

/// <summary>
/// Универсальный интерфейс репозитория с базовыми операциями CRUD.
/// </summary>
/// <typeparam name="T">Тип сущности.</typeparam>
public interface IRepository<T> where T : class
{
    /// <summary>Получить все сущности.</summary>
    Task<IEnumerable<T>> GetAllAsync(Func<IQueryable<T>, IQueryable<T>>? include = null);

    /// <summary>Получить сущность по идентификатору.</summary>
    Task<T?> GetByIdAsync(int id);

    /// <summary>Получить сущности по условию.</summary>
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);

    /// <summary>Добавить новую сущность.</summary>
    Task AddAsync(T entity);

    /// <summary>Обновить существующую сущность.</summary>
    Task UpdateAsync(T entity);

    /// <summary>Удалить сущность по идентификатору.</summary>
    Task DeleteAsync(int id);

    /// <summary>Проверка существования сущности по идентификатору.</summary>
    Task<bool> ExistsAsync(int id);
}
