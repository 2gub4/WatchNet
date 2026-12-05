using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using WatchNet.Data.Entities;
using WatchNet.Data.Enums;
using WatchNet.Shared.Validation;

namespace WatchNet.Models.Ratings;

public record RatingSubscoreDto(
    [EnumDataType(typeof(RatingCriterion))] RatingCriterion Criterion,
    [Range(RatingConstraints.MinSubscoreValue, RatingConstraints.MaxSubscoreValue)] int Value
)
{
    public static readonly Expression<Func<RatingSubscore, RatingSubscoreDto>> Projection =
        s => new RatingSubscoreDto(s.Criterion, s.Value);

    public RatingSubscore ToEntity() => new() { Criterion = Criterion, Value = Value };

    public RatingSubscore ToEntity(int ratingId) =>
        new()
        {
            RatingId = ratingId,
            Criterion = Criterion,
            Value = Value,
        };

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
