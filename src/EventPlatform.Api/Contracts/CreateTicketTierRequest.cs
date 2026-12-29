using System.ComponentModel.DataAnnotations;
using EventPlatform.Api.Domain;

namespace EventPlatform.Api.Contracts;

public sealed class CreateTicketTierRequest : IValidatableObject
{
    [Required, StringLength(100)]
    public string Name { get; init; } = string.Empty;

    [Required, Range(typeof(decimal), "0", "9999999999.99")]
    public decimal? Price { get; init; }

    [Required, RegularExpression("^[A-Za-z]{3}$")]
    public string Currency { get; init; } = string.Empty;

    [Required]
    public InventoryType? InventoryType { get; init; }

    [Range(1, 1000000)]
    public int? StandingCapacity { get; init; }

    [MaxLength(1000)]
    public List<SeatInput>? Seats { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Seats is not null && Seats.Any(seat => seat is null))
        {
            yield return new ValidationResult("Seat entries cannot be null.", [nameof(Seats)]);
        }

        if (Price is decimal price && decimal.Round(price, 2) != price)
        {
            yield return new ValidationResult("Price must have at most two decimal places.", [nameof(Price)]);
        }

        if (InventoryType == Domain.InventoryType.Seated)
        {
            if (Seats is null || Seats.Count == 0)
            {
                yield return new ValidationResult("Seated tiers require at least one seat.", [nameof(Seats)]);
            }
            if (StandingCapacity is not null)
            {
                yield return new ValidationResult("Seated tiers derive capacity from their seats.", [nameof(StandingCapacity)]);
            }
            if (Seats is not null && Seats.Where(seat => seat is not null && seat.RowLabel is not null)
                .GroupBy(seat => (Row: seat.RowLabel.Trim().ToUpperInvariant(), seat.SeatNumber))
                .Any(group => group.Count() > 1))
            {
                yield return new ValidationResult("Seat positions must be unique within the tier.", [nameof(Seats)]);
            }
        }
        else if (InventoryType == Domain.InventoryType.Standing)
        {
            if (StandingCapacity is null)
            {
                yield return new ValidationResult("Standing tiers require a capacity.", [nameof(StandingCapacity)]);
            }
            if (Seats is { Count: > 0 })
            {
                yield return new ValidationResult("Standing tiers cannot contain seats.", [nameof(Seats)]);
            }
        }
    }
}
