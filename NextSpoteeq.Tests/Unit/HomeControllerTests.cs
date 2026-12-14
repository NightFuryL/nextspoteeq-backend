using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NextSpoteeq.Server.Controllers;
using NextSpoteeq.Server.Features.Home.Query.GetNewReleases;
using NextSpoteeq.Server.Features.Home.Query.GetRecommendations;
using NextSpoteeq.Shared.DTOs.Home;

namespace NextSpoteeq.Tests.Unit;

public class HomeControllerTests
{
    private readonly Mock<ISender> _senderMock;
    private readonly HomeController _controller;

    public HomeControllerTests()
    {
        _senderMock = new Mock<ISender>();
        _controller = new HomeController(_senderMock.Object);
    }

    #region GetNewReleases

    [Fact]
    public async Task GetNewReleases_WhenCalled_ReturnsOkWithAlbums()
    {
        // Arrange
        var albums = new List<AlbumCardDto>
        {
            new() { Id = 1, Title = "Latest Album", ArtistId = 5, ArtistName = "Artist A" }
        };

        _senderMock
            .Setup(s => s.Send(new GetNewReleasesQuery(5), It.IsAny<CancellationToken>()))
            .ReturnsAsync(albums);

        // Act
        var result = await _controller.GetNewReleases(5, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(StatusCodes.Status200OK, okResult.StatusCode);
        var payload = Assert.IsType<List<AlbumCardDto>>(okResult.Value);
        Assert.Single(payload);
        Assert.Equal("Latest Album", payload[0].Title);
    }

    #endregion

    #region GetRecommendations

    [Fact]
    public async Task GetRecommendations_WhenCalled_ReturnsOkWithTracks()
    {
        // Arrange
        var tracks = new List<RecommendedTrackDto>
        {
            new() { Id = 10, Title = "Top Track", DurationSeconds = 210, AudioUrl = "/audio/top.mp3", LikesCount = 42 }
        };

        _senderMock
            .Setup(s => s.Send(new GetRecommendationsQuery(10), It.IsAny<CancellationToken>()))
            .ReturnsAsync(tracks);

        // Act
        var result = await _controller.GetRecommendations(10, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(StatusCodes.Status200OK, okResult.StatusCode);
        var payload = Assert.IsType<List<RecommendedTrackDto>>(okResult.Value);
        Assert.Single(payload);
        Assert.Equal("Top Track", payload[0].Title);
    }

    #endregion
}
