using System.ComponentModel.DataAnnotations;

namespace EventPlatform.Api.Contracts;

public sealed class CreateHoldRequest
{
    [MaxLength(1000)]
    public List<Guid>? SeatIds { get; init; }

    [Range(1, 1000000)]
    public int? Quantity { get; init; }
}
