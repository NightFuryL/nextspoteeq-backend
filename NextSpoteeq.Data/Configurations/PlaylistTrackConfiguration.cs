using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NextSpoteeq.Data.Entities;

namespace NextSpoteeq.Data.Configurations;

internal sealed class PlaylistTrackConfiguration : IEntityTypeConfiguration<PlaylistTrack>
{
    public void Configure(EntityTypeBuilder<PlaylistTrack> builder)
    {
        builder.ToTable("playlist_tracks", table =>
            table.HasCheckConstraint("playlist_tracks_position_check", "position > 0"));

        builder.HasKey(link => new { link.PlaylistId, link.TrackId });
        builder.Property(link => link.PlaylistId).HasColumnName("playlist_id");
        builder.Property(link => link.TrackId).HasColumnName("track_id");
        builder.Property(link => link.Position).HasColumnName("position");
        builder.Property(link => link.AddedAt).HasColumnName("added_at").HasDefaultValueSql("now()");

        builder.HasIndex(link => link.TrackId).HasDatabaseName("playlist_tracks_track_id_idx");
        builder.HasIndex(link => new { link.PlaylistId, link.Position })
            .HasDatabaseName("playlist_tracks_playlist_id_position_key")
            .IsUnique();
        builder.HasOne(link => link.Playlist)
            .WithMany(playlist => playlist.PlaylistTracks)
            .HasForeignKey(link => link.PlaylistId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(link => link.Track)
            .WithMany(track => track.PlaylistTracks)
            .HasForeignKey(link => link.TrackId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
