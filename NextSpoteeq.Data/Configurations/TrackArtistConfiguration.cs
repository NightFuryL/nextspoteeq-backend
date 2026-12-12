using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NextSpoteeq.Data.Entities;

namespace NextSpoteeq.Data.Configurations;

internal sealed class TrackArtistConfiguration : IEntityTypeConfiguration<TrackArtist>
{
    public void Configure(EntityTypeBuilder<TrackArtist> builder)
    {
        builder.ToTable("track_artists", table => table.HasCheckConstraint(
            "track_artists_role_check",
            "role IN ('main', 'feat')"));

        builder.HasKey(link => new { link.TrackId, link.ArtistId });
        builder.Property(link => link.TrackId).HasColumnName("track_id");
        builder.Property(link => link.ArtistId).HasColumnName("artist_id");
        builder.Property(link => link.Role).HasColumnName("role").HasMaxLength(10).HasDefaultValue("main");

        builder.HasIndex(link => link.ArtistId).HasDatabaseName("track_artists_artist_id_idx");
        builder.HasOne(link => link.Track)
            .WithMany(track => track.TrackArtists)
            .HasForeignKey(link => link.TrackId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(link => link.Artist)
            .WithMany(artist => artist.TrackArtists)
            .HasForeignKey(link => link.ArtistId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
