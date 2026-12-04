using System.ComponentModel.DataAnnotations;
using Hangfire;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using WatchNet.Data;
using WatchNet.Data.Entities;
using WatchNet.Data.Enums;
using WatchNet.Models;
using WatchNet.Models.Lists;
using WatchNet.Shared.Services.Email;

namespace WatchNet.Features.Auth;

public static class RegisterUser
{
    public record RegistrationRequest(
        [Required] [MaxLength(128)] [EmailAddress] string Email,
        [Required] [MaxLength(128)] string Username,
        string? FullName,
        [Required] string Password,
        Gender Gender,
        Language PreferredLanguage,
        int? BirthYear,
        bool SubscribesNewsletter = false,
        bool IsProfilePublic = true
    );

    public static void MapRegisterEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(
            "/auth/register",
            async (
                HttpContext context,
                RegistrationRequest request,
                UserManager<WatchNetUser> userManager,
                LinkGenerator linkGenerator,
                IWatchNetDbContext dbContext,
                IBackgroundJobClient backgroundJobClient,
                CancellationToken cancellationToken
            ) =>
            {
                var existingUsername = await userManager.FindByNameAsync(request.Username);

                if (existingUsername is not null)
                    return Results.BadRequest("Username already exists");

                var existingEmail = await userManager.FindByEmailAsync(request.Email);

                if (existingEmail is not null)
                    return Results.BadRequest("An account bound to this email already exists");

                var (requester, registrationError) = await dbContext.ExecuteInTransactionAsync<(
                    WatchNetUser? User,
                    IResult? Error
                )>(
                    async ct =>
                    {
                        var requester = new WatchNetUser
                        {
                            Email = request.Email,
                            UserName = request.Username,
                            FullName = request.FullName,
                            Gender = request.Gender,
                            PreferredLanguage = request.PreferredLanguage,
                            BirthYear = request.BirthYear,
                            SubscribesNewsletter = request.SubscribesNewsletter,
                            IsProfilePublic = request.IsProfilePublic,
                        };

                        var identityResult = await userManager.CreateAsync(
                            requester,
                            request.Password
                        );

                        if (!identityResult.Succeeded)
                        {
                            await dbContext.Database.RollbackTransactionAsync(ct);
                            dbContext.ChangeTracker.Clear();
                            return (null, Results.BadRequest(identityResult.Errors));
                        }

                        var roleAdditionResult = await userManager.AddToRoleAsync(
                            requester,
                            Roles.User
                        );

                        if (!roleAdditionResult.Succeeded)
                        {
                            await dbContext.Database.RollbackTransactionAsync(ct);
                            dbContext.ChangeTracker.Clear();
                            return (null, Results.BadRequest(roleAdditionResult.Errors));
                        }

                        var defaultLists = DefaultUserListsFactory.CreateForUser(requester.Id);

                        await dbContext.UserLists.AddRangeAsync(defaultLists, ct);
                        await dbContext.SaveChangesAsync(ct);

                        return (requester, null);
                    },
                    cancellationToken
                );

                if (registrationError is not null)
                    return registrationError;

                var confirmationToken = await userManager.GenerateEmailConfirmationTokenAsync(
                    requester!
                );
                var encodedToken = WebEncoders.Base64UrlEncode(
                    System.Text.Encoding.UTF8.GetBytes(confirmationToken)
                );
                var confirmationUrl = linkGenerator.GetUriByName(
                    context,
                    "ConfirmEmail",
                    values: new { uid = requester!.Id, token = encodedToken }
                );

                var recipient = new EmailRecipient(request.Email, request.Username);

                backgroundJobClient.Enqueue<IEmailSender>(sender =>
                    sender.SendEmailConfirmationAsync(
                        recipient,
                        confirmationUrl!,
                        requester.PreferredLanguage.ToLangString(),
                        CancellationToken.None
                    )
                );

                return Results.Ok("User successfully registered");
            }
        );
    }
}
