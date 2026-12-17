using MediatR;
using NextSpoteeq.Shared.Common;
using NextSpoteeq.Shared.DTOs.Podcast;

namespace NextSpoteeq.Server.Features.Podcast.Query.GetPodcastEpisodes;

public record GetPodcastEpisodesQuery(
    long PodcastId,
    int PageNumber = 1,
    int PageSize = 20) : IRequest<PageResponse<PodcastEpisodeDto>?>;
