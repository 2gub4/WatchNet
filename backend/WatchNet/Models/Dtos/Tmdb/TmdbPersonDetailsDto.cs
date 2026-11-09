using System.Text.Json.Serialization;
using WatchNet.Data.Enums;
using WatchNet.Models.Dtos;

namespace WatchNet.Models.Dtos.Tmdb;

public record TmdbPersonDetailsDto : ITmdbMediaDto
{
   
    [JsonPropertyName("id")]
    public int TmdbId { get; init; }

    [JsonPropertyName("imdb_id")]
    public string? ImdbId { get; init; }

    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonPropertyName("gender")]
    public Gender? Gender { get; init; } = null;

    [JsonPropertyName("birthday")]
    public string? Birthday { get; init; }

    [JsonPropertyName("deathday")]
    public string? Deathday { get; init; }

    [JsonPropertyName("profile_path")]
    public string? ProfilePath { get; init; }

    [JsonPropertyName("biography")]
    public string? Biography { get; init; }

    [JsonPropertyName("known_for_department")]
    public string? KnownForDepartment { get; init; }

    [JsonPropertyName("place_of_birth")]
    public string? PlaceOfBirth { get; init; }

    [JsonPropertyName("popularity")]
    public decimal Popularity { get; init; }

    [JsonPropertyName("combined_credits")]
    public TmdbPersonCombinedCreditsDto? CombinedCredits { get; init; } 

    public static string MediaType => "person";
    public static string AppendToResponseOptions => "combined_credits";

}
