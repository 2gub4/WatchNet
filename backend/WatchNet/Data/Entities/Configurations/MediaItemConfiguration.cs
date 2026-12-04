using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WatchNet.Data.Enums;

namespace WatchNet.Data.Entities.Configurations;

public sealed class MediaItemConfiguration : IEntityTypeConfiguration<MediaItem>
{
    public void Configure(EntityTypeBuilder<MediaItem> builder)
    {
        builder.ToTable("MediaItems", DbSchemas.Public, table =>
        {
            table.HasCheckConstraint("CK_MediaItems_TmdbId_Positive", "\"TmdbId\" > 0");

            table.HasCheckConstraint(
                "CK_MediaItems_MediaType_Valid",
                $"\"MediaType\" IN ({(int)MediaType.Movie}, {(int)MediaType.TvSeries})"
            );
        });

        builder.Property(m => m.TmdbId).IsRequired();

        builder.Property(m => m.Title).IsRequired();

        builder.Property(m => m.OriginalTitle).IsRequired();

        builder.Property(m => m.PosterPath).IsRequired();

        builder.Property(m => m.BackdropPath).IsRequired();

        builder.Property(m => m.MediaType).HasConversion<int>().IsRequired();

        builder.Property(m => m.ReleaseDate).IsRequired();

        builder.HasIndex(m => new { m.TmdbId, m.MediaType }).IsUnique();
    }
}
