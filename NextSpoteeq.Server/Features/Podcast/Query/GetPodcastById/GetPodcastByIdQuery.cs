using MediatR;
using NextSpoteeq.Shared.DTOs.Podcast;

namespace NextSpoteeq.Server.Features.Podcast.Query.GetPodcastById;

public record GetPodcastByIdQuery(long PodcastId) : IRequest<PodcastDetailsDto?>;
