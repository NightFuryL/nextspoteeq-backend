using Microsoft.AspNetCore.Hosting;
using Moq;
using NextSpoteeq.Server.Services.Audio;

namespace NextSpoteeq.Tests.Unit;

public class AudioStreamingServiceTests : IDisposable
{
    private readonly string _tempRoot;
    private readonly string _audioDir;
    private readonly LocalAudioStorageService _service;

    public AudioStreamingServiceTests()
    {
        _tempRoot = Path.Combine(Path.GetTempPath(), $"NextSpoteeq_AudioTests_{Guid.NewGuid():N}");
        _audioDir = Path.Combine(_tempRoot, "uploads", "audio");
        Directory.CreateDirectory(_audioDir);

        File.WriteAllBytes(Path.Combine(_audioDir, "track.mp3"), [1, 2, 3, 4]);
        File.WriteAllBytes(Path.Combine(_audioDir, "track.wav"), [1, 2, 3, 4]);
        File.WriteAllBytes(Path.Combine(_audioDir, "track.ogg"), [1, 2, 3, 4]);

        var siblingDir = Path.Combine(_tempRoot, "uploads", "audio-secret");
        Directory.CreateDirectory(siblingDir);
        File.WriteAllBytes(Path.Combine(siblingDir, "secret.wav"), [1, 2, 3, 4]);
        File.WriteAllText(Path.Combine(_tempRoot, "secret.txt"), "top-secret");

        var envMock = new Mock<IWebHostEnvironment>();
        envMock.SetupGet(e => e.WebRootPath).Returns(_tempRoot);
        envMock.SetupGet(e => e.ContentRootPath).Returns(_tempRoot);

        _service = new LocalAudioStorageService(envMock.Object);
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempRoot))
        {
            Directory.Delete(_tempRoot, recursive: true);
        }
    }

    #region ResolveAudioFile

    [Fact]
    public void ResolveAudioFile_WhenMp3FileExists_ReturnsPathAndAudioMpegContentType()
    {
        // Arrange
        var expectedPath = Path.GetFullPath(Path.Combine(_audioDir, "track.mp3"));

        // Act
        var result = _service.ResolveAudioFile("track.mp3");

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedPath, result.PhysicalPath);
        Assert.Equal("audio/mpeg", result.ContentType);
    }

    [Fact]
    public void ResolveAudioFile_WhenWavAndOggExist_ReturnsExpectedContentTypes()
    {
        // Arrange & Act
        var wavResult = _service.ResolveAudioFile("track.wav");
        var oggResult = _service.ResolveAudioFile("track.ogg");

        // Assert
        Assert.NotNull(wavResult);
        Assert.Equal("audio/wav", wavResult.ContentType);
        Assert.NotNull(oggResult);
        Assert.Equal("audio/ogg", oggResult.ContentType);
    }

    [Fact]
    public void ResolveAudioFile_WhenAudioUrlHasUploadsPrefix_ResolvesCorrectly()
    {
        // Arrange
        var expectedPath = Path.GetFullPath(Path.Combine(_audioDir, "track.wav"));

        // Act
        var result = _service.ResolveAudioFile("/uploads/audio/track.wav");

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedPath, result.PhysicalPath);
        Assert.Equal("audio/wav", result.ContentType);
    }

    [Fact]
    public void ResolveAudioFile_WhenFileDoesNotExist_ReturnsNull()
    {
        // Arrange & Act
        var result = _service.ResolveAudioFile("missing.mp3");

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void ResolveAudioFile_WhenPathTraversalAttempt_ReturnsNull()
    {
        // Arrange & Act
        var parentEscape = _service.ResolveAudioFile("../../secret.txt");
        var siblingEscape = _service.ResolveAudioFile("../audio-secret/secret.wav");

        // Assert
        Assert.Null(parentEscape);
        Assert.Null(siblingEscape);
    }

    [Fact]
    public void ResolveAudioFile_WhenAudioUrlIsEmptyOrWhitespace_ReturnsNull()
    {
        // Arrange & Act
        var emptyResult = _service.ResolveAudioFile(string.Empty);
        var whitespaceResult = _service.ResolveAudioFile("   ");

        // Assert
        Assert.Null(emptyResult);
        Assert.Null(whitespaceResult);
    }

    #endregion
}
