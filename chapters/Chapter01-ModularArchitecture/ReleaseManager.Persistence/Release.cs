namespace ReleaseManager.Persistence;

public class Release
{
    public string ProductName {get;}
    public string Version {get;}
    public string Description {get;}

    public Release(
        string productName,
        string version,
        string description)
    {
        ProductName = productName;
        Version = version;
        Description = description;
    }

}