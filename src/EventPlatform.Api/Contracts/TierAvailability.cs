using EventPlatform.Api.Domain;

namespace EventPlatform.Api.Contracts;

public sealed record SeatAvailability(Guid Id, string RowLabel, int SeatNumber, SeatState State);

public sealed record TierAvailability(
    Guid TicketTierId,
    InventoryType InventoryType,
    int Capacity,
    int AvailableQuantity,
    IReadOnlyList<SeatAvailability> Seats);
