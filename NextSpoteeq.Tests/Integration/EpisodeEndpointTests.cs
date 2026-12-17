using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentValidation;
using FluentValidation.Results;
using Moq;
using NextSpoteeq.Server.Features.Audio.Query.GetTrackStream;
using NextSpoteeq.Server.Features.Episode.Query.GetEpisodeById;
using NextSpoteeq.Server.Features.Episode.Query.GetEpisodeStream;
using NextSpoteeq.Shared.DTOs.Podcast;

namespace NextSpoteeq.Tests.Integration;

public class EpisodeEndpointTests : IClassFixture<ApiWebApplicationFactory>, IDisposable
{
    private readonly ApiWebApplicationFactory _factory;
    private readonly HttpClient _client;
    private readonly string _tempFilePath;
    private readonly byte[] _fileBytes;

    public EpisodeEndpointTests(ApiWebApplicationFactory factory)
    {
        _factory = factory;
        _factory.SenderMock.Reset();
        _client = _factory.CreateClient();

        _fileBytes = new byte[4096];
        for (var i = 0; i < _fileBytes.Length; i++)
        {
            _fileBytes[i] = (byte)(i % 256);
        }

        _tempFilePath = Path.Combine(Path.GetTempPath(), $"NextSpoteeq_Episode_{Guid.NewGuid():N}.wav");
        File.WriteAllBytes(_tempFilePath, _fileBytes);
    }

    public void Dispose()
    {
        if (File.Exists(_tempFilePath))
        {
            File.Delete(_tempFilePath);
        }
    }

    #region GetById

    [Fact]
    public async Task GetEpisodeById_WhenExists_Returns200Ok()
    {
        // Arrange
        var episode = new PodcastEpisodeDto
        {
            Id = 1,
            PodcastId = 2,
            Title = "Pilot Episode",
            DurationSeconds = 1200,
            AudioUrl = "sample.wav"
        };

        _factory.SenderMock
            .Setup(s => s.Send(new GetEpisodeByIdQuery(1), It.IsAny<CancellationToken>()))
            .ReturnsAsync(episode);

        // Act
        var response = await _client.GetAsync("/api/episode/1");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var payload = await response.Content.ReadFromJsonAsync<PodcastEpisodeDto>();
        Assert.NotNull(payload);
        Assert.Equal("Pilot Episode", payload.Title);
    }

    [Fact]
    public async Task GetEpisodeById_WhenNotFound_Returns404NotFound()
    {
        // Arrange
        _factory.SenderMock
            .Setup(s => s.Send(new GetEpisodeByIdQuery(404), It.IsAny<CancellationToken>()))
            .ReturnsAsync((PodcastEpisodeDto?)null);

        // Act
        var response = await _client.GetAsync("/api/episode/404");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    #endregion

    #region StreamEpisode

    [Fact]
    public async Task StreamEpisode_WithoutRangeHeader_Returns200OkAndFullContent()
    {
        // Arrange
        _factory.SenderMock
            .Setup(s => s.Send(new GetEpisodeStreamQuery(1), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AudioFileResult(_tempFilePath, "audio/wav"));

        // Act
        var response = await _client.GetAsync("/api/episode/1/stream");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("bytes", response.Headers.AcceptRanges);
        Assert.Equal("audio/wav", response.Content.Headers.ContentType?.MediaType);

        var bytes = await response.Content.ReadAsByteArrayAsync();
        Assert.Equal(_fileBytes.Length, bytes.Length);
    }

    [Fact]
    public async Task StreamEpisode_WithRangeHeader_Returns206PartialContent()
    {
        // Arrange
        _factory.SenderMock
            .Setup(s => s.Send(new GetEpisodeStreamQuery(1), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AudioFileResult(_tempFilePath, "audio/wav"));

        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/episode/1/stream");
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
    public async Task StreamEpisode_WithOutOfRangeHeader_Returns416RangeNotSatisfiable()
    {
        // Arrange
        _factory.SenderMock
            .Setup(s => s.Send(new GetEpisodeStreamQuery(1), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AudioFileResult(_tempFilePath, "audio/wav"));

        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/episode/1/stream");
        request.Headers.Range = new RangeHeaderValue(999999, 1000000);

        // Act
        var response = await _client.SendAsync(request);

        // Assert
        Assert.Equal(HttpStatusCode.RequestedRangeNotSatisfiable, response.StatusCode);
    }

    [Fact]
    public async Task StreamEpisode_WhenNotFound_Returns404NotFound()
    {
        // Arrange
        _factory.SenderMock
            .Setup(s => s.Send(new GetEpisodeStreamQuery(404), It.IsAny<CancellationToken>()))
            .ReturnsAsync((AudioFileResult?)null);

        // Act
        var response = await _client.GetAsync("/api/episode/404/stream");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task StreamEpisode_WhenValidationFails_Returns400BadRequest()
    {
        // Arrange
        _factory.SenderMock
            .Setup(s => s.Send(new GetEpisodeStreamQuery(0), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ValidationException(
            [
                new ValidationFailure("EpisodeId", "Episode ID must be greater than 0.")
            ]));

        // Act
        var response = await _client.GetAsync("/api/episode/0/stream");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    #endregion
}
