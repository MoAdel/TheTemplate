using Application.DTOs;
using MediatR;

namespace Application.Commands.Users;

/// <summary>
/// Command for updating an existing user
/// </summary>
public record UpdateUserCommand : IRequest<UserDto>
{
    public Guid Id { get; init; }
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
}

