using Microsoft.EntityFrameworkCore;
using NextSpoteeq.Data.Entities;

namespace NextSpoteeq.Data;

public sealed class NextSpoteeqDbContext(DbContextOptions<NextSpoteeqDbContext> options)
    : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Artist> Artists => Set<Artist>();
    public DbSet<Album> Albums => Set<Album>();
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<Track> Tracks => Set<Track>();
    public DbSet<TrackArtist> TrackArtists => Set<TrackArtist>();
    public DbSet<Playlist> Playlists => Set<Playlist>();
    public DbSet<PlaylistTrack> PlaylistTracks => Set<PlaylistTrack>();
    public DbSet<LikedTrack> LikedTracks => Set<LikedTrack>();
    public DbSet<Podcast> Podcasts => Set<Podcast>();
    public DbSet<PodcastEpisode> PodcastEpisodes => Set<PodcastEpisode>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(NextSpoteeqDbContext).Assembly);
    }
}
