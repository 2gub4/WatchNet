using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WatchNet.Shared.Validation;

namespace WatchNet.Data.Entities.Configurations;

public sealed class RatingConfiguration : IEntityTypeConfiguration<Rating>
{
    public void Configure(EntityTypeBuilder<Rating> builder)
    {
        builder.ToTable(
            "Ratings",
            DbSchemas.Public,
            table =>
            {
                table.HasCheckConstraint(
                    "CK_Ratings_OverallScore_Range",
                    FormattableString.Invariant(
                        $"\"OverallScore\" >= {RatingConstraints.MinOverallScore:F1} AND \"OverallScore\" <= {RatingConstraints.MaxOverallScore:F1}"
                    )
                );
            }
        );

        builder
            .Property(r => r.OverallScore)
            .HasPrecision(
                RatingConstraints.OverallScorePrecision,
                RatingConstraints.OverallScoreScale
            )
            .IsRequired();

        builder.Property(r => r.Comment).HasMaxLength(RatingConstraints.CommentMaxLength);

        builder
            .Property(r => r.CreatedAt)
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.Property(r => r.UpdatedAt).HasColumnType("timestamp with time zone");

        builder.HasIndex(r => new { r.UserId, r.MediaItemId }).IsUnique();

        builder.HasIndex(r => new { r.MediaItemId, r.CreatedAt });

        builder
            .HasOne(r => r.User)
            .WithMany(u => u.Ratings)
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(r => r.MediaItem)
            .WithMany(m => m.Ratings)
            .HasForeignKey(r => r.MediaItemId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
