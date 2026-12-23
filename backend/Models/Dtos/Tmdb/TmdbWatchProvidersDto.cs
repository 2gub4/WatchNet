using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WatchNet.Models.Dtos.Tmdb;

public class TmdbWatchProvidersResponseDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("results")]
    public Dictionary<string, TmdbCountryProvidersDto>? Results { get; set; }

    [JsonIgnore]
    public TmdbCountryProvidersDto? PolandProviders =>
        Results != null && Results.TryGetValue("PL", out var providers) ? providers : null;
}

public class TmdbCountryProvidersDto
{
    [JsonPropertyName("link")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Link { get; set; }

    [JsonPropertyName("flatrate")]
    public List<TmdbProviderDto>? Stream { get; set; }

    [JsonPropertyName("free")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<TmdbProviderDto>? Free { get; set; }

    [JsonPropertyName("ads")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<TmdbProviderDto>? Ads { get; set; }

    [JsonPropertyName("rent")]
    public List<TmdbProviderDto>? Rent { get; set; }

    [JsonPropertyName("buy")]
    public List<TmdbProviderDto>? Buy { get; set; }
}

public class TmdbProviderDto
{
    [JsonPropertyName("provider_id")]
    public int ProviderId { get; set; }

    [JsonPropertyName("provider_name")]
    public string ProviderName { get; set; } = string.Empty;

    [JsonPropertyName("logo_path")]
    public string? LogoPath { get; set; }

    [JsonPropertyName("display_priority")]
    public int DisplayPriority { get; set; }
}
