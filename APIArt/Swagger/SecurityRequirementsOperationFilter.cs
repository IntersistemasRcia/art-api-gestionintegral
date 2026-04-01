using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace ArtApiGestionIntegral.Swagger;

public class SecurityRequirementsOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        // No hacer nada aquí, dejar para el DocumentFilter
    }
}

public class SecurityRequirementsDocumentFilter : IDocumentFilter
{
    public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
    {
        // Obtener el esquema de seguridad definido
        if (!swaggerDoc.Components.SecuritySchemes.TryGetValue("Bearer", out var securityScheme))
            return;

        // Crear la referencia al esquema con el documento
        var schemeRef = new OpenApiSecuritySchemeReference("Bearer", swaggerDoc);

        foreach (var path in swaggerDoc.Paths.Values)
        {
            foreach (var operation in path.Operations.Values)
            {
                // Verificar si el endpoint tiene el atributo Authorize (por tags o convencion)
                // Aplicar seguridad a todas las operaciones por defecto
                operation.Security ??= new List<OpenApiSecurityRequirement>();
                operation.Security.Clear();
                operation.Security.Add(new OpenApiSecurityRequirement
                {
                    [schemeRef] = new List<string>()
                });
            }
        }
    }
}
