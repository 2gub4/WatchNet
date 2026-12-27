using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Hangfire;
using WatchNet.Data.Entities;
using WatchNet.Shared.Validation;
using WatchNet.Shared.Auth;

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
                    [FromQuery(Name = "uid")] string? userId,
                    [FromQuery(Name = "token")] string? encodedToken,
                    UserManager<WatchNetUser> userManager,
                    IBackgroundJobClient backgroundJobClient,
                    IOptions<ClientsOptions> options
                ) =>
                {
                    var webUrl = options.Value.Web.Login;
                    var normalizedUid = string.IsNullOrWhiteSpace(userId) ? null : userId.Trim();

                    IResult RedirectResult(string status) =>
                        normalizedUid is null
                            ? Results.Redirect($"{webUrl}{status}")
                            : Results.Redirect(
                                $"{webUrl}{status}#uid={Uri.EscapeDataString(normalizedUid)}"
                            );

                    if (normalizedUid is null || string.IsNullOrWhiteSpace(encodedToken))
                        return RedirectResult("failed");

                    var user = await userManager.FindByIdAsync(normalizedUid);

                    if (user is null)
                        return RedirectResult("failed");

                    if (user.EmailConfirmed)
                    {
                        return RedirectResult("already-confirmed");
                    }

                    if (!AuthEmailDispatcher.TryDecodeToken(encodedToken, out var originalToken))
                        return RedirectResult("failed");

                    var confirmationResult = await userManager.ConfirmEmailAsync(
                        user,
                        originalToken
                    );

                    if (!confirmationResult.Succeeded)
                        return RedirectResult("failed");

                    AuthEmailDispatcher.EnqueueAccountActivated(user, backgroundJobClient);

                    return RedirectResult("success");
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
