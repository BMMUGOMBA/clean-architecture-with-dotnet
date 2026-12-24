using Renoir.Application.Events;
using Renoir.Application.Interfaces;
using Renoir.Application.Services;
using Renoir.Domain.AccessControl;
using Renoir.Domain.Documents;
using Renoir.Domain.Events;
using Renoir.Domain.Services;
using Xunit;

namespace Renoir.Application.Tests;

public class DocumentPublicationServiceTests
{
    private static Document CreateDocument()
    {
        var document = Document.CreateReleaseNote(
            1,
            1,
            new DocumentTitle("Merchant Portal"),
            new DateOnly(2027, 1, 15)
        );

        document.AddItem(
            1,
            DocumentItemType.BugFix,
            "Fixed transaction validation."
        );

        return document;
    }

    private static ProductMembership CreateWriterMembership()
    {
        return new ProductMembership(
            "USER-001",
            1,
            ProductRole.Contributor,
            ProductPermission.None,
            ProductPermission.None
        );
    }

    private static DocumentPublicationService CreateService(
        ProductMembership? membership,
        IDomainEventHandler handler)
    {
        return new DocumentPublicationService(
            new FixedMembershipStore(membership),
            new ProductPermissionPolicy(),
            new DomainEventDispatcher(new[] { handler })
        );
    }

    [Fact]
    public void Publish_AuthorizedUser_PublishesDocument()
    {
        var document = CreateDocument();

        var handler = new RecordingHandler();

        var service = CreateService(
            CreateWriterMembership(),
            handler
        );

        bool result = service.Publish(
            "USER-001",
            document
        );

        Assert.True(result);

        Assert.Equal(
            DocumentStatus.Published,
            document.Status
        );
    }

    [Fact]
    public void Publish_UnauthorizedUser_DoesNotPublish()
    {
        var document = CreateDocument();

        var handler = new RecordingHandler();

        var service = CreateService(null, handler);

        bool result = service.Publish(
            "USER-001",
            document
        );

        Assert.False(result);

        Assert.Equal(
            DocumentStatus.Draft,
            document.Status
        );

        Assert.Empty(handler.ReceivedEvents);
        Assert.Empty(document.DomainEvents);
    }

    [Fact]
    public void Publish_Success_DispatchesAndClearsEvents()
    {
        var document = CreateDocument();

        var handler = new RecordingHandler();

        var service = CreateService(
            CreateWriterMembership(),
            handler
        );

        service.Publish("USER-001", document);

        var domainEvent = Assert.Single(
            handler.ReceivedEvents
        );

        Assert.IsType<DocumentPublished>(domainEvent);

        Assert.Empty(document.DomainEvents);
    }

    [Fact]
    public void Publish_HandlerFails_RetainsDomainEvents()
    {
        var document = CreateDocument();

        var service = CreateService(
            CreateWriterMembership(),
            new FailingHandler()
        );

        Assert.Throws<InvalidOperationException>(
            () => service.Publish("USER-001", document)
        );

        Assert.Equal(
            DocumentStatus.Published,
            document.Status
        );

        Assert.Single(document.DomainEvents);
    }

    private sealed class FixedMembershipStore
        : IProductMembershipStore
    {
        private readonly ProductMembership? _membership;

        public FixedMembershipStore(
            ProductMembership? membership)
        {
            _membership = membership;
        }

        public ProductMembership? FindMembership(
            string userId,
            int productId)
        {
            return _membership;
        }
    }

    private sealed class RecordingHandler
        : IDomainEventHandler
    {
        public List<IDomainEvent> ReceivedEvents { get; }
            = new();

        public bool CanHandle(IDomainEvent domainEvent)
        {
            return true;
        }

        public void Handle(IDomainEvent domainEvent)
        {
            ReceivedEvents.Add(domainEvent);
        }
    }

    private sealed class FailingHandler
        : IDomainEventHandler
    {
        public bool CanHandle(IDomainEvent domainEvent)
        {
            return true;
        }

        public void Handle(IDomainEvent domainEvent)
        {
            throw new InvalidOperationException(
                "Event handler failed."
            );
        }
    }
}