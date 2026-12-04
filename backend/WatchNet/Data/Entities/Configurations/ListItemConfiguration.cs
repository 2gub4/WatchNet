using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace WatchNet.Data.Entities.Configurations;

public sealed class ListItemConfiguration : IEntityTypeConfiguration<ListItem>
{
    public void Configure(EntityTypeBuilder<ListItem> builder)
    {
        builder.ToTable("ListItems", DbSchemas.Public);

        builder
            .Property(li => li.AddedAt)
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.HasIndex(li => new { li.UserListId, li.MediaItemId }).IsUnique();

        builder.HasIndex(li => li.MediaItemId);

        builder
            .HasOne(li => li.UserList)
            .WithMany(l => l.Items)
            .HasForeignKey(li => li.UserListId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(li => li.MediaItem)
            .WithMany(m => m.ListItems)
            .HasForeignKey(li => li.MediaItemId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
