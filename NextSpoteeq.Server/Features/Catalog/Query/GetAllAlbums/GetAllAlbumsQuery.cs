using MediatR;
using NextSpoteeq.Shared.DTOs.Catalog;

namespace NextSpoteeq.Server.Features.Catalog.Query.GetAllAlbums;

public sealed record GetAllAlbumsQuery() : IRequest<List<AlbumCatalogDto>>;
