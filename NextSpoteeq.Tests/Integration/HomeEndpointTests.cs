using System.Net;
using System.Net.Http.Json;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NextSpoteeq.Server.Features.Home.Query.GetNewReleases;
using NextSpoteeq.Server.Features.Home.Query.GetRecommendations;
using NextSpoteeq.Shared.DTOs.Home;

namespace NextSpoteeq.Tests.Integration;

public class HomeEndpointTests : IClassFixture<ApiWebApplicationFactory>
{
    private readonly ApiWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public HomeEndpointTests(ApiWebApplicationFactory factory)
    {
        _factory = factory;
        _factory.SenderMock.Reset();
        _client = _factory.CreateClient();
    }

    #region GetNewReleases

    [Fact]
    public async Task GetNewReleases_WhenValid_ReturnsOkAndAlbums()
    {
        // Arrange
        var albums = new List<AlbumCardDto>
        {
            new() { Id = 1, Title = "New Drop", ArtistId = 2, ArtistName = "Demo Artist" }
        };

        _factory.SenderMock
            .Setup(s => s.Send(new GetNewReleasesQuery(6), It.IsAny<CancellationToken>()))
            .ReturnsAsync(albums);

        // Act
        var response = await _client.GetAsync("/api/home/new-releases?limit=6");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var payload = await response.Content.ReadFromJsonAsync<List<AlbumCardDto>>();
        Assert.NotNull(payload);
        Assert.Single(payload);
        Assert.Equal("New Drop", payload[0].Title);
    }

    [Fact]
    public async Task GetNewReleases_WhenValidationExceptionThrown_ReturnsBadRequestProblemDetails()
    {
        // Arrange
        var failures = new List<ValidationFailure>
        {
            new("Limit", "Limit must be between 1 and 50")
        };

        _factory.SenderMock
            .Setup(s => s.Send(It.IsAny<GetNewReleasesQuery>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ValidationException(failures));

        // Act
        var response = await _client.GetAsync("/api/home/new-releases?limit=0");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(problem);
        Assert.Equal(400, problem.Status);
        Assert.Equal("Validation error", problem.Title);
    }

    #endregion

    #region GetRecommendations

    [Fact]
    public async Task GetRecommendations_WhenValid_ReturnsOkAndTracks()
    {
        // Arrange
        var tracks = new List<RecommendedTrackDto>
        {
            new() { Id = 7, Title = "Hit Song", DurationSeconds = 185, AudioUrl = "/audio/hit.mp3", LikesCount = 12 }
        };

        _factory.SenderMock
            .Setup(s => s.Send(new GetRecommendationsQuery(10), It.IsAny<CancellationToken>()))
            .ReturnsAsync(tracks);

        // Act
        var response = await _client.GetAsync("/api/home/recommendations");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var payload = await response.Content.ReadFromJsonAsync<List<RecommendedTrackDto>>();
        Assert.NotNull(payload);
        Assert.Single(payload);
        Assert.Equal("Hit Song", payload[0].Title);
    }

    #endregion
}
