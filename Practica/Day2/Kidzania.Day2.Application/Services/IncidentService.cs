using Kidzania.Day2.Domain.Entities;
using Kidzania.Day2.Application.ValueObjects;

namespace Kidzania.Day2.Application.Services;

/// <summary>
/// Servicio de aplicación para gestionar incidentes operativos.
/// Implementa la lógica de negocio y validaciones.
/// </summary>
public sealed class IncidentService
{
    private const int StatusCreated = 201;
    private const int StatusBadRequest = 400;
    private const int StatusNotFound = 404;
    private const int StatusConflict = 409;

    private readonly List<Incident> _incidents = [];
    private readonly object _sync = new();

    /// <summary>
    /// Obtiene todos los incidentes ordenados por fecha de creación descendente.
    /// </summary>
    public IReadOnlyCollection<Incident> GetAll()
    {
        lock (_sync)
        {
            return _incidents
                .OrderByDescending(x => x.CreatedAtUtc)
                .ToArray();
        }
    }

    public IncidentOutcome Create(CreateIncidentRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return IncidentOutcome.Fail(StatusBadRequest, "Title es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(request.Description))
        {
            return IncidentOutcome.Fail(StatusBadRequest, "Description es obligatorio.");
        }

        if (!Enum.IsDefined(request.Severity))
        {
            return IncidentOutcome.Fail(StatusBadRequest, "Severity no es valido.");
        }

        var incident = new Incident(
            Guid.NewGuid(),
            request.Title.Trim(),
            request.Description.Trim(),
            request.Severity,
            false,
            DateTime.UtcNow,
            null);

        lock (_sync)
        {
            _incidents.Add(incident);
        }

        return IncidentOutcome.Ok(incident, StatusCreated);
    }

    /// <summary>
    /// Resuelve un incidente existente.
    /// </summary>
    public IncidentOutcome Resolve(Guid id)
    {
        lock (_sync)
        {
            var index = _incidents.FindIndex(x => x.Id == id);
            if (index < 0)
            {
                return IncidentOutcome.Fail(StatusNotFound, "No se encontro el incidente.");
            }

            var current = _incidents[index];
            if (current.IsResolved)
            {
                return IncidentOutcome.Fail(StatusConflict, "El incidente ya estaba resuelto.");
            }

            var updated = current with
            {
                IsResolved = true,
                ResolvedAtUtc = DateTime.UtcNow
            };

            _incidents[index] = updated;
            return IncidentOutcome.Ok(updated);
        }
    }
}

/// <summary>
/// Contrato (DTO) para crear un incidente.
/// </summary>
public sealed record CreateIncidentRequest(string Title, string Description, IncidentSeverity Severity);
