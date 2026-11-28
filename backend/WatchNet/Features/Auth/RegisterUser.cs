using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using WatchNet.Data;
using WatchNet.Data.Entities;
using WatchNet.Data.Enums;
using WatchNet.Shared.Services;

namespace WatchNet.Features.Auth;

public static class RegisterUser
{
    public record RegistrationRequest(
        [Required] [MaxLength(128)] [EmailAddress] string Email,
        [Required] [MaxLength(128)] string Username,
        string? FullName,
        [Required] string Password,
        Gender Gender,
        int? BirthYear,
        bool SubscribesNewsletter = false
    );

    public static void MapRegisterEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(
            "/auth/register",
            async (
                RegistrationRequest request,
                UserManager<WatchNetUser> userManager,
                IWatchNetDbContext dbContext,
                CancellationToken cancellationToken
            ) =>
            {
                var existingUsername = await userManager.FindByNameAsync(request.Username);

                if (existingUsername is not null)
                    return Results.BadRequest("Username already exists");

                var existingEmail = await userManager.FindByEmailAsync(request.Email);

                if (existingEmail is not null)
                    return Results.BadRequest("E-mail address already in use");

                return await dbContext.ExecuteInTransactionAsync(
                    async ct =>
                    {
                        var requester = new WatchNetUser
                        {
                            UserName = request.Username,
                            FullName = request.FullName,
                            Email = request.Email,
                            Gender = request.Gender,
                            BirthYear = request.BirthYear,
                            SubscribesNewsletter = request.SubscribesNewsletter,
                        };

                        var identityResult = await userManager.CreateAsync(
                            requester,
                            request.Password
                        );

                        if (!identityResult.Succeeded)
                        {
                            await dbContext.Database.RollbackTransactionAsync(ct);
                            dbContext.ChangeTracker.Clear();
                            return Results.BadRequest(identityResult.Errors);
                        }

                        var roleAdditionResult = await userManager.AddToRoleAsync(
                            requester,
                            Roles.User
                        );

                        if (!roleAdditionResult.Succeeded)
                        {
                            await dbContext.Database.RollbackTransactionAsync(ct);
                            dbContext.ChangeTracker.Clear();
                            return Results.BadRequest(roleAdditionResult.Errors);
                        }

                        var defaultLists = DefaultUserListsFactory.CreateForUser(requester.Id);

                        await dbContext.UserLists.AddRangeAsync(defaultLists, ct);
                        await dbContext.SaveChangesAsync(ct);

                        return Results.Ok("User successfully registered");
                    },
                    cancellationToken
                );
            }
        );
    }
}
