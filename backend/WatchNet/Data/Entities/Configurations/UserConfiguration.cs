using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WatchNet.Data.Enums;
using WatchNet.Shared.Validation;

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

            table.HasCheckConstraint(
                "CK_AspNetUsers_Gender_Valid",
                $"\"Gender\" BETWEEN {(int)Gender.NotSpecified} AND {(int)Gender.NonBinary}"
            );

            table.HasCheckConstraint(
                "CK_AspNetUsers_BirthYear_Range",
                $"\"BirthYear\" IS NULL OR (\"BirthYear\" BETWEEN {UserConstraints.MinBirthYear} AND EXTRACT(YEAR FROM TIMEZONE('UTC', CURRENT_TIMESTAMP))::int)"
            );
        });

        builder.Property(u => u.UserName).HasMaxLength(UserConstraints.UserNameMaxLength);

        builder.Property(u => u.NormalizedUserName).HasMaxLength(UserConstraints.UserNameMaxLength);

        builder.Property(u => u.Email).HasMaxLength(UserConstraints.EmailMaxLength);

        builder.Property(u => u.NormalizedEmail).HasMaxLength(UserConstraints.EmailMaxLength);

        builder.Property(u => u.PhoneNumber).HasMaxLength(UserConstraints.PhoneNumberMaxLength);

        builder.Property(u => u.FullName).HasMaxLength(UserConstraints.FullNameMaxLength);

        builder
            .Property(u => u.ProfilePicturePath)
            .HasMaxLength(UserConstraints.ProfilePicturePathMaxLength);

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
