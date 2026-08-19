using Kidzania.Day1.Application.Services;

namespace Kidzania.Day1.Api.Controllers;

// =============================================================================
// DEMO AGENT MODE — 3 problemas intencionales para demostrar /fix
// =============================================================================
// Problema 1: no valida Guid.Empty → debería retornar 400
// Problema 2: no retorna 404 cuando la reserva no existe
// Problema 3: falta metadata OpenAPI (WithName, WithSummary, WithOpenApi)
// =============================================================================
public static class CancelBookingEndpoint
{
    public static void MapCancelBooking(this RouteGroupBuilder api)
    {
        api.MapDelete("/bookings/{id}", (Guid id, WorkshopOperationsService service) =>
        {
            service.CancelBooking(id);
            return Results.NoContent(); // siempre 204, aunque la reserva no exista
        });
    }
}
