using Hangfire;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using System.Security.Cryptography;
using WatchNet.Data;
using WatchNet.Data.Entities;
using WatchNet.Shared.Validation;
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

    public async Task<string> GenerateUniqueUsernameAsync(
        string email,
        UserManager<WatchNetUser> userManager
    )
    {
        var localPart = email.Split('@')[0];
        var sanitizedChars = localPart
            .Select(ch => ch is '.' or ' ' ? '_' : ch)
            .Where(ch => char.IsAsciiLetterOrDigit(ch) || ch is '-' or '_')
            .ToArray();

        var baseUsername = new string(sanitizedChars).Trim('_', '-');

        const int suffixReserve = 9;
        var maxBaseLength = UserConstraints.UserNameMaxLength - suffixReserve;

        if (baseUsername.Length > maxBaseLength)
            baseUsername = baseUsername[..maxBaseLength].TrimEnd('_', '-');

        if (baseUsername.Length < UserConstraints.UserNameMinLength)
            baseUsername = "watchnet_user";

        if (await userManager.FindByNameAsync(baseUsername) is null)
            return baseUsername;

        while (true)
        {
            var suffix = RandomNumberGenerator.GetHexString(8, lowercase: true);
            var candidate = $"{baseUsername}_{suffix}";

            if (await userManager.FindByNameAsync(candidate) is null)
                return candidate;
        }
    }
}
