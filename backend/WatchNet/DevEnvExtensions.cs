using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WatchNet.Data;
using WatchNet.Data.Entities;

namespace WatchNet;

public static class DevEnvExtensions
{
    public static void AddSwagger(this WebApplication app)
    {
        app.MapOpenApi();
        app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "WatchNetApi v1")); 
    }

    public static async Task SeedDbWithDevUser(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<WatchNetDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<WatchNetUser>>();

        bool isConnected = await dbContext.Database.CanConnectAsync();
        Console.WriteLine($"Database is connected: {isConnected}");

        if (isConnected)
        {
            await dbContext.Database.MigrateAsync();

            var devUser = await userManager.FindByEmailAsync("dev@local.pl");
            if (devUser is null)
            {
                devUser = new WatchNetUser
                {
                    Id = "dev-id",
                    UserName = "developer",
                    Email = "dev@local.pl",
                    EmailConfirmed = true,
                    RegistrationDate = DateTime.UtcNow
                };

                var devPassword = app.Configuration["Secrets:DevEnvUser"]!;
                await userManager.CreateAsync(devUser, devPassword);
            }
        }
    }
}
