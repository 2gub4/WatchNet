using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WatchNet.Data.Enums;
using WatchNet.Shared.Validation;

namespace WatchNet.Data.Entities.Configurations;

public sealed class MediaItemConfiguration : IEntityTypeConfiguration<MediaItem>
{
    public void Configure(EntityTypeBuilder<MediaItem> builder)
    {
        builder.ToTable(
            "MediaItems",
            DbSchemas.Public,
            table =>
            {
                table.HasCheckConstraint("CK_MediaItems_TmdbId_Positive", "\"TmdbId\" > 0");

                table.HasCheckConstraint(
                    "CK_MediaItems_MediaType_Valid",
                    $"\"MediaType\" IN ({(int)MediaType.Movie}, {(int)MediaType.TvSeries})"
                );
            }
        );

        builder.Property(m => m.TmdbId).IsRequired();

        builder.Property(m => m.ImdbId).HasMaxLength(MediaItemConstraints.ImdbIdMaxLength);

        builder
            .Property(m => m.Title)
            .HasMaxLength(MediaItemConstraints.TitleMaxLength)
            .IsRequired();

        builder
            .Property(m => m.OriginalTitle)
            .HasMaxLength(MediaItemConstraints.OriginalTitleMaxLength)
            .IsRequired();

        builder
            .Property(m => m.PosterPath)
            .HasMaxLength(MediaItemConstraints.ImagePathMaxLength)
            .IsRequired();

        builder
            .Property(m => m.BackdropPath)
            .HasMaxLength(MediaItemConstraints.ImagePathMaxLength)
            .IsRequired();

        builder.Property(m => m.MediaType).HasConversion<int>().IsRequired();

        builder.Property(m => m.ReleaseDate).IsRequired();

        builder.HasIndex(m => new { m.TmdbId, m.MediaType }).IsUnique();
    }
}
