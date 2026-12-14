using System.Net;
using System.Net.Http.Json;
using Moq;
using NextSpoteeq.Server.Features.Genre.Query.GetAllGenres;
using NextSpoteeq.Server.Features.Genre.Query.GetGenreById;
using NextSpoteeq.Shared.DTOs.Genre;

namespace NextSpoteeq.Tests.Integration;

public class GenreEndpointTests : IClassFixture<ApiWebApplicationFactory>
{
    private readonly ApiWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public GenreEndpointTests(ApiWebApplicationFactory factory)
    {
        _factory = factory;
        _factory.SenderMock.Reset();
        _client = _factory.CreateClient();
    }

    #region GetAll

    [Fact]
    public async Task GetAllGenres_WhenCalled_ReturnsOkAndList()
    {
        // Arrange
        var genres = new List<GenreDto>
        {
            new() { Id = 1, Name = "Indie" },
            new() { Id = 2, Name = "Jazz" }
        };

        _factory.SenderMock
            .Setup(s => s.Send(It.IsAny<GetAllGenresQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(genres);

        // Act
        var response = await _client.GetAsync("/api/genre");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var payload = await response.Content.ReadFromJsonAsync<List<GenreDto>>();
        Assert.NotNull(payload);
        Assert.Equal(2, payload.Count);
    }

    #endregion

    #region GetById

    [Fact]
    public async Task GetGenreById_WhenNotFound_Returns404()
    {
        // Arrange
        _factory.SenderMock
            .Setup(s => s.Send(new GetGenreByIdQuery(404), It.IsAny<CancellationToken>()))
            .ReturnsAsync((GenreDto?)null);

        // Act
        var response = await _client.GetAsync("/api/genre/404");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    #endregion
}
