using FreightTransportFleet.Domain.Entities;
using FreightTransportFleet.Domain.Repositories;
using FreightTransportFleet.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FreightTransportFleet.Infrastructure.Repositories;

/// <summary>
/// Репозиторий пользователей с дополнительным поиском по логину.
/// </summary>
public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(AppDbContext context) : base(context) { }

    public async Task<User?> GetByUsernameAsync(string username)
    {
        try
        {
            return await _dbSet.AsNoTracking()
                .FirstOrDefaultAsync(u => u.Username == username);
        }
        catch (Exception ex)
        {
            throw new RepositoryException($"Ошибка при поиске пользователя по логину '{username}'", ex);
        }
    }
}
