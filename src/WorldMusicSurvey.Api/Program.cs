using Microsoft.EntityFrameworkCore;
using WorldMusicSurvey.Api.Endpoints;
using WorldMusicSurvey.Data;

var builder = WebApplication.CreateBuilder(args);

// The connection string comes from configuration: appsettings.json, user-secrets
// (Development), or the ConnectionStrings__Survey environment variable.
builder.Services.AddDbContext<SurveyDbContext>((services, options) =>
{
    var connectionString = services.GetRequiredService<IConfiguration>().GetConnectionString("Survey")
        ?? throw new InvalidOperationException("Set ConnectionStrings:Survey in appsettings.json, user-secrets or the environment.");
    options.UseSqlServer(connectionString);
});

builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();

var origins = builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? [];
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p.WithOrigins(origins).AllowAnyHeader().WithMethods("GET")));

var app = builder.Build();

app.UseExceptionHandler();
app.UseCors();

app.MapOpenApi();
app.UseSwaggerUI(o => o.SwaggerEndpoint("/openapi/v1.json", "World Music Survey API v1"));

var api = app.MapGroup("/api");
api.MapRegionEndpoints();
api.MapTrackEndpoints();

await app.RunAsync();
