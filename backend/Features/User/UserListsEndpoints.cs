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

    public static void MapUserListsEndpoints(this IEndpointRouteBuilder app)
    {
        var profileLists = app.MapGroup("/user/{username}/lists").RequireAuthorization();

        profileLists.MapGet(
            "",
            async (
                string username,
                ClaimsPrincipal principal,
                HttpContext httpContext,
                ProfileAccessService accessService,
                IWatchNetDbContext dbContext,
                CancellationToken ct
            ) =>
            {
                var accessResult = await accessService.ResolveAccessAsync(
                    principal,
                    httpContext,
                    username,
                    requirePublicProfile: true,
                    ct
                );

                if (accessResult.Status != ProfileAccessStatus.Allowed)
                {
                    return accessResult.Status switch
                    {
                        ProfileAccessStatus.Unauthorized => Results.Unauthorized(),
                        ProfileAccessStatus.NotFound => Results.NotFound(),
                        ProfileAccessStatus.Forbidden => Results.Forbid(),
                        _ => Results.Forbid(),
                    };
                }

                var result = await dbContext.GetUserListsAsync(
                    accessResult.Target!.Id,
                    onlyPublic: !accessResult.IsOwner,
                    ct: ct
                );

                return Results.Ok(result);
            }
        );

        profileLists.MapGet(
            "/{id:int}",
            async (
                string username,
                int id,
                ClaimsPrincipal principal,
                HttpContext httpContext,
                ProfileAccessService accessService,
                IWatchNetDbContext dbContext,
                CancellationToken ct
            ) =>
            {
                var accessResult = await accessService.ResolveAccessAsync(
                    principal,
                    httpContext,
                    username,
                    requirePublicProfile: true,
                    ct
                );

                if (accessResult.Status != ProfileAccessStatus.Allowed)
                {
                    return accessResult.Status switch
                    {
                        ProfileAccessStatus.Unauthorized => Results.Unauthorized(),
                        ProfileAccessStatus.NotFound => Results.NotFound(),
                        ProfileAccessStatus.Forbidden => Results.Forbid(),
                        _ => Results.Forbid(),
                    };
                }

                var list = await dbContext.GetUserListDetailsAsync(
                    accessResult.Target!.Id,
                    id,
                    onlyPublic: !accessResult.IsOwner,
                    ct: ct
                );

                return list is null
                    ? Results.NotFound("List not found or does not belong to the user.")
                    : Results.Ok(list);
            }
        );

        var ownLists = app.MapGroup("/user/lists").RequireAuthorization(AuthPolicies.ConfirmedEmail);

        ownLists.MapGet(
            "",
            async (ClaimsPrincipal principal, IWatchNetDbContext dbContext, CancellationToken ct) =>
            {
                var userId = principal.GetUserId();
                if (userId is null)
                    return Results.Unauthorized();

                var result = await dbContext.GetUserListsAsync(userId, ct: ct);

                return Results.Ok(result);
            }
        );

        ownLists.MapGet(
            "/{id:int}",
            async (
                int id,
                ClaimsPrincipal principal,
                IWatchNetDbContext dbContext,
                CancellationToken ct
            ) =>
            {
                var userId = principal.GetUserId();
                if (userId is null)
                    return Results.Unauthorized();

                var list = await dbContext.GetUserListDetailsAsync(userId, id, ct: ct);

                return list is null
                    ? Results.NotFound("List not found or does not belong to the user.")
                    : Results.Ok(list);
            }
        );

        ownLists.MapPost(
            "",
            async (
                CreateUserListDto listDto,
                ClaimsPrincipal principal,
                IWatchNetDbContext dbContext,
                CancellationToken ct
            ) =>
            {
                var userId = principal.GetUserId();
                if (userId is null)
                    return Results.Unauthorized();

                var (status, createdList) = await dbContext.CreateUserListAsync(userId, listDto, ct);

                return status switch
                {
                    UserListStatus.Created => Results.Created(
                        $"/user/lists/{createdList!.Id}",
                        createdList
                    ),
                    UserListStatus.NameAlreadyExists => Results.Conflict(
                        "A list with this name already exists."
                    ),
                    _ => Results.BadRequest(),
                };
            }
        );

        ownLists.MapPut(
            "/{id:int}",
            async (
                int id,
                UpdateUserListDto listDto,
                ClaimsPrincipal principal,
                IWatchNetDbContext dbContext,
                CancellationToken ct
            ) =>
            {
                var userId = principal.GetUserId();
                if (userId is null)
                    return Results.Unauthorized();

                var (status, updatedList) = await dbContext.UpdateUserListAsync(
                    userId,
                    id,
                    listDto,
                    ct
                );

                return status switch
                {
                    UserListStatus.Updated => Results.Ok(updatedList),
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

        ownLists.MapDelete(
            "/{id:int}",
            async (
                int id,
                ClaimsPrincipal principal,
                IWatchNetDbContext dbContext,
                CancellationToken ct
            ) =>
            {
                var userId = principal.GetUserId();
                if (userId is null)
                    return Results.Unauthorized();

                var status = await dbContext.DeleteUserListAsync(userId, id, ct);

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

        ownLists.MapPost(
            "/{id:int}/items/{mediaType}/{tmdbId:int}",
            async (
                int id,
                string mediaType,
                int tmdbId,
                ClaimsPrincipal principal,
                IWatchNetDbContext dbContext,
                CancellationToken ct,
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

                var (status, addedItem) = await dbContext.AddItemToListAsync(
                    userId,
                    id,
                    parsedMediaType,
                    tmdbId,
                    ct,
                    mediaItem
                );

                return status switch
                {
                    ListItemStatus.Added => Results.Created($"/user/lists/{id}", addedItem),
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

        ownLists.MapDelete(
            "/{id:int}/items/{mediaType}/{tmdbId:int}",
            async (
                int id,
                string mediaType,
                int tmdbId,
                ClaimsPrincipal principal,
                IWatchNetDbContext dbContext,
                CancellationToken ct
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
                    ct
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
