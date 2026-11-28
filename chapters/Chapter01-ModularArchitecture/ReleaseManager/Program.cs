using ReleaseManager.Business;
using ReleaseManager.Business.Abstractions;
using ReleaseManager.Persistence;


namespace ReleaseManager;

internal class Program
{
    static void Main(string[] args)
    {
        IReleaseStorage storage= new ReleaseStorage("release.txt");
        ReleaseService service = new ReleaseService(storage);

        Console.Write("Enter product name: ");
        string? productName = Console.ReadLine();

        Console.Write("Enter release version: ");
        string? version = Console.ReadLine();

        Console.Write("Enter release description: ");
        string? description = Console.ReadLine();

        bool success = service.CreateRelease(
            productName,
            version,
            description
        );

        if(success)
        {
            Console.WriteLine("Release saved succesfully");
        }
        else
        {
            Console.WriteLine("All fields are required");
        }
    }
}