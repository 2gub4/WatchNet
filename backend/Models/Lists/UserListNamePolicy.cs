using WatchNet.Shared.Validation;

namespace WatchNet.Models.Lists;

public static class UserListNamePolicy
{
    public static (string?, string?) ValidateInput(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return (null, "Name cannot be empty.");

        var trimmed = name.Trim();

        if (trimmed.Length < UserListConstraints.NameMinLength)
            return (
                null,
                $"Name of a list must be at least {UserListConstraints.NameMinLength} characters."
            );

        if (trimmed.Length > UserListConstraints.NameMaxLength)
            return (
                null,
                $"Name of a list cannot exceed {UserListConstraints.NameMaxLength} characters."
            );

        if (ReservedListNames.All.Contains(trimmed))
            return (null, "Cannot assign reserved name for a list.");

        return (trimmed, null);
    }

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

        var maxSuffix = 1;
        var prefix = $"{incomingName} ";

        foreach (var existingName in existingSet)
        {
            if (existingName.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                var suffixPart = existingName.AsSpan(prefix.Length);

                if (int.TryParse(suffixPart, out var number) && number > maxSuffix)
                {
                    maxSuffix = number;
                }
            }
        }

        var suffix = $" {maxSuffix + 1}";
        var maxBaseLength = UserListConstraints.NameMaxLength - suffix.Length;
        var baseName =
            incomingName.Length > maxBaseLength
                ? incomingName[..maxBaseLength].TrimEnd()
                : incomingName;

        return $"{baseName}{suffix}";
    }
}
