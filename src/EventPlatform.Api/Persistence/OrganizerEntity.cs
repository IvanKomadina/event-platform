namespace EventPlatform.Api.Persistence;

public sealed class OrganizerEntity
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}
