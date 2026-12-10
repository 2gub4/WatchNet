namespace WatchNet.Data.Enums;

public enum Language
{
    Polish = 0,
    English = 1,
}

public static class LanguageExtensions
{
    public static string ToLangString(this Language language) =>
        language switch
        {
            Language.Polish => "pl-PL",
            Language.English => "en-US",
            _ => "en-US",
        };
}
