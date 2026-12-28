using SolidarityConnection.Users.Domain.Entities;
using SolidarityConnection.Users.Domain.Enums;
using SolidarityConnection.Users.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SolidarityConnection.Users.Infrastructure.Persistence.Configurations;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");

        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id).HasColumnName("id");

        builder.Property(u => u.FullName)
            .HasColumnName("full_name")
            .HasMaxLength(FullName.MaxLength)
            .HasConversion(v => v.Value, v => FullName.Create(v))
            .IsRequired();

        builder.Property(u => u.Email)
            .HasColumnName("email")
            .HasMaxLength(254)
            .HasConversion(v => v.Value, v => Email.Create(v))
            .IsRequired();

        builder.Property(u => u.Cpf)
            .HasColumnName("cpf")
            .HasMaxLength(11)
            .HasConversion(v => v.Value, v => Cpf.Create(v))
            .IsRequired();

        builder.Property(u => u.PasswordHash)
            .HasColumnName("password_hash")
            .HasMaxLength(255)
            .HasConversion(v => v.Value, v => PasswordHash.Create(v))
            .IsRequired();

        builder.Property(u => u.Role)
            .HasColumnName("role")
            .HasMaxLength(32)
            .HasConversion(v => v.ToString(), v => Enum.Parse<UserRole>(v))
            .IsRequired();

        builder.Property(u => u.KeycloakUserId)
            .HasColumnName("keycloak_user_id")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(u => u.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(u => u.UpdatedAt)
            .HasColumnName("updated_at");

        builder.HasIndex(u => u.Email).IsUnique().HasDatabaseName("ix_users_email");
        builder.HasIndex(u => u.Cpf).IsUnique().HasDatabaseName("ix_users_cpf");
        builder.HasIndex(u => u.KeycloakUserId).IsUnique().HasDatabaseName("ix_users_keycloak_user_id");
    }
}
