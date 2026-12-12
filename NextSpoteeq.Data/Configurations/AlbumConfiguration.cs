using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NextSpoteeq.Data.Entities;

namespace NextSpoteeq.Data.Configurations;

internal sealed class AlbumConfiguration : IEntityTypeConfiguration<Album>
{
    public void Configure(EntityTypeBuilder<Album> builder)
    {
        builder.ToTable("albums");
        builder.HasKey(album => album.Id);
        builder.Property(album => album.Id).HasColumnName("id").UseIdentityAlwaysColumn();
        builder.Property(album => album.ArtistId).HasColumnName("artist_id");
        builder.Property(album => album.Title).HasColumnName("title").HasMaxLength(200).IsRequired();
        builder.Property(album => album.ReleaseDate).HasColumnName("release_date");
        builder.Property(album => album.CoverUrl).HasColumnName("cover_url").HasColumnType("text");

        builder.HasIndex(album => album.ArtistId).HasDatabaseName("albums_artist_id_idx");
        builder.HasOne(album => album.Artist)
            .WithMany(artist => artist.Albums)
            .HasForeignKey(album => album.ArtistId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
