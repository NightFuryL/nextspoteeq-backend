namespace NextSpoteeq.Shared.DTOs.UserSettings;

public record UserSettingsDto
{
    public string Theme { get; init; } = "dark";

    public int Volume { get; init; } = 75;
}

