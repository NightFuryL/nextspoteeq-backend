using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NextSpoteeq.Data.Entities;

namespace NextSpoteeq.Data.Configurations;

internal sealed class PodcastConfiguration : IEntityTypeConfiguration<Podcast>
{
    public void Configure(EntityTypeBuilder<Podcast> builder)
    {
        builder.ToTable("podcasts", table =>
        {
            table.HasCheckConstraint("podcasts_title_check", "btrim(title) <> ''");
            table.HasCheckConstraint("podcasts_author_check", "btrim(author) <> ''");
        });

        builder.HasKey(podcast => podcast.Id);
        builder.Property(podcast => podcast.Id).HasColumnName("id").UseIdentityAlwaysColumn();
        builder.Property(podcast => podcast.Title).HasColumnName("title").HasColumnType("text").IsRequired();
        builder.Property(podcast => podcast.Author).HasColumnName("author").HasColumnType("text").IsRequired();
        builder.Property(podcast => podcast.Description).HasColumnName("description").HasColumnType("text");
    }
}
