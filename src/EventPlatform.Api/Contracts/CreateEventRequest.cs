using System.ComponentModel.DataAnnotations;

namespace EventPlatform.Api.Contracts;

public sealed class CreateEventRequest
{
    [Required, StringLength(150)]
    public string Title { get; init; } = string.Empty;

    [Required, StringLength(200)]
    public string Venue { get; init; } = string.Empty;

    [Required]
    public DateTimeOffset? StartsAt { get; init; }

    [Required]
    public Guid? OrganizerId { get; init; }
}
