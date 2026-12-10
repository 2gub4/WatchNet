using Microsoft.AspNetCore.Identity;
using static WatchNet.Features.Auth.LoginUser;
using static WatchNet.Features.Auth.RegisterUser;

namespace WatchNet.Shared.Auth;

public interface IAuthService
{
    Task RegisterUserAsync(RegistrationRequest request, CancellationToken ct = default);

    Task LoginUserAsync(LoginRequest request, CancellationToken ct = default);

    Task LoginWithExternalProvider(
        ExternalLoginInfo loginInfo,
        string? returnUrl,
        CancellationToken ct
    );

    //Task GenerateRefreshTokenAsync();
}
