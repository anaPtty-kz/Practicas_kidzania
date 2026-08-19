using Kidzania.Day2.Domain.Entities;

namespace Kidzania.Day2.Api.Contracts;

/// <summary>
/// Contrato (DTO) para crear un incidente.
/// Se ubica en la capa API para mantener independencia del dominio.
/// </summary>
public sealed record CreateIncidentRequest(string Title, string Description, IncidentSeverity Severity);
