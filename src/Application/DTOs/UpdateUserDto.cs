namespace Application.DTOs;

/// <summary>
/// DTO for updating an existing user
/// </summary>
public record UpdateUserDto
{
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
}

