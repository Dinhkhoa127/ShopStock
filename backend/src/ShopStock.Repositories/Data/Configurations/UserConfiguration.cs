using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopStock.Repositories.Data.Conversions;
using ShopStock.Repositories.Entities;
using ShopStock.Repositories.Entities.Enums;

namespace ShopStock.Repositories.Data.Configurations;

internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    // The longest address an email system accepts (RFC 5321).
    private const int EmailMaxLength = 254;

    public void Configure(EntityTypeBuilder<User> builder)
    {
        // Identity names its tables and indexes itself (AspNetUsers, EmailIndex), so ours are set explicitly.
        builder.ToTable("users", table => table.HasCheckConstraint(
            "ck_users_role", SnakeCaseEnumConverter<UserRole>.CheckSql("role")));

        builder.Property(user => user.Email).HasMaxLength(EmailMaxLength).IsRequired();
        builder.Property(user => user.NormalizedEmail).HasMaxLength(EmailMaxLength).IsRequired();
        builder.Property(user => user.UserName).HasMaxLength(EmailMaxLength).IsRequired();
        builder.Property(user => user.NormalizedUserName).HasMaxLength(EmailMaxLength).IsRequired();
        builder.Property(user => user.PasswordHash).IsRequired();
        builder.Property(user => user.SecurityStamp).IsRequired();

        // Identity checks for a duplicate email in code only; the unique index also stops two requests at once.
        builder.HasIndex(user => user.NormalizedEmail).IsUnique().HasDatabaseName("ix_users_normalized_email");
        builder.HasIndex(user => user.NormalizedUserName).IsUnique().HasDatabaseName("ix_users_normalized_user_name");

        builder.Property(user => user.FullName).HasMaxLength(100);
        builder.Property(user => user.Role)
            .HasConversion(new SnakeCaseEnumConverter<UserRole>())
            .HasMaxLength(20);
    }
}

// Identity expects these three tables. They stay empty for now.
internal sealed class UserClaimConfiguration : IEntityTypeConfiguration<IdentityUserClaim<long>>
{
    public void Configure(EntityTypeBuilder<IdentityUserClaim<long>> builder) => builder.ToTable("user_claims");
}

internal sealed class UserLoginConfiguration : IEntityTypeConfiguration<IdentityUserLogin<long>>
{
    public void Configure(EntityTypeBuilder<IdentityUserLogin<long>> builder) => builder.ToTable("user_logins");
}

internal sealed class UserTokenConfiguration : IEntityTypeConfiguration<IdentityUserToken<long>>
{
    public void Configure(EntityTypeBuilder<IdentityUserToken<long>> builder) => builder.ToTable("user_tokens");
}
