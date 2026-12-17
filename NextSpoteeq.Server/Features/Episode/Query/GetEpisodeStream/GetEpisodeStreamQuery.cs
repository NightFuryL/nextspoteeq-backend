using MediatR;
using NextSpoteeq.Server.Features.Audio.Query.GetTrackStream;

namespace NextSpoteeq.Server.Features.Episode.Query.GetEpisodeStream;

public record GetEpisodeStreamQuery(long EpisodeId) : IRequest<AudioFileResult?>;
