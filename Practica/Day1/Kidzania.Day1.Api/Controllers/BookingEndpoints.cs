using Microsoft.AspNetCore.Mvc;
using Kidzania.Day1.Api.Contracts;
using Kidzania.Day1.Application.Services;

namespace Kidzania.Day1.Api.Controllers;

/// <summary>
/// Endpoints para gestionar reservas de atracciones.
/// </summary>
public static class BookingEndpoints
{
    /// <summary>
    /// Configura todos los endpoints relacionados con reservas.
    /// </summary>
    public static void MapBookingEndpoints(this WebApplication app)
    {
        var api = app.MapGroup("/api")
            .WithTags("Bookings");

        api.MapGetAttractions();
        api.MapGetBookings();
        api.MapGetBookingById();
        api.MapCreateBooking();

        // DEMO Agent Mode: endpoint de cancelación (ver CancelBookingEndpoint.cs)
        api.MapCancelBooking();
    }

    /// <summary>
    /// GET /api/attractions - Obtiene el catálogo de atracciones disponibles
    /// </summary>
    private static void MapGetAttractions(this RouteGroupBuilder api)
    {
        api.MapGet("/attractions", (WorkshopOperationsService service) =>
                Results.Ok(service.GetAttractions()))
            .WithName("GetAttractions")
            .WithSummary("Obtiene el catalogo de atracciones para el workshop")
            .WithDescription("Retorna la lista completa de atracciones disponibles con capacidades y edades mínimas")
            .Produces<IReadOnlyCollection<object>>(StatusCodes.Status200OK)
            .WithOpenApi();
    }

    /// <summary>
    /// GET /api/bookings - Lista todas las reservas creadas
    /// </summary>
    private static void MapGetBookings(this RouteGroupBuilder api)
    {
        api.MapGet("/bookings", (WorkshopOperationsService service) =>
                Results.Ok(service.GetBookings()))
            .WithName("GetBookings")
            .WithSummary("Lista las reservas creadas")
            .WithDescription("Retorna todas las reservas ordenadas por fecha de creación descendente")
            .Produces<IReadOnlyCollection<object>>(StatusCodes.Status200OK)
            .WithOpenApi();
    }

    /// <summary>
    /// GET /api/bookings/{id} - Busca una reserva por su ID
    /// </summary>
    private static void MapGetBookingById(this RouteGroupBuilder api)
    {
        api.MapGet("/bookings/{id:guid}", (Guid id, WorkshopOperationsService service) =>
            {
                var booking = service.GetBookingById(id);
                return booking is null 
                    ? Results.NotFound() 
                    : Results.Ok(booking);
            })
            .WithName("GetBookingById")
            .WithSummary("Busca una reserva por id")
            .WithDescription("Retorna los detalles de una reserva específica si existe")
            .Produces<object>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound)
            .WithOpenApi();
    }

    /// <summary>
    /// POST /api/bookings - Crea una nueva reserva
    /// </summary>
    private static void MapCreateBooking(this RouteGroupBuilder api)
    {
        api.MapPost("/bookings", (global::Kidzania.Day1.Api.Contracts.CreateBookingRequest request, WorkshopOperationsService service) =>
            {
                // Convertir DTO de API a DTO interna de Application
                var appRequest = new global::Kidzania.Day1.Application.Services.CreateBookingRequest(
                    request.AttractionId,
                    request.VisitorName,
                    request.VisitorAge,
                    request.SlotUtc);

                var outcome = service.CreateBooking(appRequest);
                return outcome.Success
                    ? Results.Created($"/api/bookings/{outcome.Booking!.Id}", outcome.Booking)
                    : Results.Problem(outcome.Error, statusCode: outcome.StatusCode);
            })
            .WithName("CreateBooking")
            .WithSummary("Crea una reserva validando edad minima y cupos")
            .WithDescription("Crea una nueva reserva validando: edad mínima, disponibilidad de cupos, y slot futuro")
            .Accepts<global::Kidzania.Day1.Api.Contracts.CreateBookingRequest>("application/json")
            .Produces<object>(StatusCodes.Status201Created)
            .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
            .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
            .Produces<ProblemDetails>(StatusCodes.Status409Conflict)
            .Produces<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)
            .WithOpenApi();
    }
}
