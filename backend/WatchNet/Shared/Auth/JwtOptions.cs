using System.ComponentModel.DataAnnotations;

namespace WatchNet.Shared.Auth;

public class JwtOptions
{
    public const string SectionName = "Secrets:JWT";

    [Required]
    public string Issuer { get; set; } = string.Empty;

    [Required]
    public string Audience { get; set; } = string.Empty;

    [Required]
    public int ExpirationInMinutes { get; set; }

    [Required]
    public string SecretKey { get; set; } = string.Empty;
}
