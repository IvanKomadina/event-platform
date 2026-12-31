namespace EventPlatform.Api.Persistence;

public sealed class HoldSeatEntity
{
    public Guid HoldId { get; set; }
    public ReservationHoldEntity Hold { get; set; } = null!;
    public Guid SeatId { get; set; }
    public EventSeatEntity Seat { get; set; } = null!;
}
