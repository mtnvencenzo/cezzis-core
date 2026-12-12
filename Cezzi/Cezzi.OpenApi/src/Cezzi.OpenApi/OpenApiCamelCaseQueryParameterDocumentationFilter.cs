namespace Cezzi.OpenApi;

using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;
using System;

/// <summary>
/// 
/// </summary>
/// <seealso cref="Swashbuckle.AspNetCore.SwaggerGen.IDocumentFilter" />
public class OpenApiCamelCaseQueryParameterDocumentationFilter : IDocumentFilter
{
    /// <summary>Applies the specified swagger document.</summary>
    /// <param name="swaggerDoc">The swagger document.</param>
    /// <param name="context">The context.</param>
    /// <exception cref="NotImplementedException"></exception>
    public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
    {
        foreach (var path in swaggerDoc.Paths)
        {
            foreach (var op in path.Value.Operations)
            {
                foreach (var opParam in op.Value.Parameters)
                {
                    // IOpenApiParameter exposes read-only Name/In members; the concrete OpenApiParameter is required to rename the query parameter
                    if (opParam is OpenApiParameter openApiParam && openApiParam.In == ParameterLocation.Query)
                    {
                        if (openApiParam.Name.Length > 1)
                        {
                            openApiParam.Name = openApiParam.Name[0].ToString().ToLower() + openApiParam.Name[1..];
                        }
                    }
                }
            }
        }
    }
}
