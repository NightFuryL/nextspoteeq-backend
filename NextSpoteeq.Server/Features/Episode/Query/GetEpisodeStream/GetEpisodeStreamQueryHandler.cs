using MediatR;
using Microsoft.EntityFrameworkCore;
using NextSpoteeq.Data;
using NextSpoteeq.Server.Features.Audio.Query.GetTrackStream;
using NextSpoteeq.Server.Services.Audio;

namespace NextSpoteeq.Server.Features.Episode.Query.GetEpisodeStream;

public class GetEpisodeStreamQueryHandler : IRequestHandler<GetEpisodeStreamQuery, AudioFileResult?>
{
    private readonly NextSpoteeqDbContext _dbContext;
    private readonly IAudioStorageService _audioStorageService;

    public GetEpisodeStreamQueryHandler(
        NextSpoteeqDbContext dbContext,
        IAudioStorageService audioStorageService)
    {
        _dbContext = dbContext;
        _audioStorageService = audioStorageService;
    }

    public async Task<AudioFileResult?> Handle(
        GetEpisodeStreamQuery request,
        CancellationToken cancellationToken)
    {
        var audioUrl = await _dbContext.PodcastEpisodes
            .AsNoTracking()
            .Where(e => e.Id == request.EpisodeId)
            .Select(e => e.AudioUrl)
            .FirstOrDefaultAsync(cancellationToken);

        if (string.IsNullOrWhiteSpace(audioUrl))
        {
            return null;
        }

        return _audioStorageService.ResolveAudioFile(audioUrl);
    }
}
