using Hangfire;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using WatchNet.Data.Entities;
using WatchNet.Shared.Services.Newsletters;

namespace WatchNet.Features.Auth;

public static class AuthEmailEndpoints
{
    public static void MapAuthEmailEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet(
                "/auth/email-confirmation",
                async (
                    [FromQuery(Name = "uid")] string userId,
                    [FromQuery(Name = "token")] string encodedToken,
                    UserManager<WatchNetUser> userManager,
                    INewsletterService newsletterService
                ) =>
                {
                    var user = await userManager.FindByIdAsync(userId);

                    if (user is null)
                        return Results.BadRequest();

                    if (user.EmailConfirmed)
                        return Results.Ok("Email is already confirmed.");

                    byte[] originalTokenBytes;

                    try
                    {
                        originalTokenBytes = WebEncoders.Base64UrlDecode(encodedToken);
                    }
                    catch (FormatException)
                    {
                        return Results.BadRequest();
                    }

                    var originalToken = System.Text.Encoding.UTF8.GetString(originalTokenBytes);

                    var confirmationResult = await userManager.ConfirmEmailAsync(
                        user,
                        originalToken
                    );

                    if (!confirmationResult.Succeeded)
                        return Results.BadRequest("Could not confirm email for this account.");

                    if (user.SubscribesNewsletter)
                    {
                        // tutaj powinna być funkcja, która doda użytkownika do newslettera lub wyśle mu wiadomość z premierami;
                    }

                    return Results.Ok("Email confirmed successfully."); // wymuszenie redirect na frontendzie
                }
            )
            .WithName("ConfirmEmail");
    }
}
