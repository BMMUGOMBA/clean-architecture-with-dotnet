using Renoir.Application.Commands;
using Renoir.Application.Features.Documents;
using Renoir.Application.IntegrationEvents;
using Renoir.Application.Modules.AccessControl;
using Renoir.Application.Tests.TestDoubles;
using Renoir.Domain.AccessControl;
using Renoir.Domain.Documents;
using Renoir.Domain.Services;
using Renoir.Persistence.Repositories;
using Xunit;

namespace Renoir.Application.Tests;

public class RenameDocumentWorkflowTests
{
    [Fact]
    public void Execute_Success_PublishesIntegrationEvent()
    {
        var subscriber = new RecordingHandler();

        var workflow = CreateWorkflow(
            ProductRole.Owner,
            subscriber
        );

        var result = workflow.Execute(
            new RenameDocumentCommand(
                "USER-001",
                1,
                1,
                "Updated Release Note"
            )
        );

        Assert.Equal(
            RenameDocumentResult.Success,
            result
        );

        var recordedEvent = Assert.Single(
            subscriber.ReceivedEvents
        );

        Assert.Equal(1, recordedEvent.DocumentId);
        Assert.Equal(1, recordedEvent.ProductId);
        Assert.NotEqual(Guid.Empty, recordedEvent.EventId);
    }

    [Fact]
    public void Execute_AccessDenied_DoesNotPublish()
    {
        var subscriber = new RecordingHandler();

        var workflow = CreateWorkflow(
            ProductRole.Viewer,
            subscriber
        );

        var result = workflow.Execute(
            new RenameDocumentCommand(
                "USER-001",
                1,
                1,
                "New Title"
            )
        );

        Assert.Equal(
            RenameDocumentResult.AccessDenied,
            result
        );

        Assert.Empty(subscriber.ReceivedEvents);
    }

    [Fact]
    public void Publish_MultipleSubscribers_AllReceiveEvent()
    {
        var first = new RecordingHandler();
        var second = new RecordingHandler();

        var bus =
            new InProcessIntegrationEventBus<
                DocumentRenamedIntegrationEvent>(
                new[] { first, second }
            );

        var integrationEvent =
            new DocumentRenamedIntegrationEvent(
                Guid.NewGuid(),
                1,
                1
            );

        bus.Publish(integrationEvent);

        Assert.Equal(
            integrationEvent,
            Assert.Single(first.ReceivedEvents)
        );

        Assert.Equal(
            integrationEvent,
            Assert.Single(second.ReceivedEvents)
        );
    }

    private static RenameDocumentWorkflow CreateWorkflow(
        ProductRole role,
        RecordingHandler subscriber)
    {
        var repository =
            new InMemoryDocumentRepository();

        var document = Document.CreateDraft(
            1,
            1,
            new DocumentTitle("Original Release Note"),
            DocumentType.ReleaseNote,
            new DateOnly(2026, 12, 28)
        );

        repository.Save(document);

        var membership = new ProductMembership(
            "USER-001",
            1,
            role
        );

        var accessModule = new ProductAccessModule(
            new StubProductMembershipStore(membership),
            new ProductPermissionPolicy()
        );

        var handler = new RenameDocumentCommandHandler(
            repository,
            accessModule
        );

        var eventBus =
            new InProcessIntegrationEventBus<
                DocumentRenamedIntegrationEvent>(
                new[] { subscriber }
            );

        return new RenameDocumentWorkflow(
            handler,
            eventBus
        );
    }

    private sealed class RecordingHandler
        : IIntegrationEventHandler<
            DocumentRenamedIntegrationEvent>
    {
        public List<DocumentRenamedIntegrationEvent>
            ReceivedEvents { get; } = new();

        public void Handle(
            DocumentRenamedIntegrationEvent integrationEvent)
        {
            ReceivedEvents.Add(integrationEvent);
        }
    }
}