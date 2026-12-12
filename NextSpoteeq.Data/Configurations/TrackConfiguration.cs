using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NextSpoteeq.Data.Entities;

namespace NextSpoteeq.Data.Configurations;

internal sealed class TrackConfiguration : IEntityTypeConfiguration<Track>
{
    public void Configure(EntityTypeBuilder<Track> builder)
    {
        builder.ToTable("tracks", table =>
        {
            table.HasCheckConstraint("tracks_duration_sec_check", "duration_sec > 0");
            table.HasCheckConstraint("tracks_track_number_check", "track_number > 0");
        });

        builder.HasKey(track => track.Id);
        builder.Property(track => track.Id).HasColumnName("id").UseIdentityAlwaysColumn();
        builder.Property(track => track.AlbumId).HasColumnName("album_id");
        builder.Property(track => track.GenreId).HasColumnName("genre_id");
        builder.Property(track => track.Title).HasColumnName("title").HasMaxLength(200).IsRequired();
        builder.Property(track => track.DurationSeconds).HasColumnName("duration_sec");
        builder.Property(track => track.TrackNumber).HasColumnName("track_number");
        builder.Property(track => track.AudioUrl).HasColumnName("audio_url").HasColumnType("text").IsRequired();

        builder.HasIndex(track => new { track.AlbumId, track.TrackNumber }).IsUnique();
        builder.HasIndex(track => track.Title)
            .HasDatabaseName("tracks_title_idx")
            .HasMethod("gin")
            .HasOperators("gin_trgm_ops");
        builder.HasIndex(track => track.GenreId).HasDatabaseName("tracks_genre_id_idx");
        builder.HasOne(track => track.Album)
            .WithMany(album => album.Tracks)
            .HasForeignKey(track => track.AlbumId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(track => track.Genre)
            .WithMany(genre => genre.Tracks)
            .HasForeignKey(track => track.GenreId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
