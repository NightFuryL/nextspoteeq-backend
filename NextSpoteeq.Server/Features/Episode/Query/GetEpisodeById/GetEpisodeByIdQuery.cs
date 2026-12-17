using MediatR;
using NextSpoteeq.Shared.DTOs.Podcast;

namespace NextSpoteeq.Server.Features.Episode.Query.GetEpisodeById;

public record GetEpisodeByIdQuery(long EpisodeId) : IRequest<PodcastEpisodeDto?>;
