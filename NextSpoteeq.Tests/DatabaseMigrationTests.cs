using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using NextSpoteeq.Data;

namespace NextSpoteeq.Tests;

public sealed class DatabaseMigrationTests
{
    [Fact]
    public void InitialMigrationCreatesPostgreSqlSchema()
    {
        var options = new DbContextOptionsBuilder<NextSpoteeqDbContext>()
            .UseNpgsql("Host=localhost;Database=nextspoteeq;Username=postgres")
            .Options;

        using var context = new NextSpoteeqDbContext(options);
        var migrator = context.GetService<IMigrator>();
        var script = migrator.GenerateScript(
            fromMigration: null,
            toMigration: "20261212083839_InitialCreate");

        Assert.Contains("CREATE EXTENSION IF NOT EXISTS pg_trgm;", script);
        Assert.Contains("CREATE TABLE users (", script);
        Assert.Contains("CREATE TABLE podcast_episodes (", script);
        Assert.Contains("CREATE INDEX artists_name_idx ON artists (lower(name));", script);
        Assert.Contains(
            "CREATE UNIQUE INDEX users_email_uq ON users (lower(email));",
            script);
        Assert.Contains(
            "CREATE UNIQUE INDEX playlist_tracks_playlist_id_position_key ON playlist_tracks "
            + "(playlist_id, position) DEFERRABLE INITIALLY IMMEDIATE;",
            script);
        Assert.Contains(
            "CREATE INDEX tracks_title_idx ON tracks USING gin (title gin_trgm_ops);",
            script);
    }
}
