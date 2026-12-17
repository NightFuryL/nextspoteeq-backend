namespace NextSpoteeq.Shared.DTOs.Catalog;

/// <summary>Represents an album and its primary artist.</summary>
public sealed record AlbumCatalogDto
{
    public long Id { get; init; }

    public string Title { get; init; } = string.Empty;

    public long ArtistId { get; init; }

    public string ArtistName { get; init; } = string.Empty;

    public DateOnly? ReleaseDate { get; init; }

    public string? CoverUrl { get; init; }
}
