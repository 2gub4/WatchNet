using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using WatchNet.Data;

namespace WatchNet.Shared.Auth.AuthorizationHandlers;

public sealed class ConfirmedEmailAuthHandler(WatchNetDbContext dbContext) : AuthorizationHandler<ConfirmedEmailRequirement>
{
    
    private readonly WatchNetDbContext _dbContext = dbContext;

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        ConfirmedEmailRequirement requirement
    )
    {
        var uid = context.User.GetUserId();

        if (uid is null)
            return;

        var cancellationToken = (context.Resource as HttpContext)?.RequestAborted ?? 
            CancellationToken.None;

        var isEmailConfirmed = await _dbContext.Users
            .AsNoTracking()
            .Where(u => u.Id == uid)
            .Select(u => u.EmailConfirmed)
            .FirstOrDefaultAsync(cancellationToken);

        if (isEmailConfirmed) 
            context.Succeed(requirement);
        
    }
}
