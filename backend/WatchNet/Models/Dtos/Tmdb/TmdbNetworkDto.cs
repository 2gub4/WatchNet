using System.Text.Json.Serialization;

namespace WatchNet.Models.Dtos.Tmdb;

public record TmdbNetworkDto
{
    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    [JsonPropertyName("logo_path")]
    public string? LogoPath { get; init; }

    [JsonPropertyName("homepage")]
    public string? Homepage { get; init; }

    [JsonPropertyName("origin_country")]
    public string? OriginCountry { get; init; }

    [JsonPropertyName("headquarters")]
    public string? Headquarters { get; init; }
}
