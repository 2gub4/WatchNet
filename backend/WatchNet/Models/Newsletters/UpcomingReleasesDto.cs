using System.Globalization;
using System.Net;
using System.Text;
using WatchNet.Models.Dtos.Tmdb;
using WatchNet.Shared.Services.Email;

namespace WatchNet.Models.Newsletters;

public record UpcomingReleasesDto(UpcomingTv Tv, UpcomingMovies Movies, DateOnly? Period = null)
{
    public string GetPeriodLabel(string language = "en")
    {
        var date = Period ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var isPolish = language.StartsWith("pl", StringComparison.OrdinalIgnoreCase);
        var culture = CultureInfo.GetCultureInfo(isPolish ? "pl-PL" : "en-US");
        var monthName = culture.DateTimeFormat.MonthNames[date.Month - 1];

        return culture.TextInfo.ToTitleCase($"{monthName} {date.Year}");
    }

    public static TemplateValue FormatMediaList(
        IReadOnlyCollection<TmdbMediaPreviewDto> items,
        Func<TmdbMediaPreviewDto, string?> labelSelector,
        string emptyMessage
    )
    {
        var labels = items
            .Select(labelSelector)
            .Where(label => !string.IsNullOrWhiteSpace(label))
            .Select(label => label!.Trim())
            .ToList();

        if (labels.Count == 0)
        {
            return TemplateValue.FromFragments(
                $"<p>{WebUtility.HtmlEncode(emptyMessage)}</p>",
                emptyMessage
            );
        }

        var htmlBuilder = new StringBuilder("<ul>");
        var textBuilder = new StringBuilder();

        for (var i = 0; i < labels.Count; i++)
        {
            if (i > 0)
                textBuilder.AppendLine();

            textBuilder.Append($"\u2022 {labels[i]}");
            htmlBuilder.Append($"<li>{WebUtility.HtmlEncode(labels[i])}</li>");
        }

        htmlBuilder.Append("</ul>");

        return TemplateValue.FromFragments(htmlBuilder.ToString(), textBuilder.ToString());
    }

    internal static string? FormatReleaseLabel(string? title, string? releaseDate)
    {
        if (string.IsNullOrWhiteSpace(title))
            return null;

        return string.IsNullOrWhiteSpace(releaseDate)
            ? title.Trim()
            : $"{title.Trim()} ({releaseDate.Trim()})";
    }
}

public record UpcomingTv(List<TmdbMediaPreviewDto> Upcoming)
{
    public TemplateValue ToTemplateValue(string language = "en") =>
        UpcomingReleasesDto.FormatMediaList(
            Upcoming,
            tv => UpcomingReleasesDto.FormatReleaseLabel(tv.Name, tv.FirstAirDate),
            language.StartsWith("pl", StringComparison.OrdinalIgnoreCase)
                ? "Brak nadchodzących premier seriali."
                : "No upcoming TV series releases."
        );

    public override string ToString() => ToTemplateValue().Text;
}

public record UpcomingMovies(List<TmdbMediaPreviewDto> Upcoming)
{
    public TemplateValue ToTemplateValue(string language = "en") =>
        UpcomingReleasesDto.FormatMediaList(
            Upcoming,
            movie => UpcomingReleasesDto.FormatReleaseLabel(movie.Title, movie.ReleaseDate),
            language.StartsWith("pl", StringComparison.OrdinalIgnoreCase)
                ? "Brak nadchodzących premier filmowych."
                : "No upcoming movie releases."
        );

    public override string ToString() => ToTemplateValue().Text;
}
