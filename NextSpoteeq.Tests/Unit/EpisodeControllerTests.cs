using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NextSpoteeq.Server.Controllers;
using NextSpoteeq.Server.Features.Audio.Query.GetTrackStream;
using NextSpoteeq.Server.Features.Episode.Query.GetEpisodeById;
using NextSpoteeq.Server.Features.Episode.Query.GetEpisodeStream;
using NextSpoteeq.Shared.DTOs.Podcast;

namespace NextSpoteeq.Tests.Unit;

public class EpisodeControllerTests
{
    private readonly Mock<ISender> _senderMock;
    private readonly EpisodeController _controller;

    public EpisodeControllerTests()
    {
        _senderMock = new Mock<ISender>();
        _controller = new EpisodeController(_senderMock.Object);
    }

    #region GetById

    [Fact]
    public async Task GetById_WhenEpisodeExists_ReturnsOkWithEpisode()
    {
        // Arrange
        var episode = new PodcastEpisodeDto
        {
            Id = 5,
            PodcastId = 1,
            Title = "Episode 5",
            DurationSeconds = 900,
            AudioUrl = "sample.wav"
        };

        _senderMock
            .Setup(s => s.Send(new GetEpisodeByIdQuery(5), It.IsAny<CancellationToken>()))
            .ReturnsAsync(episode);

        // Act
        var result = await _controller.GetById(5, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var payload = Assert.IsType<PodcastEpisodeDto>(okResult.Value);
        Assert.Equal(5, payload.Id);
        Assert.Equal("Episode 5", payload.Title);
    }

    [Fact]
    public async Task GetById_WhenEpisodeDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        _senderMock
            .Setup(s => s.Send(new GetEpisodeByIdQuery(404), It.IsAny<CancellationToken>()))
            .ReturnsAsync((PodcastEpisodeDto?)null);

        // Act
        var result = await _controller.GetById(404, CancellationToken.None);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    #endregion

    #region StreamEpisode

    [Fact]
    public async Task StreamEpisode_WhenEpisodeExists_ReturnsPhysicalFileWithRangeProcessingEnabled()
    {
        // Arrange
        var expected = new AudioFileResult(@"C:\audio\episode.wav", "audio/wav");

        _senderMock
            .Setup(s => s.Send(new GetEpisodeStreamQuery(1), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        // Act
        var result = await _controller.StreamEpisode(1, CancellationToken.None);

        // Assert
        var fileResult = Assert.IsType<PhysicalFileResult>(result);
        Assert.Equal(expected.PhysicalPath, fileResult.FileName);
        Assert.Equal(expected.ContentType, fileResult.ContentType);
        Assert.True(fileResult.EnableRangeProcessing);
        _senderMock.Verify(s => s.Send(new GetEpisodeStreamQuery(1), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task StreamEpisode_WhenEpisodeNotFound_ReturnsNotFound()
    {
        // Arrange
        _senderMock
            .Setup(s => s.Send(new GetEpisodeStreamQuery(404), It.IsAny<CancellationToken>()))
            .ReturnsAsync((AudioFileResult?)null);

        // Act
        var result = await _controller.StreamEpisode(404, CancellationToken.None);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    #endregion
}
