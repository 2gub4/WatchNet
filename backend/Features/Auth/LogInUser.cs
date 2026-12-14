using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Hangfire;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Facebook;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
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
                    CancellationToken ct
                ) =>
                {
                    if (!string.IsNullOrWhiteSpace(remoteError))
                    {
                        await context.SignOutAsync(IdentityConstants.ExternalScheme);
                        return Results.BadRequest($"External provider error: {remoteError}");
                    }

                    var loginInfo = await signInManager.GetExternalLoginInfoAsync();
                    await context.SignOutAsync(IdentityConstants.ExternalScheme);

                    if (loginInfo is null)
                        return Results.Unauthorized();

                    var email = loginInfo.Principal.FindFirstValue(ClaimTypes.Email)?.Trim();

                    if (string.IsNullOrWhiteSpace(email))
                        return Results.BadRequest(
                            "Google account did not provide an email address."
                        );

                    var emailVerifiedClaim = loginInfo.Principal.FindFirstValue(
                        AuthExtensions.EmailVerifiedClaimType
                    );

                    if (
                        !bool.TryParse(emailVerifiedClaim, out var isEmailVerified)
                        || !isEmailVerified
                    )
                    {
                        return Results.BadRequest("Google account email is not verified.");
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
                                    IResult? Error
                                )>(
                                    async _ =>
                                    {
                                        var targetUser = await userManager.FindByIdAsync(
                                            existingUserByEmail.Id
                                        );

                                        if (targetUser is null)
                                            return (null, false, Results.Unauthorized());

                                        var wasUnconfirmed = !targetUser.EmailConfirmed;

                                        if (wasUnconfirmed)
                                        {
                                            if (
                                                await userManager.HasPasswordAsync(targetUser)
                                                && await userManager.RemovePasswordAsync(targetUser)
                                                    is { Succeeded: false } removePasswordResult
                                            )
                                            {
                                                return (
                                                    null,
                                                    false,
                                                    Results.BadRequest(removePasswordResult.Errors)
                                                );
                                            }

                                            targetUser.EmailConfirmed = true;

                                            if (
                                                await userManager.UpdateAsync(targetUser) is
                                                { Succeeded: false } updateResult
                                            )
                                            {
                                                return (
                                                    null,
                                                    false,
                                                    Results.BadRequest(updateResult.Errors)
                                                );
                                            }
                                        }

                                        if (
                                            await userManager.AddLoginAsync(
                                                targetUser,
                                                loginInfo
                                            ) is
                                            { Succeeded: false } addLoginResult
                                        )
                                        {
                                            return (
                                                null,
                                                false,
                                                Results.BadRequest(addLoginResult.Errors)
                                            );
                                        }

                                        return (targetUser, wasUnconfirmed, null);
                                    },
                                    ct,
                                    shouldCommit: r => r.Error is null
                                );

                            if (linkError is not null)
                                return linkError;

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
                                    IResult? Error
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
                                            { Succeeded: false } createResult
                                        )
                                        {
                                            return (null, Results.BadRequest(createResult.Errors));
                                        }

                                        if (
                                            await userManager.AddToRoleAsync(newUser, Roles.User) is
                                            { Succeeded: false } roleResult
                                        )
                                        {
                                            return (null, Results.BadRequest(roleResult.Errors));
                                        }

                                        if (
                                            await userManager.AddLoginAsync(newUser, loginInfo) is
                                            { Succeeded: false } addLoginResult
                                        )
                                        {
                                            return (
                                                null,
                                                Results.BadRequest(addLoginResult.Errors)
                                            );
                                        }

                                        return (newUser, null);
                                    },
                                    ct,
                                    shouldCommit: r => r.Error is null
                                );

                            if (registerError is not null)
                                return registerError;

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
                    {
                        return Results.Problem(
                            title: "Account temporarily locked",
                            detail: "Too many failed login attempts. Please try again later.",
                            statusCode: StatusCodes.Status423Locked
                        );
                    }

                    if (!await signInManager.CanSignInAsync(user))
                        return Results.Unauthorized();

                    await dbContext.CreateUserLoginEventAsync(user.Id, LoginMethod.Google, ct);

                    var roles = await userManager.GetRolesAsync(user);
                    var accessToken = tokenService.GenerateJwtToken(user, roles);

                    // TODO: Gdy powstanie frontend, zastąpić redirectem
                    return Results.Ok(
                        new
                        {
                            accessToken.TokenValue,
                            accessToken.ExpirationTime,
                            IsNewUser = isNewUser,
                        }
                    );
                }
            )
            .AllowAnonymous()
            .WithName(AuthEndpointsNames.GoogleLoginCallback);
    }
}
