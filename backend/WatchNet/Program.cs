using WatchNet.Shared.Authentication;
using WatchNet.Shared.Cors;
using WatchNet.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOptions<AuthOptions>()
    .Bind(builder.Configuration.GetSection(AuthOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddValidation();

builder.AddWatchNetDb();

builder.SetupCors();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseCors();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/swagger/v1/swagger.json", "WatchNetApi v1"));
}

app.MapGet("/", () => Results.Ok("Hello World!"));

app.MapGet("/sth",() => Results.Ok("Test Endpoint"));


var scope = app.Services.CreateScope();
var dbContext = scope.ServiceProvider.GetRequiredService<WatchNetDbContext>();

bool isConnected = await dbContext.Database.CanConnectAsync();

app.Run();