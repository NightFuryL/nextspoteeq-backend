using MediatR;
using Microsoft.EntityFrameworkCore;
using NextSpoteeq.Data;
using NextSpoteeq.Server.Services.Audio;

namespace NextSpoteeq.Server.Features.Audio.Query.GetTrackStream;

public sealed class GetTrackStreamQueryHandler : IRequestHandler<GetTrackStreamQuery, AudioFileResult?>
{
    private readonly NextSpoteeqDbContext _dbContext;
    private readonly IAudioStorageService _audioStorageService;

    public GetTrackStreamQueryHandler(
        NextSpoteeqDbContext dbContext,
        IAudioStorageService audioStorageService)
    {
        _dbContext = dbContext;
        _audioStorageService = audioStorageService;
    }

    public async Task<AudioFileResult?> Handle(GetTrackStreamQuery request, CancellationToken cancellationToken)
    {
        var audioUrl = await _dbContext.Tracks
            .AsNoTracking()
            .Where(t => t.Id == request.TrackId)
            .Select(t => t.AudioUrl)
            .FirstOrDefaultAsync(cancellationToken);

        if (string.IsNullOrWhiteSpace(audioUrl))
        {
            return null;
        }

        return _audioStorageService.ResolveAudioFile(audioUrl);
    }
}
