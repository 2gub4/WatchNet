using System.ComponentModel.DataAnnotations;

namespace WatchNet.Shared.Utilities.StreamingUrlParser;

public class StreamingUrlParserOptions
{
    public const string SectionName = "Secrets";

    [Required, Url]
    public string StreamingPlatform { get; set; } = string.Empty;
}
