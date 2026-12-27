using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Hangfire;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using WatchNet.Data;
using WatchNet.Data.Entities;
using WatchNet.Data.Enums;
using WatchNet.Data.Queries;
using WatchNet.Models.Lists;
using WatchNet.Shared.Auth;
using WatchNet.Shared.Utilities;
using WatchNet.Shared.Validation;

namespace WatchNet.Features.Auth;

public class LoginUser
{
    public record LoginRequest(
        [Required] [MaxLength(UserConstraints.EmailMaxLength)] string Identifier,
        [Required] [MaxLength(UserConstraints.PasswordMaxLength)] string Password
    );

    public static void MapLoginEndpoints(IEndpointRouteBuilder app)
    {
        var signIns = app.MapGroup("/auth/login");

        signIns.MapPost(
            "",
            async (
                LoginRequest request,
                SignInManager<WatchNetUser> signInManager,
                UserManager<WatchNetUser> userManager,
                ITokenService tokenService,
                IWatchNetDbContext dbContext,
                CancellationToken ct
            ) =>
            {
                var login = request.Identifier;

                var user = RegexPatterns.Email().IsMatch(login)
                    ? await userManager.FindByEmailAsync(login)
                    : await userManager.FindByNameAsync(login);

                if (user is null)
                    return Results.Unauthorized();

                var signInResult = await signInManager.CheckPasswordSignInAsync(
                    user,
                    request.Password,
                    lockoutOnFailure: true
                );

                if (signInResult.IsLockedOut)
                {
                    return Results.Problem(
                        title: "Account temporarily locked",
                        detail: "Too many failed login attempts. Please try again later.",
                        statusCode: StatusCodes.Status423Locked
                    );
                }

                if (!signInResult.Succeeded)
                    return Results.Unauthorized();

                await dbContext.CreateUserLoginEventAsync(user.Id, Data.Enums.LoginMethod.Credentials, ct);

                var roles = await userManager.GetRolesAsync(user);

                var accessToken = tokenService.GenerateJwtToken(user, roles);

                var userLang = user.PreferredLanguage.ToLangString();

                return Results.Ok(new { accessToken.TokenValue, accessToken.ExpirationTime, userLang });
            }
        );

        signIns
            .MapGet(
                "/google",
                (
                    [FromQuery] string? returnUrl,
                    LinkGenerator linkGenerator,
                    SignInManager<WatchNetUser> signInManager,
                    HttpContext context
                ) =>
                {
                    var callbackUrl = linkGenerator.GetPathByName(
                        context,
                        AuthEndpointsNames.GoogleLoginCallback,
                        values: string.IsNullOrWhiteSpace(returnUrl) ? null : new { returnUrl }
                    );

                    if (string.IsNullOrEmpty(callbackUrl))
                        return Results.InternalServerError(
                            "Failed to generate Google callback URL."
                        );

                    var properties = signInManager.ConfigureExternalAuthenticationProperties(
                        provider: GoogleDefaults.AuthenticationScheme,
                        redirectUrl: callbackUrl
                    );

                    return Results.Challenge(properties, [GoogleDefaults.AuthenticationScheme]);
                }
            )
            .AllowAnonymous();

        signIns
            .MapGet(
                "/google/callback",
                async (
                    [FromQuery] string? returnUrl,
                    [FromQuery] string? remoteError,
                    HttpContext context,
                    UserManager<WatchNetUser> userManager,
                    SignInManager<WatchNetUser> signInManager,
                    ITokenService tokenService,
                    IWatchNetDbContext dbContext,
                    IBackgroundJobClient backgroundJobClient,
                    IAuthService authService,
                    IOptions<ClientsOptions> options,
                    CancellationToken ct
                ) =>
                {
                    var webUrl = options.Value.Web.Home.TrimEnd('/');

                    IResult RedirectionSuccess(
                        string token,
                        DateTime? expirationTime,
                        bool firstSignIn
                    )
                    {
                        var isoExpiration = expirationTime?.ToString("O") ?? string.Empty;
                        var firstSignInFlag = firstSignIn ? "true" : "false";

                        return Results.Redirect(
                            $"{webUrl}/auth/callback"
                                + $"#token={Uri.EscapeDataString(token)}"
                                + $"&tokenExpiration={Uri.EscapeDataString(isoExpiration)}"
                                + $"&firstSignIn={firstSignInFlag}"
                        );
                    }

                    IResult RedirectionFailed(string errorCode) =>
                        Results.Redirect(
                            $"{webUrl}/auth/callback#error={Uri.EscapeDataString(errorCode)}"
                        );

                    if (!string.IsNullOrWhiteSpace(remoteError))
                    {
                        await context.SignOutAsync(IdentityConstants.ExternalScheme);
                        var errorCode = string.Equals(
                            remoteError,
                            "access_denied",
                            StringComparison.OrdinalIgnoreCase
                        )
                            ? "cancelled"
                            : "provider-error";
                        return RedirectionFailed(errorCode);
                    }

                    var loginInfo = await signInManager.GetExternalLoginInfoAsync();
                    await context.SignOutAsync(IdentityConstants.ExternalScheme);

                    if (loginInfo is null)
                        return RedirectionFailed("login-failed");

                    var email = loginInfo.Principal.FindFirstValue(ClaimTypes.Email)?.Trim();

                    if (string.IsNullOrWhiteSpace(email))
                        return RedirectionFailed("missing-email");

                    var emailVerifiedClaim = loginInfo.Principal.FindFirstValue(
                        AuthExtensions.EmailVerifiedClaimType
                    );

                    if (
                        !bool.TryParse(emailVerifiedClaim, out var isEmailVerified)
                        || !isEmailVerified
                    )
                    {
                        return RedirectionFailed("unverified-email");
                    }

                    var isNewUser = false;
                    var sendActivationEmail = false;

                    var user = await userManager.FindByLoginAsync(
                        loginInfo.LoginProvider,
                        loginInfo.ProviderKey
                    );

                    if (user is null)
                    {
                        var existingUserByEmail = await userManager.FindByEmailAsync(email);

                        if (existingUserByEmail is not null)
                        {
                            var (linkedUser, activatedNow, linkError) =
                                await dbContext.ExecuteInTransactionAsync<(
                                    WatchNetUser? User,
                                    bool ActivatedNow,
                                    string? ErrorCode
                                )>(
                                    async _ =>
                                    {
                                        var targetUser = await userManager.FindByIdAsync(
                                            existingUserByEmail.Id
                                        );

                                        if (targetUser is null)
                                            return (null, false, "login-failed");

                                        var wasUnconfirmed = !targetUser.EmailConfirmed;

                                        if (wasUnconfirmed)
                                        {
                                            if (
                                                await userManager.HasPasswordAsync(targetUser)
                                                && await userManager.RemovePasswordAsync(targetUser)
                                                    is { Succeeded: false }
                                            )
                                            {
                                                return (
                                                    null,
                                                    false,
                                                    "account-linking-failed"
                                                );
                                            }

                                            targetUser.EmailConfirmed = true;

                                            if (
                                                await userManager.UpdateAsync(targetUser) is
                                                { Succeeded: false }
                                            )
                                            {
                                                return (
                                                    null,
                                                    false,
                                                    "account-linking-failed"
                                                );
                                            }
                                        }

                                        if (
                                            await userManager.AddLoginAsync(
                                                targetUser,
                                                loginInfo
                                            ) is
                                            { Succeeded: false }
                                        )
                                        {
                                            return (
                                                null,
                                                false,
                                                "account-linking-failed"
                                            );
                                        }

                                        return (targetUser, wasUnconfirmed, null);
                                    },
                                    ct,
                                    shouldCommit: r => r.ErrorCode is null
                                );

                            if (linkError is not null)
                                return RedirectionFailed(linkError);

                            user = linkedUser!;
                            sendActivationEmail = activatedNow;
                        }
                        else
                        {
                            var generatedUsername = await AuthService.GenerateUniqueUsernameAsync(
                                email,
                                userManager
                            );

                            var (createdUser, registerError) =
                                await dbContext.ExecuteInTransactionAsync<(
                                    WatchNetUser? User,
                                    string? ErrorCode
                                )>(
                                    async _ =>
                                    {
                                        var rawFullName = loginInfo
                                            .Principal.FindFirstValue(ClaimTypes.Name)
                                            ?.Trim();

                                        var fullName =
                                            string.IsNullOrWhiteSpace(rawFullName) ? null
                                            : rawFullName.Length > UserConstraints.FullNameMaxLength
                                                ? rawFullName[..UserConstraints.FullNameMaxLength]
                                            : rawFullName;

                                        var newUser = new WatchNetUser
                                        {
                                            Email = email,
                                            EmailConfirmed = true,
                                            UserName = generatedUsername,
                                            FullName = fullName,
                                            Gender = Gender.NotSpecified,
                                            PreferredLanguage = Language.Polish,
                                            BirthYear = null,
                                            SubscribesNewsletter = false,
                                            IsProfilePublic = false,
                                        };

                                        newUser.Lists =
                                        [
                                            .. DefaultUserListsFactory.CreateForUser(newUser.Id),
                                        ];

                                        if (
                                            await userManager.CreateAsync(newUser) is
                                            { Succeeded: false }
                                        )
                                        {
                                            return (null, "registration-failed");
                                        }

                                        if (
                                            await userManager.AddToRoleAsync(newUser, Roles.User) is
                                            { Succeeded: false }
                                        )
                                        {
                                            return (null, "registration-failed");
                                        }

                                        if (
                                            await userManager.AddLoginAsync(newUser, loginInfo) is
                                            { Succeeded: false }
                                        )
                                        {
                                            return (null, "registration-failed");
                                        }

                                        return (newUser, null);
                                    },
                                    ct,
                                    shouldCommit: r => r.ErrorCode is null
                                );

                            if (registerError is not null)
                                return RedirectionFailed(registerError);

                            user = createdUser!;
                            isNewUser = true;
                            sendActivationEmail = true;
                        }
                    }

                    if (sendActivationEmail)
                    {
                        AuthEmailDispatcher.EnqueueAccountActivated(user, backgroundJobClient);
                    }

                    if (await userManager.IsLockedOutAsync(user))
                        return RedirectionFailed("account-locked");

                    if (!await signInManager.CanSignInAsync(user))
                        return RedirectionFailed("sign-in-not-allowed");

                    await dbContext.CreateUserLoginEventAsync(user.Id, LoginMethod.Google, ct);

                    var roles = await userManager.GetRolesAsync(user);
                    var accessToken = tokenService.GenerateJwtToken(user, roles);

                    return RedirectionSuccess(
                        token: accessToken.TokenValue,
                        expirationTime: accessToken.ExpirationTime,
                        firstSignIn: isNewUser
                    );
                }
            )
            .AllowAnonymous()
            .WithName(AuthEndpointsNames.GoogleLoginCallback);
    }
}
