using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Projects_And_Tasks_Management_WebAPI.OpenApi.Transformers;

public sealed class VersionInfoTransformer : IOpenApiDocumentTransformer
{
    public Task TransformAsync(OpenApiDocument doc, OpenApiDocumentTransformerContext ctx, CancellationToken ct)
    {
        doc.Info.Version = "v1";
        doc.Info.Title = "Projects & Tasks Management API";
        doc.Info.Description = """
A RESTful API for managing projects and their associated tasks.

The API provides endpoints for creating, retrieving, updating, and deleting projects and tasks.
It also supports task assignment, status management, project budgeting, and project lifecycle management.

Authentication is required to access protected endpoints.
""";
        
        return Task.CompletedTask;
    }
}