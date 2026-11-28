using System.Text.RegularExpressions;

namespace WatchNet.Shared.Utilities;

public static partial class RegexPatterns
{
    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase)]
    public static partial Regex Email();

    [GeneratedRegex(@"\{\{\s*(?<key>[A-Za-z0-9_]+)\s*\}\}")]
    public static partial Regex Placeholder();
}
