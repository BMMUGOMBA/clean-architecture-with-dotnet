
using ReleaseManager.Domain;
using ReleaseManager.Business.Abstractions;

namespace ReleaseManager.Persistence;

public class ReleaseStorage : IReleaseStorage
{
    private readonly string _filePath;

    public ReleaseStorage(string filePath)
    {
        _filePath = filePath;
    }

    public void Save(Release release)
    {
        string content = $"{release.ProductName} | " +
                         $"{release.Version} | " +
                         $"{release.Description}";

        File.AppendAllText(
            _filePath,
            content + Environment.NewLine
        );
    }
}
