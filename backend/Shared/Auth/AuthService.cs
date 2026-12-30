using System.Security.Claims;
using System.Security.Cryptography;
using Hangfire;
using Microsoft.AspNetCore.Identity;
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
    ITokenService tokenService
) : IAuthService
{
    private readonly UserManager<WatchNetUser> _userManager = userManager;
    private readonly SignInManager<WatchNetUser> _signInManager = signInManager;
    private readonly IWatchNetDbContext _dbContext = dbContext;
    private readonly ITokenService _tokenService = tokenService;

    public Task RegisterUserAsync(RegistrationRequest request, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    public async Task LoginUserAsync(LoginRequest request, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    public Task LoginWithExternalProvider(
        ExternalLoginInfo loginInfo,
        string? returnUrl,
        CancellationToken ct
    )
    {
        throw new NotImplementedException();
    }

    //zmienić na private jak wyciągnę tu logikę tworzenia usera albo zignoruję i to będzie uzupełniane na froncie
    public static async Task<string> GenerateUniqueUsernameAsync(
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

        if (
            baseUsername.Length < UserConstraints.UserNameMinLength
            || ReservedUserNames.IsReserved(baseUsername)
        )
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
