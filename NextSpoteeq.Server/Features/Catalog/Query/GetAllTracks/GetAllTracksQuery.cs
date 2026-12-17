using MediatR;
using NextSpoteeq.Shared.DTOs.Catalog;

namespace NextSpoteeq.Server.Features.Catalog.Query.GetAllTracks;

public sealed record GetAllTracksQuery() : IRequest<List<TrackCatalogDto>>;
