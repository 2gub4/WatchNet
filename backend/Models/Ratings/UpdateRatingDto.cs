using System.ComponentModel.DataAnnotations;
using WatchNet.Shared.Validation;

namespace WatchNet.Models.Ratings;

public record UpdateRatingDto(
    [Range(RatingConstraints.MinOverallScore, RatingConstraints.MaxOverallScore)]
        decimal OverallScore,
    [StringLength(RatingConstraints.CommentMaxLength)] string? Comment = null,
    List<RatingSubscoreDto>? Subscores = null
) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) =>
        RatingSubscoreDto.ValidateUniqueCriteria(Subscores, nameof(Subscores));
}
