using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NextSpoteeq.Data;
using NextSpoteeq.Data.Entities;
using NextSpoteeq.Server.Services;
using NextSpoteeq.Shared.DTOs.Playlist;

namespace NextSpoteeq.Tests.Integration;

public sealed class PlaylistEndpointTests
{
    [Fact]
    public async Task Create_WithValidData_Returns201AndSavesOwner()
    {
        await using var factory = new FavoritesApiFactory();
        await factory.InitializeDatabaseAsync(SeedUsersAsync);
        using var client = factory.CreateClient();
        var user = await GetUserAsync(factory);
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", CreateToken(factory, user));

        using var response = await client.PostAsJsonAsync(
            "/api/playlists",
            new CreatePlaylistRequest("  Road trip  ", true));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var dto = await response.Content.ReadFromJsonAsync<PlaylistDto>();
        Assert.NotNull(dto);
        Assert.Equal("Road trip", dto.Title);
        Assert.Equal(user.Id, dto.UserId);
        Assert.True(dto.IsPublic);
        Assert.StartsWith("/api/playlists/", response.Headers.Location?.ToString());

        await using var scope = factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider
            .GetRequiredService<NextSpoteeqDbContext>();
        var saved = await dbContext.Playlists.SingleAsync();
        Assert.Equal(user.Id, saved.UserId);
        Assert.Equal("Road trip", saved.Title);
    }

    [Fact]
    public async Task Create_WithInvalidTitle_Returns400AndDoesNotSave()
    {
        await using var factory = new FavoritesApiFactory();
        await factory.InitializeDatabaseAsync(SeedUsersAsync);
        using var client = factory.CreateClient();
        var user = await GetUserAsync(factory);
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", CreateToken(factory, user));

        using var response = await client.PostAsJsonAsync(
            "/api/playlists",
            new CreatePlaylistRequest("   ", false));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        await using var scope = factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider
            .GetRequiredService<NextSpoteeqDbContext>();
        Assert.Equal(0, await dbContext.Playlists.CountAsync());
    }

    [Fact]
    public async Task UpdateOwnPlaylist_Returns200AndKeepsOwnerAndTracks()
    {
        await using var factory = new FavoritesApiFactory();
        await factory.InitializeDatabaseAsync(SeedPlaylistAsync);
        using var client = factory.CreateClient();
        var owner = await GetUserAsync(factory);
        var playlist = await GetPlaylistAsync(factory);
        var track = await GetTrackAsync(factory);
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", CreateToken(factory, owner));

        using var response = await client.PutAsJsonAsync(
            $"/api/playlists/{playlist.Id}",
            new UpdatePlaylistRequest("  Updated  ", true));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var dto = await response.Content.ReadFromJsonAsync<PlaylistDto>();
        Assert.Equal("Updated", dto?.Title);
        Assert.Equal(owner.Id, dto?.UserId);

        await using var scope = factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider
            .GetRequiredService<NextSpoteeqDbContext>();
        var saved = await dbContext.Playlists
            .Include(item => item.PlaylistTracks)
            .SingleAsync();
        Assert.Equal(owner.Id, saved.UserId);
        Assert.True(saved.IsPublic);
        Assert.Single(saved.PlaylistTracks);
        Assert.True(await dbContext.Tracks.AnyAsync(item => item.Id == track.Id));
    }

    [Fact]
    public async Task UpdateForeignPlaylist_Returns404()
    {
        await using var factory = new FavoritesApiFactory();
        await factory.InitializeDatabaseAsync(SeedPlaylistAsync);
        using var client = factory.CreateClient();
        var owner = await GetUserAsync(factory);
        var foreignUser = await GetForeignUserAsync(factory);
        var playlist = await GetPlaylistAsync(factory);
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", CreateToken(factory, foreignUser));

        using var response = await client.PutAsJsonAsync(
            $"/api/playlists/{playlist.Id}",
            new UpdatePlaylistRequest("Changed", true));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

        await using var scope = factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider
            .GetRequiredService<NextSpoteeqDbContext>();
        var unchanged = await dbContext.Playlists.SingleAsync();
        Assert.Equal(owner.Id, unchanged.UserId);
        Assert.Equal("Original", unchanged.Title);
    }

    [Fact]
    public async Task DeleteOwnPlaylist_RemovesLinksAndKeepsTrack()
    {
        await using var factory = new FavoritesApiFactory();
        await factory.InitializeDatabaseAsync(SeedPlaylistAsync);
        using var client = factory.CreateClient();
        var owner = await GetUserAsync(factory);
        var playlist = await GetPlaylistAsync(factory);
        var track = await GetTrackAsync(factory);
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", CreateToken(factory, owner));

        using var response = await client.DeleteAsync(
            $"/api/playlists/{playlist.Id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        await using var scope = factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider
            .GetRequiredService<NextSpoteeqDbContext>();
        Assert.Equal(0, await dbContext.Playlists.CountAsync());
        Assert.Equal(0, await dbContext.PlaylistTracks.CountAsync());
        Assert.True(await dbContext.Tracks.AnyAsync(item => item.Id == track.Id));
    }

    [Fact]
    public async Task DeleteForeignPlaylist_Returns404AndKeepsPlaylist()
    {
        await using var factory = new FavoritesApiFactory();
        await factory.InitializeDatabaseAsync(SeedPlaylistAsync);
        using var client = factory.CreateClient();
        var foreignUser = await GetForeignUserAsync(factory);
        var playlist = await GetPlaylistAsync(factory);
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", CreateToken(factory, foreignUser));

        using var response = await client.DeleteAsync(
            $"/api/playlists/{playlist.Id}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        await using var scope = factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider
            .GetRequiredService<NextSpoteeqDbContext>();
        Assert.Equal(1, await dbContext.Playlists.CountAsync());
        Assert.Equal(1, await dbContext.PlaylistTracks.CountAsync());
    }

    [Theory]
    [InlineData("POST", "/api/playlists")]
    [InlineData("PUT", "/api/playlists/1")]
    [InlineData("DELETE", "/api/playlists/1")]
    public async Task MutatingEndpoint_WithoutAuthentication_Returns401(
        string method,
        string route)
    {
        await using var factory = new FavoritesApiFactory();
        await factory.InitializeDatabaseAsync(SeedUsersAsync);
        using var client = factory.CreateClient();
        using var request = new HttpRequestMessage(new HttpMethod(method), route);

        if (method is "POST" or "PUT")
        {
            request.Content = method == "POST"
                ? JsonContent.Create(new CreatePlaylistRequest("Test", true))
                : JsonContent.Create(new UpdatePlaylistRequest("Test", true));
        }

        using var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private static async Task SeedUsersAsync(
        NextSpoteeqDbContext dbContext,
        CancellationToken cancellationToken)
    {
        dbContext.Users.AddRange(
            new User
            {
                Username = "playlist_owner",
                Email = "owner@example.test",
                PasswordHash = "hash"
            },
            new User
            {
                Username = "foreign_user",
                Email = "foreign@example.test",
                PasswordHash = "hash"
            });
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static async Task SeedPlaylistAsync(
        NextSpoteeqDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var owner = new User
        {
            Username = "playlist_owner",
            Email = "owner@example.test",
            PasswordHash = "hash"
        };
        var foreignUser = new User
        {
            Username = "foreign_user",
            Email = "foreign@example.test",
            PasswordHash = "hash"
        };
        var artist = new Artist { Name = "Artist" };
        var album = new Album
        {
            Title = "Album",
            Artist = artist
        };
        var track = new Track
        {
            Title = "Track",
            DurationSeconds = 180,
            AudioUrl = "https://example.test/track.mp3",
            Album = album
        };
        var playlist = new Data.Entities.Playlist
        {
            User = owner,
            Title = "Original",
            IsPublic = false
        };
        dbContext.AddRange(owner, foreignUser, artist, album, track, playlist);
        await dbContext.SaveChangesAsync(cancellationToken);
        dbContext.PlaylistTracks.Add(new PlaylistTrack
        {
            PlaylistId = playlist.Id,
            TrackId = track.Id,
            Position = 1
        });
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static async Task<User> GetUserAsync(FavoritesApiFactory factory)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider
            .GetRequiredService<NextSpoteeqDbContext>();
        return await dbContext.Users
            .SingleAsync(user => user.Username == "playlist_owner");
    }

    private static async Task<User> GetForeignUserAsync(FavoritesApiFactory factory)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider
            .GetRequiredService<NextSpoteeqDbContext>();
        return await dbContext.Users
            .SingleAsync(user => user.Username == "foreign_user");
    }

    private static async Task<Data.Entities.Playlist> GetPlaylistAsync(
        FavoritesApiFactory factory)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider
            .GetRequiredService<NextSpoteeqDbContext>();
        return await dbContext.Playlists.SingleAsync();
    }

    private static async Task<Track> GetTrackAsync(FavoritesApiFactory factory)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider
            .GetRequiredService<NextSpoteeqDbContext>();
        return await dbContext.Tracks.SingleAsync();
    }

    private static string CreateToken(FavoritesApiFactory factory, User user)
    {
        using var scope = factory.Services.CreateScope();
        var tokenService = scope.ServiceProvider
            .GetRequiredService<IJwtTokenService>();
        return tokenService.CreateToken(user);
    }
}
