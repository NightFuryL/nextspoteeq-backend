namespace NextSpoteeq.Shared.DTOs.Catalog;

/// <summary>Represents an artist's public catalog profile.</summary>
public sealed record ArtistCatalogDto
{
    public long Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public string? Bio { get; init; }

    public string? ImageUrl { get; init; }
}
