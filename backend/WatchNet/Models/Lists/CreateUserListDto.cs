using System.ComponentModel.DataAnnotations;
using WatchNet.Data.Entities;
using WatchNet.Data.Enums;

namespace WatchNet.Models.Lists;

public record CreateUserListDto(
    [Required, StringLength(100, MinimumLength = 2)] string Name,
    [StringLength(256)] string? Description = null,
    [RegularExpression(
        @"^0x[0-9A-Fa-f]{8}$",
        ErrorMessage = "Color must be in '0xAARRGGBB' hex format."
    )]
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
