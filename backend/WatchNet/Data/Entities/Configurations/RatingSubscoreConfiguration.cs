using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WatchNet.Data.Enums;
using WatchNet.Shared.Validation;

namespace WatchNet.Data.Entities.Configurations;

public sealed class RatingSubscoreConfiguration : IEntityTypeConfiguration<RatingSubscore>
{
    public void Configure(EntityTypeBuilder<RatingSubscore> builder)
    {
        builder.ToTable(
            "RatingSubscores",
            DbSchemas.Public,
            table =>
            {
                table.HasCheckConstraint(
                    "CK_RatingSubscores_Value_Range",
                    $"\"Value\" BETWEEN {RatingConstraints.MinSubscoreValue} AND {RatingConstraints.MaxSubscoreValue}"
                );

                table.HasCheckConstraint(
                    "CK_RatingSubscores_Criterion_Valid",
                    $"\"Criterion\" BETWEEN {(int)RatingCriterion.Plot} AND {(int)RatingCriterion.Sfx}"
                );
            }
        );

        builder.HasKey(s => new { s.RatingId, s.Criterion });

        builder.Property(s => s.Criterion).HasConversion<int>().IsRequired();

        builder.Property(s => s.Value).IsRequired();

        builder
            .HasOne(s => s.Rating)
            .WithMany(r => r.Subscores)
            .HasForeignKey(s => s.RatingId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
