namespace NextSpoteeq.Shared.DTOs.Catalog;

/// <summary>Represents a track and its public catalog details.</summary>
public sealed record TrackCatalogDto
{
    public long Id { get; init; }

    public string Title { get; init; } = string.Empty;

    public int DurationSeconds { get; init; }

    public long? AlbumId { get; init; }

    public string? AlbumTitle { get; init; }

    public string? CoverUrl { get; init; }

    public List<TrackArtistCatalogDto> Artists { get; init; } = [];
}
