using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Blog.AppConfig;

public class EnableODataQueryFilter : IOpenApiOperationTransformer
{
    public Task TransformAsync(OpenApiOperation operation, OpenApiOperationTransformerContext context, CancellationToken cancellationToken)
    {
        var hasEnableQuery = context.Description.ActionDescriptor.EndpointMetadata
            .OfType<EnableQueryAttribute>()
            .Any();

        if (!hasEnableQuery)
            return Task.CompletedTask;

        if (operation.Parameters == null)
        {
            operation.Parameters = new List<IOpenApiParameter>();
        }

        var odataParams = new List<(string Name, string Description, JsonSchemaType Type)>
        {
            ("$select", "Wybiera konkretne właściwości (np. Id,Title)", JsonSchemaType.String),
            ("$filter", "Filtruje wyniki (np. Id gt 5)", JsonSchemaType.String),
            ("$orderby", "Sortuje wyniki (np. Title desc)", JsonSchemaType.String),
            ("$expand", "Dołącza powiązane encje", JsonSchemaType.String),
            ("$top", "Ogranicza liczbę rekordów", JsonSchemaType.Integer),
            ("$skip", "Pomija określoną liczbę rekordów", JsonSchemaType.Integer),
        };

        foreach (var (name, description, type) in odataParams)
        {
            if (operation.Parameters.Any(p => p.Name == name))
                continue;

            operation.Parameters.Add(new OpenApiParameter
            {
                Name = name,
                In = ParameterLocation.Query,
                Description = description,
                Required = false,
                Schema = new OpenApiSchema { Type = type }
            });
        }

        return Task.CompletedTask;
    }
}
