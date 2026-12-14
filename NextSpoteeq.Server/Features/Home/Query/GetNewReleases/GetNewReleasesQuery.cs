using MediatR;
using NextSpoteeq.Shared.DTOs.Home;

namespace NextSpoteeq.Server.Features.Home.Query.GetNewReleases;

public record GetNewReleasesQuery(int Limit = 10) : IRequest<List<AlbumCardDto>>;
