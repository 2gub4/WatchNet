//TEMPORARY SOLUTION FOR DEVELOPMENT

using System.Security.Claims;

namespace WatchNet.Shared.Helpers;

public class DevUsrAuth
{
    private readonly RequestDelegate _next;

    public DevUsrAuth(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, "dev-id"),
            new Claim(ClaimTypes.Name, "developer"),
            new Claim(ClaimTypes.Email, "dev@local.pl"),
            new Claim(ClaimTypes.Role, "Developer"),
        };

        var identity = new ClaimsIdentity(claims, "DevAuthenticationType");
        context.User = new ClaimsPrincipal(identity);

        await _next(context);
    }
}
