using System.ComponentModel.DataAnnotations;
using Hangfire;
using Microsoft.AspNetCore.Identity;
using WatchNet.Data;
using WatchNet.Data.Entities;
using WatchNet.Data.Enums;
using WatchNet.Models.Lists;
using WatchNet.Shared.Auth;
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
        bool IsProfilePublic = true
    ) : IValidatableObject
    {
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var currentYear = DateTime.UtcNow.Year;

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

                var (requester, registrationError) = await dbContext.ExecuteInTransactionAsync<(
                    WatchNetUser? User,
                    IResult? Error
                )>(
                    async innerCt =>
                    {
                        var requester = new WatchNetUser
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
                            IsProfilePublic = false,
                        };

                        var identityResult = await userManager.CreateAsync(
                            requester,
                            request.Password
                        );

                        if (!identityResult.Succeeded)
                        {
                            await dbContext.Database.RollbackTransactionAsync(innerCt);
                            dbContext.ChangeTracker.Clear();
                            return (null, Results.BadRequest(identityResult.Errors));
                        }

                        var roleAdditionResult = await userManager.AddToRoleAsync(
                            requester,
                            Roles.User
                        );

                        if (!roleAdditionResult.Succeeded)
                        {
                            await dbContext.Database.RollbackTransactionAsync(innerCt);
                            dbContext.ChangeTracker.Clear();
                            return (null, Results.BadRequest(roleAdditionResult.Errors));
                        }

                        var defaultLists = DefaultUserListsFactory.CreateForUser(requester.Id);

                        await dbContext.UserLists.AddRangeAsync(defaultLists, innerCt);
                        await dbContext.SaveChangesAsync(innerCt);

                        return (requester, null);
                    },
                    ct
                );

                if (registrationError is not null)
                    return registrationError;

                await AuthEmailDispatcher.EnqueueEmailConfirmationAsync(
                    context,
                    requester!,
                    userManager,
                    linkGenerator,
                    backgroundJobClient
                );

                return Results.Ok("User successfully registered");
            }
        );
    }
}
