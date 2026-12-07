using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations;

public sealed class CandidateConfiguration : IEntityTypeConfiguration<Candidate>
{
    public void Configure(EntityTypeBuilder<Candidate> builder)
    {
        builder.ToTable("candidates");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasColumnName("id");

        builder.Property(c => c.Email)
            .HasColumnName("email")
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(c => c.PasswordHash)
            .HasColumnName("password_hash")
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(c => c.Name)
            .HasColumnName("name")
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(c => c.DateOfBirth)
            .HasColumnName("date_of_birth");

        builder.Property(c => c.Gender)
            .HasColumnName("gender")
            .HasMaxLength(30);

        builder.Property(c => c.Location)
            .HasColumnName("location")
            .HasMaxLength(120);

        builder.Property(c => c.Education)
            .HasColumnName("education")
            .HasMaxLength(50);

        builder.Property(c => c.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(c => c.LastLoginAt)
            .HasColumnName("last_login_at");

        builder.HasIndex(c => c.Email)
            .IsUnique()
            .HasDatabaseName("ix_candidates_email");

        // Indexes supporting common filter and default sort columns.
        builder.HasIndex(c => c.Education).HasDatabaseName("ix_candidates_education");
        builder.HasIndex(c => c.Location).HasDatabaseName("ix_candidates_location");
        builder.HasIndex(c => c.DateOfBirth).HasDatabaseName("ix_candidates_date_of_birth");
        builder.HasIndex(c => c.CreatedAt).HasDatabaseName("ix_candidates_created_at");
        builder.HasIndex(c => c.LastLoginAt).HasDatabaseName("ix_candidates_last_login_at");
    }
}
