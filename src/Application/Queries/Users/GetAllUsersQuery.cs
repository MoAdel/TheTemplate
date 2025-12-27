using Application.DTOs;
using MediatR;

namespace Application.Queries.Users;

/// <summary>
/// Query for getting all users
/// </summary>
public record GetAllUsersQuery : IRequest<IEnumerable<UserDto>>
{
}

