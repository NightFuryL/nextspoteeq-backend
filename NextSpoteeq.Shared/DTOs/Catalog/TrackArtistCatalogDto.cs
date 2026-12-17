namespace NextSpoteeq.Shared.DTOs.Catalog;

/// <summary>Represents an artist credited on a catalog track.</summary>
public sealed record TrackArtistCatalogDto
{
    public long Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public string Role { get; init; } = string.Empty;
}
