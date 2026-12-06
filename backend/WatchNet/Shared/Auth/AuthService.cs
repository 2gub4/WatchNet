using System.Security.Claims;
using static WatchNet.Features.Auth.RegisterUser;
using static WatchNet.Features.Auth.LoginUser;

namespace WatchNet.Shared.Auth;

public sealed class AuthService : IAuthService
{
    public async Task RegisterUserAsync(RegistrationRequest request, CancellationToken ct = default)
    {

    }

    public async Task LoginUserAsync(LoginRequest request, CancellationToken ct = default)
    {

    }

    public async Task LoginWithGoogleAsync(ClaimsPrincipal? claimsPrincipal, CancellationToken ct = default)
    {

    }

    public async Task LoginWithFacebookAsync(ClaimsPrincipal? claimsPrincipal, CancellationToken ct = default) 
    {
        
    }
}
