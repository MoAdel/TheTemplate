using Application.DTOs;
using MediatR;

namespace Application.Queries.Users;

/// <summary>
/// Query for getting a user by ID
/// </summary>
public record GetUserByIdQuery : IRequest<UserDto?>
{
    public Guid Id { get; init; }
}

