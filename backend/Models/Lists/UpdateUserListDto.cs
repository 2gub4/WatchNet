using System.ComponentModel.DataAnnotations;
using WatchNet.Shared.Validation;

namespace WatchNet.Models.Lists;

public record UpdateUserListDto(
    [StringLength(UserListConstraints.NameMaxLength)] string? Name = null,
    [StringLength(UserListConstraints.DescriptionMaxLength)] string? Description = null,
    [
        StringLength(
            UserListConstraints.ColorLength,
            MinimumLength = UserListConstraints.ColorLength
        ),
        RegularExpression(
            UserListConstraints.ColorPattern,
            ErrorMessage = "Color must be in '0xAARRGGBB' hex format."
        )
    ]
        string? Color = null,
    bool? IsPublic = null
) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.IsNullOrWhiteSpace(Name))
            yield break;

        var (_, errorMessage) = UserListNamePolicy.ValidateInput(Name);
        if (errorMessage is not null)
            yield return new ValidationResult(errorMessage, [nameof(Name)]);
    }
}
