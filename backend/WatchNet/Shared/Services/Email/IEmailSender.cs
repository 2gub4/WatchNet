using WatchNet.Models;
using WatchNet.Models.Newsletters;

namespace WatchNet.Shared.Services.Email;

public interface IEmailSender
{
    Task SendTestAsync(EmailRecipient recipient, string language, CancellationToken ct = default);

    Task SendEmailConfirmationAsync(
        EmailRecipient recipient,
        string confirmationUrl,
        string language,
        CancellationToken ct = default
    );

    Task SendPasswordResetAsync(
        EmailRecipient recipient,
        string resetUrl,
        string language,
        CancellationToken ct = default
    );

    Task SendAccountActivatedAsync(
        EmailRecipient recipient,
        string language,
        CancellationToken ct = default
    );

    Task SendPasswordChangedAsync(
        EmailRecipient recipient,
        string language,
        CancellationToken ct = default
    );

    Task SendMonthlyReleasesAsync(
        EmailRecipient recipient,
        UpcomingReleasesDto releasesDto,
        string language,
        CancellationToken ct = default
    );

    Task SendMonthlySummaryAsync(
        EmailRecipient recipient,
        MonthlySummaryDto summaryDto,
        string language,
        CancellationToken ct = default
    );

    Task SendAsync(
        EmailTemplate template,
        EmailRecipient recipient,
        Dictionary<string, TemplateValue> values,
        string language,
        CancellationToken ct
    );
}
