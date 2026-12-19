using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using NextSpoteeq.Data;
using NextSpoteeq.Data.Entities;
using NextSpoteeq.Server.Features.Playlist.Command.CreatePlaylist;
using NextSpoteeq.Server.Features.Playlist.Command.DeletePlaylist;
using NextSpoteeq.Server.Features.Playlist.Command.UpdatePlaylist;

namespace NextSpoteeq.Tests.Unit;

public sealed class PlaylistCommandHandlerTests
{
    [Fact]
    public async Task CreateAndUpdateKeepOwnerAndTracks()
    {
        await using var fixture = await CreateFixtureAsync();
        var user = await fixture.CreateUserAsync();
        var track = await fixture.CreateTrackAsync();
        var playlist = await fixture.CreatePlaylistAsync(user.Id);
        fixture.Context.PlaylistTracks.Add(new PlaylistTrack
        {
            PlaylistId = playlist.Id,
            TrackId = track.Id,
            Position = 1
        });
        await fixture.Context.SaveChangesAsync();

        var updateHandler = new UpdatePlaylistCommandHandler(fixture.Context);
        var updated = await updateHandler.Handle(
            new UpdatePlaylistCommand(
                playlist.Id,
                user.Id,
                "  Updated  ",
                true),
            CancellationToken.None);

        Assert.Equal(user.Id, updated.UserId);
        Assert.Equal("Updated", updated.Title);
        Assert.True(updated.IsPublic);
        Assert.Equal(1, await fixture.Context.PlaylistTracks.CountAsync());
        Assert.True(await fixture.Context.Tracks.AnyAsync(item => item.Id == track.Id));
    }

    [Fact]
    public async Task UpdateForeignPlaylistReturnsNotFound()
    {
        await using var fixture = await CreateFixtureAsync();
        var owner = await fixture.CreateUserAsync();
        var playlist = await fixture.CreatePlaylistAsync(owner.Id);
        var handler = new UpdatePlaylistCommandHandler(fixture.Context);

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            handler.Handle(
                new UpdatePlaylistCommand(
                    playlist.Id,
                    owner.Id + 100,
                    "Changed",
                    true),
                CancellationToken.None));

        fixture.Context.ChangeTracker.Clear();
        var unchanged = await fixture.Context.Playlists.SingleAsync();
        Assert.Equal("Original", unchanged.Title);
    }

    [Fact]
    public async Task DeleteRemovesPlaylistLinkButKeepsTrack()
    {
        await using var fixture = await CreateFixtureAsync();
        var user = await fixture.CreateUserAsync();
        var track = await fixture.CreateTrackAsync();
        var playlist = await fixture.CreatePlaylistAsync(user.Id);
        fixture.Context.PlaylistTracks.Add(new PlaylistTrack
        {
            PlaylistId = playlist.Id,
            TrackId = track.Id,
            Position = 1
        });
        await fixture.Context.SaveChangesAsync();

        var handler = new DeletePlaylistCommandHandler(fixture.Context);
        Assert.True(await handler.Handle(
            new DeletePlaylistCommand(playlist.Id, user.Id),
            CancellationToken.None));

        Assert.Equal(0, await fixture.Context.Playlists.CountAsync());
        Assert.Equal(0, await fixture.Context.PlaylistTracks.CountAsync());
        Assert.Equal(1, await fixture.Context.Tracks.CountAsync());
    }

    private static async Task<PlaylistFixture> CreateFixtureAsync()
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
        return new PlaylistFixture(connection, context);
    }

    private sealed class PlaylistFixture
        : IAsyncDisposable
    {
        private readonly SqliteConnection _connection;

        public PlaylistFixture(
            SqliteConnection connection,
            NextSpoteeqDbContext context)
        {
            _connection = connection;
            Context = context;
        }

        public NextSpoteeqDbContext Context { get; }

        public async Task<User> CreateUserAsync()
        {
            var user = new User
            {
                Username = "playlist_owner",
                Email = "owner@example.test",
                PasswordHash = "hash"
            };
            Context.Users.Add(user);
            await Context.SaveChangesAsync();
            return user;
        }

        public async Task<Track> CreateTrackAsync()
        {
            var track = new Track
            {
                Title = "Track",
                DurationSeconds = 180,
                AudioUrl = "https://example.test/track.mp3"
            };
            Context.Tracks.Add(track);
            await Context.SaveChangesAsync();
            return track;
        }

        public async Task<Data.Entities.Playlist> CreatePlaylistAsync(long userId)
        {
            var playlist = new Data.Entities.Playlist
            {
                UserId = userId,
                Title = "Original",
                IsPublic = false
            };
            Context.Playlists.Add(playlist);
            await Context.SaveChangesAsync();
            return playlist;
        }

        public async ValueTask DisposeAsync()
        {
            await Context.DisposeAsync();
            await _connection.DisposeAsync();
        }
    }
}
