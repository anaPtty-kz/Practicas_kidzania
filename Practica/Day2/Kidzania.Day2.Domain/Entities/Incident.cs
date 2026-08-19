namespace Kidzania.Day2.Domain.Entities;

/// <summary>
/// Enum para niveles de severidad de incidentes.
/// Parte del dominio, no de la API.
/// </summary>
public enum IncidentSeverity
{
    Low = 1,
    Medium = 2,
    High = 3,
    Critical = 4
}

/// <summary>
/// Entidad de dominio para incidentes operativos.
/// </summary>
public sealed record Incident(
    Guid Id,
    string Title,
    string Description,
    IncidentSeverity Severity,
    bool IsResolved,
    DateTime CreatedAtUtc,
    DateTime? ResolvedAtUtc);
