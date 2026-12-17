using System.Net;
using System.Net.Http.Json;
using FluentValidation;
using FluentValidation.Results;
using Moq;
using NextSpoteeq.Server.Features.Podcast.Query.GetPodcastById;
using NextSpoteeq.Server.Features.Podcast.Query.GetPodcastEpisodes;
using NextSpoteeq.Server.Features.Podcast.Query.GetPodcasts;
using NextSpoteeq.Shared.Common;
using NextSpoteeq.Shared.DTOs.Podcast;

namespace NextSpoteeq.Tests.Integration;

public class PodcastEndpointTests : IClassFixture<ApiWebApplicationFactory>
{
    private readonly ApiWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public PodcastEndpointTests(ApiWebApplicationFactory factory)
    {
        _factory = factory;
        _factory.SenderMock.Reset();
        _client = _factory.CreateClient();
    }

    #region GetAll

    [Fact]
    public async Task GetPodcasts_WithFilterAndPagination_Returns200OkAndPageResponse()
    {
        // Arrange
        var expected = new PageResponse<PodcastDto>
        {
            Items =
            [
                new PodcastDto
                {
                    Id = 1,
                    Title = "C# Weekly",
                    Author = "Lev",
                    Description = "Backend tips",
                    EpisodesCount = 3
                }
            ],
            TotalCount = 5,
            PageNumber = 2,
            PageSize = 2
        };

        _factory.SenderMock
            .Setup(s => s.Send(new GetPodcastsQuery("C#", 2, 2), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        // Act
        var response = await _client.GetAsync("/api/podcast?q=C%23&pageNumber=2&pageSize=2");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var payload = await response.Content.ReadFromJsonAsync<PageResponse<PodcastDto>>();
        Assert.NotNull(payload);
        Assert.Single(payload.Items);
        Assert.Equal(5, payload.TotalCount);
        Assert.Equal(3, payload.TotalPages);
    }

    [Fact]
    public async Task GetPodcasts_WhenValidationFails_Returns400BadRequest()
    {
        // Arrange
        _factory.SenderMock
            .Setup(s => s.Send(new GetPodcastsQuery(null, 0, 100), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ValidationException(
            [
                new ValidationFailure("PageNumber", "PageNumber must be at least 1.")
            ]));

        // Act
        var response = await _client.GetAsync("/api/podcast?pageNumber=0&pageSize=100");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    #endregion

    #region GetById

    [Fact]
    public async Task GetPodcastById_WhenExists_Returns200OkWithEpisodes()
    {
        // Arrange
        var podcast = new PodcastDetailsDto
        {
            Id = 1,
            Title = "C# Weekly",
            Author = "Lev",
            Episodes =
            [
                new PodcastEpisodeDto
                {
                    Id = 2,
                    PodcastId = 1,
                    Title = "Episode 2",
                    PublishedAt = new DateTimeOffset(2026, 12, 10, 10, 0, 0, TimeSpan.Zero),
                    DurationSeconds = 1500,
                    AudioUrl = "sample.wav"
                }
            ]
        };

        _factory.SenderMock
            .Setup(s => s.Send(new GetPodcastByIdQuery(1), It.IsAny<CancellationToken>()))
            .ReturnsAsync(podcast);

        // Act
        var response = await _client.GetAsync("/api/podcast/1");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var payload = await response.Content.ReadFromJsonAsync<PodcastDetailsDto>();
        Assert.NotNull(payload);
        Assert.Equal("C# Weekly", payload.Title);
        Assert.Single(payload.Episodes);
    }

    [Fact]
    public async Task GetPodcastById_WhenNotFound_Returns404NotFound()
    {
        // Arrange
        _factory.SenderMock
            .Setup(s => s.Send(new GetPodcastByIdQuery(404), It.IsAny<CancellationToken>()))
            .ReturnsAsync((PodcastDetailsDto?)null);

        // Act
        var response = await _client.GetAsync("/api/podcast/404");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    #endregion

    #region GetEpisodes

    [Fact]
    public async Task GetPodcastEpisodes_WhenExists_Returns200OkAndPageResponse()
    {
        // Arrange
        var page = new PageResponse<PodcastEpisodeDto>
        {
            Items =
            [
                new PodcastEpisodeDto
                {
                    Id = 2,
                    PodcastId = 1,
                    Title = "Episode 2",
                    DurationSeconds = 1500,
                    AudioUrl = "sample.wav"
                }
            ],
            TotalCount = 1,
            PageNumber = 1,
            PageSize = 10
        };

        _factory.SenderMock
            .Setup(s => s.Send(new GetPodcastEpisodesQuery(1, 1, 10), It.IsAny<CancellationToken>()))
            .ReturnsAsync(page);

        // Act
        var response = await _client.GetAsync("/api/podcast/1/episodes?pageNumber=1&pageSize=10");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var payload = await response.Content.ReadFromJsonAsync<PageResponse<PodcastEpisodeDto>>();
        Assert.NotNull(payload);
        Assert.Single(payload.Items);
        Assert.Equal("Episode 2", payload.Items[0].Title);
    }

    [Fact]
    public async Task GetPodcastEpisodes_WhenPodcastNotFound_Returns404NotFound()
    {
        // Arrange
        _factory.SenderMock
            .Setup(s => s.Send(new GetPodcastEpisodesQuery(404, 1, 20), It.IsAny<CancellationToken>()))
            .ReturnsAsync((PageResponse<PodcastEpisodeDto>?)null);

        // Act
        var response = await _client.GetAsync("/api/podcast/404/episodes");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    #endregion
}
