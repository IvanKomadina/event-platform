using EventPlatform.Api.Domain;

namespace EventPlatform.Api.Persistence;

public sealed class ReservationHoldEntity
{
    public Guid Id { get; set; }
    public Guid TicketTierId { get; set; }
    public TicketTierEntity TicketTier { get; set; } = null!;
    public int Quantity { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset ExpiresAt { get; set; }
    public HoldStatus Status { get; set; }
    public List<HoldSeatEntity> Seats { get; set; } = [];
}
