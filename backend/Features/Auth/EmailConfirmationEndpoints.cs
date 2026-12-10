using System.ComponentModel.DataAnnotations;
using Hangfire;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WatchNet.Data.Entities;
using WatchNet.Shared.Validation;

namespace WatchNet.Features.Auth;

public static class EmailConfirmationEndpoints
{
    public record ResendEmailConfirmationRequest(
        [Required] [MaxLength(UserConstraints.EmailMaxLength)] [EmailAddress] string Email
    );

    public static void MapEmailConfirmationEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/auth/email-confirmation");

        group
            .MapGet(
                "",
                async (
                    [FromQuery(Name = "uid")] string userId,
                    [FromQuery(Name = "token")] string encodedToken,
                    UserManager<WatchNetUser> userManager,
                    IBackgroundJobClient backgroundJobClient
                ) =>
                {
                    var user = await userManager.FindByIdAsync(userId);

                    if (user is null)
                        return Results.BadRequest();

                    if (user.EmailConfirmed)
                    {
                        // tutaj będzie redirect na frontend
                        return Results.Ok("Email is already confirmed.");
                    }

                    if (!AuthEmailDispatcher.TryDecodeToken(encodedToken, out var originalToken))
                        return Results.BadRequest();

                    var confirmationResult = await userManager.ConfirmEmailAsync(
                        user,
                        originalToken
                    );

                    if (!confirmationResult.Succeeded)
                        return Results.BadRequest("Could not confirm email for this account.");

                    AuthEmailDispatcher.EnqueueAccountActivated(user, backgroundJobClient);

                    if (user.SubscribesNewsletter)
                    {
                        // tutaj będzie opcjonalna wysyłka powitalnego zestawienia premier dla nowego użytkownika
                    }

                    // tutaj będzie redirect na frontend
                    return Results.Ok("Email confirmed successfully.");
                }
            )
            .AllowAnonymous()
            .WithName(AuthEndpointsNames.ConfirmEmail);

        group
            .MapPost(
                "/resend",
                async (
                    ResendEmailConfirmationRequest request,
                    HttpContext context,
                    UserManager<WatchNetUser> userManager,
                    LinkGenerator linkGenerator,
                    IBackgroundJobClient backgroundJobClient
                ) =>
                {
                    var user = await userManager.FindByEmailAsync(request.Email);

                    if (user is not null && !user.EmailConfirmed)
                    {
                        await AuthEmailDispatcher.EnqueueEmailConfirmationAsync(
                            context,
                            user,
                            userManager,
                            linkGenerator,
                            backgroundJobClient
                        );
                    }

                    return Results.Ok(
                        "If an unconfirmed account with this email exists, a confirmation link has been sent."
                    );
                }
            )
            .AllowAnonymous()
            .WithName(AuthEndpointsNames.ResendEmailConfirmation);
    }
}
