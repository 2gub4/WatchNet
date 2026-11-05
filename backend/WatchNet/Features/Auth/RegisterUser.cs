using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WatchNet.Data;
using WatchNet.Data.Entities;
using WatchNet.Data.Enums;
using WatchNet.Shared.Services;

namespace WatchNet.Features.Auth;

public static class RegisterUser
{
    public record RegistrationRequest(
        string Email,
        string Username,
        string? FullName,
        string Password,
        Gender Gender,
        int? BirthYear,
        bool SubscribesNewsletter=false
    );

    public static void MapRegisterEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/auth/register", async (RegistrationRequest request, UserManager<WatchNetUser> userManager, WatchNetDbContext dbContext) =>
        {
            // dodać walidację pól z Request

            var strategy = dbContext.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                using var transaction = await dbContext.Database.BeginTransactionAsync();

                try
                {
                    var requester = new WatchNetUser
                    {
                        UserName = request.Username,
                        FullName = request.FullName,
                        Email = request.Email,
                        Gender = request.Gender,
                        BirthYear = request.BirthYear,
                        SubscribesNewsletter = request.SubscribesNewsletter
                    };

                    IdentityResult identityResult = await userManager.CreateAsync(requester, request.Password);

                    if (!identityResult.Succeeded)
                    {
                        await transaction.RollbackAsync();
                        return Results.BadRequest(identityResult.Errors);
                    }

                    IdentityResult roleAdditionResult = await userManager.AddToRoleAsync(requester, "User");

                    if (!roleAdditionResult.Succeeded)
                    {
                        await transaction.RollbackAsync();
                        return Results.BadRequest(roleAdditionResult.Errors);
                    }

                    var user = await userManager.FindByEmailAsync(request.Email);

                    if (user is null)
                    {
                        await transaction.RollbackAsync();
                        return Results.BadRequest("Unable to register user");
                    }

                    var defaultLists = DefaultUserListsFactory.CreateForUser(user.Id);

                    await dbContext.UserLists.AddRangeAsync(defaultLists);
                    await dbContext.SaveChangesAsync();

                    await transaction.CommitAsync();

                    return Results.Ok("User successfully registered");
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            });
        });
    }
}
