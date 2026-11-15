using System.Text.RegularExpressions;

namespace WatchNet.Shared.Utilities;

public static class RegexConstants
{
    public static readonly Regex EmailRegex = new(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase
    );
}
