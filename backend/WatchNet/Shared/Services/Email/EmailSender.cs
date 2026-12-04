using MailKit;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using MimeKit;
using WatchNet.Models;
using WatchNet.Models.Newsletters;

namespace WatchNet.Shared.Services.Email;

public sealed class EmailSender(IEmailMessageBuilder renderer, IOptions<SmtpOptions> smtpOptions)
    : IEmailSender
{
    private readonly SmtpOptions _smtp = smtpOptions.Value;

    public Task SendTestAsync(
        EmailRecipient recipient,
        string language,
        CancellationToken ct = default
    ) => SendAsync(EmailTemplate.Test, recipient, [], language, ct);

    public Task SendEmailConfirmationAsync(
        EmailRecipient recipient,
        string confirmationUrl,
        string language,
        CancellationToken ct = default
    ) =>
        SendAsync(
            EmailTemplate.EmailConfirmation,
            recipient,
            new() { ["Url"] = confirmationUrl },
            language,
            ct
        );

    public Task SendPasswordResetAsync(
        EmailRecipient recipient,
        string resetUrl,
        string language,
        CancellationToken ct = default
    ) =>
        SendAsync(
            EmailTemplate.PasswordReset,
            recipient,
            new() { ["Url"] = resetUrl },
            language,
            ct
        );

    public Task SendAccountActivatedAsync(
        EmailRecipient recipient,
        string language,
        CancellationToken ct = default
    ) => SendAsync(EmailTemplate.AccountActivated, recipient, [], language, ct);

    public Task SendPasswordChangedAsync(
        EmailRecipient recipient,
        string language,
        CancellationToken ct = default
    ) => SendAsync(EmailTemplate.PasswordChanged, recipient, [], language, ct);

    public Task SendMonthlyReleasesAsync(
        EmailRecipient recipient,
        UpcomingReleasesDto releasesDto,
        string language,
        CancellationToken ct = default
    ) =>
        SendAsync(
            EmailTemplate.MonthlyReleases,
            recipient,
            new()
            {
                ["Period"] = releasesDto.GetPeriodLabel(language),
                ["Movies"] = releasesDto.Movies.ToTemplateValue(language),
                ["TvSeries"] = releasesDto.Tv.ToTemplateValue(language),
                ["LocalReleases"] = releasesDto.Local.ToTemplateValue(language),
            },
            language,
            ct
        );

    public Task SendMonthlySummaryAsync(
        EmailRecipient recipient,
        MonthlySummaryDto summaryDto,
        string language,
        CancellationToken ct = default
    ) =>
        SendAsync(
            EmailTemplate.MonthlySummary,
            recipient,
            new()
            {
                ["LoginCount"] = summaryDto.LoginCount.ToString(),
                ["Activity"] = summaryDto.ToTemplateValue(),
            },
            language,
            ct
        );

    public async Task SendAsync(
        EmailTemplate template,
        EmailRecipient recipient,
        Dictionary<string, TemplateValue> values,
        string language,
        CancellationToken ct
    )
    {
        var templateLanguage = NormalizeTemplateLanguage(language);

        values.TryAdd(
            "UserName",
            string.IsNullOrWhiteSpace(recipient.Name) ? "there" : recipient.Name
        );

        var email = await renderer.BuildAsync(template, values, templateLanguage, ct);

        var message = new MimeMessage();

        message.From.Add(new MailboxAddress(_smtp.FromName, _smtp.FromAddress));

        message.To.Add(new MailboxAddress(recipient.Name ?? string.Empty, recipient.Address));

        message.Subject = email.Subject;

        message.Body = new BodyBuilder
        {
            HtmlBody = email.HtmlBody,
            TextBody = email.TextBody,
        }.ToMessageBody();

        using var client = new SmtpClient();

        await client.ConnectAsync(_smtp.Host, _smtp.Port, _smtp.UseSsl, ct);

        if (!string.IsNullOrEmpty(_smtp.UserName))
            await client.AuthenticateAsync(_smtp.UserName, _smtp.Password, ct);

        await client.SendAsync(new SendRequest(message), ct);

        await client.DisconnectAsync(true, ct);
    }

    private static string NormalizeTemplateLanguage(string language) =>
        string.IsNullOrWhiteSpace(language) || language.Trim().Length < 2
            ? "en"
            : language.Trim()[..2].ToLowerInvariant();
}
