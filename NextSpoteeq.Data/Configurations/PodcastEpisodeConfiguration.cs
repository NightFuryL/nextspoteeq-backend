using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NextSpoteeq.Data.Entities;

namespace NextSpoteeq.Data.Configurations;

internal sealed class PodcastEpisodeConfiguration : IEntityTypeConfiguration<PodcastEpisode>
{
    public void Configure(EntityTypeBuilder<PodcastEpisode> builder)
    {
        builder.ToTable("podcast_episodes", table =>
        {
            table.HasCheckConstraint(
                "podcast_episodes_title_check",
                "btrim(title) <> ''");
            table.HasCheckConstraint(
                "podcast_episodes_duration_seconds_check",
                "duration_seconds > 0");
            table.HasCheckConstraint(
                "podcast_episodes_audio_url_check",
                "btrim(audio_url) <> ''");
        });

        builder.HasKey(episode => episode.Id);
        builder.Property(episode => episode.Id).HasColumnName("id").UseIdentityAlwaysColumn();
        builder.Property(episode => episode.PodcastId).HasColumnName("podcast_id");
        builder.Property(episode => episode.Title).HasColumnName("title").HasColumnType("text").IsRequired();
        builder.Property(episode => episode.PublishedAt).HasColumnName("published_at");
        builder.Property(episode => episode.DurationSeconds).HasColumnName("duration_seconds");
        builder.Property(episode => episode.AudioUrl).HasColumnName("audio_url").HasColumnType("text").IsRequired();

        builder.HasIndex(episode => episode.PodcastId).HasDatabaseName("podcast_episodes_podcast_id_idx");
        builder.HasOne(episode => episode.Podcast)
            .WithMany(podcast => podcast.Episodes)
            .HasForeignKey(episode => episode.PodcastId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
