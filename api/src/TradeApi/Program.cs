using System.Text.Json.Serialization;
using TradeApi.Composition;
using TradeApi.Features.Health;
using TradeApi.Features.Trades;
using TradeApi.Http;

var builder = WebApplication.CreateBuilder(args);
builder.Services.ConfigureHttpJsonOptions(options => options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddProblemDetails();
// Binding failures (e.g. malformed JSON) always throw, so BadRequestExceptionHandler answers them the same way in every environment.
builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = true);
builder.Services.AddExceptionHandler<BadRequestExceptionHandler>();
// OpenAPI document for the web client; written to api/openapi at build time.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SupportNonNullableReferenceTypes();
    options.AddSchemaFilterInstance(new RequireNonNullablePropertiesFilter());
});
builder.Services.AddApplication();
builder.Services.AddInfrastructure();

var app = builder.Build();

// Exceptions and empty error responses become RFC 7807 problem details.
app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "TradeApi v1");
        options.RoutePrefix = string.Empty;
    });
}

app.MapHealthEndpoint();
app.MapTradesEndpoints();

app.Run();
