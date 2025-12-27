using Application.DTOs;
using MediatR;

namespace Application.Commands.Users;

/// <summary>
/// Command for creating a new user
/// </summary>
public record CreateUserCommand : IRequest<UserDto>
{
    public string Email { get; init; } = string.Empty;
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
}

