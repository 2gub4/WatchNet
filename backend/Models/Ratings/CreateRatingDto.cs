using System.ComponentModel.DataAnnotations;
using WatchNet.Data.Entities;
using WatchNet.Shared.Validation;

namespace WatchNet.Models.Ratings;

public record CreateRatingDto(
    [Range(RatingConstraints.MinOverallScore, RatingConstraints.MaxOverallScore)]
        decimal OverallScore,
    [StringLength(RatingConstraints.CommentMaxLength)] string? Comment = null,
    List<RatingSubscoreDto>? Subscores = null
) : IValidatableObject
{
    public Rating ToEntity(string userId, int mediaItemId) =>
        new()
        {
            UserId = userId,
            MediaItemId = mediaItemId,
            OverallScore = NormalizeScore(OverallScore),
            Comment = NormalizeComment(Comment),
            CreatedAt = DateTime.UtcNow,
            Subscores = [.. (Subscores ?? []).Select(s => s.ToEntity())],
        };

    public static decimal NormalizeScore(decimal score) =>
        Math.Round(score, 1, MidpointRounding.AwayFromZero);

    public static string? NormalizeComment(string? comment) =>
        string.IsNullOrWhiteSpace(comment) ? null : comment.Trim();

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) =>
        RatingSubscoreDto.ValidateUniqueCriteria(Subscores, nameof(Subscores));
}
