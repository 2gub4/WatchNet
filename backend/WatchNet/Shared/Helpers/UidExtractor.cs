using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;

namespace WatchNet.Shared.Helpers;

public static class UidExtractor
{
    public static string? GetUserId(ClaimsPrincipal principal)
        => principal.FindFirstValue(ClaimTypes.NameIdentifier)
           ?? principal.FindFirstValue(JwtRegisteredClaimNames.Sub)
           ?? principal.FindFirstValue("sub");
}
