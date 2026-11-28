using ReleaseManager.Domain;

namespace ReleaseManager.Business.Abstractions;

public interface IReleaseStorage
{
    void Save(Release release);
}