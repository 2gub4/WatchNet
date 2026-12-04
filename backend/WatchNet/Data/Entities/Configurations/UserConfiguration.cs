using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WatchNet.Data.Enums;

namespace WatchNet.Data.Entities.Configurations;

public sealed class UserConfiguration : IEntityTypeConfiguration<WatchNetUser>
{
    public void Configure(EntityTypeBuilder<WatchNetUser> builder)
    {
        builder.ToTable(table =>
        {
            table.HasCheckConstraint(
                "CK_AspNetUsers_PreferredLanguage_Valid",
                $"\"PreferredLanguage\" IN ({(int)Language.Polish}, {(int)Language.English})" // na razie obsługa tylko dwóch języków
            );
        });

        builder.Property(u => u.BirthYear).IsRequired();

        builder.Property(u => u.ProfilePicturePath).HasMaxLength(256);

        builder
            .Property(u => u.RegistrationDate)
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.Property(u => u.Gender).HasConversion<int>().IsRequired();

        builder.Property(u => u.SubscribesNewsletter).IsRequired();

        builder.Property(u => u.IsProfilePublic).HasDefaultValue(false).IsRequired();

        builder
            .Property(u => u.PreferredLanguage)
            .HasConversion<int>()
            .HasDefaultValue(Language.Polish)
            .IsRequired();
    }
}
