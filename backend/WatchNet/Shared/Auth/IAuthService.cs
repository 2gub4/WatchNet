using System.Security.Claims;
using static WatchNet.Features.Auth.RegisterUser;
using static WatchNet.Features.Auth.LoginUser;

namespace WatchNet.Shared.Auth;

public interface IAuthService
{
    Task RegisterUserAsync(RegistrationRequest request, CancellationToken ct = default);
    Task LoginUserAsync(LoginRequest request, CancellationToken ct = default);

    Task LoginWithGoogleAsync(ClaimsPrincipal? claimsPrincipal, CancellationToken ct = default);
    Task LoginWithFacebookAsync(ClaimsPrincipal? claimsPrincipal, CancellationToken ct = default);

    //Task GenerateRefreshTokenAsync();
}
