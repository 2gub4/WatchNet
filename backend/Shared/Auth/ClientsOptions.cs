using System.ComponentModel.DataAnnotations;

namespace WatchNet.Shared.Auth;

public sealed class ClientsOptions
{
    public const string SectionName = "Clients";

    [Required]
    [Url]
    public string Web { get; init; } = string.Empty;
}
