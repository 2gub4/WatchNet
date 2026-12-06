using Hangfire;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using WatchNet.Data;
using WatchNet.Data.Entities;
using static WatchNet.Features.Auth.LoginUser;
using static WatchNet.Features.Auth.RegisterUser;

namespace WatchNet.Shared.Auth;

public sealed class AuthService(
    UserManager<WatchNetUser> userManager,
    SignInManager<WatchNetUser> signInManager,
    IWatchNetDbContext dbContext,
    ITokenService tokenService,
    IBackgroundJobClient backgroundJobClient
) : IAuthService
{
    private readonly UserManager<WatchNetUser> _userManager = userManager;
    private readonly SignInManager<WatchNetUser> _signInManager = signInManager;
    private readonly IWatchNetDbContext _dbContext = dbContext;
    private readonly ITokenService _tokenService = tokenService;
    private readonly IBackgroundJobClient _backgroundJobClient = backgroundJobClient;

    public Task RegisterUserAsync(RegistrationRequest request, HttpContext context, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }
    

    public async Task LoginUserAsync(LoginRequest request, CancellationToken ct = default)
    {

    }


    public Task LoginWithExternalProvider(ExternalLoginInfo loginInfo, string? returnUrl, CancellationToken ct)
    {
        throw new NotImplementedException();
    }
}
