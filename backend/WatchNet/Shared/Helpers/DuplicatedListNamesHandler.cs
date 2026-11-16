namespace WatchNet.Shared.Helpers;

public static class DuplicatedListNamesHandler
{
    public static string ResolveUniqueName(
        string incomingName,
        IEnumerable<string> existingMatchingNames
    )
    {
        var existingSet = new HashSet<string>(
            existingMatchingNames,
            StringComparer.OrdinalIgnoreCase
        );

        if (!existingSet.Contains(incomingName))
            return incomingName;

        int maxSuffix = 1;
        string prefix = $"{incomingName} ";

        foreach (var existingName in existingSet)
        {
            if (existingName.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                var suffixPart = existingName.AsSpan(prefix.Length);

                if (int.TryParse(suffixPart, out int number) && number > maxSuffix)
                {
                    maxSuffix = number;
                }
            }
        }

        return $"{incomingName} {maxSuffix + 1}";
    }
}
