
using ReleaseManager.Domain;
using ReleaseManager.Business.Abstractions;

namespace ReleaseManager.Business;

public class ReleaseService
{
    private readonly IReleaseStorage _storage;

    public ReleaseService(IReleaseStorage storage)
    {
        _storage = storage;
    }

    public bool CreateRelease(
        string? productName,
        string? version,
        string? description)
    {
        if (string.IsNullOrWhiteSpace(productName) ||
            string.IsNullOrWhiteSpace(version) ||
            string.IsNullOrWhiteSpace(description))
        {
            return false;
        }

        Release release = new Release(
            productName,
            version,
            description
        );

        _storage.Save(release);

        return true;
    }
}
