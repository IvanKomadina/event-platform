using EventPlatform.Api.Contracts;

namespace EventPlatform.Api.Reservations;

public interface IHoldService
{
    Task<HoldCreationResult> CreateAsync(Guid eventId, Guid tierId, CreateHoldRequest request, CancellationToken cancellationToken);
    Task<HoldSummary?> FindAsync(Guid holdId, CancellationToken cancellationToken);
    Task<HoldSummary?> ReleaseAsync(Guid holdId, CancellationToken cancellationToken);
    Task<TierAvailability?> GetAvailabilityAsync(Guid eventId, Guid tierId, CancellationToken cancellationToken);
    Task<int> ExpireAsync(CancellationToken cancellationToken);
}
