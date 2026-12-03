using System.Security.Claims;
using WatchNet.Data;
using WatchNet.Data.Queries;
using WatchNet.Models.Lists;
using WatchNet.Models.Media;
using WatchNet.Shared.Auth;
using WatchNet.Shared.Utilities;

namespace WatchNet.Features.User;

public static class UserListsEndpoints
{
    private const string UnsupportedMediaTypeMessage =
        "Lists are only supported for movies and TV series.";

    //możliwe że będzie konieczna zmiana na list view/profile z wszystkimi overview do produkcji, jako gotowe do wyświetlenia
    public static void MapUserListsEndpoints(this IEndpointRouteBuilder app)
    {
        var lists = app.MapGroup("/user/lists").RequireAuthorization(AuthPolicies.ConfirmedEmail);

        lists.MapGet(
            "",
            async (
                ClaimsPrincipal principal,
                IWatchNetDbContext dbContext,
                CancellationToken cancellationToken
            ) =>
            {
                var userId = principal.GetUserId();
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
                var userId = principal.GetUserId();
                if (userId is null)
                    return Results.Unauthorized();

                var list = await dbContext.GetUserListDetailsAsync(userId, id, cancellationToken);

                return list is null
                    ? Results.NotFound("List not found or does not belong to the user.")
                    : Results.Ok(list);
            }
        );

        lists.MapPost(
            "",
            async (
                CreateUserListDto listDto,
                ClaimsPrincipal principal,
                IWatchNetDbContext dbContext,
                CancellationToken cancellationToken
            ) =>
            {
                var userId = principal.GetUserId();
                if (userId is null)
                    return Results.Unauthorized();

                var status = await dbContext.CreateUserListAsync(
                    userId,
                    listDto,
                    cancellationToken
                );

                return status switch
                {
                    UserListStatus.Created => Results.Created(),
                    UserListStatus.NameAlreadyExists => Results.Conflict(
                        "A list with this name already exists."
                    ),
                    _ => Results.BadRequest(),
                };
            }
        );

        lists.MapPut(
            "/{id:int}",
            async (
                int id,
                UpdateUserListDto listDto,
                ClaimsPrincipal principal,
                IWatchNetDbContext dbContext,
                CancellationToken cancellationToken
            ) =>
            {
                var userId = principal.GetUserId();
                if (userId is null)
                    return Results.Unauthorized();

                var status = await dbContext.UpdateUserListAsync(
                    userId,
                    id,
                    listDto,
                    cancellationToken
                );

                return status switch
                {
                    UserListStatus.Updated => Results.Ok(),
                    UserListStatus.NotFound => Results.NotFound(
                        "List not found or does not belong to the user."
                    ),
                    UserListStatus.CannotModify => Results.BadRequest(
                        "This list cannot be modified."
                    ),
                    UserListStatus.NameAlreadyExists => Results.Conflict(
                        "A list with this name already exists."
                    ),
                    _ => Results.BadRequest(),
                };
            }
        );

        lists.MapDelete(
            "/{id:int}",
            async (
                int id,
                ClaimsPrincipal principal,
                IWatchNetDbContext dbContext,
                CancellationToken cancellationToken
            ) =>
            {
                var userId = principal.GetUserId();
                if (userId is null)
                    return Results.Unauthorized();

                var status = await dbContext.DeleteUserListAsync(userId, id, cancellationToken);

                return status switch
                {
                    UserListStatus.Deleted => Results.NoContent(),
                    UserListStatus.NotFound => Results.NotFound(
                        "List not found or does not belong to the user."
                    ),
                    UserListStatus.CannotDelete => Results.BadRequest(
                        "This list cannot be deleted."
                    ),
                    _ => Results.BadRequest(),
                };
            }
        );

        lists.MapPost(
            "/{id:int}/items/{mediaType}/{tmdbId:int}",
            async (
                int id,
                string mediaType,
                int tmdbId,
                ClaimsPrincipal principal,
                IWatchNetDbContext dbContext,
                CancellationToken cancellationToken,
                MediaItemDto? mediaItem = null
            ) =>
            {
                var userId = principal.GetUserId();
                if (userId is null)
                    return Results.Unauthorized();

                if (!MediaTypeParser.TryParse(mediaType, out var parsedMediaType))
                    return Results.BadRequest(UnsupportedMediaTypeMessage);

                if (
                    mediaItem is not null
                    && (mediaItem.MediaType != parsedMediaType || mediaItem.TmdbId != tmdbId)
                )
                    return Results.BadRequest(
                        "Media item in request body does not match route parameters."
                    );

                var status = await dbContext.AddItemToListAsync(
                    userId,
                    id,
                    parsedMediaType,
                    tmdbId,
                    cancellationToken,
                    mediaItem
                );

                return status switch
                {
                    ListItemStatus.Added => Results.Created(),
                    ListItemStatus.ListNotFound => Results.NotFound(
                        "List not found or does not belong to the user."
                    ),
                    ListItemStatus.MediaNotFound => Results.NotFound("Media item not found."),
                    ListItemStatus.AlreadyInList => Results.Conflict(
                        "Media item is already in this list."
                    ),
                    ListItemStatus.AlreadyWatched => Results.Conflict(
                        "Media item has already been watched and cannot be added to To Watch."
                    ),
                    ListItemStatus.CannotModifyList => Results.BadRequest(
                        "Items in the Rated list are managed automatically by ratings."
                    ),
                    _ => Results.BadRequest(),
                };
            }
        );

        lists.MapDelete(
            "/{id:int}/items/{mediaType}/{tmdbId:int}",
            async (
                int id,
                string mediaType,
                int tmdbId,
                ClaimsPrincipal principal,
                IWatchNetDbContext dbContext,
                CancellationToken cancellationToken
            ) =>
            {
                var userId = principal.GetUserId();
                if (userId is null)
                    return Results.Unauthorized();

                if (!MediaTypeParser.TryParse(mediaType, out var parsedMediaType))
                    return Results.BadRequest(UnsupportedMediaTypeMessage);

                var status = await dbContext.RemoveItemFromListAsync(
                    userId,
                    id,
                    parsedMediaType,
                    tmdbId,
                    cancellationToken
                );

                return status switch
                {
                    ListItemStatus.Removed => Results.NoContent(),
                    ListItemStatus.NotFound => Results.NotFound(
                        "Media item not found in the specified list."
                    ),
                    ListItemStatus.CannotModifyList => Results.BadRequest(
                        "Items in the Rated list are managed automatically by ratings."
                    ),
                    _ => Results.BadRequest(),
                };
            }
        );
    }
}
