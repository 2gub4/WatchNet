using Microsoft.AspNetCore.Identity;
using WatchNet.Data.Entities;
using WatchNet.Shared.Validation;

namespace WatchNet.Shared.Auth;

public sealed class ReservedUserNameValidator : IUserValidator<WatchNetUser>
{
    public const string ErrorCode = "ReservedUserName";

    public Task<IdentityResult> ValidateAsync(
        UserManager<WatchNetUser> manager,
        WatchNetUser user
    )
    {
        if (ReservedUserNames.IsReserved(user.UserName))
        {
            return Task.FromResult(
                IdentityResult.Failed(
                    new IdentityError
                    {
                        Code = ErrorCode,
                        Description = "This username is reserved and cannot be used.",
                    }
                )
            );
        }

        return Task.FromResult(IdentityResult.Success);
    }
}
