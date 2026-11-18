using System.Text.RegularExpressions;

namespace WatchNet.Shared.Utilities;


// trzeba będzie użyć atrybutu dla kompilatora zamiast stałych, ale póki co działa
public static class RegexConstants
{
    public static readonly Regex EmailRegex = new(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase
    );

    public static readonly Regex PlaceholderRegex = new(
        @"\{\{\s*(?<key>[A-Za-z0-9_]+)\s*\}\}",
        RegexOptions.Compiled
    );
}
