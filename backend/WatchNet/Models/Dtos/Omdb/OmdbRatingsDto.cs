using System.Text.Json.Serialization;

namespace WatchNet.Models.Dtos.Omdb;

public record OmdbRatingsDto
{
    [JsonPropertyName("Response")]
    public string? ResponseStatus
    {
        init =>
            IsValidResponse = !string.Equals(value, "False", StringComparison.OrdinalIgnoreCase);
    }

    [JsonIgnore]
    public bool IsValidResponse { get; private init; } = true;

    [JsonPropertyName("Type")]
    public string MediaType { get; init; } = string.Empty;

    [JsonPropertyName("imdbRating")]
    public string ImdbRating { get; init; } = string.Empty;

    [JsonPropertyName("imdbVotes")]
    public string ImdbVotes { get; init; } = string.Empty;

    [JsonPropertyName("Metascore")]
    public string Metascore { get; init; } = string.Empty;

    [JsonPropertyName("Ratings")]
    public List<OmdbExternalRatingDto> ExternalRatings { get; init; } = [];
}

public record OmdbExternalRatingDto
{
    [JsonPropertyName("Source")]
    public string Source { get; init; } = string.Empty;

    [JsonPropertyName("Value")]
    public string Value { get; init; } = string.Empty;
}
