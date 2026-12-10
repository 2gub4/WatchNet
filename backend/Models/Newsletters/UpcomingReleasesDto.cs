using System.Globalization;
using System.Net;
using System.Text;
using WatchNet.Models.Dtos.Tmdb;
using WatchNet.Shared.Services.Email;

namespace WatchNet.Models.Newsletters;

public record UpcomingReleasesDto(
    UpcomingTv Tv,
    UpcomingMovies Movies,
    UpcomingLocal Local,
    DateOnly? Period = null
)
{
    public string GetPeriodLabel(string language = "en")
    {
        var date = Period ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var isPolish = IsPolish(language);
        var culture = CultureInfo.GetCultureInfo(isPolish ? "pl-PL" : "en-US");
        var monthName = culture.DateTimeFormat.MonthNames[date.Month - 1];

        return culture.TextInfo.ToTitleCase($"{monthName} {date.Year}");
    }

    public static TemplateValue FormatList<T>(
        IReadOnlyCollection<T> items,
        Func<T, string?> labelSelector,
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

    internal static bool IsPolish(string language) =>
        language.StartsWith("pl", StringComparison.OrdinalIgnoreCase);

    internal static string? FormatReleaseLabel(
        string? title,
        string? releaseDate,
        string? mediaKindLabel = null
    )
    {
        if (string.IsNullOrWhiteSpace(title))
            return null;

        var trimmedTitle = title.Trim();
        var hasDate = !string.IsNullOrWhiteSpace(releaseDate);
        var hasKind = !string.IsNullOrWhiteSpace(mediaKindLabel);

        return (hasKind, hasDate) switch
        {
            (true, true) => $"{trimmedTitle} ({mediaKindLabel}, {releaseDate!.Trim()})",
            (true, false) => $"{trimmedTitle} ({mediaKindLabel})",
            (false, true) => $"{trimmedTitle} ({releaseDate!.Trim()})",
            (false, false) => trimmedTitle,
        };
    }
}

public record UpcomingTv(List<TmdbMediaPreviewDto> Upcoming)
{
    public TemplateValue ToTemplateValue(string language = "en") =>
        UpcomingReleasesDto.FormatList(
            Upcoming,
            tv => UpcomingReleasesDto.FormatReleaseLabel(tv.Name, tv.FirstAirDate),
            UpcomingReleasesDto.IsPolish(language)
                ? "Brak nadchodzących premier seriali."
                : "No upcoming TV series releases."
        );

    public override string ToString() => ToTemplateValue().Text;
}

public record UpcomingMovies(List<TmdbMediaPreviewDto> Upcoming)
{
    public TemplateValue ToTemplateValue(string language = "en") =>
        UpcomingReleasesDto.FormatList(
            Upcoming,
            movie => UpcomingReleasesDto.FormatReleaseLabel(movie.Title, movie.ReleaseDate),
            UpcomingReleasesDto.IsPolish(language)
                ? "Brak nadchodzących premier filmowych."
                : "No upcoming movie releases."
        );

    public override string ToString() => ToTemplateValue().Text;
}

public record UpcomingLocal(List<TmdbMediaPreviewDto> Movies, List<TmdbMediaPreviewDto> TvSeries)
{
    public TemplateValue ToTemplateValue(string language = "en")
    {
        var isPolish = UpcomingReleasesDto.IsPolish(language);
        var movieLabel = isPolish ? "Film" : "Movie";
        var tvLabel = isPolish ? "Serial" : "TV Series";

        List<(TmdbMediaPreviewDto Item, bool IsMovie)> combined =
        [
            .. Movies.Select(m => (m, true)),
            .. TvSeries.Select(tv => (tv, false)),
        ];

        return UpcomingReleasesDto.FormatList(
            combined,
            entry =>
                entry.IsMovie
                    ? UpcomingReleasesDto.FormatReleaseLabel(
                        entry.Item.Title,
                        entry.Item.ReleaseDate,
                        movieLabel
                    )
                    : UpcomingReleasesDto.FormatReleaseLabel(
                        entry.Item.Name,
                        entry.Item.FirstAirDate,
                        tvLabel
                    ),
            isPolish
                ? "Brak zapowiedzianych lokalnych premier w tym okresie."
                : "No local releases scheduled for this period."
        );
    }

    public override string ToString() => ToTemplateValue().Text;
}
