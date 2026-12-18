using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using NextSpoteeq.Data;
using NextSpoteeq.Data.Entities;
using NextSpoteeq.Server.Features.Favorites.Command.AddTrackToFavorites;

namespace NextSpoteeq.Tests.Unit;

public sealed class FavoriteTrackHandlerTests
{
    [Fact]
    public async Task AddTrack_FirstTime_SavesOneRelation()
    {
        await using var fixture = await CreateFixtureAsync();
        var user = await fixture.CreateUserAsync("first");
        var track = await fixture.CreateTrackAsync("Track one");

        var handler = new AddTrackToFavoritesCommandHandler(fixture.Context);
        var result = await handler.Handle(
            new AddTrackToFavoritesCommand(user.Id, track.Id),
            CancellationToken.None);

        Assert.True(result.IsFavorite);
        Assert.Equal(track.Id, result.TrackId);
        Assert.Equal(
            1,
            await fixture.Context.LikedTracks.CountAsync(
                liked => liked.UserId == user.Id && liked.TrackId == track.Id));
    }

    [Fact]
    public async Task AddTrack_SecondTime_DoesNotCreateDuplicate()
    {
        await using var fixture = await CreateFixtureAsync();
        var user = await fixture.CreateUserAsync("repeat");
        var track = await fixture.CreateTrackAsync("Track repeat");

        var handler = new AddTrackToFavoritesCommandHandler(fixture.Context);
        await handler.Handle(
            new AddTrackToFavoritesCommand(user.Id, track.Id),
            CancellationToken.None);
        await handler.Handle(
            new AddTrackToFavoritesCommand(user.Id, track.Id),
            CancellationToken.None);

        Assert.Equal(
            1,
            await fixture.Context.LikedTracks.CountAsync(
                liked => liked.UserId == user.Id && liked.TrackId == track.Id));
    }

    [Fact]
    public async Task AddTrack_DifferentUsersAndTracks_SaveSeparateRelations()
    {
        await using var fixture = await CreateFixtureAsync();
        var firstUser = await fixture.CreateUserAsync("first");
        var secondUser = await fixture.CreateUserAsync("second");
        var firstTrack = await fixture.CreateTrackAsync("Track one");
        var secondTrack = await fixture.CreateTrackAsync("Track two");
        var handler = new AddTrackToFavoritesCommandHandler(fixture.Context);

        await handler.Handle(
            new AddTrackToFavoritesCommand(firstUser.Id, firstTrack.Id),
            CancellationToken.None);
        await handler.Handle(
            new AddTrackToFavoritesCommand(firstUser.Id, secondTrack.Id),
            CancellationToken.None);
        await handler.Handle(
            new AddTrackToFavoritesCommand(secondUser.Id, firstTrack.Id),
            CancellationToken.None);

        Assert.Equal(3, await fixture.Context.LikedTracks.CountAsync());
    }

    [Fact]
    public async Task AddTrack_UnknownTrack_ThrowsNotFound()
    {
        await using var fixture = await CreateFixtureAsync();
        var user = await fixture.CreateUserAsync("owner");
        var handler = new AddTrackToFavoritesCommandHandler(fixture.Context);

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            handler.Handle(
                new AddTrackToFavoritesCommand(user.Id, 999),
                CancellationToken.None));

        Assert.Equal(0, await fixture.Context.LikedTracks.CountAsync());
    }

    private static async Task<FavoriteFixture> CreateFixtureAsync()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        connection.CreateFunction<string, string>("btrim", value => value.Trim());
        connection.CreateFunction("now", () => DateTimeOffset.UtcNow.ToString("O"));

        var options = new DbContextOptionsBuilder<NextSpoteeqDbContext>()
            .UseSqlite(connection)
            .Options;
        var context = new NextSpoteeqDbContext(options);
        await context.Database.EnsureCreatedAsync();

        return new FavoriteFixture(connection, context);
    }

    private sealed class FavoriteFixture
        : IAsyncDisposable
    {
        private readonly SqliteConnection _connection;

        public FavoriteFixture(
            SqliteConnection connection,
            NextSpoteeqDbContext context)
        {
            _connection = connection;
            Context = context;
        }

        public NextSpoteeqDbContext Context { get; }

        public async Task<User> CreateUserAsync(string name)
        {
            var user = new User
            {
                Username = name,
                Email = $"{name}@example.test",
                PasswordHash = "hash"
            };
            Context.Users.Add(user);
            await Context.SaveChangesAsync();
            return user;
        }

        public async Task<Track> CreateTrackAsync(string title)
        {
            var track = new Track
            {
                Title = title,
                DurationSeconds = 180,
                AudioUrl = $"https://example.test/{title}.mp3"
            };
            Context.Tracks.Add(track);
            await Context.SaveChangesAsync();
            return track;
        }

        public async ValueTask DisposeAsync()
        {
            await Context.DisposeAsync();
            await _connection.DisposeAsync();
        }
    }
}
