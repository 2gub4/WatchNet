using System.Text.Json.Serialization;
using WatchNet.Data.Enums;

namespace WatchNet.Models.Dtos.Tmdb;

public record TmdbCreditsDto
{
    public const int MaxCastMembers = 25;
    public const int MaxCrewMembers = 25;

    private List<TmdbCastMemberDto> _cast = [];
    private List<TmdbCrewMemberDto> _crew = [];

    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? MediaId { get; init; }

    [JsonPropertyName("cast")]
    public List<TmdbCastMemberDto> Cast
    {
        get => _cast;
        init =>
            _cast = (value ?? [])
                .OrderByDescending(c => c.TotalEpisodeCount ?? 0)
                .ThenBy(c => c.Order)
                .ThenByDescending(c => c.Popularity)
                .Take(MaxCastMembers)
                .ToList();
    }

    [JsonPropertyName("crew")]
    public List<TmdbCrewMemberDto> Crew
    {
        get => _crew;
        init =>
            _crew = (value ?? [])
                .OrderBy(c => GetCrewPriority(c.Job))
                .ThenByDescending(c => c.TotalEpisodeCount ?? 0)
                .ThenByDescending(c => c.Popularity)
                .Take(MaxCrewMembers)
                .ToList();
    }

    private static int GetCrewPriority(string? job)
    {
        if (string.IsNullOrWhiteSpace(job))
            return 10;

        if (
            job.Contains("Director", StringComparison.OrdinalIgnoreCase)
            && !job.Contains("Photography", StringComparison.OrdinalIgnoreCase)
            && !job.Contains("Art", StringComparison.OrdinalIgnoreCase)
        )
        {
            return 0;
        }

        if (
            job.Contains("Screenplay", StringComparison.OrdinalIgnoreCase)
            || job.Contains("Writer", StringComparison.OrdinalIgnoreCase)
            || job.Contains("Teleplay", StringComparison.OrdinalIgnoreCase)
            || job.Equals("Story", StringComparison.OrdinalIgnoreCase)
        )
        {
            return 1;
        }

        if (
            job.Contains("Music Composer", StringComparison.OrdinalIgnoreCase)
            || job.Contains("Director of Photography", StringComparison.OrdinalIgnoreCase)
        )
        {
            return 2;
        }

        if (job.Contains("Producer", StringComparison.OrdinalIgnoreCase))
            return 3;

        return 10;
    }
}

public record TmdbCastMemberDto
{
    private string? _character;
    private string? _rolesCharacter;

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
    public List<TmdbCreditRolesDto?>? Roles
    {
        init =>
            _rolesCharacter =
                value is { Count: > 0 }
                    ? string.Join(
                        " / ",
                        value
                            .Where(r => !string.IsNullOrWhiteSpace(r?.Character))
                            .Select(r => r!.Character)
                    )
                    : null;
    }

    [JsonPropertyName("total_episode_count")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? TotalEpisodeCount { get; init; }

    [JsonPropertyName("popularity")]
    public double Popularity { get; init; }

    [JsonPropertyName("known_for_department")]
    public string? KnownForDepartment { get; init; }

    [JsonPropertyName("credit_id")]
    public string CreditId { get; init; } = string.Empty;
}

public record TmdbCrewMemberDto
{
    private string? _job;
    private string? _jobsSummary;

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

    // Furtka: w aggregate_credits funkcje ekipy przychodzą jako tablica jobs; spłaszczamy je w locie do pola Job.
    [JsonPropertyName("jobs")]
    public List<TmdbCreditJobsDto?>? Jobs
    {
        init =>
            _jobsSummary =
                value is { Count: > 0 }
                    ? string.Join(
                        " / ",
                        value.Where(j => !string.IsNullOrWhiteSpace(j?.Job)).Select(j => j!.Job)
                    )
                    : null;
    }

    [JsonPropertyName("total_episode_count")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? TotalEpisodeCount { get; init; }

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
