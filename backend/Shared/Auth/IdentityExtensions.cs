using Microsoft.AspNetCore.Identity;
using WatchNet.Data;
using WatchNet.Data.Entities;
using WatchNet.Shared.Validation;

namespace WatchNet.Shared.Auth
{
    public static class IdentityExtensions
    {
        public static void AddWatchNetIdentity(this WebApplicationBuilder builder)
        {
            builder
                .Services.AddIdentityCore<WatchNetUser>(options =>
                {
                    options.User.RequireUniqueEmail = true;
                    options.User.AllowedUserNameCharacters = builder.Configuration[
                        "AllowedUsernameCharacters"
                    ]!;

                    options.Password.RequireDigit = true;
                    options.Password.RequireLowercase = true;
                    options.Password.RequireUppercase = true;
                    options.Password.RequireNonAlphanumeric = true;
                    options.Password.RequiredLength = UserConstraints.PasswordMinLength;

                    options.Lockout.AllowedForNewUsers = true;
                    options.Lockout.MaxFailedAccessAttempts = 3;
                    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);

                    options.SignIn.RequireConfirmedEmail = false;
                })
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<WatchNetDbContext>()
                .AddSignInManager()
                .AddUserValidator<ReservedUserNameValidator>()
                .AddDefaultTokenProviders();
        }
    }
}
