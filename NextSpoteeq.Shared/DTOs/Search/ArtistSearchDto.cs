namespace NextSpoteeq.Shared.DTOs.Search;

public record ArtistSearchDto
{
    public long Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public string? ImageUrl { get; init; }
}
