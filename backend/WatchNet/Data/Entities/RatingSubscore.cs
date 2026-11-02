using WatchNet.Data.Enums;

namespace WatchNet.Data.Entities;

public class RatingSubscore
{
    public int RatingId { get; set; }
    public Rating Rating { get; set; } = null!;

    public RatingCriterion Criterion { get; set; }

    public int Value { get; set; }
}
