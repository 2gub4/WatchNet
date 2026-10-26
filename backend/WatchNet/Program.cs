using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Text.Json.Serialization;
using WatchNet;
using WatchNet.Data;
using WatchNet.Helpers;
using WatchNet.Shared.ApiClients.TmdbApi;
using WatchNet.Shared.Authentication;
using WatchNet.Shared.Cors;
using WatchNet.Utilities;
using WatchNet.Shared.ApiClients.OmdbApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddOpenApi(options =>
{
    options.OpenApiVersion =
        Microsoft.OpenApi.OpenApiSpecVersion.OpenApi3_0;
});

builder.AddTmdbApiHttpClient();
builder.AddOmdbApiHttpClient();

builder.AddWatchNetDb();

builder.SetupCors();

builder.Services.AddValidation();

builder.AddStreamingUrlParser();

// builder.Services.AddOptions<AuthOptions>()
//     .Bind(builder.Configuration.GetSection(AuthOptions.SectionName))
//     .ValidateDataAnnotations()
//     .ValidateOnStart();
// builder.Services.ConfigureOptions<JwtBearerOptionsSetup>();


var app = builder.Build();

app.UseHttpsRedirection();

app.UseCors();

if (app.Environment.IsDevelopment())
{
    app.AddSwagger();

    //await app.SeedDbWithDevUser();

    app.UseMiddleware<DevUsrAuth>();
}
else
{
    app.UseAuthentication();
    app.UseAuthorization();
}

app.MapGet("/", () => Results.Ok("WatchNet API is running."));

app.MapGet("/sth", () => Results.Ok("Test Endpoint"));

app.MapGet("/api/me", (ClaimsPrincipal user) =>
{
    return Results.Ok(new
    {
        IsAuthenticated = user.Identity?.IsAuthenticated ?? false,
        UserId = user.FindFirstValue(ClaimTypes.NameIdentifier),
        UserName = user.Identity?.Name,
        Email = user.FindFirstValue(ClaimTypes.Email),
        Role = user.FindFirstValue(ClaimTypes.Role)
    });
});

app.MapGet("/api/movies/test/details/{id:int}", async (int id, TmdbApiClient tmdbClient) =>
{
    var res = await tmdbClient.GetMediaDetailsAsync(id);
    if (res is not null)
    {
        return Results.Ok(res);
    }
    return Results.InternalServerError();
});

app.Run();