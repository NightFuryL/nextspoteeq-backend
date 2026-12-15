using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NextSpoteeq.Server.Controllers;
using NextSpoteeq.Server.Features.Audio.Query.GetTrackStream;

namespace NextSpoteeq.Tests.Unit;

public class TrackStreamControllerTests
{
    private readonly Mock<ISender> _senderMock;
    private readonly TrackStreamController _controller;

    public TrackStreamControllerTests()
    {
        _senderMock = new Mock<ISender>();
        _controller = new TrackStreamController(_senderMock.Object);
    }

    #region StreamTrack

    [Fact]
    public async Task StreamTrack_WhenTrackExists_ReturnsPhysicalFileWithRangeProcessingEnabled()
    {
        // Arrange
        var expected = new AudioFileResult(@"C:\audio\sample.wav", "audio/wav");

        _senderMock
            .Setup(s => s.Send(new GetTrackStreamQuery(1), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        // Act
        var result = await _controller.StreamTrack(1, CancellationToken.None);

        // Assert
        var fileResult = Assert.IsType<PhysicalFileResult>(result);
        Assert.Equal(expected.PhysicalPath, fileResult.FileName);
        Assert.Equal(expected.ContentType, fileResult.ContentType);
        Assert.True(fileResult.EnableRangeProcessing);
        _senderMock.Verify(s => s.Send(new GetTrackStreamQuery(1), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task StreamTrack_WhenTrackNotFound_ReturnsNotFound()
    {
        // Arrange
        _senderMock
            .Setup(s => s.Send(new GetTrackStreamQuery(404), It.IsAny<CancellationToken>()))
            .ReturnsAsync((AudioFileResult?)null);

        // Act
        var result = await _controller.StreamTrack(404, CancellationToken.None);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    #endregion

    #region Validator

    [Fact]
    public void Validator_WhenTrackIdIsValid_PassesValidation()
    {
        // Arrange
        var validator = new GetTrackStreamQueryValidator();

        // Act
        var result = validator.Validate(new GetTrackStreamQuery(1));

        // Assert
        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validator_WhenTrackIdIsZeroOrNegative_FailsValidation()
    {
        // Arrange
        var validator = new GetTrackStreamQueryValidator();

        // Act
        var zeroResult = validator.Validate(new GetTrackStreamQuery(0));
        var negativeResult = validator.Validate(new GetTrackStreamQuery(-5));

        // Assert
        Assert.False(zeroResult.IsValid);
        Assert.False(negativeResult.IsValid);
    }

    #endregion
}
