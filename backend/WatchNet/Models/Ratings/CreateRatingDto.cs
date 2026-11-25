using System.ComponentModel.DataAnnotations;

namespace WatchNet.Models.Ratings;

public record CreateRatingDto(
    [Range(1.0, 10.0)] decimal OverallScore,
    [StringLength(2000)] string? Comment = null,
    List<RatingSubscoreDto>? Subscores = null
) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) =>
        RatingSubscoreDto.ValidateUniqueCriteria(Subscores, nameof(Subscores));
}
