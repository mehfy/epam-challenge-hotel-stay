using System.Text.Json.Serialization;
using HotelStay.Api.Endpoints;
using HotelStay.Api.Providers;
using HotelStay.Api.Providers.BudgetNests;
using HotelStay.Api.Providers.PremierStays;
using HotelStay.Api.Services;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.AddSingleton<IHotelProvider, PremierStaysProvider>();
builder.Services.AddSingleton<IHotelProvider, BudgetNestsProvider>();
// A third provider is added with exactly one line here — no other file changes.

builder.Services.AddSingleton<IHotelSearchService, HotelSearchService>();
builder.Services.AddSingleton<IReservationStore, ReservationStore>();

const string FrontendCorsPolicy = "Frontend";
builder.Services.AddCors(options =>
{
    // No auth/secrets in scope (spec §6), so a permissive dev policy is fine —
    // the React frontend runs on Vite's dev server port, not the API's origin.
    options.AddPolicy(FrontendCorsPolicy, policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "SkyRoute Hotel Stay Availability API",
        Version = "v1",
        Description = "Search, reserve, and look up hotel stays across multiple providers (in-memory demo, no auth)."
    });
});

var app = builder.Build();

app.UseCors(FrontendCorsPolicy);

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "SkyRoute Hotel Stay Availability API v1");
});

app.MapGet("/", () => "Hello World!").ExcludeFromDescription();

app.MapGet("/health", () => Results.Ok(new { status = "healthy" }))
    .WithName("HealthCheck")
    .WithTags("System")
    .WithSummary("Liveness check")
    .Produces(StatusCodes.Status200OK);

app.MapHotelEndpoints();

app.Run();

// Exposed so WebApplicationFactory<Program> can host this app in integration tests.
public partial class Program;
