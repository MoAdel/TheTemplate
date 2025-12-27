using Application.DTOs;
using MediatR;

namespace Application.Commands.Users;

/// <summary>
/// Command for activating a user
/// </summary>
public record ActivateUserCommand : IRequest<UserDto>
{
    public Guid Id { get; init; }
}

