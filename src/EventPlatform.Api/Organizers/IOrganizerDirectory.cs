using EventPlatform.Api.Contracts;

namespace EventPlatform.Api.Organizers;

public interface IOrganizerDirectory
{
    IReadOnlyList<OrganizerProfile> GetAll();
    OrganizerProfile? FindById(Guid id);
    OrganizerProfile Create(CreateOrganizerRequest request);
}
