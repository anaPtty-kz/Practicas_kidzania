namespace Kidzania.Day1.Api.Contracts;

/// <summary>
/// Contrato (DTO) para crear una reserva.
/// Se ubica en la capa API para mantener independencia del dominio.
/// </summary>
public sealed record CreateBookingRequest(Guid AttractionId, string VisitorName, int VisitorAge, DateTime SlotUtc);
