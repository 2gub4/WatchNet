namespace WatchNet.Shared.Services.Email;

public enum EmailTemplate
{
    Test = 0,
    EmailConfirmation = 1,
    PasswordReset = 2,
    MonthlyReleases = 3,
    MonthlySummary = 4,
    AccountActivated = 5,
    PasswordChanged = 6,
}

public sealed record EmailTemplateDefinition(string Subject, string FileName);

public static class EmailTemplateCatalog
{
    public static EmailTemplateDefinition Get(EmailTemplate template, string language) =>
        template switch
        {
            EmailTemplate.Test => new(
                GetSubject(
                    language,
                    en: "WatchNet - Test mail",
                    pl: "WatchNet - Wiadomość testowa"
                ),
                "test"
            ),
            EmailTemplate.EmailConfirmation => new(
                GetSubject(
                    language,
                    en: "WatchNet - Confirm your email",
                    pl: "WatchNet - Potwierdź swój adres e-mail"
                ),
                "email-confirmation"
            ),
            EmailTemplate.PasswordReset => new(
                GetSubject(
                    language,
                    en: "WatchNet - Password reset",
                    pl: "WatchNet - Resetowanie hasła"
                ),
                "password-reset"
            ),
            EmailTemplate.MonthlyReleases => new(
                GetSubject(
                    language,
                    en: "WatchNet - Upcoming releases ({{Period}})",
                    pl: "WatchNet - Nadchodzące premiery ({{Period}})"
                ),
                "monthly-releases"
            ),
            EmailTemplate.MonthlySummary => new(
                GetSubject(
                    language,
                    en: "WatchNet - Your activity last month",
                    pl: "WatchNet - Twoja aktywność w ostatnim miesiącu"
                ),
                "monthly-summary"
            ),
            EmailTemplate.AccountActivated => new(
                GetSubject(
                    language,
                    en: "WatchNet - Your account is now active",
                    pl: "WatchNet - Twoje konto zostało aktywowane"
                ),
                "account-activated"
            ),
            EmailTemplate.PasswordChanged => new(
                GetSubject(
                    language,
                    en: "WatchNet - Your password has been changed",
                    pl: "WatchNet - Twoje hasło zostało zmienione"
                ),
                "password-changed"
            ),
            _ => throw new ArgumentOutOfRangeException(
                nameof(template),
                template,
                "Unknown e-mail template."
            ),
        };

    private static string GetSubject(string language, string en, string pl) =>
        language.ToLowerInvariant() switch
        {
            "pl" => pl,
            _ => en,
        };
}
