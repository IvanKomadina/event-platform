using EventPlatform.Api.Contracts;
using EventPlatform.Api.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EventPlatform.Api.Catalog;

public sealed class PostgresEventCatalog(PlatformDbContext db) : IEventCatalog
{
    public async Task<IReadOnlyList<EventSummary>> GetAllAsync(CancellationToken cancellationToken) =>
        await db.Events.AsNoTracking()
            .OrderBy(item => item.StartsAt)
            .Select(item => new EventSummary(item.Id, item.Title, item.StartsAt, item.Venue, item.OrganizerId))
            .ToListAsync(cancellationToken);

    public Task<EventSummary?> FindByIdAsync(Guid id, CancellationToken cancellationToken) =>
        db.Events.AsNoTracking()
            .Where(item => item.Id == id)
            .Select(item => new EventSummary(item.Id, item.Title, item.StartsAt, item.Venue, item.OrganizerId))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<EventSummary?> CreateAsync(CreateEventRequest request, CancellationToken cancellationToken)
    {
        var organizerId = request.OrganizerId!.Value;
        if (!await db.Organizers.AnyAsync(item => item.Id == organizerId, cancellationToken))
        {
            return null;
        }

        var entity = new EventEntity
        {
            Id = Guid.NewGuid(),
            Title = request.Title.Trim(),
            Venue = request.Venue.Trim(),
            StartsAt = request.StartsAt!.Value.ToUniversalTime(),
            OrganizerId = organizerId
        };
        db.Events.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return new EventSummary(entity.Id, entity.Title, entity.StartsAt, entity.Venue, entity.OrganizerId);
    }
}
