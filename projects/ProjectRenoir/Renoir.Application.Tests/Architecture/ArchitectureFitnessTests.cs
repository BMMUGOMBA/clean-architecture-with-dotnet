using Renoir.Application.Features.Documents;
using Renoir.Application.Modules.AccessControl;
using Renoir.Domain.Documents;
using Renoir.Persistence.Repositories;
using Xunit;

namespace Renoir.Application.Tests.Architecture;

public class ArchitectureFitnessTests
{
    [Fact]
    public void Domain_MustNotReferenceOuterLayers()
    {
        // Arrange
        var domainAssembly = typeof(Document).Assembly;

        var forbiddenDependencies = new[]
        {
            "Renoir.Application",
            "Renoir.Persistence",
            "Renoir.Infrastructure",
            "Renoir.App"
        };

        // Act
        var references = domainAssembly
            .GetReferencedAssemblies();

        var violations = references
            .Where(reference =>
                forbiddenDependencies.Contains(
                    reference.Name
                ))
            .ToList();

        // Assert
        Assert.Empty(violations);
    }

    [Fact]
    public void Domain_MustNotReferenceDatabaseLibraries()
    {
        // Arrange
        var domainAssembly = typeof(Document).Assembly;

        var forbiddenPrefixes = new[]
        {
            "Microsoft.EntityFrameworkCore",
            "Microsoft.Data.Sqlite",
            "Microsoft.Data.SqlClient",
            "Dapper"
        };

        // Act
        var violations = domainAssembly
            .GetReferencedAssemblies()
            .Where(reference =>
                forbiddenPrefixes.Any(prefix =>
                    reference.Name?.StartsWith(
                        prefix,
                        StringComparison.Ordinal
                    ) == true
                ))
            .ToList();

        // Assert
        Assert.Empty(violations);
    }

    [Fact]
    public void RenameHandler_MustUseApprovedDependencies()
    {
        // Arrange
        var handlerType =
            typeof(RenameDocumentCommandHandler);

        // Act
        var constructor = Assert.Single(
            handlerType.GetConstructors()
        );

        var dependencies = constructor
            .GetParameters()
            .Select(parameter => parameter.ParameterType)
            .ToList();

        // Assert
        Assert.Equal(2, dependencies.Count);

        Assert.Contains(
            typeof(IDocumentRepository),
            dependencies
        );

        Assert.Contains(
            typeof(IProductAccessModule),
            dependencies
        );
    }

    [Fact]
    public void EfRepository_MustImplementDomainContract()
    {
        // Arrange
        var contract = typeof(IDocumentRepository);

        var implementation = typeof(EfDocumentRepository);

        // Act
        bool implementsContract =
            contract.IsAssignableFrom(implementation);

        // Assert
        Assert.True(implementsContract);
    }
}