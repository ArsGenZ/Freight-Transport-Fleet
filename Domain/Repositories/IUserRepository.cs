using FreightTransportFleet.Domain.Entities;

namespace FreightTransportFleet.Domain.Repositories;

/// <summary>
/// Репозиторий пользователей (расширение универсального интерфейса).
/// </summary>
public interface IUserRepository : IRepository<User>
{
    /// <summary>Найти пользователя по логину.</summary>
    Task<User?> GetByUsernameAsync(string username);
}
