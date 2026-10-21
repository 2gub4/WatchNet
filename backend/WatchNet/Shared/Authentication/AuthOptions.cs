using System.ComponentModel.DataAnnotations;

namespace WatchNet.Shared.Authentication;

public class AuthOptions
{
    public const string SectionName = "Auth";

    [Required]
    public string Authority { get; set; } = string.Empty;

    [Required]
    public string Audience { get; set; } = string.Empty;

    [Required]
    public string ApiScope { get; set; } = string.Empty;
}
