using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace WatchNet.Data.Entities.Configurations;

public sealed class RatingSubscoreConfiguration : IEntityTypeConfiguration<RatingSubscore>
{
    public void Configure(EntityTypeBuilder<RatingSubscore> builder)
    {
        builder.ToTable("RatingSubscores", DbSchemas.Public, table =>
        {
            table.HasCheckConstraint(
                "CK_RatingSubscores_Value_Range",
                "\"Value\" BETWEEN 1 AND 10"
            );
        });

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
