using System.ComponentModel.DataAnnotations;

namespace WatchNet.Shared.ApiClients.TmdbApi;

public class TmdbClientOptions
{
    public const string SectionName = "Secrets:TmdbClient";

    [Required]
    public string BaseUrl { get; set; } = string.Empty;

    [Required]
    public string ApiKey { get; set; } = string.Empty;

    [Required]
    public string AccessTokenKey { get; set; } = string.Empty;

}
