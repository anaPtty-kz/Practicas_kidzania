namespace Kidzania.Day1.Domain.Entities;

public sealed record Booking(
    Guid Id,
    Guid AttractionId,
    string AttractionName,
    string VisitorName,
    int VisitorAge,
    DateTime SlotUtc,
    DateTime CreatedAtUtc);
