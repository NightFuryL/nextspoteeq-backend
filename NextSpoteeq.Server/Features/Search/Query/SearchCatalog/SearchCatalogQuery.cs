using MediatR;
using NextSpoteeq.Shared.DTOs.Search;

namespace NextSpoteeq.Server.Features.Search.Query.SearchCatalog;

public record SearchCatalogQuery(
    string? Q,
    string? Genre,
    int? GenreId,
    string? Artist,
    long? ArtistId,
    int PageNumber = 1,
    int PageSize = 20) : IRequest<SearchResponseDto>;
