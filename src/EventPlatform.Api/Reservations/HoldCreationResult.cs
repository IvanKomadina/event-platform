using EventPlatform.Api.Contracts;

namespace EventPlatform.Api.Reservations;

public enum HoldOutcome
{
    Created,
    TierNotFound,
    InvalidSelection,
    Unavailable
}

public sealed record HoldCreationResult(HoldOutcome Outcome, HoldSummary? Hold = null, string? Message = null);
