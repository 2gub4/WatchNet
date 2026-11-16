using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using WatchNet.Data;
using WatchNet.Data.Entities;
using WatchNet.Data.Enums;
using WatchNet.Shared.Helpers;
using WatchNet.Shared.Services;
using WatchNet.Shared.Utilities;

namespace WatchNet.Features.User;

public static class UserListsEndpoints
{
    public record UserListSummaryDto(
        int Id,
        string Name,
        ListType Type,
        string Color,
        string? Description,
        DateTime CreationTime,
        int ItemCount
    );

    public record UserListDetailsDto(
        int Id,
        string Name,
        ListType Type,
        string Color,
        string? Description,
        DateTime CreationTime,
        List<ListItemDto> Items
    );

    public record ListItemDto(
        int Id,
        int MediaItemId,
        int TmdbId,
        string? Title,
        string? PosterPath,
        MediaType MediaType,
        DateTime AddedAt
    );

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
                WatchNetDbContext dbContext,
                CancellationToken cancellationToken
            ) =>
            {
                var userId = UidExtractor.GetUserId(principal);
                if (userId is null)
                    return Results.Unauthorized();

                var result = await dbContext
                    .UserLists.AsNoTracking()
                    .Where(l => l.UserId == userId)
                    .OrderBy(l => l.Type == ListType.Custom ? 1 : 0)
                    .ThenBy(l => l.Type)
                    .ThenByDescending(l => l.CreationTime)
                    .Select(l => new UserListSummaryDto(
                        l.Id,
                        l.Name,
                        l.Type,
                        l.Color,
                        l.Description,
                        l.CreationTime,
                        l.Items.Count
                    ))
                    .ToListAsync(cancellationToken);

                return Results.Ok(result);
            }
        );

        lists.MapGet(
            "/{id:int}",
            async (
                int id,
                ClaimsPrincipal principal,
                WatchNetDbContext dbContext,
                CancellationToken cancellationToken
            ) =>
            {
                var userId = UidExtractor.GetUserId(principal);
                if (userId is null)
                    return Results.Unauthorized();

                var list = await dbContext
                    .UserLists.AsNoTracking()
                    .Where(l => l.Id == id && l.UserId == userId)
                    .Select(l => new UserListDetailsDto(
                        l.Id,
                        l.Name,
                        l.Type,
                        l.Color,
                        l.Description,
                        l.CreationTime,
                        l.Items.OrderByDescending(i => i.AddedAt)
                            .Select(i => new ListItemDto(
                                i.Id,
                                i.MediaItemId,
                                i.MediaItem.TmdbId,
                                i.MediaItem.Title,
                                i.MediaItem.PosterPath,
                                i.MediaItem.MediaType,
                                i.AddedAt
                            ))
                            .ToList()
                    ))
                    .FirstOrDefaultAsync(cancellationToken);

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
                    WatchNetDbContext dbContext,
                    CancellationToken cancellationToken
                ) =>
                {
                    var userId = UidExtractor.GetUserId(principal);
                    if (userId is null)
                        return Results.Unauthorized();

                    var (name, errorMessage) = UserListNamePolicy.ValidateInput(request.Name);
                    if (errorMessage is not null || name is null)
                        return Results.BadRequest(errorMessage ?? "Invalid list name.");

                    // wersja z iterowaniem duplikatów
                    var existingNames = await dbContext
                        .UserLists.Where(ul => ul.Name.StartsWith(name))
                        .Select(ul => ul.Name)
                        .ToListAsync(cancellationToken);

                    var finalName = DuplicatedListNamesHandler.ResolveUniqueName(
                        name,
                        existingNames
                    );

                    //wersja nie zezwalająca na duplikaty
                    //var nameExists = await dbContext.UserLists
                    //    .AnyAsync(
                    //        l => l.UserId == userId &&
                    //        l.Name.ToLower() == name.ToLower(),
                    //        cancellationToken
                    //    );
                    //if (nameExists) return Results.BadRequest("A list with this name already exists.");

                    var list = new UserList
                    {
                        UserId = userId,
                        Name = finalName,
                        Type = ListType.Custom,
                        Color = string.IsNullOrWhiteSpace(request.Color)
                            ? ListColors.Default
                            : request.Color.Trim().ToUpperInvariant(),
                        Description = string.IsNullOrWhiteSpace(request.Description)
                            ? null
                            : request.Description.Trim(),
                        CreationTime = DateTime.UtcNow,
                    };

                    dbContext.UserLists.Add(list);
                    await dbContext.SaveChangesAsync(cancellationToken);

                    var dto = new UserListSummaryDto(
                        list.Id,
                        list.Name,
                        list.Type,
                        list.Color,
                        list.Description,
                        list.CreationTime,
                        ItemCount: 0
                    );

                    return Results.Created($"/user/lists/{list.Id}", dto);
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
                    WatchNetDbContext dbContext,
                    CancellationToken cancellationToken
                ) =>
                {
                    var userId = UidExtractor.GetUserId(principal);
                    if (userId is null)
                        return Results.Unauthorized();

                    var list = await dbContext.UserLists.FirstOrDefaultAsync(
                        l => l.Id == id && l.UserId == userId,
                        cancellationToken
                    );

                    if (list is null)
                        return Results.NotFound("List not found or does not belong to the user.");

                    if (list.Type != ListType.Custom)
                        return Results.BadRequest("This list cannot be modified.");

                    if (!string.IsNullOrWhiteSpace(request.Name))
                    {
                        var (validatedName, errorMessage) = UserListNamePolicy.ValidateInput(
                            request.Name
                        );
                        if (errorMessage is not null || validatedName is null)
                            return Results.BadRequest(errorMessage ?? "Invalid list name.");

                        var nameConflict = await dbContext.UserLists.AnyAsync(
                            l =>
                                l.UserId == userId
                                && l.Id != id
                                && l.Name.ToLower().Equals(validatedName.ToLower()),
                            cancellationToken
                        );

                        if (nameConflict)
                            return Results.BadRequest("A list with this name already exists.");

                        list.Name = validatedName;
                    }

                    if (!string.IsNullOrWhiteSpace(request.Description))
                    {
                        list.Description = request.Description.Trim();
                    }

                    if (!string.IsNullOrWhiteSpace(request.Color))
                    {
                        list.Color = request.Color.Trim().ToUpperInvariant();
                    }

                    if (string.IsNullOrWhiteSpace(list.Color))
                    {
                        list.Color = ListColors.Default;
                    }

                    await dbContext.SaveChangesAsync(cancellationToken);

                    var itemCount = await dbContext.ListItems.CountAsync(
                        i => i.UserListId == id,
                        cancellationToken
                    );

                    return Results.Ok(
                        new UserListSummaryDto(
                            list.Id,
                            list.Name,
                            list.Type,
                            list.Color,
                            list.Description,
                            list.CreationTime,
                            itemCount
                        )
                    );
                }
            )
            .AddEndpointFilter<ValidationFilter<UpdateUserListRequest>>();

        lists.MapDelete(
            "/{id:int}",
            async (
                int id,
                ClaimsPrincipal principal,
                WatchNetDbContext dbContext,
                CancellationToken cancellationToken
            ) =>
            {
                var userId = UidExtractor.GetUserId(principal);
                if (userId is null)
                    return Results.Unauthorized();

                var list = await dbContext.UserLists.FirstOrDefaultAsync(
                    l => l.Id == id && l.UserId == userId,
                    cancellationToken
                );

                if (list is null)
                    return Results.NotFound("List not found or does not belong to the user.");

                if (list.Type != ListType.Custom)
                    return Results.BadRequest("This list cannot be deleted.");

                dbContext.UserLists.Remove(list);
                await dbContext.SaveChangesAsync(cancellationToken);

                return Results.NoContent();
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
