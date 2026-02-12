using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Text.Json.Nodes;
using TaskManagmentSystem.Domain.Enums;

namespace TaskManagementSystem.API.Swagger
{
    public class AddSwaggerHeadersOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            operation.Parameters ??= new List<IOpenApiParameter>();

            operation.Parameters.Add(new OpenApiParameter
            {
                Name = "UserId",
                In = ParameterLocation.Header,
                Required = true,
                Description = "Authenticated user identifier",
                Schema = new OpenApiSchema
                {
                    Type = JsonSchemaType.Integer,
                    Example = JsonValue.Create(1)
                }
            });

            operation.Parameters.Add(new OpenApiParameter
            {
                Name = "UserRole",
                In = ParameterLocation.Header,
                Required = true,
                Description = "User role",
                Schema = new OpenApiSchema
                {
                    Type = JsonSchemaType.String,
                    Enum = Enum.GetNames(typeof(UserRole))
                           .Select(r => (JsonNode)JsonValue.Create(r))
                           .ToList(),
                    Example = JsonValue.Create(UserRole.Admin.ToString())
                }
            });
        }
    }
}

