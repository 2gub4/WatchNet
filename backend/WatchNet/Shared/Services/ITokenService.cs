using WatchNet.Data.Entities;

namespace WatchNet.Shared.Services;

public sealed record JwtToken(
    string TokenValue,
    DateTime? /*or DateTimeOffset*/
    ExpirationTime
);

public interface ITokenService
{
    JwtToken GenerateJwtToken(WatchNetUser user, IEnumerable<string> roles);

    // RefreshToken GenerateRefreshToken(WatchNetUser user, IEnumerable<string> roles);
}
