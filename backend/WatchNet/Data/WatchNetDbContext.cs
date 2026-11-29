using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WatchNet.Data.Entities;
using WatchNet.Data.Enums;

namespace WatchNet.Data;

public class WatchNetDbContext(DbContextOptions<WatchNetDbContext> options)
    : IdentityDbContext<WatchNetUser>(options),
        IWatchNetDbContext
{
    public DbSet<UserList> UserLists => Set<UserList>();
    public DbSet<ListItem> ListItems => Set<ListItem>();
    public DbSet<MediaItem> MediaItems => Set<MediaItem>();
    public DbSet<Rating> Ratings => Set<Rating>();
    public DbSet<RatingSubscore> RatingSubscores => Set<RatingSubscore>();
    public DbSet<UserLogin> UserLoginEvents => Set<UserLogin>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.HasDefaultSchema("identity");

        base.OnModelCreating(builder);

        ConfigureUser(builder);
        ConfigureUserLists(builder);
        ConfigureMediaItems(builder);
        ConfigureListItems(builder);
        ConfigureRatings(builder);
        ConfigureRatingSubscores(builder);
        ConfigureLoginHistory(builder);
    }

    private static void ConfigureUser(ModelBuilder builder)
    {
        builder.Entity<WatchNetUser>(entity =>
        {
            entity.ToTable(table =>
            {
                table.HasCheckConstraint(
                    "CK_AspNetUsers_PreferredLanguage_Valid",
                    "\"PreferredLanguage\" IN (0, 1)" // na razie obsługa tylko dwóch języków
                );
            });

            entity.Property(u => u.FullName);

            entity.Property(u => u.BirthYear).IsRequired();

            entity.Property(u => u.ProfilePicturePath).HasMaxLength(256);

            entity
                .Property(u => u.RegistrationDate)
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .IsRequired();

            entity.Property(u => u.Gender).HasConversion<int>();

            entity.Property(u => u.SubscribesNewsletter).IsRequired();

            entity.Property(u => u.IsProfilePublic).HasDefaultValue(false).IsRequired();

            entity
                .Property(u => u.PreferredLanguage)
                .HasConversion<int>()
                .HasDefaultValue(Language.Polish)
                .IsRequired();
        });
    }

    private static void ConfigureUserLists(ModelBuilder builder)
    {
        builder.Entity<UserList>(entity =>
        {
            entity.ToTable("UserLists", "public", table =>
            {
                table.HasCheckConstraint(
                    "CK_UserLists_Name_NotBlank",
                    "length(btrim(\"Name\")) > 0"
                );

                table.HasCheckConstraint(
                    "CK_UserLists_CustomName_NotReserved",
                    "\"Type\" <> 0 OR lower(btrim(\"Name\")) NOT IN "
                        + "('favorites', 'favourites', 'watched', 'seen', 'watchlist', 'to watch', 'rated', 'ratedmovies', 'rated movies', "
                        + "'ulubione', 'obejrzane', 'do obejrzenia', 'ocenione')"
                );

                table.HasCheckConstraint("CK_UserLists_Type_Valid", "\"Type\" BETWEEN 0 AND 4");
            });

            entity.Property(l => l.Name).HasMaxLength(100).IsRequired();

            entity.Property(l => l.Type).HasConversion<int>().IsRequired();

            entity.Property(l => l.Color).HasMaxLength(10).IsRequired();

            entity.Property(l => l.Description).HasMaxLength(256);

            entity
                .Property(l => l.CreationTime)
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .IsRequired();

            entity.Property(l => l.IsPublic).HasDefaultValue(false).IsRequired();

            entity.HasIndex(l => new { l.UserId, l.Name }).IsUnique();

            entity.HasIndex(l => new { l.UserId, l.Type }).IsUnique().HasFilter("\"Type\" <> 0");

            entity.HasIndex(l => new { l.UserId, l.CreationTime });

            entity
                .HasOne(l => l.User)
                .WithMany(u => u.Lists)
                .HasForeignKey(l => l.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static void ConfigureMediaItems(ModelBuilder builder)
    {
        builder.Entity<MediaItem>(entity =>
        {
            entity.ToTable("MediaItems", "public", table =>
            {
                table.HasCheckConstraint("CK_MediaItems_TmdbId_Positive", "\"TmdbId\" > 0");

                table.HasCheckConstraint(
                    "CK_MediaItems_MediaType_Valid",
                    "\"MediaType\" IN (0, 1)"
                );
            });

            entity.Property(m => m.TmdbId).IsRequired();

            entity.Property(m => m.ImdbId);

            entity.Property(m => m.Title).IsRequired();

            entity.Property(m => m.OriginalTitle).IsRequired();

            entity.Property(m => m.PosterPath).IsRequired();

            entity.Property(m => m.BackdropPath).IsRequired();

            entity.Property(m => m.MediaType).HasConversion<int>().IsRequired();

            entity.Property(m => m.ReleaseDate).IsRequired();

            entity.HasIndex(m => new { m.TmdbId, m.MediaType }).IsUnique();
        });
    }

    private static void ConfigureListItems(ModelBuilder builder)
    {
        builder.Entity<ListItem>(entity =>
        {
            entity.ToTable("ListItems", "public");

            entity
                .Property(li => li.AddedAt)
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .IsRequired();

            entity.HasIndex(li => new { li.UserListId, li.MediaItemId }).IsUnique();

            entity.HasIndex(li => li.MediaItemId);

            entity
                .HasOne(li => li.UserList)
                .WithMany(l => l.Items)
                .HasForeignKey(li => li.UserListId)
                .OnDelete(DeleteBehavior.Cascade);

            entity
                .HasOne(li => li.MediaItem)
                .WithMany(m => m.ListItems)
                .HasForeignKey(li => li.MediaItemId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureRatings(ModelBuilder builder)
    {
        builder.Entity<Rating>(entity =>
        {
            entity.ToTable("Ratings", "public", table =>
            {
                table.HasCheckConstraint(
                    "CK_Ratings_OverallScore_Range",
                    "\"OverallScore\" >= 1.0 AND \"OverallScore\" <= 10.0"
                );
            });

            entity.Property(r => r.OverallScore).HasPrecision(3, 1).IsRequired();

            entity.Property(r => r.Comment).HasMaxLength(2000);

            entity
                .Property(r => r.CreatedAt)
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .IsRequired();

            entity.Property(r => r.UpdatedAt).HasColumnType("timestamp with time zone");

            entity.HasIndex(r => new { r.UserId, r.MediaItemId }).IsUnique();

            entity.HasIndex(r => new { r.MediaItemId, r.CreatedAt });

            entity
                .HasOne(r => r.User)
                .WithMany(u => u.Ratings)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity
                .HasOne(r => r.MediaItem)
                .WithMany(m => m.Ratings)
                .HasForeignKey(r => r.MediaItemId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureRatingSubscores(ModelBuilder builder)
    {
        builder.Entity<RatingSubscore>(entity =>
        {
            entity.ToTable("RatingSubscores", "public", table =>
            {
                table.HasCheckConstraint(
                    "CK_RatingSubscores_Value_Range",
                    "\"Value\" BETWEEN 1 AND 10"
                );
            });

            entity.HasKey(s => new { s.RatingId, s.Criterion });

            entity.Property(s => s.Value).IsRequired();

            entity
                .HasOne(s => s.Rating)
                .WithMany(r => r.Subscores)
                .HasForeignKey(s => s.RatingId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static void ConfigureLoginHistory(ModelBuilder builder)
    {
        builder.Entity<UserLogin>(entity =>
        {
            entity.ToTable("UserLoginsHistory", "public");

            entity
                .Property(e => e.LoginTime)
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .IsRequired();

            entity.HasIndex(e => new { e.UserId, e.LoginTime });

            entity
                .HasOne(e => e.User)
                .WithMany(u => u.LoginHistory)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
