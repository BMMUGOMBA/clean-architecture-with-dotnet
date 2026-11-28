
using ReleaseManager.Domain;
using ReleaseManager.Persistence;
namespace ReleaseManager.Business;

public class ReleaseService
{
    private readonly ReleaseStorage _storage;
    public ReleaseService(ReleaseStorage storage)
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