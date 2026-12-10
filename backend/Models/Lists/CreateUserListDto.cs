using System.ComponentModel.DataAnnotations;
using WatchNet.Data.Entities;
using WatchNet.Data.Enums;
using WatchNet.Shared.Validation;

namespace WatchNet.Models.Lists;

public record CreateUserListDto(
    [
        Required,
        StringLength(
            UserListConstraints.NameMaxLength,
            MinimumLength = UserListConstraints.NameMinLength
        )
    ]
        string Name,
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
    bool IsPublic = false
) : IValidatableObject
{
    public UserList ToEntity(string userId, string resolvedName) =>
        new()
        {
            UserId = userId,
            Name = resolvedName.Trim(),
            Type = ListType.Custom,
            Color = NormalizeColor(Color),
            Description = NormalizeDescription(Description),
            IsPublic = IsPublic,
            CreationTime = DateTime.UtcNow,
        };

    public static string NormalizeColor(string? color) =>
        string.IsNullOrWhiteSpace(color) ? ListColors.Default : color.Trim().ToUpperInvariant();

    public static string? NormalizeDescription(string? description) =>
        string.IsNullOrWhiteSpace(description) ? null : description.Trim();

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var (_, errorMessage) = UserListNamePolicy.ValidateInput(Name);
        if (errorMessage is not null)
            yield return new ValidationResult(errorMessage, [nameof(Name)]);
    }
}
