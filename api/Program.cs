using System.Text.Json.Serialization;
using TradeApi;

var builder = WebApplication.CreateBuilder(args);
builder.Services.ConfigureHttpJsonOptions(options => options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddProblemDetails();
// Development throws on an unreadable request body by default, and UseExceptionHandler would report that as a 500.
builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = false);
builder.Services.AddSingleton(new TradeStore(SeedData.Create()));

var app = builder.Build();
// Together with AddProblemDetails these give every error response the same JSON format.
app.UseExceptionHandler();
app.UseStatusCodePages();

app.MapGet("/api/health", () => Results.Ok(new { status = "ok" }));
app.MapTradeEndpoints();

app.Run();

// Top-level statements generate an internal Program class; the tests need it to be public.
public partial class Program { }
