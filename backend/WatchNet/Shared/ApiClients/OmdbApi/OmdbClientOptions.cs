using System.ComponentModel.DataAnnotations;

namespace WatchNet.Shared.ApiClients.OmdbApi;

public class OmdbClientOptions
{
    public const string SectionName = "Secrets:OmdbClient";

    [Required]
    public string BaseUrl { get; set; } = string.Empty;

    [Required]
    public string ApiKey { get; set; } = string.Empty;
}
