using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NextSpoteeq.Server.Controllers;
using NextSpoteeq.Server.Features.Podcast.Query.GetPodcastById;
using NextSpoteeq.Server.Features.Podcast.Query.GetPodcastEpisodes;
using NextSpoteeq.Server.Features.Podcast.Query.GetPodcasts;
using NextSpoteeq.Shared.Common;
using NextSpoteeq.Shared.DTOs.Podcast;

namespace NextSpoteeq.Tests.Unit;

public class PodcastControllerTests
{
    private readonly Mock<ISender> _senderMock;
    private readonly PodcastController _controller;

    public PodcastControllerTests()
    {
        _senderMock = new Mock<ISender>();
        _controller = new PodcastController(_senderMock.Object);
    }

    #region GetAll

    [Fact]
    public async Task GetAll_WhenCalled_ReturnsOkWithPageResponse()
    {
        // Arrange
        var page = new PageResponse<PodcastDto>
        {
            Items =
            [
                new PodcastDto { Id = 1, Title = "Tech Talk", Author = "Alice", EpisodesCount = 10 },
                new PodcastDto { Id = 2, Title = "Music Daily", Author = "Bob", EpisodesCount = 5 }
            ],
            TotalCount = 2,
            PageNumber = 1,
            PageSize = 20
        };

        _senderMock
            .Setup(s => s.Send(new GetPodcastsQuery("tech", 1, 20), It.IsAny<CancellationToken>()))
            .ReturnsAsync(page);

        // Act
        var result = await _controller.GetAll("tech", 1, 20, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(StatusCodes.Status200OK, okResult.StatusCode);
        var payload = Assert.IsType<PageResponse<PodcastDto>>(okResult.Value);
        Assert.Equal(2, payload.Items.Count);
        Assert.Equal(2, payload.TotalCount);
        _senderMock.Verify(s => s.Send(new GetPodcastsQuery("tech", 1, 20), It.IsAny<CancellationToken>()), Times.Once);
    }

    #endregion

    #region GetById

    [Fact]
    public async Task GetById_WhenPodcastExists_ReturnsOkWithDetails()
    {
        // Arrange
        var podcast = new PodcastDetailsDto
        {
            Id = 1,
            Title = "Tech Talk",
            Author = "Alice",
            Description = "Weekly tech stories",
            Episodes =
            [
                new PodcastEpisodeDto
                {
                    Id = 10,
                    PodcastId = 1,
                    Title = "Episode 1",
                    DurationSeconds = 1800,
                    AudioUrl = "ep1.wav"
                }
            ]
        };

        _senderMock
            .Setup(s => s.Send(new GetPodcastByIdQuery(1), It.IsAny<CancellationToken>()))
            .ReturnsAsync(podcast);

        // Act
        var result = await _controller.GetById(1, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var payload = Assert.IsType<PodcastDetailsDto>(okResult.Value);
        Assert.Equal("Tech Talk", payload.Title);
        Assert.Single(payload.Episodes);
    }

    [Fact]
    public async Task GetById_WhenPodcastDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        _senderMock
            .Setup(s => s.Send(new GetPodcastByIdQuery(404), It.IsAny<CancellationToken>()))
            .ReturnsAsync((PodcastDetailsDto?)null);

        // Act
        var result = await _controller.GetById(404, CancellationToken.None);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    #endregion

    #region GetEpisodes

    [Fact]
    public async Task GetEpisodes_WhenPodcastExists_ReturnsOkWithPageResponse()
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
                    Title = "Latest Episode",
                    DurationSeconds = 1200,
                    AudioUrl = "ep2.wav"
                }
            ],
            TotalCount = 1,
            PageNumber = 1,
            PageSize = 10
        };

        _senderMock
            .Setup(s => s.Send(new GetPodcastEpisodesQuery(1, 1, 10), It.IsAny<CancellationToken>()))
            .ReturnsAsync(page);

        // Act
        var result = await _controller.GetEpisodes(1, 1, 10, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var payload = Assert.IsType<PageResponse<PodcastEpisodeDto>>(okResult.Value);
        Assert.Single(payload.Items);
        Assert.Equal("Latest Episode", payload.Items[0].Title);
    }

    [Fact]
    public async Task GetEpisodes_WhenPodcastDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        _senderMock
            .Setup(s => s.Send(new GetPodcastEpisodesQuery(404, 1, 20), It.IsAny<CancellationToken>()))
            .ReturnsAsync((PageResponse<PodcastEpisodeDto>?)null);

        // Act
        var result = await _controller.GetEpisodes(404, 1, 20, CancellationToken.None);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    #endregion
}
