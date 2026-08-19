using Kidzania.Day1.Domain.Entities;
using Kidzania.Day1.Domain.ValueObjects;

namespace Kidzania.Day1.Application.Services;

/// <summary>
/// Servicio de aplicación para operaciones del workshop.
/// Contiene la lógica de negocio para gestionar atracciones y reservas.
/// </summary>
public sealed class WorkshopOperationsService
{
    private const int StatusBadRequest = 400;
    private const int StatusNotFound = 404;
    private const int StatusConflict = 409;
    private const int StatusUnprocessable = 422;

    private readonly List<Attraction> _attractions;
    private readonly List<Booking> _bookings = [];
    private readonly object _sync = new();

    public WorkshopOperationsService()
    {
        _attractions =
        [
            new(Guid.Parse("86fc8fd4-d8b1-46dc-9d42-4f381d5eccfe"), "Bomberos", 5, 10),
            new(Guid.Parse("f86e4df2-1945-4604-b9b0-c11257b6694a"), "Hospital", 6, 8),
            new(Guid.Parse("64fd1ec2-6e99-4d7d-a980-a1e2c8bfc065"), "Piloto de Avion", 8, 6)
        ];
    }

    /// <summary>
    /// Obtiene el catálogo de atracciones disponibles.
    /// </summary>
    public IReadOnlyCollection<Attraction> GetAttractions() => _attractions.AsReadOnly();

    /// <summary>
    /// Obtiene todas las reservas ordenadas por fecha de creación descendente.
    /// </summary>
    public IReadOnlyCollection<Booking> GetBookings()
    {
        lock (_sync)
        {
            return _bookings
                .OrderByDescending(x => x.CreatedAtUtc)
                .ToArray();
        }
    }

    /// <summary>
    /// Busca una reserva por su identificador.
    /// </summary>
    public Booking? GetBookingById(Guid id)
    {
        lock (_sync)
        {
            return _bookings.FirstOrDefault(x => x.Id == id);
        }
    }

    /// <summary>
    /// Crea una nueva reserva aplicando validaciones de negocio:
    /// - Edad mínima requerida
    /// - Cupo disponible en el horario
    /// - Validaciones de entrada
    /// </summary>
    public BookingOutcome CreateBooking(CreateBookingRequest request)
    {
        if (request.AttractionId == Guid.Empty)
        {
            return BookingOutcome.Fail(StatusBadRequest, "AttractionId es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(request.VisitorName))
        {
            return BookingOutcome.Fail(StatusBadRequest, "VisitorName es obligatorio.");
        }

        if (request.VisitorAge <= 0)
        {
            return BookingOutcome.Fail(StatusBadRequest, "VisitorAge debe ser mayor que 0.");
        }

        if (request.SlotUtc <= DateTime.UtcNow)
        {
            return BookingOutcome.Fail(StatusBadRequest, "SlotUtc debe ser una fecha futura.");
        }

        var attraction = _attractions.FirstOrDefault(x => x.Id == request.AttractionId);
        if (attraction is null)
        {
            return BookingOutcome.Fail(StatusNotFound, "La atraccion no existe.");
        }

        if (request.VisitorAge < attraction.MinimumAge)
        {
            return BookingOutcome.Fail(StatusUnprocessable, "El visitante no cumple la edad minima.");
        }

        var slot = NormalizeSlot(request.SlotUtc);

        lock (_sync)
        {
            var usedCapacity = _bookings.Count(x => x.AttractionId == attraction.Id && NormalizeSlot(x.SlotUtc) == slot);
            if (usedCapacity >= attraction.CapacityPerSlot)
            {
                return BookingOutcome.Fail(StatusConflict, "No hay cupos disponibles para ese horario.");
            }

            var booking = new Booking(
                Guid.NewGuid(),
                attraction.Id,
                attraction.Name,
                request.VisitorName.Trim(),
                request.VisitorAge,
                slot,
                DateTime.UtcNow);

            _bookings.Add(booking);
            return BookingOutcome.Ok(booking);
        }
    }

    /// <summary>
    /// Cancela (elimina) una reserva por su identificador.
    /// Retorna true si la reserva existía, false si no se encontró.
    /// </summary>
    public bool CancelBooking(Guid id)
    {
        // DEMO Agent Mode: falta lock (_sync) — bug de concurrencia intencional
        // Usar /fix para que Copilot detecte y corrija el problema de thread-safety
        var booking = _bookings.FirstOrDefault(x => x.Id == id);
        if (booking is null) return false;
        _bookings.Remove(booking);
        return true;
    }

    /// <summary>
    /// Normaliza el slot de horario a intervalos de 1 hora.
    /// </summary>
    private static DateTime NormalizeSlot(DateTime slotUtc)
    {
        return new DateTime(slotUtc.Year, slotUtc.Month, slotUtc.Day, slotUtc.Hour, 0, 0, DateTimeKind.Utc);
    }
}

/// <summary>
/// Contrato interno de Application para crear una reserva.
/// </summary>
public sealed record CreateBookingRequest(Guid AttractionId, string VisitorName, int VisitorAge, DateTime SlotUtc);
