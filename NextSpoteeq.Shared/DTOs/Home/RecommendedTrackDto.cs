namespace NextSpoteeq.Shared.DTOs.Home;

public record RecommendedTrackDto
{
    public long Id { get; init; }

    public string Title { get; init; } = string.Empty;

    public int DurationSeconds { get; init; }

    public string AudioUrl { get; init; } = string.Empty;

    public long? AlbumId { get; init; }

    public string? AlbumTitle { get; init; }

    public string? CoverUrl { get; init; }

    public string? GenreName { get; init; }

    public List<string> ArtistNames { get; init; } = [];

    public int LikesCount { get; init; }
}
