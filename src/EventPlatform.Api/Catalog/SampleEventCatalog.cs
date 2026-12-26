using EventPlatform.Api.Contracts;

namespace EventPlatform.Api.Catalog;

// Temporary sample data for learning the request flow. Persistence comes later.
public sealed class SampleEventCatalog : IEventCatalog
{
    private readonly IReadOnlyList<EventSummary> _events = Array.AsReadOnly(new[]
    {
        new EventSummary(
            Guid.Parse("d8bc47bd-9bc5-49e5-ae2d-2f4cf0c91201"),
            "Summer Courtyard Concert",
            new DateTimeOffset(2027, 7, 17, 19, 30, 0, TimeSpan.FromHours(2)),
            "Courtyard Stage"),
        new EventSummary(
            Guid.Parse("d8bc47bd-9bc5-49e5-ae2d-2f4cf0c91202"),
            "City Jazz Evening",
            new DateTimeOffset(2027, 9, 10, 20, 0, 0, TimeSpan.FromHours(2)),
            "Jazz Hall")
    });

    public IReadOnlyList<EventSummary> GetAll() => _events;

    public EventSummary? FindById(Guid id) => _events.FirstOrDefault(item => item.Id == id);
}
