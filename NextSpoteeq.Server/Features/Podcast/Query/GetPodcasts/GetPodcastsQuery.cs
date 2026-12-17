using MediatR;
using NextSpoteeq.Shared.Common;
using NextSpoteeq.Shared.DTOs.Podcast;

namespace NextSpoteeq.Server.Features.Podcast.Query.GetPodcasts;

public record GetPodcastsQuery(
    string? Q,
    int PageNumber = 1,
    int PageSize = 20) : IRequest<PageResponse<PodcastDto>>;
