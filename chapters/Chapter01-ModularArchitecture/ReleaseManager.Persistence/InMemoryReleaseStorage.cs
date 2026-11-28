
using ReleaseManager.Domain;
using ReleaseManager.Business.Abstractions;

namespace ReleaseManager.Persistence;

public class InMemoryReleaseStorage : IReleaseStorage
{
    private readonly List<Release> _releases = new();

    public void Save(Release release)
    {
        _releases.Add(release);
    }

    public IReadOnlyList<Release> GetAll()
    {
        return _releases.AsReadOnly();
    }
}
