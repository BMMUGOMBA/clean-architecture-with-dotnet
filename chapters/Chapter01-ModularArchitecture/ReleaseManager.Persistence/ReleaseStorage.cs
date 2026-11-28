using ReleaseManager.Domain;

namespace ReleaseManager.Persistence;

public class ReleaseStorage
{
    private readonly string _filepath;

    public ReleaseStorage(string filepath)
    {
        _filepath = filepath;
    }

    public void Save(Release release)
    {
        string content = $"{release.ProductName} |" +
                         $"{release.Version} |" +
                         $"{release.Description}";

        File.AppendAllText(
            _filepath,
            content + Environment.NewLine
        );
    }
}