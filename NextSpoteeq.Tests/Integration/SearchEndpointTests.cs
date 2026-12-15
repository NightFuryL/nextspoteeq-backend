using System.Net;
using System.Net.Http.Json;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NextSpoteeq.Server.Features.Search.Query.SearchCatalog;
using NextSpoteeq.Shared.Common;
using NextSpoteeq.Shared.DTOs.Search;

namespace NextSpoteeq.Tests.Integration;

public class SearchEndpointTests : IClassFixture<ApiWebApplicationFactory>
{
    private readonly ApiWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public SearchEndpointTests(ApiWebApplicationFactory factory)
    {
        _factory = factory;
        _factory.SenderMock.Reset();
        _client = _factory.CreateClient();
    }

    #region Search

    [Fact]
    public async Task Search_WithCombinedFiltersAndPagination_ReturnsOkAndSearchResponse()
    {
        // Arrange
        var expectedQuery = new SearchCatalogQuery("night", "Rock", 3, "Queen", 7, 2, 10);
        var expectedResponse = new SearchResponseDto
        {
            Tracks = new PageResponse<TrackSearchDto>
            {
                Items =
                [
                    new TrackSearchDto
                    {
                        Id = 42,
                        Title = "Night Song",
                        DurationSeconds = 215,
                        AudioUrl = "/uploads/audio/night.mp3",
                        AlbumId = 9,
                        AlbumTitle = "Midnight",
                        GenreId = 3,
                        GenreName = "Rock",
                        ArtistNames = ["Queen"]
                    }
                ],
                TotalCount = 25,
                PageNumber = 2,
                PageSize = 10
            },
            Artists =
            [
                new ArtistSearchDto { Id = 7, Name = "Queen" }
            ],
            Albums =
            [
                new AlbumSearchDto { Id = 9, Title = "Midnight", ArtistId = 7, ArtistName = "Queen" }
            ]
        };

        _factory.SenderMock
            .Setup(s => s.Send(expectedQuery, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var response = await _client.GetAsync("/api/search?q=night&genre=Rock&genreId=3&artist=Queen&artistId=7&pageNumber=2&pageSize=10");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var payload = await response.Content.ReadFromJsonAsync<SearchResponseDto>();
        Assert.NotNull(payload);
        Assert.Single(payload.Tracks.Items);
        Assert.Equal("Night Song", payload.Tracks.Items[0].Title);
        Assert.Equal(25, payload.Tracks.TotalCount);
        Assert.Equal(2, payload.Tracks.PageNumber);
        Assert.Equal(10, payload.Tracks.PageSize);
        Assert.Equal(3, payload.Tracks.TotalPages);
        Assert.Single(payload.Artists);
        Assert.Single(payload.Albums);
    }

    [Fact]
    public async Task Search_WithoutParameters_UsesDefaultPaginationAndReturnsOk()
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

        _factory.SenderMock
            .Setup(s => s.Send(expectedQuery, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var response = await _client.GetAsync("/api/search");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var payload = await response.Content.ReadFromJsonAsync<SearchResponseDto>();
        Assert.NotNull(payload);
        Assert.Empty(payload.Tracks.Items);
        Assert.Equal(1, payload.Tracks.PageNumber);
        Assert.Equal(20, payload.Tracks.PageSize);
    }

    [Fact]
    public async Task Search_WhenValidationExceptionThrown_ReturnsBadRequestProblemDetails()
    {
        // Arrange
        var failures = new List<ValidationFailure>
        {
            new("PageSize", "PageSize must be between 1 and 50.")
        };

        _factory.SenderMock
            .Setup(s => s.Send(It.IsAny<SearchCatalogQuery>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ValidationException(failures));

        // Act
        var response = await _client.GetAsync("/api/search?pageSize=100");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(problem);
        Assert.Equal(400, problem.Status);
        Assert.Equal("Validation error", problem.Title);
    }

    #endregion
}
