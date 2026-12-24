using Microsoft.Extensions.Options;
using System.ComponentModel.DataAnnotations;

namespace WatchNet.Shared.Auth;

public sealed class ClientsOptions
{
    public const string SectionName = "Clients";

    [Required]
    public Web Web { get; init; } = new Web();

    [Required]
    public Mobile Mobile { get; init; } = new Mobile();
}

public sealed class Web
{
    public const string SectionName = "Web";

    [Required]
    [Url]
    public string Home{ get; init; } = string.Empty;

    [Required]
    [Url]
    public string Login { get; init; } = string.Empty;
}

public sealed class Mobile
{
    public const string SectionName = "Mobile";

    [Required]
    [Url]
    public string Home { get; init; } = string.Empty;

    [Required]
    [Url]
    public string? Login { get; init; } = string.Empty;
}
