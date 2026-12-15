using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NextSpoteeq.Server.Controllers;
using NextSpoteeq.Server.Features.Search.Query.SearchCatalog;
using NextSpoteeq.Shared.Common;
using NextSpoteeq.Shared.DTOs.Search;

namespace NextSpoteeq.Tests.Unit;

public class SearchControllerTests
{
    private readonly Mock<ISender> _senderMock;
    private readonly SearchController _controller;

    public SearchControllerTests()
    {
        _senderMock = new Mock<ISender>();
        _controller = new SearchController(_senderMock.Object);
    }

    #region Search

    [Fact]
    public async Task Search_WithFiltersAndPagination_ReturnsOkWithSearchResponse()
    {
        // Arrange
        var expectedQuery = new SearchCatalogQuery("bohemian", "Rock", 2, "Queen", 5, 2, 10);
        var expectedResponse = new SearchResponseDto
        {
            Tracks = new PageResponse<TrackSearchDto>
            {
                Items =
                [
                    new TrackSearchDto
                    {
                        Id = 1,
                        Title = "Bohemian Rhapsody",
                        DurationSeconds = 354,
                        AudioUrl = "/uploads/audio/bohemian.mp3",
                        GenreId = 2,
                        GenreName = "Rock",
                        ArtistNames = ["Queen"]
                    }
                ],
                TotalCount = 15,
                PageNumber = 2,
                PageSize = 10
            },
            Artists =
            [
                new ArtistSearchDto { Id = 5, Name = "Queen" }
            ],
            Albums =
            [
                new AlbumSearchDto { Id = 3, Title = "A Night at the Opera", ArtistId = 5, ArtistName = "Queen" }
            ]
        };

        _senderMock
            .Setup(s => s.Send(expectedQuery, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.Search("bohemian", "Rock", 2, "Queen", 5, 2, 10, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(StatusCodes.Status200OK, okResult.StatusCode);
        var payload = Assert.IsType<SearchResponseDto>(okResult.Value);
        Assert.Single(payload.Tracks.Items);
        Assert.Equal("Bohemian Rhapsody", payload.Tracks.Items[0].Title);
        Assert.Equal(2, payload.Tracks.TotalPages);
        Assert.Single(payload.Artists);
        Assert.Single(payload.Albums);
        _senderMock.Verify(s => s.Send(expectedQuery, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Search_WithDefaultParameters_SendsDefaultPagination()
    {
        // Arrange
        var expectedQuery = new SearchCatalogQuery(null, null, null, null, null, 1, 20);
        var expectedResponse = new SearchResponseDto
        {
            Tracks = new PageResponse<TrackSearchDto>
            {
                Items = [],
                TotalCount = 0,
                PageNumber = 1,
                PageSize = 20
            }
        };

        _senderMock
            .Setup(s => s.Send(expectedQuery, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.Search(null, null, null, null, null);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(StatusCodes.Status200OK, okResult.StatusCode);
        var payload = Assert.IsType<SearchResponseDto>(okResult.Value);
        Assert.Empty(payload.Tracks.Items);
        Assert.Equal(0, payload.Tracks.TotalPages);
        _senderMock.Verify(s => s.Send(expectedQuery, It.IsAny<CancellationToken>()), Times.Once);
    }

    #endregion
}
