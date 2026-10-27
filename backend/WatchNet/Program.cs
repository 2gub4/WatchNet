using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Text.Json;
using System.Text.Json.Serialization;
using WatchNet;
using WatchNet.Data;
using WatchNet.Helpers;
using WatchNet.Shared.ApiClients.TmdbApi;
using WatchNet.Shared.Authentication;
using WatchNet.Shared.Cors;
using WatchNet.Utilities;
using WatchNet.Shared.ApiClients.OmdbApi;
using WatchNet.Shared.ApiClients;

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

app.MapGet("/api/movies/test/details/{id:int}", async (int id, 
        IMoviesApiClient<int> tmdbApi,
        IMoviesApiClient<string> omdbApi) =>
{
    var res = await tmdbApi.GetMediaDetailsAsync(id);
    if (res is not null)
    {
        using JsonDocument jsonBody = JsonDocument.Parse(res);
        string? imdbId = null;
        if (jsonBody.RootElement.TryGetProperty("imdb_id", out JsonElement imdbIdelement)) {
             imdbId = imdbIdelement.GetString();
        }
        var res2 = imdbId is not null ? await omdbApi.GetMediaDetailsAsync(imdbId) : "Could not retrieve OMDb data";
        return Results.Ok(new
        {
            TmdbResult = res,
            OmdbResult = res2 
        });
    }
    return Results.InternalServerError();
});

app.Run();