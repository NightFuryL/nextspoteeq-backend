using NextSpoteeq.Server.Features.Audio.Query.GetTrackStream;

namespace NextSpoteeq.Server.Services.Audio;

public interface IAudioStorageService
{
    AudioFileResult? ResolveAudioFile(string audioUrl);
}
