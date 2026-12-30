using Hangfire;
using WatchNet;
using WatchNet.Data;
using WatchNet.Features.Auth;
using WatchNet.Features.Explore;
using WatchNet.Features.Media.Movies;
using WatchNet.Features.Media.People;
using WatchNet.Features.Media.TvSeries;
using WatchNet.Features.User;
using WatchNet.Shared;
using WatchNet.Shared.ApiClients.OmdbApi;
using WatchNet.Shared.ApiClients.TmdbApi;
using WatchNet.Shared.Auth;
using WatchNet.Shared.Cors;
using WatchNet.Shared.Services;
using WatchNet.Shared.Services.Email;
using WatchNet.Shared.Services.Newsletters;
using WatchNet.Shared.Services.StreamingUrlParser;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddOpenApi(options =>
{
    options.OpenApiVersion = Microsoft.OpenApi.OpenApiSpecVersion.OpenApi3_0;
});

builder.AddTmdbClient();
builder.AddOmdbClient();

builder.Services.AddHybridCaching();

builder.AddWatchNetIdentity();

builder.AddWatchNetDb();

builder.SetupCors();

builder.Services.AddValidation();

builder.Services.AddRateLimitting();


builder.Services.AddAuth(builder.Configuration);

builder.Services.AddEmailServices(builder.Configuration);

builder.Services.AddScoped<ProfileAccessService>();

builder.AddHangfire();

builder.Services.AddNewsletterService();

builder.AddStreamingUrlParser();

var app = builder.Build();

app.UseHttpsRedirection();

app.UseCors();

app.AddSwagger();

app.UseAuthentication();

app.UseAuthorization();

app.UseRateLimiter();

if (app.Environment.IsDevelopment())
{
    //app.MapTestEndpoints();
    app.UseHangfireDashboard("/hangfire");
}

app.ScheduleRecurringJobs();

RegisterUser.MapRegisterEndpoint(app);
LoginUser.MapLoginEndpoints(app);
app.MapEmailConfirmationEndpoints();
app.MapPasswordEndpoints();

app.MapUserEndpoints();
app.MapUserListsEndpoints();
app.MapRatingsEndpoints();
app.MapMoviesEndpoints();
app.MapTvSeriesEndpoints();
app.MapPeopleEndpoints();
app.MapExploreEndpoints();

app.Run();
