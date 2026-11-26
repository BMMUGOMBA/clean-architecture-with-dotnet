namespace ReleaseManager;

internal class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter product name: ");
        string ? productName = Console.ReadLine();

        Console.Write("Enter release version: ");
        string? version = Console.ReadLine();

        Console.Write("Enter release description: ");
        string? description = Console.ReadLine();

        if(string.IsNullOrWhiteSpace(productName)||
            string.IsNullOrWhiteSpace(version) ||
            string.IsNullOrWhiteSpace(description))
        {
            Console.WriteLine("All fields are required");
            return;
        }

        string release = $"{productName} | {version} | {description}";

        File.AppendAllText(
            "releases.txt",
            release + Environment.NewLine
        );

        Console.WriteLine("Release saved successfully");
    }
}