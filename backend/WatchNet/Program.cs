using WatchNet;
using WatchNet.Data;
using WatchNet.Features;
using WatchNet.Features.Auth;
using WatchNet.Shared.ApiClients.OmdbApi;
using WatchNet.Shared.ApiClients.TmdbApi;
using WatchNet.Shared.Cors;
using WatchNet.Shared.Helpers;
using WatchNet.Shared.Auth;
using WatchNet.Features.Media.Movies;
using WatchNet.Features.Media.TvSeries;
using WatchNet.Features.People;
using WatchNet.Features.Explore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddOpenApi(options =>
{
    options.OpenApiVersion =
        Microsoft.OpenApi.OpenApiSpecVersion.OpenApi3_0;
});

builder.AddTmdbClient();
builder.AddOmdbClient();

builder.AddWatchNetIdentity();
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
    app.MapTestEndpoints();
    //await app.SeedDbWithDevUser();
    app.UseMiddleware<DevUsrAuth>();
    //await app.AddRoles();
}
else
{
    app.UseAuthentication();
    app.UseAuthorization();
}

RegisterUser.MapRegisterEndpoint(app);

app.MapMoviesEndpoints();
app.MapTvSeriesEndpoints();
app.MapPeopleEndpoints();
app.MapExploreEndpoints();

app.Run();
