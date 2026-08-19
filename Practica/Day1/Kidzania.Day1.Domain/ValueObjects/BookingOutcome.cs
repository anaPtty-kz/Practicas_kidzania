using Kidzania.Day1.Domain.Entities;

namespace Kidzania.Day1.Domain.ValueObjects;

public sealed record BookingOutcome(bool Success, int StatusCode, string? Error, Booking? Booking)
{
    public static BookingOutcome Ok(Booking booking) => new(true, 201, null, booking);

    public static BookingOutcome Fail(int statusCode, string error) => new(false, statusCode, error, null);
}
