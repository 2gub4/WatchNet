using System.Net;

namespace WatchNet.Shared.Services.Email;

public sealed record TemplateValue(string Html, string Text)
{
    public static TemplateValue FromText(string? value)
    {
        value ??= string.Empty;
        return new TemplateValue(WebUtility.HtmlEncode(value), value);
    }
    
    public static TemplateValue FromFragments(string html, string text) => new(html, text);

    public static implicit operator TemplateValue(string? value) => FromText(value);
}
