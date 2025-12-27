using Application.DTOs;

namespace Application.Interfaces;

/// <summary>
/// Service interface for user operations
/// </summary>
public interface IUserService
{
    Task<UserDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<UserDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<UserDto> CreateAsync(CreateUserDto createUserDto, CancellationToken cancellationToken = default);
    Task<UserDto> UpdateAsync(Guid id, UpdateUserDto updateUserDto, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<UserDto> ActivateAsync(Guid id, CancellationToken cancellationToken = default);
    Task<UserDto> DeactivateAsync(Guid id, CancellationToken cancellationToken = default);
}

