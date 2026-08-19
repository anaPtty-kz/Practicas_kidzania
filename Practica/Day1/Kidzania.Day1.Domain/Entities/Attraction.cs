namespace Kidzania.Day1.Domain.Entities;

public sealed record Attraction(Guid Id, string Name, int MinimumAge, int CapacityPerSlot);
