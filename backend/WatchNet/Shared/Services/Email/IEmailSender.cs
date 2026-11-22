using WatchNet.Models;

namespace WatchNet.Shared.Services.Email;

public interface IEmailSender
{
    Task SendTestAsync(EmailRecipient recipient, string language, CancellationToken ct = default);

    Task SendEmailConfirmationAsync(
        EmailRecipient recipient,
        string confirmationCode,
        string language,
        CancellationToken ct = default
    );

    Task SendPasswordResetAsync(
        EmailRecipient recipient,
        string resetCode,
        string language,
        CancellationToken ct = default
    );

    //Task SendMonthlyReleasesAsync(EmailRecipient recipient, CancellationToken ct = default); + UpcomingReleasesDto -> To be added

    //Task SendMonthlySummaryAsync(EmailRecipient recipient, CancellationToken ct = default); + SummaryDto -> To be added

    Task SendAsync(
        EmailTemplate template,
        EmailRecipient recipient,
        Dictionary<string, TemplateValue> values,
        string language,
        CancellationToken ct
    );
}
