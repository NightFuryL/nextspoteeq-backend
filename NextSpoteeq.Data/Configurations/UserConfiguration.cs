using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NextSpoteeq.Data.Entities;

namespace NextSpoteeq.Data.Configurations;

internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users", table => table.HasCheckConstraint(
            "users_theme_check",
            "theme IN ('dark', 'light')"));

        builder.HasKey(user => user.Id);
        builder.Property(user => user.Id).HasColumnName("id").UseIdentityAlwaysColumn();
        builder.Property(user => user.Username).HasColumnName("username").HasMaxLength(50).IsRequired();
        builder.Property(user => user.Email).HasColumnName("email").HasMaxLength(255).IsRequired();
        builder.Property(user => user.PasswordHash).HasColumnName("password_hash").HasMaxLength(255).IsRequired();
        builder.Property(user => user.Theme).HasColumnName("theme").HasMaxLength(5).HasDefaultValue("dark");
        builder.Property(user => user.Volume).HasColumnName("volume").HasDefaultValue(75);
        builder.Property(user => user.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");

        builder.HasIndex(user => user.Username).IsUnique();
        builder.HasIndex(user => user.Email).HasDatabaseName("users_email_uq").IsUnique();
    }
}
