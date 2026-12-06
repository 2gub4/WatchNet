using static WatchNet.Features.Auth.RegisterUser;
using static WatchNet.Features.Auth.LoginUser;
using Microsoft.AspNetCore.Identity;

namespace WatchNet.Shared.Auth;

public interface IAuthService
{
    Task RegisterUserAsync(
        RegistrationRequest request, 
        HttpContext context, 
        CancellationToken ct = default
    );

    Task LoginUserAsync(
        LoginRequest request, 
        CancellationToken ct = default
    );

    Task LoginWithExternalProvider(
        ExternalLoginInfo loginInfo,
        string? returnUrl,
        CancellationToken ct
    );

    //Task GenerateRefreshTokenAsync();
}
