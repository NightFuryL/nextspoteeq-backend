using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using NextSpoteeq.Data.Entities;
using NextSpoteeq.Server.Features.Catalog.Query.GetAllAlbums;
using NextSpoteeq.Server.Features.Catalog.Query.GetAllArtists;
using NextSpoteeq.Server.Features.Catalog.Query.GetAllTracks;
using NextSpoteeq.Shared.DTOs.Catalog;

namespace NextSpoteeq.Tests.Integration;

public sealed class CatalogEndpointTests : IClassFixture<ApiWebApplicationFactory>
{
    private readonly ApiWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public CatalogEndpointTests(ApiWebApplicationFactory factory)
    {
        _factory = factory;
        _factory.SenderMock.Reset();
        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task GetTracks_ReturnsCatalogTracksWithAlbumAndArtistDetails()
    {
        var tracks = new List<TrackCatalogDto>
        {
            new()
            {
                Id = 11,
                Title = "Catalog Track",
                DurationSeconds = 210,
                AlbumId = 4,
                AlbumTitle = "Catalog Album",
                CoverUrl = "https://example.test/cover.jpg",
                Artists =
                [
                    new TrackArtistCatalogDto { Id = 7, Name = "Lead Artist", Role = "main" },
                    new TrackArtistCatalogDto { Id = 8, Name = "Guest Artist", Role = "feat" }
                ]
            }
        };
        _factory.SenderMock
            .Setup(sender => sender.Send(
                It.IsAny<GetAllTracksQuery>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(tracks);

        using var response = await _client.GetAsync("/api/tracks");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var payload = await response.Content.ReadFromJsonAsync<List<TrackCatalogDto>>();
        var track = Assert.Single(payload!);
        Assert.Equal(11, track.Id);
        Assert.Equal(210, track.DurationSeconds);
        Assert.Equal("Catalog Album", track.AlbumTitle);
        Assert.Equal(
            ["Lead Artist", "Guest Artist"],
            track.Artists.Select(artist => artist.Name));
    }

    [Fact]
    public async Task GetAlbums_ReturnsAlbumsWithArtistAndReleaseDate()
    {
        var albums = new List<AlbumCatalogDto>
        {
            new()
            {
                Id = 4,
                Title = "Catalog Album",
                ArtistId = 7,
                ArtistName = "Lead Artist",
                ReleaseDate = new DateOnly(2024, 5, 1),
                CoverUrl = "https://example.test/cover.jpg"
            }
        };
        _factory.SenderMock
            .Setup(sender => sender.Send(
                It.IsAny<GetAllAlbumsQuery>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(albums);

        using var response = await _client.GetAsync("/api/albums");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var payload = await response.Content.ReadFromJsonAsync<List<AlbumCatalogDto>>();
        var album = Assert.Single(payload!);
        Assert.Equal("Catalog Album", album.Title);
        Assert.Equal("Lead Artist", album.ArtistName);
        Assert.Equal(new DateOnly(2024, 5, 1), album.ReleaseDate);
    }

    [Fact]
    public async Task GetArtists_ReturnsPublicArtistDetails()
    {
        var artists = new List<ArtistCatalogDto>
        {
            new()
            {
                Id = 7,
                Name = "Lead Artist",
                Bio = "Artist biography",
                ImageUrl = "https://example.test/artist.jpg"
            }
        };
        _factory.SenderMock
            .Setup(sender => sender.Send(
                It.IsAny<GetAllArtistsQuery>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(artists);

        using var response = await _client.GetAsync("/api/artists");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var payload = await response.Content.ReadFromJsonAsync<List<ArtistCatalogDto>>();
        var artist = Assert.Single(payload!);
        Assert.Equal("Lead Artist", artist.Name);
        Assert.Equal("Artist biography", artist.Bio);
        Assert.Equal("https://example.test/artist.jpg", artist.ImageUrl);
    }

    [Fact]
    public async Task GetCatalog_WhenQueriesReturnNoItems_ReturnsEmptyLists()
    {
        _factory.SenderMock
            .Setup(sender => sender.Send(
                It.IsAny<GetAllTracksQuery>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        _factory.SenderMock
            .Setup(sender => sender.Send(
                It.IsAny<GetAllAlbumsQuery>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        _factory.SenderMock
            .Setup(sender => sender.Send(
                It.IsAny<GetAllArtistsQuery>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        foreach (var route in new[] { "/api/tracks", "/api/albums", "/api/artists" })
        {
            using var response = await _client.GetAsync(route);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("[]", await response.Content.ReadAsStringAsync());
        }
    }

    [Fact]
    public void CatalogMappings_MapEntityFieldsAndTrackArtists()
    {
        var mapper = _factory.Services.GetRequiredService<AutoMapper.IMapper>();
        var leadArtist = new Artist { Id = 7, Name = "Lead Artist" };
        var guestArtist = new Artist { Id = 8, Name = "Guest Artist" };
        var album = new Album
        {
            Id = 4,
            Title = "Catalog Album",
            ArtistId = leadArtist.Id,
            Artist = leadArtist,
            CoverUrl = "https://example.test/cover.jpg",
            ReleaseDate = new DateOnly(2024, 5, 1)
        };
        var track = new Track
        {
            Id = 11,
            Title = "Catalog Track",
            DurationSeconds = 210,
            AlbumId = album.Id,
            Album = album
        };
        track.TrackArtists.Add(new TrackArtist
        {
            TrackId = 11,
            ArtistId = leadArtist.Id,
            Artist = leadArtist,
            Role = "main"
        });
        track.TrackArtists.Add(new TrackArtist
        {
            TrackId = 11,
            ArtistId = guestArtist.Id,
            Artist = guestArtist,
            Role = "feat"
        });

        var trackDto = mapper.Map<TrackCatalogDto>(track);
        var albumDto = mapper.Map<AlbumCatalogDto>(album);
        var artistDto = mapper.Map<ArtistCatalogDto>(
            new Artist { Id = 7, Name = "Lead Artist", Bio = "Artist biography" });

        Assert.Equal("Catalog Album", trackDto.AlbumTitle);
        Assert.Equal("https://example.test/cover.jpg", trackDto.CoverUrl);
        Assert.Equal(
            [("Guest Artist", "feat"), ("Lead Artist", "main")],
            trackDto.Artists.Select(artist => (artist.Name, artist.Role)));
        Assert.Equal("Lead Artist", albumDto.ArtistName);
        Assert.Equal(new DateOnly(2024, 5, 1), albumDto.ReleaseDate);
        Assert.Equal("Artist biography", artistDto.Bio);
    }
}
