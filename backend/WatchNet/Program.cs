using System.Security.Claims;
using WatchNet;
using WatchNet.Data;
using WatchNet.Features.Auth;
using WatchNet.Models.Dtos.Tmdb;
using WatchNet.Shared.ApiClients.OmdbApi;
using WatchNet.Shared.ApiClients.TmdbApi;
using WatchNet.Shared.Cors;
using WatchNet.Shared.Helpers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddOpenApi(options =>
{
    options.OpenApiVersion =
        Microsoft.OpenApi.OpenApiSpecVersion.OpenApi3_0;
});

builder.AddTmdbClient();
builder.AddOmdbClient();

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

app.AddSwagger();
    
if (app.Environment.IsDevelopment())
{
    //await app.SeedDbWithDevUser();
    app.UseMiddleware<DevUsrAuth>();
    //await app.AddRoles();
}
else
{
    app.UseAuthentication();
    app.UseAuthorization();
}

app.MapGet("/", () => Results.Ok("WatchNet API is running."));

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

app.MapGet("/api/test-endpoints/movies/details/{id:int}",
    async (int id, ITmdbClient tmdb, IOmdbClient omdb) =>
    {
        var movie = await tmdb.GetMediaDetailsAsync<TmdbMovieDto>(id);

        if (movie is null) return Results.NotFound();

        var ratings = await omdb.GetRatingsAsync(movie.ImdbId);
        return Results.Ok(new
        {
            Movie = movie,
            Ratings = ratings,
            CustomFields = new
            {
                movie.PolishReleaseDate,
                movie.ProductionCompany,
                movie.WatchProviders
            }
        });
    }
);

app.MapGet("/api/test-endpoints/tv-series/details/{id:int}",
    async (int id, ITmdbClient tmdb, IOmdbClient omdb) =>
    {
        var tvShow = await tmdb.GetMediaDetailsAsync<TmdbTvSeriesDto>(id);
        if (tvShow is null)
            return Results.NotFound();

        var ratings = await omdb.GetRatingsAsync(tvShow.ImdbId);
        return Results.Ok(new
        {
            TvShow = tvShow,
            Ratings = ratings,
            CustomFields = new
            {
                tvShow.ImdbId,
                tvShow.ProductionCompany,
                tvShow.WatchProviders,
                tvShow.Network
            }
        });
    }
);

RegisterUser.MapRegisterEndpoint(app);

app.Run();
