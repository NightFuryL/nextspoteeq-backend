using NextSpoteeq.Shared.Common;

namespace NextSpoteeq.Shared.DTOs.Search;

public record SearchResponseDto
{
    public PageResponse<TrackSearchDto> Tracks { get; init; } = new();

    public List<ArtistSearchDto> Artists { get; init; } = [];

    public List<AlbumSearchDto> Albums { get; init; } = [];
}
