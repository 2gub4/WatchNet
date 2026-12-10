using System.Text;
using WatchNet.Shared.Services.Email;

namespace WatchNet.Models.Newsletters;

public record MonthlySummaryDto(List<UserLoginDto> Activity)
{
    public int LoginCount => Activity.Count;

    public TemplateValue ToTemplateValue()
    {
        if (Activity.Count == 0)
            return TemplateValue.FromText(string.Empty);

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
}
