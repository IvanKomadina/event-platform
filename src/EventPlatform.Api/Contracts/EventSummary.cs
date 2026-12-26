namespace EventPlatform.Api.Contracts;

public sealed record EventSummary(
    Guid Id,
    string Title,
    DateTimeOffset StartsAt,
    string Venue,
    Guid OrganizerId);
