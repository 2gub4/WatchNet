using System.Linq.Expressions;
using WatchNet.Data.Entities;

namespace WatchNet.Models.Ratings;

public record RatingDto(
    int Id,
    string? UserName,
    decimal OverallScore,
    string? Comment,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    List<RatingSubscoreDto> Subscores
)
{
    public static readonly Expression<Func<Rating, RatingDto>> Projection = r => new RatingDto(
        r.Id,
        r.User.UserName,
        r.OverallScore,
        r.Comment,
        r.CreatedAt,
        r.UpdatedAt,
        r.Subscores.AsQueryable().Select(RatingSubscoreDto.Projection).ToList()
    );
}
