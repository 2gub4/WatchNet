using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WatchNet.Data.Enums;

namespace WatchNet.Data.Entities.Configurations;

public sealed class UserLoginConfiguration : IEntityTypeConfiguration<UserLogin>
{
    public void Configure(EntityTypeBuilder<UserLogin> builder)
    {
        builder.ToTable("UserLoginsHistory", DbSchemas.Public, table =>
        {
            table.HasCheckConstraint(
                "CK_UserLoginsHistory_Method_Valid",
                $"\"Method\" IN ({(int)LoginMethod.Credentials}, {(int)LoginMethod.Google}, {(int)LoginMethod.Facebook})"
            );
        });

        builder
            .Property(e => e.LoginTime)
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder
            .Property(e => e.Method)
                .HasDefaultValue(LoginMethod.Credentials)
                .HasConversion<int>()
                .IsRequired();

        builder.HasIndex(e => new { e.UserId, e.LoginTime });

        builder
            .HasOne(e => e.User)
            .WithMany(u => u.LoginHistory)
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
