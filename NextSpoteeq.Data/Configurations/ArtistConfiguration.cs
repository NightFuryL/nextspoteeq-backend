using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NextSpoteeq.Data.Entities;

namespace NextSpoteeq.Data.Configurations;

internal sealed class ArtistConfiguration : IEntityTypeConfiguration<Artist>
{
    public void Configure(EntityTypeBuilder<Artist> builder)
    {
        builder.ToTable("artists");
        builder.HasKey(artist => artist.Id);
        builder.Property(artist => artist.Id).HasColumnName("id").UseIdentityAlwaysColumn();
        builder.Property(artist => artist.Name).HasColumnName("name").HasMaxLength(150).IsRequired();
        builder.Property(artist => artist.Bio).HasColumnName("bio").HasColumnType("text");
        builder.Property(artist => artist.ImageUrl).HasColumnName("image_url").HasColumnType("text");

        builder.HasIndex(artist => artist.Name).HasDatabaseName("artists_name_idx");
    }
}
