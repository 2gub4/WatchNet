using System.ComponentModel.DataAnnotations;

namespace WatchNet.Shared.Services.Email;

public class SmtpOptions
{
    public const string SectionName = "Secrets:SmtpSettings";

    [Required]
    public string Host { get; set; } = string.Empty;

    [Required]
    public int Port { get; set; }


    public bool UseSsl { get; set; } = false;

    public string UserName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string FromAddress { get; set; } = "watchnet@media.com";

    [Required]
    public string FromName { get; set; } = "WatchNet";

}
