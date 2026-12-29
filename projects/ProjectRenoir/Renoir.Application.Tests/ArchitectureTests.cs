using System.Reflection;
using System.Xml.Linq;
using Renoir.Application.Services;
using Renoir.Domain.Documents;
using Xunit;

namespace Renoir.Application.Tests;

public sealed class ArchitectureTests
{
    private static readonly string[] OuterLayers =
    {
        "Renoir.App",
        "Renoir.Application",
        "Renoir.Infrastructure",
        "Renoir.Persistence"
    };

    // TEST 1: Domain project dependencies

    [Fact]
    public void Domain_MustNotReferenceOuterLayers()
    {
        var references =
            GetProjectReferences("Renoir.Domain");

        foreach (var forbidden in OuterLayers)
        {
            Assert.DoesNotContain(
                forbidden,
                references
            );
        }
    }

    // TEST 2: Application project dependencies

    [Fact]
    public void Application_MustOnlyReferenceDomain()
    {
        var references =
            GetProjectReferences("Renoir.Application");

        Assert.Contains(
            "Renoir.Domain",
            references
        );

        Assert.All(
            references,
            reference => Assert.Equal(
                "Renoir.Domain",
                reference
            )
        );
    }

    // TEST 3: Application compiled assembly

    [Fact]
    public void ApplicationAssembly_MustNotDependOnOuterLayers()
    {
        Assembly assembly =
            typeof(DocumentAccessService).Assembly;

        string[] forbidden =
        {
            "Renoir.App",
            "Renoir.Infrastructure",
            "Renoir.Persistence"
        };

        var references = assembly
            .GetReferencedAssemblies()
            .Select(reference => reference.Name)
            .ToList();

        foreach (var dependency in forbidden)
        {
            Assert.DoesNotContain(
                dependency,
                references
            );
        }
    }

    // TEST 4: Domain compiled assembly

    [Fact]
    public void DomainAssembly_MustNotDependOnOuterLayers()
    {
        Assembly assembly =
            typeof(Document).Assembly;

        var references = assembly
            .GetReferencedAssemblies()
            .Select(reference => reference.Name)
            .ToList();

        foreach (var forbidden in OuterLayers)
        {
            Assert.DoesNotContain(
                forbidden,
                references
            );
        }
    }

    // HELPER: Read project references

    private static IReadOnlyList<string>
        GetProjectReferences(string projectName)
    {
        string root = FindSolutionDirectory();

        string projectPath = Path.Combine(
            root,
            projectName,
            $"{projectName}.csproj"
        );

        XDocument project =
            XDocument.Load(projectPath);

        return project
            .Descendants("ProjectReference")
            .Select(reference =>
                reference.Attribute("Include")?.Value
            )
            .OfType<string>()
            .Select(reference =>
                Path.GetFileNameWithoutExtension(
                    reference.Replace('\\', '/')
                )
            )
            .ToList();
    }

    // HELPER: Locate solution directory

    private static string FindSolutionDirectory()
    {
        DirectoryInfo? directory =
            new DirectoryInfo(
                AppContext.BaseDirectory
            );

        while (directory is not null)
        {
            string solutionPath = Path.Combine(
                directory.FullName,
                "Renoir.sln"
            );

            if (File.Exists(solutionPath))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException(
            "Could not locate Renoir.sln."
        );
    }
}