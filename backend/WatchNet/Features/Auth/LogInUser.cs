using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Security.Cryptography;
using Hangfire;
using Microsoft.AspNetCore.Authentication;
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

                await dbContext.CreateUserLoginEventAsync(user.Id, ct);

                var roles = await userManager.GetRolesAsync(user);

                var accessToken = tokenService.GenerateJwtToken(user, roles);

                return Results.Ok(new { accessToken.TokenValue, accessToken.ExpirationTime });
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
                        return Results.InternalServerError("Failed to generate Google callback URL.");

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
                        return Results.BadRequest("Google account did not provide an email address.");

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

                    // TODO: Docelowo przenieść poniższą logikę rejestracji/łączenia kont i wydawania JWT do IAuthService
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
                                    async innerCt =>
                                    {
                                        var targetUser = await userManager.FindByIdAsync(
                                            existingUserByEmail.Id
                                        );

                                        if (targetUser is null)
                                            return (null, false, Results.Unauthorized());

                                        var wasUnconfirmed = !targetUser.EmailConfirmed;

                                        if (wasUnconfirmed)
                                        {
                                            if (await userManager.HasPasswordAsync(targetUser))
                                            {
                                                var removePasswordResult =
                                                    await userManager.RemovePasswordAsync(
                                                        targetUser
                                                    );

                                                if (!removePasswordResult.Succeeded)
                                                {
                                                    await dbContext.Database.RollbackTransactionAsync(
                                                        innerCt
                                                    );
                                                    dbContext.ChangeTracker.Clear();
                                                    return (
                                                        null,
                                                        false,
                                                        Results.BadRequest(
                                                            removePasswordResult.Errors
                                                        )
                                                    );
                                                }
                                            }

                                            targetUser.EmailConfirmed = true;

                                            var updateResult = await userManager.UpdateAsync(
                                                targetUser
                                            );

                                            if (!updateResult.Succeeded)
                                            {
                                                await dbContext.Database.RollbackTransactionAsync(
                                                    innerCt
                                                );
                                                dbContext.ChangeTracker.Clear();
                                                return (
                                                    null,
                                                    false,
                                                    Results.BadRequest(updateResult.Errors)
                                                );
                                            }
                                        }

                                        var addLoginResult = await userManager.AddLoginAsync(
                                            targetUser,
                                            loginInfo
                                        );

                                        if (!addLoginResult.Succeeded)
                                        {
                                            await dbContext.Database.RollbackTransactionAsync(
                                                innerCt
                                            );
                                            dbContext.ChangeTracker.Clear();
                                            return (
                                                null,
                                                false,
                                                Results.BadRequest(addLoginResult.Errors)
                                            );
                                        }

                                        return (targetUser, wasUnconfirmed, null);
                                    },
                                    ct
                                );

                            if (linkError is not null)
                                return linkError;

                            user = linkedUser!;
                            sendActivationEmail = activatedNow;
                        }
                        else
                        {
                            var (createdUser, registerError) =
                                await dbContext.ExecuteInTransactionAsync<(
                                    WatchNetUser? User,
                                    IResult? Error
                                )>(
                                    async innerCt =>
                                    {
                                        var generatedUsername = await GenerateUniqueUsernameAsync(
                                            email,
                                            userManager
                                        );

                                        var rawFullName = loginInfo
                                            .Principal.FindFirstValue(ClaimTypes.Name)
                                            ?.Trim();

                                        var fullName = string.IsNullOrWhiteSpace(rawFullName)
                                            ? null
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
                                            IsProfilePublic = true,
                                        };

                                        var createResult = await userManager.CreateAsync(newUser);

                                        if (!createResult.Succeeded)
                                        {
                                            await dbContext.Database.RollbackTransactionAsync(
                                                innerCt
                                            );
                                            dbContext.ChangeTracker.Clear();
                                            return (null, Results.BadRequest(createResult.Errors));
                                        }

                                        var roleResult = await userManager.AddToRoleAsync(
                                            newUser,
                                            Roles.User
                                        );

                                        if (!roleResult.Succeeded)
                                        {
                                            await dbContext.Database.RollbackTransactionAsync(
                                                innerCt
                                            );

                                            dbContext.ChangeTracker.Clear();
                                            return (null, Results.BadRequest(roleResult.Errors));
                                        }

                                        var addLoginResult = await userManager.AddLoginAsync(
                                            newUser,
                                            loginInfo
                                        );

                                        if (!addLoginResult.Succeeded)
                                        {
                                            await dbContext.Database.RollbackTransactionAsync(
                                                innerCt
                                            );

                                            dbContext.ChangeTracker.Clear();
                                            return (
                                                null,
                                                Results.BadRequest(addLoginResult.Errors)
                                            );
                                        }

                                        var defaultLists = DefaultUserListsFactory.CreateForUser(
                                            newUser.Id
                                        );

                                        await dbContext.UserLists.AddRangeAsync(
                                            defaultLists,
                                            innerCt
                                        );
                                        await dbContext.SaveChangesAsync(innerCt);

                                        return (newUser, null);
                                    },
                                    ct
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

                    await dbContext.CreateUserLoginEventAsync(user.Id, ct);

                    var roles = await userManager.GetRolesAsync(user);
                    var accessToken = tokenService.GenerateJwtToken(user, roles);

                    // TODO: Gdy powstanie frontend, zastąpić zwrot JSONa redirectem 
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

    private static async Task<string> GenerateUniqueUsernameAsync(
        string email,
        UserManager<WatchNetUser> userManager
    )
    {
        var localPart = email.Split('@')[0];
        var sanitizedChars = localPart
            .Select(ch => ch is '.' or ' ' ? '_' : ch)
            .Where(ch => char.IsAsciiLetterOrDigit(ch) || ch is '-' or '_')
            .ToArray();

        var baseUsername = new string(sanitizedChars).Trim('_', '-');

        const int suffixReserve = 9; // '_' + 8 znaków hex
        var maxBaseLength = UserConstraints.UserNameMaxLength - suffixReserve;

        if (baseUsername.Length > maxBaseLength)
            baseUsername = baseUsername[..maxBaseLength].TrimEnd('_', '-');

        if (baseUsername.Length < UserConstraints.UserNameMinLength)
            baseUsername = "watchnet_user";

        if (await userManager.FindByNameAsync(baseUsername) is null)
            return baseUsername;

        while (true)
        {
            var suffix = RandomNumberGenerator.GetHexString(8, lowercase: true);
            var candidate = $"{baseUsername}_{suffix}";

            if (await userManager.FindByNameAsync(candidate) is null)
                return candidate;
        }
    }
}
