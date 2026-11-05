using Microsoft.AspNetCore.Identity;
using WatchNet.Data;
using WatchNet.Data.Entities;

namespace WatchNet.Shared.Auth
{
    public static class IdentityExtensions
    {
        public static void AddWatchNetIdentity(this WebApplicationBuilder builder)
        {
            builder.Services.AddIdentity<WatchNetUser, IdentityRole>(
                options => {
                    options.User.RequireUniqueEmail = true;
                    options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-_";

                    options.Password.RequireDigit = true;
                    options.Password.RequireLowercase = true;
                    options.Password.RequireUppercase = true;
                    options.Password.RequireNonAlphanumeric = true;
                    options.Password.RequiredLength = 8;

                    options.Lockout.AllowedForNewUsers = true;
                    options.Lockout.MaxFailedAccessAttempts = 3;
                    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
                }
            )
            .AddEntityFrameworkStores<WatchNetDbContext>()
            .AddDefaultTokenProviders();
            /*
                // zaimplementować i uzupełnić w przyszłości

                .AddTokenProvider<EmailConfirmationTokenProvider<WatchNetUser>>("emailconfirmation")
                .AddPasswordValidator<CustomPasswordValidator<WatchNetUser>>(); 
            */
        }
    }
}
