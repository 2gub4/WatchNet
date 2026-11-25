using System.ComponentModel.DataAnnotations;

namespace WatchNet.Data;

public class DatabaseOptions
{
    public const string SectionName = "Secrets";

    [Required]
    public string DbConnectionString { get; set; } = string.Empty;
}

