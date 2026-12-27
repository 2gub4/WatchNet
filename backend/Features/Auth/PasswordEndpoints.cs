using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Hangfire;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using WatchNet.Data.Entities;
using WatchNet.Shared.Auth;
using WatchNet.Shared.Validation;

namespace WatchNet.Features.Auth;

public static class PasswordEndpoints
{
    public record ForgotPasswordRequest(
        [property: Required]
        [property: MaxLength(UserConstraints.EmailMaxLength)]
        [property: EmailAddress]
            string Email
    );

    public record ResetPasswordRequest(
        [property: Required] [property: MaxLength(UserConstraints.IdMaxLength)] string UserId,
        [property: Required] [property: MaxLength(UserConstraints.AuthTokenMaxLength)] string Token,
        [property: Required]
        [property: StringLength(
            UserConstraints.PasswordMaxLength,
            MinimumLength = UserConstraints.PasswordMinLength
        )]
            string NewPassword,
        [property: Required]
        [property: MaxLength(UserConstraints.PasswordMaxLength)]
        [property: Compare(
            nameof(ResetPasswordRequest.NewPassword),
            ErrorMessage = "Passwords do not match."
        )]
            string ConfirmPassword
    );

    public record ChangePasswordRequest(
        [property: Required]
        [property: MaxLength(UserConstraints.PasswordMaxLength)]
            string CurrentPassword,
        [property: Required]
        [property: StringLength(
            UserConstraints.PasswordMaxLength,
            MinimumLength = UserConstraints.PasswordMinLength
        )]
            string NewPassword,
        [property: Required]
        [property: MaxLength(UserConstraints.PasswordMaxLength)]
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
                    var user = await userManager.FindByEmailAsync(request.Email.Trim());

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
                    [FromQuery(Name = "uid")] string? userId,
                    [FromQuery(Name = "token")] string? encodedToken,
                    UserManager<WatchNetUser> userManager,
                    IOptions<ClientsOptions> options
                ) =>
                {
                    var homeUrl = options.Value.Web.Home.TrimEnd('/');
                    var normalizedUid = string.IsNullOrWhiteSpace(userId) ? null : userId.Trim();

                    IResult RedirectFailed() =>
                        normalizedUid is null
                            ? Results.Redirect($"{homeUrl}/?passwordReset=failed")
                            : Results.Redirect(
                                $"{homeUrl}/?passwordReset=failed#uid={Uri.EscapeDataString(normalizedUid)}"
                            );

                    IResult RedirectValid(string uid, string token) =>
                        Results.Redirect(
                            $"{homeUrl}/?passwordReset=valid#uid={Uri.EscapeDataString(uid)}&token={Uri.EscapeDataString(token)}"
                        );

                    if (
                        normalizedUid is null
                        || string.IsNullOrWhiteSpace(encodedToken)
                    )
                    {
                        return RedirectFailed();
                    }

                    var user = await userManager.FindByIdAsync(normalizedUid);

                    if (user is null)
                        return RedirectFailed();

                    if (!AuthEmailDispatcher.TryDecodeToken(encodedToken, out var originalToken))
                        return RedirectFailed();

                    var isTokenValid = await userManager.VerifyUserTokenAsync(
                        user,
                        userManager.Options.Tokens.PasswordResetTokenProvider,
                        UserManager<WatchNetUser>.ResetPasswordTokenPurpose,
                        originalToken
                    );

                    if (!isTokenValid)
                        return RedirectFailed();

                    return RedirectValid(user.Id, encodedToken);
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

                    if (!await userManager.HasPasswordAsync(user))
                    {
                        return Results.BadRequest(
                            "Account does not have a local password set. Request a password setup link instead."
                        );
                    }

                    if (request.CurrentPassword == request.NewPassword)
                    {
                        return Results.BadRequest(
                            "New password must be different from the current password."
                        );
                    }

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
