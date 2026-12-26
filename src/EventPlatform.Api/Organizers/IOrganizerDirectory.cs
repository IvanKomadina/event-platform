using EventPlatform.Api.Contracts;

namespace EventPlatform.Api.Organizers;

public interface IOrganizerDirectory
{
    Task<IReadOnlyList<OrganizerProfile>> GetAllAsync(CancellationToken cancellationToken);
    Task<OrganizerProfile?> FindByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<OrganizerProfile> CreateAsync(CreateOrganizerRequest request, CancellationToken cancellationToken);
}
