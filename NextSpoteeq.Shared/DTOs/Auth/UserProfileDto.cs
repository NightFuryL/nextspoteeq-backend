namespace NextSpoteeq.Shared.DTOs.Auth;

public record UserProfileDto
{
    public long Id { get; init; }

    public string Username { get; init; } = string.Empty;

    public string Email { get; init; } = string.Empty;

    public string Theme { get; init; } = string.Empty;
    public int Volume { get; init; } = 75;

    public DateTimeOffset CreatedAt { get; init; }
}
