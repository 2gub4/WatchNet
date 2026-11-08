using System.Text.Json.Serialization;

namespace WatchNet.Models.Dtos.Tmdb;

public record TmdbSearchResultsPageDto
{
    [JsonPropertyName("page")]
    public int PageNumber { get; init; }

    [JsonPropertyName("results")]
    public List<TmdbMediaPreviewDto?> Results { get; init; } = [];


    [JsonPropertyName("total_pages")]
    public int TotalPages { get; init; }

    [JsonPropertyName("total_results")]
    public int TotalResults { get; init; }
}
