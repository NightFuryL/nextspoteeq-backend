namespace NextSpoteeq.Shared.DTOs.Playlist;

/// <summary>Playlist data returned by the API.</summary>
public sealed record PlaylistDto(
    long Id,
    long UserId,
    string Title,
    bool IsPublic,
    DateTimeOffset CreatedAt);
