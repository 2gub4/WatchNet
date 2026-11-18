using WatchNet.Models;

namespace WatchNet.Shared.Services.Email;

public interface IEmailMessageBuilder
{
    Task<MessageContent> BuildAsync(
        EmailTemplate template,
        IReadOnlyDictionary<string, TemplateValue> values,
        string language,
        CancellationToken ct = default
    );
}
