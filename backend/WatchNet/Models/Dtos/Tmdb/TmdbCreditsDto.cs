using System.Text.Json.Serialization;
using WatchNet.Data.Enums;

namespace WatchNet.Models.Dtos.Tmdb;

public record TmdbCreditsDto
{
    [JsonPropertyName("id")]
    public int? ProductionId { get; init; } = null;

    public List<TmdbCastMemberDto> Cast { get; init; } = [];
    public List<TmdbCrewMemberDto> Crew { get; init; } = [];

}

public record TmdbCastMemberDto
{
    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("cast_id")]
    public int? CastId { get; init; } = null;

    [JsonPropertyName("order")]
    public int Order { get; init; } = 0;

    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    [JsonPropertyName("gender")]
    public Gender Gender { get; init; } = Gender.NotSpecified;

    [JsonPropertyName("profile_path")]
    public string ProfilePath { get; init; } = string.Empty;

    [JsonPropertyName("character")]
    public string? Character { get; init; } = string.Empty;

    [JsonPropertyName("roles")]
    public List<TmdbCreditRolesDto?>? Roles { get; init; }

    [JsonPropertyName("popularity")]
    public double Popularity { get; init; } = 0.0;

    [JsonPropertyName("known_for_department")]
    public string KnownForDepartment { get; init; } = string.Empty;

    [JsonPropertyName("credit_id")]
    public string CreditId { get; init; } = string.Empty;
}

public record TmdbCrewMemberDto 
{
    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    [JsonPropertyName("gender")]
    public Gender Gender { get; init; } = Gender.NotSpecified;

    [JsonPropertyName("profile_path")]
    public string ProfilePath { get; init; } = string.Empty;

    [JsonPropertyName("popularity")]
    public double Popularity { get; init; } = 0.0;

    [JsonPropertyName("known_for_department")]
    public string KnownForDepartment { get; init; } = string.Empty;

    [JsonPropertyName("department")]
    public string Department { get; init; } = string.Empty;

    [JsonPropertyName("job")]
    public string? Job { get; init; } = string.Empty;

    [JsonPropertyName("jobs")]
    public List<TmdbCreditJobsDto?>? Jobs{ get; init; }

    [JsonPropertyName("credit_id")]
    public string CreditId { get; init; } = string.Empty;
}

public record TmdbCreatedByDto
{
    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    [JsonPropertyName("gender")]
    public Gender Gender { get; init; } = Gender.NotSpecified;

    [JsonPropertyName("profile_path")]
    public string ProfilePath { get; init; } = string.Empty;

    [JsonPropertyName("credit_id")]
    public string CreditId { get; init; } = string.Empty;
}


public record TmdbCreditRolesDto
{
    [JsonPropertyName("credit_id")]
    public string CreditId { get; init; } = string.Empty;

    [JsonPropertyName("character")]
    public string Character { get; init; } = string.Empty;

    [JsonPropertyName("episode_count")]
    public int EpisodeCount { get; init; } = 0;
}

public record TmdbCreditJobsDto
{
    [JsonPropertyName("credit_id")]
    public string CreditId { get; init; } = string.Empty;

    [JsonPropertyName("job")]
    public string Job { get; init; } = string.Empty;

    [JsonPropertyName("episode_count")]
    public int EpisodeCount { get; init; } = 0;

}