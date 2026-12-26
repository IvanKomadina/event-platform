using EventPlatform.Api.Contracts;
using EventPlatform.Api.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EventPlatform.Api.Organizers;

public sealed class PostgresOrganizerDirectory(PlatformDbContext db) : IOrganizerDirectory
{
    public async Task<IReadOnlyList<OrganizerProfile>> GetAllAsync(CancellationToken cancellationToken) =>
        await db.Organizers.AsNoTracking()
            .OrderBy(item => item.Name)
            .Select(item => new OrganizerProfile(item.Id, item.Name, item.Description))
            .ToListAsync(cancellationToken);

    public Task<OrganizerProfile?> FindByIdAsync(Guid id, CancellationToken cancellationToken) =>
        db.Organizers.AsNoTracking()
            .Where(item => item.Id == id)
            .Select(item => new OrganizerProfile(item.Id, item.Name, item.Description))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<OrganizerProfile> CreateAsync(CreateOrganizerRequest request, CancellationToken cancellationToken)
    {
        var entity = new OrganizerEntity
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim()
        };
        db.Organizers.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return new OrganizerProfile(entity.Id, entity.Name, entity.Description);
    }
}
