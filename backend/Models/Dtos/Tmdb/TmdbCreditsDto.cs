using System.Text.Json.Serialization;
using WatchNet.Data.Enums;

namespace WatchNet.Models.Dtos.Tmdb;

public record TmdbCreditsDto
{
    private List<TmdbCastMemberDto> _cast = [];
    private List<TmdbCrewMemberDto> _crew = [];

    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? MediaId { get; init; }

    [JsonPropertyName("cast")]
    public List<TmdbCastMemberDto> Cast
    {
        get => _cast;
        init => _cast = value ?? [];
    }

    [JsonPropertyName("crew")]
    public List<TmdbCrewMemberDto> Crew
    {
        get => _crew;
        init => _crew = value ?? [];
    }
}

public record TmdbCastMemberDto
{
    private string? _character;
    private string? _rolesCharacter;
    private string? _creditId;
    private string? _rolesCreditId;
    private List<TmdbCreditRolesDto?>? _roles;

    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("cast_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? CastId { get; init; }

    [JsonPropertyName("order")]
    public int Order { get; init; }

    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    [JsonPropertyName("gender")]
    public Gender Gender { get; init; } = Gender.NotSpecified;

    [JsonPropertyName("profile_path")]
    public string? ProfilePath { get; init; }

    [JsonPropertyName("character")]
    public string? Character
    {
        get => !string.IsNullOrWhiteSpace(_character) ? _character : _rolesCharacter;
        init => _character = value;
    }

    [JsonPropertyName("roles")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<TmdbCreditRolesDto?>? Roles
    {
        get => _roles;
        init
        {
            _roles = value;
            _rolesCharacter = value is { Count: > 0 }
                ? string.Join(
                    " / ",
                    value
                        .Where(r => !string.IsNullOrWhiteSpace(r?.Character))
                        .Select(r => r!.Character)
                )
                : null;
            _rolesCreditId = value
                ?.FirstOrDefault(r => !string.IsNullOrWhiteSpace(r?.CreditId))
                ?.CreditId;
        }
    }

    [JsonPropertyName("total_episode_count")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? TotalEpisodeCount { get; init; }

    [JsonPropertyName("popularity")]
    public double Popularity { get; init; }

    [JsonPropertyName("known_for_department")]
    public string? KnownForDepartment { get; init; }

    [JsonPropertyName("credit_id")]
    public string CreditId
    {
        get => !string.IsNullOrWhiteSpace(_creditId) ? _creditId : (_rolesCreditId ?? string.Empty);
        init => _creditId = value;
    }
}

public record TmdbCrewMemberDto
{
    private string? _job;
    private string? _jobsSummary;
    private string? _creditId;
    private string? _jobsCreditId;
    private List<TmdbCreditJobsDto?>? _jobs;

    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    [JsonPropertyName("gender")]
    public Gender Gender { get; init; } = Gender.NotSpecified;

    [JsonPropertyName("profile_path")]
    public string? ProfilePath { get; init; }

    [JsonPropertyName("popularity")]
    public double Popularity { get; init; }

    [JsonPropertyName("known_for_department")]
    public string? KnownForDepartment { get; init; }

    [JsonPropertyName("department")]
    public string Department { get; init; } = string.Empty;

    [JsonPropertyName("job")]
    public string? Job
    {
        get => !string.IsNullOrWhiteSpace(_job) ? _job : _jobsSummary;
        init => _job = value;
    }

    [JsonPropertyName("jobs")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<TmdbCreditJobsDto?>? Jobs
    {
        get => _jobs;
        init
        {
            _jobs = value;
            _jobsSummary = value is { Count: > 0 }
                ? string.Join(
                    " / ",
                    value.Where(j => !string.IsNullOrWhiteSpace(j?.Job)).Select(j => j!.Job)
                )
                : null;
            _jobsCreditId = value
                ?.FirstOrDefault(j => !string.IsNullOrWhiteSpace(j?.CreditId))
                ?.CreditId;
        }
    }

    [JsonPropertyName("total_episode_count")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? TotalEpisodeCount { get; init; }

    [JsonPropertyName("credit_id")]
    public string CreditId
    {
        get => !string.IsNullOrWhiteSpace(_creditId) ? _creditId : (_jobsCreditId ?? string.Empty);
        init => _creditId = value;
    }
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
    public string? ProfilePath { get; init; }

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
    public int EpisodeCount { get; init; }
}

public record TmdbCreditJobsDto
{
    [JsonPropertyName("credit_id")]
    public string CreditId { get; init; } = string.Empty;

    [JsonPropertyName("job")]
    public string Job { get; init; } = string.Empty;

    [JsonPropertyName("episode_count")]
    public int EpisodeCount { get; init; }
}
