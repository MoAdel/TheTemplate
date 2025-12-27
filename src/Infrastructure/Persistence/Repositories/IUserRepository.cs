using Domain.Entities;
using Domain.Interfaces;

namespace Infrastructure.Persistence.Repositories;

/// <summary>
/// User repository implementation
/// Implements IUserRepository from Domain layer
/// </summary>
public interface IUserRepository : Domain.Interfaces.IUserRepository
{
}

