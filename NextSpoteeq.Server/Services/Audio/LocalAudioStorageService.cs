using NextSpoteeq.Server.Features.Audio.Query.GetTrackStream;

namespace NextSpoteeq.Server.Services.Audio;

public class LocalAudioStorageService : IAudioStorageService
{
    private const string AudioUploadsPrefix = "uploads/audio/";
    private readonly IWebHostEnvironment _environment;

    public LocalAudioStorageService(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public AudioFileResult? ResolveAudioFile(string audioUrl)
    {
        if (string.IsNullOrWhiteSpace(audioUrl))
        {
            return null;
        }

        var normalizedUrl = audioUrl
            .Trim()
            .Replace('\\', '/')
            .TrimStart('/');

        if (normalizedUrl.StartsWith(AudioUploadsPrefix, StringComparison.OrdinalIgnoreCase))
        {
            normalizedUrl = normalizedUrl[AudioUploadsPrefix.Length..];
        }

        if (string.IsNullOrWhiteSpace(normalizedUrl) || Path.IsPathRooted(normalizedUrl))
        {
            return null;
        }

        var webRoot = _environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot");
        var audioRoot = Path.GetFullPath(Path.Combine(webRoot, "uploads", "audio"));
        var audioRootWithSeparator = audioRoot.EndsWith(Path.DirectorySeparatorChar)
            ? audioRoot
            : audioRoot + Path.DirectorySeparatorChar;

        var relativePath = normalizedUrl.Replace('/', Path.DirectorySeparatorChar);
        var resolvedFullPath = Path.GetFullPath(Path.Combine(audioRoot, relativePath));

        if (!resolvedFullPath.StartsWith(audioRootWithSeparator, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        if (!File.Exists(resolvedFullPath))
        {
            return null;
        }

        var contentType = Path.GetExtension(resolvedFullPath).ToLowerInvariant() switch
        {
            ".mp3" => "audio/mpeg",
            ".ogg" => "audio/ogg",
            ".wav" => "audio/wav",
            ".m4a" => "audio/mp4",
            ".aac" => "audio/aac",
            ".flac" => "audio/flac",
            _ => "application/octet-stream"
        };

        return new AudioFileResult(resolvedFullPath, contentType);
    }
}
