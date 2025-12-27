using MediatR;

namespace Application.Commands.Users;

/// <summary>
/// Command for deleting a user
/// </summary>
public record DeleteUserCommand : IRequest<Unit>
{
    public Guid Id { get; init; }
}

