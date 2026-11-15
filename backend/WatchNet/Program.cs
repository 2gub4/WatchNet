using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Security.Claims;
using WatchNet;
using WatchNet.Data;
using WatchNet.Features;
using WatchNet.Features.Auth;
using WatchNet.Features.Explore;
using WatchNet.Features.Media.Movies;
using WatchNet.Features.Media.TvSeries;
using WatchNet.Features.People;
using WatchNet.Features.User;
using WatchNet.Shared.ApiClients.OmdbApi;
using WatchNet.Shared.ApiClients.TmdbApi;
using WatchNet.Shared.Auth;
using WatchNet.Shared.Cors;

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

builder.Services.AddAuth(builder.Configuration);

builder.AddStreamingUrlParser();


var app = builder.Build();

app.UseHttpsRedirection();

app.UseCors();

app.AddSwagger();
    
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.MapTestEndpoints();
    //await app.SeedDbWithDevUser();
    //app.UseMiddleware<DevUsrAuth>();
    //await app.AddRoles();
}

RegisterUser.MapRegisterEndpoint(app);
LoginUser.MapLoginEndpoint(app);

app.MapUserEndpoints();
app.MapUserListsEndpoints();
app.MapMoviesEndpoints();
app.MapTvSeriesEndpoints();
app.MapPeopleEndpoints();
app.MapExploreEndpoints();

app.Run();
