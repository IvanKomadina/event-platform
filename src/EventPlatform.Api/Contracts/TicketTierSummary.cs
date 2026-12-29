using EventPlatform.Api.Domain;

namespace EventPlatform.Api.Contracts;

public sealed record SeatSummary(Guid Id, string RowLabel, int SeatNumber);

public sealed record TicketTierSummary(
    Guid Id,
    Guid EventId,
    string Name,
    decimal Price,
    string Currency,
    InventoryType InventoryType,
    int Capacity,
    IReadOnlyList<SeatSummary> Seats);
