namespace EventPlatform.Api.Persistence;

public sealed class EventSeatEntity
{
    public Guid Id { get; set; }
    public Guid EventId { get; set; }
    public Guid TicketTierId { get; set; }
    public TicketTierEntity TicketTier { get; set; } = null!;
    public string RowLabel { get; set; } = string.Empty;
    public int SeatNumber { get; set; }
}
