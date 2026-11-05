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
        app.MapPost("/auth/register", 
            async (RegistrationRequest request,  UserManager<WatchNetUser> userManager, 
            WatchNetDbContext dbContext, CancellationToken cancellationToken
            ) => 
        { 
            var strategy = dbContext.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await dbContext.Database.BeginTransactionAsync();

                var requester = new WatchNetUser
                {
                    UserName = request.Username,
                    FullName = request.FullName,
                    Email = request.Email,
                    Gender = request.Gender,
                    BirthYear = request.BirthYear,
                    SubscribesNewsletter = request.SubscribesNewsletter
                };

                var identityResult = await userManager.CreateAsync(requester, request.Password);

                if (!identityResult.Succeeded)
                {
                    return Results.BadRequest(identityResult.Errors);
                }

                var roleAdditionResult = await userManager.AddToRoleAsync(requester, "User");

                if (!roleAdditionResult.Succeeded)
                {
                    await transaction.RollbackAsync();
                    return Results.BadRequest(roleAdditionResult.Errors);
                }

                var defaultLists = DefaultUserListsFactory.CreateForUser(requester.Id);

                await dbContext.UserLists.AddRangeAsync(defaultLists, cancellationToken);

                await dbContext.SaveChangesAsync(cancellationToken);

                await transaction.CommitAsync(cancellationToken);

                return Results.Ok("User successfully registered");
               
            });
        });
    }
}
