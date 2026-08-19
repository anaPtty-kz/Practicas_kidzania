using Microsoft.AspNetCore.Mvc;
using Kidzania.Day2.Api.Contracts;
using Kidzania.Day2.Application.Services;

namespace Kidzania.Day2.Api.Controllers;

/// <summary>
/// Endpoints para gestionar incidentes operativos.
/// Incluye autenticación por API Key y rate limiting.
/// </summary>
public static class IncidentEndpoints
{
    /// <summary>
    /// Configura todos los endpoints relacionados con incidentes.
    /// </summary>
    public static void MapIncidentEndpoints(this WebApplication app)
    {
        // Endpoint público: estado de especificaciones
        app.MapGetSpecStatus();

        // Endpoints asegurados: incidentes
        var secured = app.MapGroup("/api/incidents")
            .RequireAuthorization()
            .RequireRateLimiting("workshop-burst")
            .WithTags("Incidents");

        secured.MapGetIncidents();
        secured.MapCreateIncident();
        secured.MapResolveIncident();
    }

    /// <summary>
    /// GET /api/spec/status - Expone rutas de artefactos spec-driven
    /// </summary>
    private static void MapGetSpecStatus(this WebApplication app)
    {
        app.MapGet("/api/spec/status", () =>
            Results.Ok(new
            {
                OpenApi = "Day2/specs/openapi.yaml",
                SpecKit = "Day2/spec-kits",
                McpProfile = "Day2/mcp/mcp-profile.json"
            }))
            .WithName("GetSpecStatus")
            .WithSummary("Expone estado de artefactos spec-driven")
            .WithDescription("Retorna las ubicaciones de OpenAPI spec, SpecKit templates, y perfil MCP")
            .Produces<object>(StatusCodes.Status200OK)
            .WithOpenApi()
            .WithTags("Specification");
    }

    /// <summary>
    /// GET /api/incidents - Lista todos los incidentes operativos
    /// </summary>
    private static void MapGetIncidents(this RouteGroupBuilder group)
    {
        group.MapGet("/", (IncidentService service) =>
                Results.Ok(service.GetAll()))
            .WithName("GetIncidents")
            .WithSummary("Lista incidentes operativos")
            .WithDescription("Retorna la lista de todos los incidentes con sus estados actuales")
            .Produces<IReadOnlyCollection<object>>(StatusCodes.Status200OK)
            .WithOpenApi();
    }

    /// <summary>
    /// POST /api/incidents - Crea un nuevo incidente
    /// </summary>
    private static void MapCreateIncident(this RouteGroupBuilder group)
    {
        group.MapPost("/", (global::Kidzania.Day2.Api.Contracts.CreateIncidentRequest request, IncidentService service) =>
            {
                // Convertir DTO de API a DTO interna de Application
                var appRequest = new global::Kidzania.Day2.Application.Services.CreateIncidentRequest(
                    request.Title,
                    request.Description,
                    request.Severity);

                var outcome = service.Create(appRequest);
                return outcome.Success
                    ? Results.Created($"/api/incidents/{outcome.Incident!.Id}", outcome.Incident)
                    : Results.Problem(outcome.Error, statusCode: outcome.StatusCode);
            })
            .WithName("CreateIncident")
            .WithSummary("Crea un incidente validado por severidad")
            .WithDescription("Crea un nuevo incidente operativo con validación de severidad y campos requeridos")
            .Accepts<global::Kidzania.Day2.Api.Contracts.CreateIncidentRequest>("application/json")
            .Produces<object>(StatusCodes.Status201Created)
            .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
            .Produces<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)
            .WithOpenApi();
    }

    /// <summary>
    /// PUT /api/incidents/{id}/resolve - Marca un incidente como resuelto
    /// </summary>
    private static void MapResolveIncident(this RouteGroupBuilder group)
    {
        group.MapPut("/{id:guid}/resolve", (Guid id, IncidentService service) =>
            {
                var outcome = service.Resolve(id);
                return outcome.Success
                    ? Results.Ok(outcome.Incident)
                    : Results.Problem(outcome.Error, statusCode: outcome.StatusCode);
            })
            .WithName("ResolveIncident")
            .WithSummary("Marca un incidente como resuelto")
            .WithDescription("Marca un incidente existente como resuelto. No permite marcar como resuelto dos veces")
            .Produces<object>(StatusCodes.Status200OK)
            .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
            .Produces<ProblemDetails>(StatusCodes.Status409Conflict)
            .WithOpenApi();
    }
}
