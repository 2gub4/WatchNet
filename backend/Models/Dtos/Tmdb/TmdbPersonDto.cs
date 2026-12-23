using System.Text.Json.Serialization;
using WatchNet.Data.Enums;
using WatchNet.Models.Dtos.Tmdb.Converters;

namespace WatchNet.Models.Dtos.Tmdb;

public record TmdbPersonDto : ITmdbMediaDto
{
    private string? _imdbId;
    private List<string> _alsoKnownAs = [];

    [JsonPropertyName("id")]
    public int TmdbId { get; init; }

    [JsonPropertyName("imdb_id")]
    public string? ImdbId
    {
        get => _imdbId;
        init => _imdbId = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonPropertyName("also_known_as")]
    public List<string> AlsoKnownAs
    {
        get => _alsoKnownAs;
        init => _alsoKnownAs = value ?? [];
    }

    [JsonPropertyName("gender")]
    public Gender? Gender { get; init; }

    [JsonPropertyName("birthday")]
    [JsonConverter(typeof(NullableDateOnlyJsonConverter))]
    public DateOnly? Birthday { get; init; }

    [JsonPropertyName("deathday")]
    [JsonConverter(typeof(NullableDateOnlyJsonConverter))]
    public DateOnly? Deathday { get; init; }

    [JsonPropertyName("profile_path")]
    public string? ProfilePath { get; init; }

    [JsonPropertyName("biography")]
    public string? Biography { get; init; }

    [JsonPropertyName("known_for_department")]
    public string? KnownForDepartment { get; init; }

    [JsonPropertyName("place_of_birth")]
    public string? PlaceOfBirth { get; init; }

    [JsonPropertyName("homepage")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Homepage { get; init; }

    [JsonPropertyName("adult")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool Adult { get; init; }

    [JsonPropertyName("popularity")]
    public decimal Popularity { get; init; }

    [JsonPropertyName("combined_credits")]
    public TmdbPersonCombinedCreditsDto? CombinedCredits { get; init; }

    public static string MediaTypeString => "person";
    public static string AppendToResponseOptions => "combined_credits";
}
