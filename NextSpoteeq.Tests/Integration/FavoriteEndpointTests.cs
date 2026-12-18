using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NextSpoteeq.Data;
using NextSpoteeq.Data.Entities;
using NextSpoteeq.Server.Services;
using NextSpoteeq.Shared.DTOs.Favorites;

namespace NextSpoteeq.Tests.Integration;

public sealed class FavoriteEndpointTests
{
    [Fact]
    public async Task AddTrack_WithAuthentication_SavesFavoriteAndIsIdempotent()
    {
        await using var factory = new FavoritesApiFactory();
        await factory.InitializeDatabaseAsync(SeedAsync);
        using var client = factory.CreateClient();

        var user = await GetUserAsync(factory, "favorite_user");
        var track = await GetTrackAsync(factory, "Favorite Track");
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", CreateToken(factory, user));

        using var first = await client.PostAsync(
            $"/api/favorites/{track.Id}",
            content: null);
        using var second = await client.PostAsync(
            $"/api/favorites/{track.Id}",
            content: null);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);

        var firstDto = await first.Content.ReadFromJsonAsync<FavoriteTrackDto>();
        Assert.True(firstDto?.IsFavorite);
        Assert.Equal(track.Id, firstDto?.TrackId);

        await using var scope = factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider
            .GetRequiredService<NextSpoteeqDbContext>();
        Assert.Equal(
            1,
            await dbContext.LikedTracks.CountAsync(
                liked => liked.UserId == user.Id && liked.TrackId == track.Id));
    }

    [Fact]
    public async Task AddTrack_WithoutAuthentication_Returns401()
    {
        await using var factory = new FavoritesApiFactory();
        await factory.InitializeDatabaseAsync(SeedAsync);
        using var client = factory.CreateClient();
        var track = await GetTrackAsync(factory, "Favorite Track");

        using var response = await client.PostAsync(
            $"/api/favorites/{track.Id}",
            content: null);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);

        await using var scope = factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider
            .GetRequiredService<NextSpoteeqDbContext>();
        Assert.Equal(0, await dbContext.LikedTracks.CountAsync());
    }

    [Fact]
    public async Task AddTrack_MissingTrack_Returns404()
    {
        await using var factory = new FavoritesApiFactory();
        await factory.InitializeDatabaseAsync(SeedAsync);
        using var client = factory.CreateClient();
        var user = await GetUserAsync(factory, "favorite_user");
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", CreateToken(factory, user));

        using var response = await client.PostAsync(
            "/api/favorites/999",
            content: null);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

        await using var scope = factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider
            .GetRequiredService<NextSpoteeqDbContext>();
        Assert.Equal(0, await dbContext.LikedTracks.CountAsync());
    }

    [Fact]
    public async Task AddTrack_InvalidTrackId_Returns400()
    {
        await using var factory = new FavoritesApiFactory();
        await factory.InitializeDatabaseAsync(SeedAsync);
        using var client = factory.CreateClient();
        var user = await GetUserAsync(factory, "favorite_user");
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", CreateToken(factory, user));

        using var response = await client.PostAsync(
            "/api/favorites/0",
            content: null);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task AddTrack_DifferentUsers_SaveSeparateRelations()
    {
        await using var factory = new FavoritesApiFactory();
        await factory.InitializeDatabaseAsync(SeedAsync);
        using var firstClient = factory.CreateClient();
        using var secondClient = factory.CreateClient();

        var firstUser = await GetUserAsync(factory, "favorite_user");
        var secondUser = await GetUserAsync(factory, "second_user");
        var track = await GetTrackAsync(factory, "Favorite Track");
        firstClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", CreateToken(factory, firstUser));
        secondClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", CreateToken(factory, secondUser));

        var firstRequest = firstClient.PostAsync(
            $"/api/favorites/{track.Id}",
            content: null);
        var secondRequest = secondClient.PostAsync(
            $"/api/favorites/{track.Id}",
            content: null);
        var responses = await Task.WhenAll(firstRequest, secondRequest);
        using var firstResponse = responses[0];
        using var secondResponse = responses[1];

        Assert.Equal(HttpStatusCode.OK, firstResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, secondResponse.StatusCode);

        await using var scope = factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider
            .GetRequiredService<NextSpoteeqDbContext>();
        Assert.Equal(2, await dbContext.LikedTracks.CountAsync());
        Assert.True(await dbContext.LikedTracks.AnyAsync(
            liked => liked.UserId == firstUser.Id && liked.TrackId == track.Id));
        Assert.True(await dbContext.LikedTracks.AnyAsync(
            liked => liked.UserId == secondUser.Id && liked.TrackId == track.Id));
    }

    [Fact]
    public async Task AddTrack_ConcurrentRequests_CreateOnlyOneRelation()
    {
        await using var factory = new FavoritesApiFactory();
        await factory.InitializeDatabaseAsync(SeedAsync);
        using var firstClient = factory.CreateClient();
        using var secondClient = factory.CreateClient();

        var user = await GetUserAsync(factory, "favorite_user");
        var track = await GetTrackAsync(factory, "Favorite Track");
        firstClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", CreateToken(factory, user));
        secondClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", CreateToken(factory, user));

        var firstRequest = firstClient.PostAsync(
            $"/api/favorites/{track.Id}",
            content: null);
        var secondRequest = secondClient.PostAsync(
            $"/api/favorites/{track.Id}",
            content: null);
        var responses = await Task.WhenAll(firstRequest, secondRequest);
        using var firstResponse = responses[0];
        using var secondResponse = responses[1];

        Assert.Equal(HttpStatusCode.OK, firstResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, secondResponse.StatusCode);

        await using var scope = factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider
            .GetRequiredService<NextSpoteeqDbContext>();
        Assert.Equal(
            1,
            await dbContext.LikedTracks.CountAsync(
                liked => liked.UserId == user.Id && liked.TrackId == track.Id));
    }

    private static async Task SeedAsync(
        NextSpoteeqDbContext dbContext,
        CancellationToken cancellationToken)
    {
        dbContext.Users.AddRange(
            new User
            {
                Username = "favorite_user",
                Email = "favorite@example.test",
                PasswordHash = "hash"
            },
            new User
            {
                Username = "second_user",
                Email = "second@example.test",
                PasswordHash = "hash"
            });
        dbContext.Tracks.Add(
            new Track
            {
                Title = "Favorite Track",
                DurationSeconds = 180,
                AudioUrl = "https://example.test/favorite.mp3"
            });
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static async Task<User> GetUserAsync(
        FavoritesApiFactory factory,
        string username)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider
            .GetRequiredService<NextSpoteeqDbContext>();
        return await dbContext.Users.SingleAsync(user => user.Username == username);
    }

    private static async Task<Track> GetTrackAsync(
        FavoritesApiFactory factory,
        string title)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider
            .GetRequiredService<NextSpoteeqDbContext>();
        return await dbContext.Tracks.SingleAsync(track => track.Title == title);
    }

    private static string CreateToken(FavoritesApiFactory factory, User user)
    {
        using var scope = factory.Services.CreateScope();
        var tokenService = scope.ServiceProvider
            .GetRequiredService<IJwtTokenService>();
        return tokenService.CreateToken(user);
    }
}
