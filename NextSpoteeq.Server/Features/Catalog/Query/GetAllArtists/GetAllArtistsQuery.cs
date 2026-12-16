using MediatR;
using NextSpoteeq.Shared.DTOs.Catalog;

namespace NextSpoteeq.Server.Features.Catalog.Query.GetAllArtists;

public sealed record GetAllArtistsQuery() : IRequest<List<ArtistCatalogDto>>;
