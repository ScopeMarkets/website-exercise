using System.Reflection;
using System.Text.Json;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace TradeApi.Http;

/// <summary>Marks every property whose .NET type is not nullable as required in the OpenAPI schema, so
/// generated clients type it as always present. Nullable properties stay optional.</summary>
public sealed class RequireNonNullablePropertiesFilter : ISchemaFilter
{
    /// <inheritdoc />
    public void Apply(IOpenApiSchema schema, SchemaFilterContext context)
    {
        if (schema is not OpenApiSchema { Properties.Count: > 0 } objectSchema)
        {
            return;
        }

        // NullabilityInfoContext is not thread-safe, so each call gets its own.
        var nullability = new NullabilityInfoContext();
        objectSchema.Required ??= new HashSet<string>();
        foreach (var property in context.Type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            var name = JsonNamingPolicy.CamelCase.ConvertName(property.Name);
            if (objectSchema.Properties.ContainsKey(name)
                && nullability.Create(property).ReadState == NullabilityState.NotNull)
            {
                objectSchema.Required.Add(name);
            }
        }
    }
}
