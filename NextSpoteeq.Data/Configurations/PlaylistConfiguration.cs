using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NextSpoteeq.Data.Entities;

namespace NextSpoteeq.Data.Configurations;

internal sealed class PlaylistConfiguration : IEntityTypeConfiguration<Playlist>
{
    public void Configure(EntityTypeBuilder<Playlist> builder)
    {
        builder.ToTable("playlists");
        builder.HasKey(playlist => playlist.Id);
        builder.Property(playlist => playlist.Id).HasColumnName("id").UseIdentityAlwaysColumn();
        builder.Property(playlist => playlist.UserId).HasColumnName("user_id");
        builder.Property(playlist => playlist.Title).HasColumnName("title").HasMaxLength(100).IsRequired();
        builder.Property(playlist => playlist.IsPublic).HasColumnName("is_public").HasDefaultValue(false);
        builder.Property(playlist => playlist.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");

        builder.HasIndex(playlist => playlist.UserId).HasDatabaseName("playlists_user_id_idx");
        builder.HasOne(playlist => playlist.User)
            .WithMany(user => user.Playlists)
            .HasForeignKey(playlist => playlist.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
