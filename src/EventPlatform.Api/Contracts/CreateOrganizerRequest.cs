using System.ComponentModel.DataAnnotations;

namespace EventPlatform.Api.Contracts;

public sealed class CreateOrganizerRequest
{
    [Required]
    [StringLength(100)]
    public string Name { get; init; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; init; }
}
