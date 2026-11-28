using System.Collections.Concurrent;
using Microsoft.Extensions.Options;
using WatchNet.Models;
using WatchNet.Shared.Utilities;

namespace WatchNet.Shared.Services.Email;

public sealed partial class EmailMessageBuilder(IOptions<TemplateOptions> options)
    : IEmailMessageBuilder
{
    private readonly string _templatesDirectory = Path.Combine(
        AppContext.BaseDirectory,
        options.Value.EmailsPath
    );
    private readonly ConcurrentDictionary<string, string> _cache = new();

    public async Task<MessageContent> BuildAsync(
        EmailTemplate template,
        IReadOnlyDictionary<string, TemplateValue> values,
        string language,
        CancellationToken ct = default
    )
    {
        var definition = EmailTemplateCatalog.Get(template, language);

        var htmlTemplate = await LoadAsync($"{definition.FileName}-{language}.html", ct);
        var textTemplate = await LoadAsync($"{definition.FileName}-{language}.txt", ct);

        return new MessageContent(
            Subject: Fill(definition.Subject, values, v => v.Text, template),
            HtmlBody: Fill(htmlTemplate, values, v => v.Html, template),
            TextBody: Fill(textTemplate, values, v => v.Text, template)
        );
    }

    private static string Fill(
        string content,
        IReadOnlyDictionary<string, TemplateValue> values,
        Func<TemplateValue, string> selector,
        EmailTemplate template
    )
    {
        return RegexPatterns
            .Placeholder()
            .Replace(content, match =>
            {
                var key = match.Groups["key"].Value;

                return values.TryGetValue(key, out var value)
                    ? selector(value)
                    : throw new InvalidOperationException(
                        $"No value provided for placeholder '{key}' in e-mail template '{template}'."
                    );
            });
    }

    private async Task<string> LoadAsync(string fileName, CancellationToken ct)
    {
        if (_cache.TryGetValue(fileName, out var cached))
            return cached;

        var fullPath = Path.Combine(_templatesDirectory, fileName);

        if (!File.Exists(fullPath))
            throw new FileNotFoundException($"E-mail template '{fileName}' not found.", fullPath);

        var content = await File.ReadAllTextAsync(fullPath, ct);

        return _cache.GetOrAdd(fileName, content);
    }
}
