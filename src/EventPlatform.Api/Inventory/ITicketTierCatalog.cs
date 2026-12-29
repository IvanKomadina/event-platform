using EventPlatform.Api.Contracts;

namespace EventPlatform.Api.Inventory;

public interface ITicketTierCatalog
{
    Task<IReadOnlyList<TicketTierSummary>?> GetForEventAsync(Guid eventId, CancellationToken cancellationToken);
    Task<TicketTierSummary?> FindByIdAsync(Guid eventId, Guid tierId, CancellationToken cancellationToken);
    Task<TicketTierSummary?> CreateAsync(Guid eventId, CreateTicketTierRequest request, CancellationToken cancellationToken);
}
