using System.Net;
using System.Text;
using WatchNet.Shared.Services.Email;

namespace WatchNet.Models.Newsletters;

public record MonthlySummaryDto(List<UserLoginDto> Activity)
{
    public int LoginCount => Activity.Count;

    public TemplateValue ToTemplateValue(string language = "en")
    {
        if (Activity.Count == 0)
        {
            var emptyMessage = GetEmptyMessage(language);
            return TemplateValue.FromFragments(
                $"<p>{WebUtility.HtmlEncode(emptyMessage)}</p>",
                emptyMessage
            );
        }

        var htmlBuilder = new StringBuilder("<ul>");
        var textBuilder = new StringBuilder();

        for (var i = 0; i < Activity.Count; i++)
        {
            var item = Activity[i].ToTemplateValue();

            if (i > 0)
                textBuilder.AppendLine();

            textBuilder.Append(item.Text);
            htmlBuilder.Append(item.Html);
        }

        htmlBuilder.Append("</ul>");

        return TemplateValue.FromFragments(htmlBuilder.ToString(), textBuilder.ToString());
    }

    public override string ToString() => ToTemplateValue().Text;

    private static string GetEmptyMessage(string language) =>
        language.StartsWith("pl", StringComparison.OrdinalIgnoreCase)
            ? "Brak zarejestrowanych logowań w ostatnim miesiącu."
            : "No recorded logins in the past month.";
}
