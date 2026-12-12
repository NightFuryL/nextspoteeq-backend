using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NextSpoteeq.Data.Entities;

namespace NextSpoteeq.Data.Configurations;

internal sealed class GenreConfiguration : IEntityTypeConfiguration<Genre>
{
    public void Configure(EntityTypeBuilder<Genre> builder)
    {
        builder.ToTable("genres");
        builder.HasKey(genre => genre.Id);
        builder.Property(genre => genre.Id).HasColumnName("id").UseIdentityAlwaysColumn();
        builder.Property(genre => genre.Name).HasColumnName("name").HasMaxLength(50).IsRequired();
        builder.HasIndex(genre => genre.Name).IsUnique();
    }
}
