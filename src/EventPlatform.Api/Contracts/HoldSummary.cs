using EventPlatform.Api.Domain;

namespace EventPlatform.Api.Contracts;

public sealed record HoldSummary(
    Guid Id,
    Guid EventId,
    Guid TicketTierId,
    int Quantity,
    IReadOnlyList<Guid> SeatIds,
    DateTimeOffset CreatedAt,
    DateTimeOffset ExpiresAt,
    HoldStatus Status);
