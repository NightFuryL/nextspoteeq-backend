using MediatR;

namespace NextSpoteeq.Server.Features.Audio.Query.GetTrackStream;

public sealed record GetTrackStreamQuery(long TrackId) : IRequest<AudioFileResult?>;
