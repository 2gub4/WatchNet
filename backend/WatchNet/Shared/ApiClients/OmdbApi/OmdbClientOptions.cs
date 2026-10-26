using System.ComponentModel.DataAnnotations;

namespace WatchNet.Shared.ApiClients.OmdbApi
{
    public class OmdbClientOptions
    {
        public const string SectionName = "Secrets:OtherDataProviders";

        [Required]
        public string OmdbApiBaseUrl { get; set; } = string.Empty;
    }
}
