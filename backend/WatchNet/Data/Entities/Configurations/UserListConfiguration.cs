using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WatchNet.Data.Enums;

namespace WatchNet.Data.Entities.Configurations;

public sealed class UserListConfiguration : IEntityTypeConfiguration<UserList>
{
    public void Configure(EntityTypeBuilder<UserList> builder)
    {
        builder.ToTable("UserLists", DbSchemas.Public, table =>
        {
            table.HasCheckConstraint("CK_UserLists_Name_NotBlank", "length(btrim(\"Name\")) > 0");

            table.HasCheckConstraint(
                "CK_UserLists_CustomName_NotReserved",
                $"\"Type\" <> {(int)ListType.Custom} OR lower(btrim(\"Name\")) NOT IN "
                    + "('favorites', 'favourites', 'watched', 'seen', 'watchlist', 'to watch', 'rated', 'ratedmovies', 'rated movies', "
                    + "'ulubione', 'obejrzane', 'do obejrzenia', 'ocenione')"
            );

            table.HasCheckConstraint(
                "CK_UserLists_Type_Valid",
                $"\"Type\" BETWEEN {(int)ListType.Custom} AND {(int)ListType.Rated}"
            );
        });

        builder.Property(l => l.Name).HasMaxLength(100).IsRequired();

        builder.Property(l => l.Type).HasConversion<int>().IsRequired();

        builder.Property(l => l.Color).HasMaxLength(10).IsRequired();

        builder.Property(l => l.Description).HasMaxLength(256);

        builder
            .Property(l => l.CreationTime)
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.Property(l => l.IsPublic).HasDefaultValue(false).IsRequired();

        builder.HasIndex(l => new { l.UserId, l.Name }).IsUnique();

        builder
            .HasIndex(l => new { l.UserId, l.Type })
            .IsUnique()
            .HasFilter($"\"Type\" <> {(int)ListType.Custom}");

        builder.HasIndex(l => new { l.UserId, l.CreationTime });

        builder
            .HasOne(l => l.User)
            .WithMany(u => u.Lists)
            .HasForeignKey(l => l.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
