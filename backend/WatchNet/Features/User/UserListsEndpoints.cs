using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using WatchNet.Data;
using WatchNet.Shared.Helpers;
using WatchNet.Shared.Services;
using WatchNet.Shared.Services.Queries;

namespace WatchNet.Features.User;

public static class UserListsEndpoints
{
    public record CreateUserListRequest(
        [Required, StringLength(100, MinimumLength = 2)] string Name,
        [StringLength(512)] string? Description,
        [RegularExpression(
            @"^0x[0-9A-Fa-f]{8}$",
            ErrorMessage = "Color must be in '0xAARRGGBB' hex format."
        )]
            string? Color
    );

    public record UpdateUserListRequest(
        [StringLength(100)] string? Name = null,
        [StringLength(512)] string? Description = null,
        [RegularExpression(
            @"^0x[0-9A-Fa-f]{8}$",
            ErrorMessage = "Color must be in '0xAARRGGBB' hex format."
        )]
            string? Color = null
    );

    //możliwe że będzie konieczna zmiana na list view/profile z wszystkimi overview do produkcji, jako gotowe do wyświetlenia
    public static void MapUserListsEndpoints(this IEndpointRouteBuilder app)
    {
        var lists = app.MapGroup("/user/lists").RequireAuthorization();

        lists.MapGet(
            "",
            async (
                ClaimsPrincipal principal,
                IWatchNetDbContext dbContext,
                CancellationToken cancellationToken
            ) =>
            {
                var userId = UidExtractor.GetUserId(principal);
                if (userId is null)
                    return Results.Unauthorized();

                var result = await dbContext.GetUserListsAsync(userId, cancellationToken);

                return Results.Ok(result);
            }
        );

        lists.MapGet(
            "/{id:int}",
            async (
                int id,
                ClaimsPrincipal principal,
                IWatchNetDbContext dbContext,
                CancellationToken cancellationToken
            ) =>
            {
                var userId = UidExtractor.GetUserId(principal);
                if (userId is null)
                    return Results.Unauthorized();

                var list = await dbContext.GetUserListDetailsAsync(userId, id, cancellationToken);

                return list is null
                    ? Results.NotFound("List not found or does not belong to the user.")
                    : Results.Ok(list);
            }
        );

        lists
            .MapPost(
                "",
                async (
                    CreateUserListRequest request,
                    ClaimsPrincipal principal,
                    IWatchNetDbContext dbContext,
                    CancellationToken cancellationToken
                ) =>
                {
                    var userId = UidExtractor.GetUserId(principal);
                    if (userId is null)
                        return Results.Unauthorized();

                    var (name, errorMessage) = UserListNamePolicy.ValidateInput(request.Name);
                    if (errorMessage is not null || name is null)
                        return Results.BadRequest(errorMessage ?? "Invalid list name.");

                    var dto = await dbContext.CreateUserListAsync(
                        userId,
                        name,
                        request.Description,
                        request.Color,
                        cancellationToken
                    );

                    return Results.Created($"/user/lists/{dto.Id}", dto);
                }
            )
            .AddEndpointFilter<ValidationFilter<CreateUserListRequest>>();

        lists
            .MapPut(
                "/{id:int}",
                async (
                    int id,
                    UpdateUserListRequest request,
                    ClaimsPrincipal principal,
                    IWatchNetDbContext dbContext,
                    CancellationToken cancellationToken
                ) =>
                {
                    var userId = UidExtractor.GetUserId(principal);
                    if (userId is null)
                        return Results.Unauthorized();

                    string? validatedName = null;
                    if (!string.IsNullOrWhiteSpace(request.Name))
                    {
                        var (name, errorMessage) = UserListNamePolicy.ValidateInput(request.Name);
                        if (errorMessage is not null || name is null)
                            return Results.BadRequest(errorMessage ?? "Invalid list name.");

                        validatedName = name;
                    }

                    var result = await dbContext.UpdateUserListAsync(
                        userId,
                        id,
                        validatedName,
                        request.Description,
                        request.Color,
                        cancellationToken
                    );

                    return result.Status switch
                    {
                        UpdateUserListStatus.NotFound => Results.NotFound(
                            "List not found or does not belong to the user."
                        ),
                        UpdateUserListStatus.CannotModify => Results.BadRequest(
                            "This list cannot be modified."
                        ),
                        UpdateUserListStatus.NameAlreadyExists => Results.BadRequest(
                            "A list with this name already exists."
                        ),
                        _ => Results.Ok(result.List),
                    };
                }
            )
            .AddEndpointFilter<ValidationFilter<UpdateUserListRequest>>();

        lists.MapDelete(
            "/{id:int}",
            async (
                int id,
                ClaimsPrincipal principal,
                IWatchNetDbContext dbContext,
                CancellationToken cancellationToken
            ) =>
            {
                var userId = UidExtractor.GetUserId(principal);
                if (userId is null)
                    return Results.Unauthorized();

                var status = await dbContext.DeleteUserListAsync(userId, id, cancellationToken);

                return status switch
                {
                    DeleteUserListStatus.NotFound => Results.NotFound(
                        "List not found or does not belong to the user."
                    ),
                    DeleteUserListStatus.CannotDelete => Results.BadRequest(
                        "This list cannot be deleted."
                    ),
                    _ => Results.NoContent(),
                };
            }
        );
    }

    private class ValidationFilter<T> : IEndpointFilter
        where T : class
    {
        public async ValueTask<object?> InvokeAsync(
            EndpointFilterInvocationContext context,
            EndpointFilterDelegate next
        )
        {
            var argument = context.Arguments.OfType<T>().FirstOrDefault();

            if (argument is null)
                return Results.BadRequest("Request body is required.");

            var validationResults = new List<ValidationResult>();
            var validationContext = new ValidationContext(argument);

            if (
                !Validator.TryValidateObject(
                    argument,
                    validationContext,
                    validationResults,
                    validateAllProperties: true
                )
            )
            {
                var errors = validationResults
                    .Where(r => r.ErrorMessage is not null)
                    .GroupBy(r => r.MemberNames.FirstOrDefault() ?? "General")
                    .ToDictionary(g => g.Key, g => g.Select(r => r.ErrorMessage!).ToArray());

                return Results.ValidationProblem(errors);
            }

            return await next(context);
        }
    }
}
