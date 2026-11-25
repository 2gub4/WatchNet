using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using WatchNet.Data.Entities;
using WatchNet.Data.Enums;

namespace WatchNet.Models.Ratings;

public record RatingSubscoreDto(
    [EnumDataType(typeof(RatingCriterion))] RatingCriterion Criterion,
    [Range(1, 10)] int Value
)
{
    public static IEnumerable<ValidationResult> ValidateUniqueCriteria(
        IEnumerable<RatingSubscoreDto>? subscores,
        string memberName
    )
    {
        if (subscores is null)
            yield break;

        var duplicated = subscores
            .GroupBy(s => s.Criterion)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();

        if (duplicated.Count > 0)
            yield return new ValidationResult(
                $"Duplicated subscore criteria: {string.Join(", ", duplicated)}.",
                [memberName]
            );
    }
}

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
        r.Subscores.Select(s => new RatingSubscoreDto(s.Criterion, s.Value)).ToList()
    );
}
