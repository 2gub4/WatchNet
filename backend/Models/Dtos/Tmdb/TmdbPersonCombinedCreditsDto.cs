using System.Text.Json.Serialization;
using WatchNet.Models.Dtos.Tmdb.Converters;

namespace WatchNet.Models.Dtos.Tmdb;

public record TmdbPersonCombinedCreditsDto
{
    private List<TmdbPersonCastCreditDto> _cast = [];
    private List<TmdbPersonCrewCreditDto> _crew = [];

    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public int Id { get; init; }

    [JsonPropertyName("cast")]
    public List<TmdbPersonCastCreditDto> Cast
    {
        get => _cast;
        init => _cast = value ?? [];
    }

    [JsonPropertyName("crew")]
    public List<TmdbPersonCrewCreditDto> Crew
    {
        get => _crew;
        init => _crew = value ?? [];
    }
}

public record TmdbPersonCastCreditDto
{
    private List<int> _genreIds = [];

    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("credit_id")]
    public string CreditId { get; init; } = string.Empty;

    [JsonPropertyName("order")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Order { get; init; }

    [JsonPropertyName("media_type")]
    public string MediaType { get; init; } = string.Empty;

    [JsonPropertyName("title")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Title { get; init; }

    [JsonPropertyName("name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Name { get; init; }

    [JsonPropertyName("original_title")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? OriginalTitle { get; init; }

    [JsonPropertyName("original_name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? OriginalName { get; init; }

    [JsonPropertyName("character")]
    public string? Character { get; init; }

    [JsonPropertyName("genre_ids")]
    public List<int> GenreIds
    {
        get => _genreIds;
        init => _genreIds = value ?? [];
    }

    [JsonPropertyName("poster_path")]
    public string? PosterPath { get; init; }

    [JsonPropertyName("backdrop_path")]
    public string? BackdropPath { get; init; }

    [JsonPropertyName("release_date")]
    [JsonConverter(typeof(NullableDateOnlyJsonConverter))]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateOnly? ReleaseDate { get; init; }

    [JsonPropertyName("first_air_date")]
    [JsonConverter(typeof(NullableDateOnlyJsonConverter))]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateOnly? FirstAirDate { get; init; }

    [JsonPropertyName("popularity")]
    public double Popularity { get; init; }

    [JsonPropertyName("vote_average")]
    public double VoteAverage { get; init; }

    [JsonPropertyName("vote_count")]
    public int VoteCount { get; init; }

    [JsonPropertyName("episode_count")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? EpisodeCount { get; init; }
}

public record TmdbPersonCrewCreditDto
{
    private List<int> _genreIds = [];

    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("credit_id")]
    public string CreditId { get; init; } = string.Empty;

    [JsonPropertyName("media_type")]
    public string MediaType { get; init; } = string.Empty;

    [JsonPropertyName("title")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Title { get; init; }

    [JsonPropertyName("name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Name { get; init; }

    [JsonPropertyName("original_title")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? OriginalTitle { get; init; }

    [JsonPropertyName("original_name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? OriginalName { get; init; }

    [JsonPropertyName("department")]
    public string Department { get; init; } = string.Empty;

    [JsonPropertyName("job")]
    public string Job { get; init; } = string.Empty;

    [JsonPropertyName("genre_ids")]
    public List<int> GenreIds
    {
        get => _genreIds;
        init => _genreIds = value ?? [];
    }

    [JsonPropertyName("poster_path")]
    public string? PosterPath { get; init; }

    [JsonPropertyName("backdrop_path")]
    public string? BackdropPath { get; init; }

    [JsonPropertyName("release_date")]
    [JsonConverter(typeof(NullableDateOnlyJsonConverter))]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateOnly? ReleaseDate { get; init; }

    [JsonPropertyName("first_air_date")]
    [JsonConverter(typeof(NullableDateOnlyJsonConverter))]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateOnly? FirstAirDate { get; init; }

    [JsonPropertyName("popularity")]
    public double Popularity { get; init; }

    [JsonPropertyName("vote_average")]
    public double VoteAverage { get; init; }

    [JsonPropertyName("vote_count")]
    public int VoteCount { get; init; }

    [JsonPropertyName("episode_count")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? EpisodeCount { get; init; }
}
