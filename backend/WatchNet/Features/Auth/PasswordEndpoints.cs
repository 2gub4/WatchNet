using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Hangfire;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WatchNet.Data.Entities;
using WatchNet.Shared.Auth;

namespace WatchNet.Features.Auth;

public static class PasswordEndpoints
{
    public record ForgotPasswordRequest(
        [property: Required] [property: MaxLength(128)] [property: EmailAddress] string Email
    );

    public record ResetPasswordRequest(
        [property: Required] string UserId,
        [property: Required] string Token,
        [property: Required] string NewPassword,
        [property: Required]
        [property: Compare(
            nameof(ResetPasswordRequest.NewPassword),
            ErrorMessage = "Passwords do not match."
        )]
            string ConfirmPassword
    );

    public record ChangePasswordRequest(
        [property: Required] string CurrentPassword,
        [property: Required] string NewPassword,
        [property: Required]
        [property: Compare(
            nameof(ChangePasswordRequest.NewPassword),
            ErrorMessage = "Passwords do not match."
        )]
            string ConfirmPassword
    );

    public static void MapPasswordEndpoints(this IEndpointRouteBuilder app)
    {
        var password = app.MapGroup("/auth/password");

        password
            .MapPost(
                "/forgot",
                async (
                    ForgotPasswordRequest request,
                    HttpContext context,
                    UserManager<WatchNetUser> userManager,
                    LinkGenerator linkGenerator,
                    IBackgroundJobClient backgroundJobClient
                ) =>
                {
                    var user = await userManager.FindByEmailAsync(request.Email);

                    if (user is not null)
                    {
                        await AuthEmailDispatcher.EnqueuePasswordResetAsync(
                            context,
                            user,
                            userManager,
                            linkGenerator,
                            backgroundJobClient
                        );
                    }

                    return Results.Ok(
                        "If an account with this email exists, a password reset link has been sent."
                    );
                }
            )
            .AllowAnonymous()
            .WithName(AuthEndpointsNames.ForgotPassword);

        password
            .MapGet(
                "/reset",
                async (
                    [FromQuery(Name = "uid")] string userId,
                    [FromQuery(Name = "token")] string encodedToken,
                    UserManager<WatchNetUser> userManager
                ) =>
                {
                    var user = await userManager.FindByIdAsync(userId);

                    if (user is null)
                        return Results.BadRequest("Invalid or expired password reset token.");

                    if (!AuthEmailDispatcher.TryDecodeToken(encodedToken, out var originalToken))
                        return Results.BadRequest("Invalid or expired password reset token.");

                    var isTokenValid = await userManager.VerifyUserTokenAsync(
                        user,
                        userManager.Options.Tokens.PasswordResetTokenProvider,
                        UserManager<WatchNetUser>.ResetPasswordTokenPurpose,
                        originalToken
                    );

                    if (!isTokenValid)
                        return Results.BadRequest("Invalid or expired password reset token.");

                    // tutaj będzie redirect na frontend
                    return Results.Ok("Password reset link is valid.");
                }
            )
            .AllowAnonymous()
            .WithName(AuthEndpointsNames.VerifyPasswordReset);

        password
            .MapPost(
                "/reset",
                async (
                    ResetPasswordRequest request,
                    UserManager<WatchNetUser> userManager,
                    IBackgroundJobClient backgroundJobClient
                ) =>
                {
                    var user = await userManager.FindByIdAsync(request.UserId);

                    if (user is null)
                        return Results.BadRequest("Invalid or expired password reset request.");

                    if (!AuthEmailDispatcher.TryDecodeToken(request.Token, out var originalToken))
                        return Results.BadRequest("Invalid or expired password reset request.");

                    var resetResult = await userManager.ResetPasswordAsync(
                        user,
                        originalToken,
                        request.NewPassword
                    );

                    if (!resetResult.Succeeded)
                        return Results.BadRequest(resetResult.Errors);

                    // tutaj po aktualizacji UserLoginEvent na UserEvent logujemy w bazie akcję zmiany hasła z datą

                    AuthEmailDispatcher.EnqueuePasswordChanged(user, backgroundJobClient);

                    return Results.Ok("Password has been reset successfully.");
                }
            )
            .AllowAnonymous()
            .WithName(AuthEndpointsNames.ResetPassword);

        password
            .MapPost(
                "/change",
                async (
                    ChangePasswordRequest request,
                    ClaimsPrincipal principal,
                    UserManager<WatchNetUser> userManager,
                    IBackgroundJobClient backgroundJobClient
                ) =>
                {
                    var userId = principal.GetUserId();
                    if (userId is null)
                        return Results.Unauthorized();

                    var user = await userManager.FindByIdAsync(userId);
                    if (user is null)
                        return Results.Unauthorized();

                    var changeResult = await userManager.ChangePasswordAsync(
                        user,
                        request.CurrentPassword,
                        request.NewPassword
                    );

                    if (!changeResult.Succeeded)
                        return Results.BadRequest(changeResult.Errors);

                    // tutaj po aktualizacji UserLoginEvent na UserEvent logujemy w bazie akcję zmiany hasła z datą

                    AuthEmailDispatcher.EnqueuePasswordChanged(user, backgroundJobClient);

                    return Results.Ok("Password has been changed successfully.");
                }
            )
            .RequireAuthorization()
            .WithName(AuthEndpointsNames.ChangePassword);
    }
}
