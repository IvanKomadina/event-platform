using System.ComponentModel.DataAnnotations;

namespace EventPlatform.Api.Contracts;

public sealed class SeatInput
{
    [Required, StringLength(12)]
    public string RowLabel { get; init; } = string.Empty;

    [Range(1, 10000)]
    public int SeatNumber { get; init; }
}
