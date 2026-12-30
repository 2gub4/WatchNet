using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using WatchNet.Data;
using WatchNet.Data.Queries;
using WatchNet.Models.Users;
using WatchNet.Shared.Auth;

namespace WatchNet.Features.User;

public enum ProfileAccessStatus
{
    Unauthorized,
    NotFound,
    Forbidden,
    Allowed,
}

public sealed record ProfileAccessResult(
    ProfileAccessStatus Status,
    UserProfileTarget? Target = null,
    bool IsOwner = false
)
{
    public static ProfileAccessResult Unauthorized() => new(ProfileAccessStatus.Unauthorized);

    public static ProfileAccessResult NotFound() => new(ProfileAccessStatus.NotFound);

    public static ProfileAccessResult Forbidden() => new(ProfileAccessStatus.Forbidden);

    public static ProfileAccessResult Allowed(UserProfileTarget target, bool isOwner) =>
        new(ProfileAccessStatus.Allowed, target, isOwner);
}

public sealed class ProfileAccessService(
    IWatchNetDbContext dbContext,
    IAuthorizationService authorizationService
)
{
    private readonly IWatchNetDbContext _dbContext = dbContext;
    private readonly IAuthorizationService _authorizationService = authorizationService;

    public async Task<ProfileAccessResult> ResolveAccessAsync(
        ClaimsPrincipal principal,
        HttpContext httpContext,
        string username,
        bool requirePublicProfile = true,
        CancellationToken ct = default
    )
    {
        var requesterId = principal.GetUserId();
        if (requesterId is null)
            return ProfileAccessResult.Unauthorized();

        var target = await _dbContext.GetUserProfileTargetAsync(username, ct);
        if (target is null)
            return ProfileAccessResult.NotFound();

        var isOwner = target.Id == requesterId;

        if (!isOwner)
        {
            var authResult = await _authorizationService.AuthorizeAsync(
                principal,
                httpContext,
                AuthPolicies.ConfirmedEmail
            );

            if (!authResult.Succeeded)
                return ProfileAccessResult.Forbidden();

            if (requirePublicProfile && !target.IsProfilePublic)
                return ProfileAccessResult.Forbidden();
        }

        return ProfileAccessResult.Allowed(target, isOwner);
    }
}
