using System.ComponentModel.DataAnnotations;

namespace WatchNet.Models.Lists;

public record UpdateUserListDto(
    [StringLength(100)] string? Name = null,
    [StringLength(256)] string? Description = null,
    [RegularExpression(
        @"^0x[0-9A-Fa-f]{8}$",
        ErrorMessage = "Color must be in '0xAARRGGBB' hex format."
    )]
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
