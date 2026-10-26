namespace WatchNet.Models;

public class Rating
{
    // rating owner? - relacja z użytkownikiem
    // rating id? - identyfikacja 
    public string MediaId { get; set; } = string.Empty;
    public decimal OveralRating { get; set; } = 0.0m;
    public decimal? Plot { get; set; } = 0.0m;
    public decimal? Characters { get; set; } = 0.0m;
    public decimal? Sfx { get; set; } = 0.0m;
    public decimal? Music { get; set; } = 0.0m;
    public string? TextContent { get; set; }
    public DateTime RatingTime { get; init; } = DateTime.UtcNow;
}
