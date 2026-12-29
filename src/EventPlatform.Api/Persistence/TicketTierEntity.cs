using EventPlatform.Api.Domain;

namespace EventPlatform.Api.Persistence;

public sealed class TicketTierEntity
{
    public Guid Id { get; set; }
    public Guid EventId { get; set; }
    public EventEntity Event { get; set; } = null!;
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Currency { get; set; } = string.Empty;
    public InventoryType InventoryType { get; set; }
    public int Capacity { get; set; }
    public List<EventSeatEntity> Seats { get; set; } = [];
}
