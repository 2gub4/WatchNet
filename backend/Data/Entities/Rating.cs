namespace WatchNet.Data.Entities;

public class Rating
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;
    public WatchNetUser User { get; set; } = null!;

    public int MediaItemId { get; set; }
    public MediaItem MediaItem { get; set; } = null!;

    public decimal OverallScore { get; set; }

    public string? Comment { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ICollection<RatingSubscore> Subscores { get; set; } = new List<RatingSubscore>();
}
