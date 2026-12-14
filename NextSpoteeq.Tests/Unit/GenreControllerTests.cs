using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NextSpoteeq.Server.Controllers;
using NextSpoteeq.Server.Features.Genre.Query.GetAllGenres;
using NextSpoteeq.Server.Features.Genre.Query.GetGenreById;
using NextSpoteeq.Shared.DTOs.Genre;

namespace NextSpoteeq.Tests.Unit;

public class GenreControllerTests
{
    private readonly Mock<ISender> _senderMock;
    private readonly GenreController _controller;

    public GenreControllerTests()
    {
        _senderMock = new Mock<ISender>();
        _controller = new GenreController(_senderMock.Object);
    }

    #region GetAll

    [Fact]
    public async Task GetAll_WhenCalled_ReturnsOkWithGenres()
    {
        // Arrange
        var genres = new List<GenreDto>
        {
            new() { Id = 1, Name = "Electronic" },
            new() { Id = 2, Name = "Rock" }
        };

        _senderMock
            .Setup(s => s.Send(It.IsAny<GetAllGenresQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(genres);

        // Act
        var result = await _controller.GetAll(CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(StatusCodes.Status200OK, okResult.StatusCode);
        var payload = Assert.IsType<List<GenreDto>>(okResult.Value);
        Assert.Equal(2, payload.Count);
        _senderMock.Verify(s => s.Send(It.IsAny<GetAllGenresQuery>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    #endregion

    #region GetById

    [Fact]
    public async Task GetById_WhenGenreExists_ReturnsOkWithGenre()
    {
        // Arrange
        var genre = new GenreDto { Id = 1, Name = "Rock" };
        _senderMock
            .Setup(s => s.Send(new GetGenreByIdQuery(1), It.IsAny<CancellationToken>()))
            .ReturnsAsync(genre);

        // Act
        var result = await _controller.GetById(1, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var payload = Assert.IsType<GenreDto>(okResult.Value);
        Assert.Equal("Rock", payload.Name);
    }

    [Fact]
    public async Task GetById_WhenGenreDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        _senderMock
            .Setup(s => s.Send(new GetGenreByIdQuery(999), It.IsAny<CancellationToken>()))
            .ReturnsAsync((GenreDto?)null);

        // Act
        var result = await _controller.GetById(999, CancellationToken.None);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    #endregion
}
