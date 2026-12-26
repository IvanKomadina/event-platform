using System.Collections.Concurrent;
using EventPlatform.Api.Contracts;

namespace EventPlatform.Api.Organizers;

public sealed class InMemoryOrganizerDirectory : IOrganizerDirectory
{
    private readonly ConcurrentDictionary<Guid, OrganizerProfile> _profiles = new();

    public IReadOnlyList<OrganizerProfile> GetAll() => _profiles.Values
        .OrderBy(profile => profile.Name, StringComparer.OrdinalIgnoreCase)
        .ThenBy(profile => profile.Id)
        .ToArray();

    public OrganizerProfile? FindById(Guid id) =>
        _profiles.TryGetValue(id, out var profile) ? profile : null;

    public OrganizerProfile Create(CreateOrganizerRequest request)
    {
        while (true)
        {
            var profile = new OrganizerProfile(
                Guid.NewGuid(),
                request.Name.Trim(),
                string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim());

            if (_profiles.TryAdd(profile.Id, profile))
            {
                return profile;
            }
        }
    }
}
