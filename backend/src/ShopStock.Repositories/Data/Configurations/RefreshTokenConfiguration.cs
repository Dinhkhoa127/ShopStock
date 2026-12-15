using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopStock.Repositories.Data.Conversions;
using ShopStock.Repositories.Entities;
using ShopStock.Repositories.Entities.Enums;

namespace ShopStock.Repositories.Data.Configurations;

internal sealed class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable(table =>
        {
            table.HasCheckConstraint("ck_refresh_tokens_client", SnakeCaseEnumConverter<ClientType>.CheckSql("client"));
            table.HasCheckConstraint(
                "ck_refresh_tokens_revoked_reason",
                SnakeCaseEnumConverter<RefreshTokenRevokedReason>.CheckSql("revoked_reason"));
        });

        builder.Property(token => token.TokenHash).HasMaxLength(64);
        builder.HasIndex(token => token.TokenHash).IsUnique();

        builder.Property(token => token.Client)
            .HasConversion(new SnakeCaseEnumConverter<ClientType>())
            .HasMaxLength(20);
        builder.Property(token => token.RevokedReason)
            .HasConversion(new SnakeCaseEnumConverter<RefreshTokenRevokedReason>())
            .HasMaxLength(20);

        builder.HasOne(token => token.User).WithMany()
            .HasForeignKey(token => token.UserId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(token => token.ReplacedBy).WithMany()
            .HasForeignKey(token => token.ReplacedById)
            .OnDelete(DeleteBehavior.Restrict);

        // Only active tokens are indexed: "revoke everything this user still has" stays fast as old rows pile up.
        builder.HasIndex(token => token.UserId).HasFilter("revoked_at IS NULL");
        builder.HasIndex(token => token.FamilyId);
    }
}
