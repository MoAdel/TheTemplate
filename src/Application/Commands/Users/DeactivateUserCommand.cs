using Application.DTOs;
using MediatR;

namespace Application.Commands.Users;

/// <summary>
/// Command for deactivating a user
/// </summary>
public record DeactivateUserCommand : IRequest<UserDto>
{
    public Guid Id { get; init; }
}

