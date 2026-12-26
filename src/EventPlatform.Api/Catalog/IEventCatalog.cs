using EventPlatform.Api.Contracts;

namespace EventPlatform.Api.Catalog;

public interface IEventCatalog
{
    IReadOnlyList<EventSummary> GetAll();
    EventSummary? FindById(Guid id);
}
