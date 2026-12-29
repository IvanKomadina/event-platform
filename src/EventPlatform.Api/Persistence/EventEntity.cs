namespace EventPlatform.Api.Persistence;

public sealed class EventEntity
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Venue { get; set; } = string.Empty;
    public DateTimeOffset StartsAt { get; set; }
    public Guid OrganizerId { get; set; }
    public OrganizerEntity Organizer { get; set; } = null!;
    public List<TicketTierEntity> TicketTiers { get; set; } = [];
}
