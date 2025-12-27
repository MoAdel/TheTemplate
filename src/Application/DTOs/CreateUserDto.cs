namespace Application.DTOs;

/// <summary>
/// DTO for creating a new user
/// </summary>
public record CreateUserDto
{
    public string Email { get; init; } = string.Empty;
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
}

