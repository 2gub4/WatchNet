using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WatchNet.Data;
using WatchNet.Data.Entities;
using WatchNet.Shared.Utilities.StreamingUrlParser;

namespace WatchNet
{
    public static class Extensions
    {
        public static void AddSwagger(this WebApplication app)
        {
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwaggerUI(options =>
                    options.SwaggerEndpoint("/openapi/v1.json", "WatchNetApi v1")
                );
            }
        }

        public static async Task SeedDbWithDevUser(this WebApplication app)
        {
            if (app.Environment.IsDevelopment())
            {
                using var scope = app.Services.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<WatchNetDbContext>();
                var userManager = scope.ServiceProvider.GetRequiredService<
                    UserManager<WatchNetUser>
                >();

                var devUser = await userManager.FindByEmailAsync("dev@local.pl");
                if (devUser is null)
                {
                    devUser = new WatchNetUser
                    {
                        Id = "dev-id",
                        UserName = "developer",
                        FullName = "John Doe",
                        Email = "dev@local.pl",
                        EmailConfirmed = true,
                        BirthYear = 1990,
                        ProfilePicturePath = "default-profile-picture.png",
                        RegistrationDate = DateTime.UtcNow,
                        Gender = Data.Enums.Gender.Male,
                        SubscribesNewsletter = false,
                    };

                    var devPassword = app.Configuration["Secrets:DevEnvUser"]!;
                    await userManager.CreateAsync(devUser, devPassword);
                }
            }
        }

        public static async Task AddRoles(this WebApplication app)
        {
            if (app.Environment.IsDevelopment())
            {
                using var scope = app.Services.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<WatchNetDbContext>();
                var userManager = scope.ServiceProvider.GetRequiredService<
                    UserManager<WatchNetUser>
                >();

                await dbContext.Database.MigrateAsync();

                var roleManager = scope.ServiceProvider.GetRequiredService<
                    RoleManager<IdentityRole>
                >();

                if (!await roleManager.RoleExistsAsync(Roles.User))
                {
                    await roleManager.CreateAsync(new IdentityRole(Roles.User));
                }
            }
        }

        public static IHostApplicationBuilder AddStreamingUrlParser(
            this IHostApplicationBuilder builder
        )
        {
            builder.Services.Configure<StreamingUrlParserOptions>(
                builder.Configuration.GetSection("Secrets")
            );
            builder.Services.AddSingleton<IStreamingUrlParser, OneShowsPlayerUrlParser>();
            return builder;
        }
    }
}
