using System.ComponentModel.DataAnnotations;

namespace WatchNet.Shared.Services.Email;

public class TemplateOptions
{
    public const string SectionName = "Templates";

    [Required]
    public string EmailsPath { get; set; } = string.Empty;
}
