using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NextSpoteeq.Data.Entities;

namespace NextSpoteeq.Data.Configurations;

internal sealed class LikedTrackConfiguration : IEntityTypeConfiguration<LikedTrack>
{
    public void Configure(EntityTypeBuilder<LikedTrack> builder)
    {
        builder.ToTable("liked_tracks");
        builder.HasKey(link => new { link.UserId, link.TrackId });
        builder.Property(link => link.UserId).HasColumnName("user_id");
        builder.Property(link => link.TrackId).HasColumnName("track_id");
        builder.Property(link => link.LikedAt).HasColumnName("liked_at").HasDefaultValueSql("now()");

        builder.HasOne(link => link.User)
            .WithMany(user => user.LikedTracks)
            .HasForeignKey(link => link.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(link => link.Track)
            .WithMany(track => track.LikedTracks)
            .HasForeignKey(link => link.TrackId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
