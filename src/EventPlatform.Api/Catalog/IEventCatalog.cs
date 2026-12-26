using EventPlatform.Api.Contracts;

namespace EventPlatform.Api.Catalog;

public interface IEventCatalog
{
    Task<IReadOnlyList<EventSummary>> GetAllAsync(CancellationToken cancellationToken);
    Task<EventSummary?> FindByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<EventSummary?> CreateAsync(CreateEventRequest request, CancellationToken cancellationToken);
}
