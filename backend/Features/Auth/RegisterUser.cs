using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Hangfire;
using Microsoft.AspNetCore.Identity;
using WatchNet.Data;
using WatchNet.Data.Enums;
using WatchNet.Data.Queries;
using WatchNet.Data.Entities;
using WatchNet.Models.Lists;
using WatchNet.Shared.Auth;
using WatchNet.Shared.Utilities;
using WatchNet.Shared.Validation;

namespace WatchNet.Features.Auth;

public static class RegisterUser
{
    public record RegistrationRequest(
        [Required] [MaxLength(UserConstraints.EmailMaxLength)] [EmailAddress] string Email,
        [Required]
        [StringLength(
            UserConstraints.UserNameMaxLength,
            MinimumLength = UserConstraints.UserNameMinLength
        )]
            string Username,
        [MaxLength(UserConstraints.FullNameMaxLength)] string? FullName,
        [Required]
        [StringLength(
            UserConstraints.PasswordMaxLength,
            MinimumLength = UserConstraints.PasswordMinLength
        )]
            string Password,
        [EnumDataType(typeof(Gender))] Gender Gender,
        [EnumDataType(typeof(Language))] Language PreferredLanguage,
        int? BirthYear = null,
        bool SubscribesNewsletter = false,
        bool IsProfilePublic = false
    ) : IValidatableObject
    {
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var currentYear = DateTime.UtcNow.Year;

            if (
                string.IsNullOrWhiteSpace(Username)
                || Username.Trim().Length < UserConstraints.UserNameMinLength
            )
            {
                yield return new ValidationResult(
                    $"Username must be at least {UserConstraints.UserNameMinLength} non-whitespace characters.",
                    [nameof(Username)]
                );
            }
            else if (ReservedUserNames.IsReserved(Username))
            {
                yield return new ValidationResult(
                    "This username is reserved and cannot be used.",
                    [nameof(Username)]
                );
            }

            if (
                BirthYear is int year
                && (year < UserConstraints.MinBirthYear || year > currentYear)
            )
            {
                yield return new ValidationResult(
                    $"Birth year must be between {UserConstraints.MinBirthYear} and {currentYear}.",
                    [nameof(BirthYear)]
                );
            }
        }
    }

    public record AccountCompletionRequest(
        [property: StringLength(
            UserConstraints.UserNameMaxLength,
            MinimumLength = UserConstraints.UserNameMinLength
        )]
            string? Username = null,
        [property: MaxLength(UserConstraints.FullNameMaxLength)] string? FullName = null,
        [property: EnumDataType(typeof(Gender))] Gender? Gender = null,
        int? BirthYear = null,
        bool? SubscribesNewsletter = null,
        bool? IsProfilePublic = null
    ) : IValidatableObject
    {
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var currentYear = DateTime.UtcNow.Year;

            if (
                Username is not null
                && (
                    string.IsNullOrWhiteSpace(Username)
                    || Username.Trim().Length < UserConstraints.UserNameMinLength
                )
            )
            {
                yield return new ValidationResult(
                    $"Username must be at least {UserConstraints.UserNameMinLength} non-whitespace characters.",
                    [nameof(Username)]
                );
            }
            else if (Username is not null && ReservedUserNames.IsReserved(Username))
            {
                yield return new ValidationResult(
                    "This username is reserved and cannot be used.",
                    [nameof(Username)]
                );
            }

            if (
                BirthYear is int year
                && (year < UserConstraints.MinBirthYear || year > currentYear)
            )
            {
                yield return new ValidationResult(
                    $"Birth year must be between {UserConstraints.MinBirthYear} and {currentYear}.",
                    [nameof(BirthYear)]
                );
            }
        }
    }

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
                ITokenService tokenService,
                IAuthService authService,
                CancellationToken ct
            ) =>
            {
                var existingUsername = await userManager.FindByNameAsync(request.Username);

                if (existingUsername is not null)
                    return Results.BadRequest("Username already exists");

                var existingEmail = await userManager.FindByEmailAsync(request.Email);

                if (existingEmail is not null)
                    return Results.BadRequest("An account bound to this email already exists");

                var (newUser, registrationError) = await dbContext.ExecuteInTransactionAsync<(
                    WatchNetUser? User,
                    IResult? Error
                )>(
                    async _ =>
                    {
                        var user = new WatchNetUser
                        {
                            Email = request.Email.Trim(),
                            UserName = request.Username.Trim(),
                            FullName = string.IsNullOrWhiteSpace(request.FullName)
                                ? null
                                : request.FullName.Trim(),
                            Gender = request.Gender,
                            PreferredLanguage = request.PreferredLanguage,
                            BirthYear = request.BirthYear,
                            SubscribesNewsletter = request.SubscribesNewsletter,
                            IsProfilePublic = request.IsProfilePublic,
                        };

                        user.Lists = [.. DefaultUserListsFactory.CreateForUser(user.Id)];

                        if (
                            await userManager.CreateAsync(user, request.Password) is
                            { Succeeded: false } identityResult
                        )
                        {
                            return (null, Results.BadRequest(identityResult.Errors));
                        }

                        if (
                            await userManager.AddToRoleAsync(user, Roles.User) is
                            { Succeeded: false } roleAdditionResult
                        )
                        {
                            return (null, Results.BadRequest(roleAdditionResult.Errors));
                        }

                        return (user, null);
                    },
                    ct,
                    shouldCommit: r => r.Error is null
                );

                if (registrationError is not null)
                    return registrationError;

                await AuthEmailDispatcher.EnqueueEmailConfirmationAsync(
                    context,
                    newUser!,
                    userManager,
                    linkGenerator,
                    backgroundJobClient
                );

                await dbContext.CreateUserLoginEventAsync(newUser!.Id, LoginMethod.Credentials, ct);

                var accessToken = tokenService.GenerateJwtToken(newUser!, [Roles.User]);

                return Results.Ok(
                    new
                    {
                        accessToken.TokenValue,
                        accessToken.ExpirationTime,
                        IsNewUser = true,
                    }
                );
            }
        );

        app.MapPatch(
                "/auth/complete-registration",
                async (
                    ClaimsPrincipal principal,
                    AccountCompletionRequest request,
                    UserManager<WatchNetUser> userManager,
                    ITokenService tokenService
                ) =>
                {
                    var userId = principal.GetUserId();
                    if (userId is null)
                        return Results.Unauthorized();

                    var user = await userManager.FindByIdAsync(userId);
                    if (user is null)
                        return Results.Unauthorized();

                    if (request.Username is not null)
                    {
                        var trimmedUsername = request.Username.Trim();
                        var existingUsername = await userManager.FindByNameAsync(trimmedUsername);

                        if (existingUsername is not null && existingUsername.Id != user.Id)
                            return Results.Conflict("Username already in use");

                        user.UserName = trimmedUsername;
                    }

                    if (request.FullName is not null)
                    {
                        user.FullName = string.IsNullOrWhiteSpace(request.FullName)
                            ? null
                            : request.FullName.Trim();
                    }

                    if (request.Gender is Gender gender)
                        user.Gender = gender;

                    if (request.BirthYear is int birthYear)
                        user.BirthYear = birthYear;

                    if (request.SubscribesNewsletter is bool subscribesNewsletter)
                        user.SubscribesNewsletter = subscribesNewsletter;

                    if (request.IsProfilePublic is bool isProfilePublic)
                        user.IsProfilePublic = isProfilePublic;

                    var updateResult = await userManager.UpdateAsync(user);
                    if (!updateResult.Succeeded)
                    {
                        if (
                            updateResult.Errors.Any(e =>
                                e.Code == nameof(IdentityErrorDescriber.DuplicateUserName)
                            )
                        )
                        {
                            return Results.Conflict("Username already exists");
                        }

                        return Results.BadRequest(updateResult.Errors);
                    }

                    var roles = await userManager.GetRolesAsync(user);
                    var accessToken = tokenService.GenerateJwtToken(user, roles);
                    var userLang = user.PreferredLanguage.ToLangString();

                    return Results.Ok(
                        new
                        {
                            accessToken.TokenValue,
                            accessToken.ExpirationTime,
                            userLang,
                        }
                    );
                }
            )
            .RequireAuthorization();
    }
}
