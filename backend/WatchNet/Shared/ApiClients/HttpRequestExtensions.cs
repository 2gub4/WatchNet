namespace WatchNet.Shared.ApiClients;

public static class HttpRequestExtensions
{
    public static string GetLanguageFromRequest(this HttpRequest request)
    {
        string[] defaultLanguages = ["en-US", "pl-PL"];
        string? headerLang = request.Headers.AcceptLanguage.ToString();
        string? queryLang = request.Query["lang"].ToString();
        Console.WriteLine($"Języki: \n\theader: {headerLang}\n\tquery: {queryLang}");

        return (headerLang is not null && defaultLanguages.Contains(headerLang)) ? headerLang :
               (queryLang is not null && defaultLanguages.Contains(queryLang)) ? queryLang :
               "en-US";
    }
}
