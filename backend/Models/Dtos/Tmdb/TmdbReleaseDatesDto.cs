using System.Text.Json.Serialization;
using WatchNet.Data.Enums;

namespace WatchNet.Models.Dtos.Tmdb;

public record TmdbReleaseDatesResponseDto
{
    [JsonPropertyName("id")]
    public int? ProductionId { get; init; }

    [JsonPropertyName("results")]
    public List<TmdbReleaseDateDto> Results { get; init; } = [];

    public DateOnly? ExtractPolishReleaseDate()
    {
        var plReleases = Results.FirstOrDefault(r => r.CountryCode == "PL")?.ReleaseDates;
        if (plReleases is null || plReleases.Count == 0)
            return null;

        var validReleases = plReleases.Where(rd => rd.ReleaseDate is not null).ToList();
        if (validReleases.Count == 0)
            return null;

        var theatricalRelease = validReleases
            .Where(rd => rd.Type is ReleaseType.Theatrical or ReleaseType.LimitedTheatrical)
            .MinBy(rd => rd.ReleaseDate);

        if (theatricalRelease?.ReleaseDate is { } theatricalDate)
            return DateOnly.FromDateTime(theatricalDate);

        var festivalRelease = validReleases
            .Where(rd => rd.Type is ReleaseType.Premiere)
            .MinBy(rd => rd.ReleaseDate);

        if (festivalRelease?.ReleaseDate is { } premiereDate)
            return DateOnly.FromDateTime(premiereDate);

        var fallbackRelease = validReleases.MinBy(rd => rd.ReleaseDate);
        return fallbackRelease?.ReleaseDate is { } fallbackDate
            ? DateOnly.FromDateTime(fallbackDate)
            : null;
    }
}

public record TmdbReleaseDateDto
{
    [JsonPropertyName("iso_3166_1")]
    public string CountryCode { get; init; } = string.Empty;

    [JsonPropertyName("release_dates")]
    public List<TmdbReleaseDateDetailsDto> ReleaseDates { get; init; } = [];
}

public record TmdbReleaseDateDetailsDto
{
    [JsonPropertyName("certification")]
    public string? AgeRestriction { get; init; }

    [JsonPropertyName("release_date")]
    public DateTime? ReleaseDate { get; init; }

    [JsonPropertyName("type")]
    public ReleaseType Type { get; init; }
}
