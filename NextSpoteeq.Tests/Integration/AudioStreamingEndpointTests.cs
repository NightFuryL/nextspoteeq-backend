using System.Net;
using System.Net.Http.Headers;
using FluentValidation;
using FluentValidation.Results;
using Moq;
using NextSpoteeq.Server.Features.Audio.Query.GetTrackStream;

namespace NextSpoteeq.Tests.Integration;

public class AudioStreamingEndpointTests : IClassFixture<ApiWebApplicationFactory>, IDisposable
{
    private readonly ApiWebApplicationFactory _factory;
    private readonly HttpClient _client;
    private readonly string _tempFilePath;
    private readonly byte[] _fileBytes;

    public AudioStreamingEndpointTests(ApiWebApplicationFactory factory)
    {
        _factory = factory;
        _factory.SenderMock.Reset();
        _client = _factory.CreateClient();

        _fileBytes = new byte[4096];
        for (var i = 0; i < _fileBytes.Length; i++)
        {
            _fileBytes[i] = (byte)(i % 256);
        }

        _tempFilePath = Path.Combine(Path.GetTempPath(), $"NextSpoteeq_Stream_{Guid.NewGuid():N}.wav");
        File.WriteAllBytes(_tempFilePath, _fileBytes);
    }

    public void Dispose()
    {
        if (File.Exists(_tempFilePath))
        {
            File.Delete(_tempFilePath);
        }
    }

    #region StreamTrack

    [Fact]
    public async Task StreamTrack_WithoutRangeHeader_Returns200OkAndFullContent()
    {
        // Arrange
        _factory.SenderMock
            .Setup(s => s.Send(new GetTrackStreamQuery(1), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AudioFileResult(_tempFilePath, "audio/wav"));

        // Act
        var response = await _client.GetAsync("/api/track/1/stream");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("bytes", response.Headers.AcceptRanges);
        Assert.Equal("audio/wav", response.Content.Headers.ContentType?.MediaType);

        var bytes = await response.Content.ReadAsByteArrayAsync();
        Assert.Equal(_fileBytes.Length, bytes.Length);
    }

    [Fact]
    public async Task StreamTrack_WithRangeHeader_Returns206PartialContent()
    {
        // Arrange
        _factory.SenderMock
            .Setup(s => s.Send(new GetTrackStreamQuery(1), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AudioFileResult(_tempFilePath, "audio/wav"));

        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/track/1/stream");
        request.Headers.Range = new RangeHeaderValue(0, 1023);

        // Act
        var response = await _client.SendAsync(request);

        // Assert
        Assert.Equal(HttpStatusCode.PartialContent, response.StatusCode);
        Assert.NotNull(response.Content.Headers.ContentRange);
        Assert.Equal(0, response.Content.Headers.ContentRange.From);
        Assert.Equal(1023, response.Content.Headers.ContentRange.To);
        Assert.Equal(_fileBytes.Length, response.Content.Headers.ContentRange.Length);

        var bytes = await response.Content.ReadAsByteArrayAsync();
        Assert.Equal(1024, bytes.Length);
    }

    [Fact]
    public async Task StreamTrack_WithOutOfRangeHeader_Returns416RangeNotSatisfiable()
    {
        // Arrange
        _factory.SenderMock
            .Setup(s => s.Send(new GetTrackStreamQuery(1), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AudioFileResult(_tempFilePath, "audio/wav"));

        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/track/1/stream");
        request.Headers.Range = new RangeHeaderValue(999999, 1000000);

        // Act
        var response = await _client.SendAsync(request);

        // Assert
        Assert.Equal(HttpStatusCode.RequestedRangeNotSatisfiable, response.StatusCode);
    }

    [Fact]
    public async Task StreamTrack_WhenNotFound_Returns404NotFound()
    {
        // Arrange
        _factory.SenderMock
            .Setup(s => s.Send(new GetTrackStreamQuery(404), It.IsAny<CancellationToken>()))
            .ReturnsAsync((AudioFileResult?)null);

        // Act
        var response = await _client.GetAsync("/api/track/404/stream");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task StreamTrack_WhenValidationFails_Returns400BadRequest()
    {
        // Arrange
        _factory.SenderMock
            .Setup(s => s.Send(new GetTrackStreamQuery(0), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ValidationException(
            [
                new ValidationFailure("TrackId", "Track ID must be greater than 0.")
            ]));

        // Act
        var response = await _client.GetAsync("/api/track/0/stream");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    #endregion
}
