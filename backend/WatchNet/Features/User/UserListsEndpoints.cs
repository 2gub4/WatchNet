using System.Security.Claims;
using WatchNet.Data;
using WatchNet.Data.Queries;
using WatchNet.Models.Lists;
using WatchNet.Shared.Auth;

namespace WatchNet.Features.User;

public static class UserListsEndpoints
{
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
    }
}
