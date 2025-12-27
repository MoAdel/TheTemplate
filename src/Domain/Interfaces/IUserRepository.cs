using Domain.Entities;

namespace Domain.Interfaces;

/// <summary>
/// User repository interface
/// Can add user-specific queries here
/// </summary>
public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
}

