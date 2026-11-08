namespace WatchNet.Shared.Utilities;

public static class TextExtensions
{
    public static string ToKebabCase(this string text)
    {
        return text.ToLower().Replace(' ', '-');
    }
}
