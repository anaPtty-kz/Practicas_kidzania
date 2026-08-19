using Kidzania.Day2.Domain.Entities;

namespace Kidzania.Day2.Application.ValueObjects;

/// <summary>
/// Value Object para encapsular el resultado de operaciones sobre incidentes.
/// </summary>
public sealed record IncidentOutcome(bool Success, int StatusCode, string? Error, Incident? Incident)
{
    public static IncidentOutcome Ok(Incident incident, int statusCode = 200) 
        => new(true, statusCode, null, incident);

    public static IncidentOutcome Fail(int statusCode, string error) 
        => new(false, statusCode, error, null);
}
