using System.Text;
using Hangfire;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using WatchNet.Data.Entities;
using WatchNet.Data.Enums;
using WatchNet.Models;
using WatchNet.Shared.Services.Email;

namespace WatchNet.Features.Auth;

public static class AuthEmailDispatcher
{
    public static async Task EnqueueEmailConfirmationAsync(
        HttpContext context,
        WatchNetUser user,
        UserManager<WatchNetUser> userManager,
        LinkGenerator linkGenerator,
        IBackgroundJobClient backgroundJobClient
    )
    {
        var rawToken = await userManager.GenerateEmailConfirmationTokenAsync(user);
        var callbackUrl = BuildCallbackUrl(
            context,
            linkGenerator,
            AuthEndpointsNames.ConfirmEmail,
            user.Id,
            rawToken
        );

        var recipient = CreateRecipient(user);
        var language = user.PreferredLanguage.ToLangString();

        backgroundJobClient.Enqueue<IEmailSender>(sender =>
            sender.SendEmailConfirmationAsync(
                recipient,
                callbackUrl,
                language,
                CancellationToken.None
            )
        );
    }

    public static async Task EnqueuePasswordResetAsync(
        HttpContext context,
        WatchNetUser user,
        UserManager<WatchNetUser> userManager,
        LinkGenerator linkGenerator,
        IBackgroundJobClient backgroundJobClient
    )
    {
        var rawToken = await userManager.GeneratePasswordResetTokenAsync(user);
        var callbackUrl = BuildCallbackUrl(
            context,
            linkGenerator,
            AuthEndpointsNames.VerifyPasswordReset,
            user.Id,
            rawToken
        );

        var recipient = CreateRecipient(user);
        var language = user.PreferredLanguage.ToLangString();

        backgroundJobClient.Enqueue<IEmailSender>(sender =>
            sender.SendPasswordResetAsync(
                recipient,
                callbackUrl,
                language,
                CancellationToken.None
            )
        );
    }

    public static void EnqueueAccountActivated(
        WatchNetUser user,
        IBackgroundJobClient backgroundJobClient
    )
    {
        var recipient = CreateRecipient(user);
        var language = user.PreferredLanguage.ToLangString();

        backgroundJobClient.Enqueue<IEmailSender>(sender =>
            sender.SendAccountActivatedAsync(recipient, language, CancellationToken.None)
        );
    }

    public static void EnqueuePasswordChanged(
        WatchNetUser user,
        IBackgroundJobClient backgroundJobClient
    )
    {
        var recipient = CreateRecipient(user);
        var language = user.PreferredLanguage.ToLangString();

        backgroundJobClient.Enqueue<IEmailSender>(sender =>
            sender.SendPasswordChangedAsync(recipient, language, CancellationToken.None)
        );
    }

    public static bool TryDecodeToken(string encodedToken, out string decodedToken)
    {
        decodedToken = string.Empty;

        if (string.IsNullOrWhiteSpace(encodedToken))
            return false;

        try
        {
            var bytes = WebEncoders.Base64UrlDecode(encodedToken);
            decodedToken = Encoding.UTF8.GetString(bytes);
            return true;
        }
        catch (FormatException)
        {
            return false;
        }
    }

    private static string BuildCallbackUrl(
        HttpContext context,
        LinkGenerator linkGenerator,
        string endpointName,
        string userId,
        string rawToken
    )
    {
        var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(rawToken));

        var url = linkGenerator.GetUriByName(
            context,
            endpointName,
            values: new { uid = userId, token = encodedToken }
        );

        return string.IsNullOrEmpty(url)
            ? throw new InvalidOperationException(
                $"Failed to generate callback URL for endpoint '{endpointName}'."
            )
            : url;
    }

    private static EmailRecipient CreateRecipient(WatchNetUser user) =>
        new(user.Email!, user.UserName ?? user.Email!);
}
