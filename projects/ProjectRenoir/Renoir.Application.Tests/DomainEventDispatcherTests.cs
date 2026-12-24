using Renoir.Application.Events;
using Renoir.Domain.Events;
using Xunit;

namespace Renoir.Application.Tests;

public class DomainEventDispatcherTests
{
    [Fact]
    public void Dispatch_MatchingHandler_ReceivesEvent()
    {
        // Arrange
        var handler = new RecordingHandler();

        var dispatcher = new DomainEventDispatcher(
            new[] { handler }
        );

        var domainEvent = new DocumentPublished(1, 1);

        // Act
        dispatcher.Dispatch(
            new[] { domainEvent }
        );

        // Assert
        var received = Assert.Single(
            handler.ReceivedEvents
        );

        Assert.Same(domainEvent, received);
    }

    [Fact]
    public void Dispatch_MultipleHandlers_AllReceiveEvent()
    {
        // Arrange
        var firstHandler = new RecordingHandler();
        var secondHandler = new RecordingHandler();

        var dispatcher = new DomainEventDispatcher(
            new[] { firstHandler, secondHandler }
        );

        // Act
        dispatcher.Dispatch(
            new[] { new DocumentPublished(1, 1) }
        );

        // Assert
        Assert.Single(firstHandler.ReceivedEvents);
        Assert.Single(secondHandler.ReceivedEvents);
    }

    [Fact]
    public void Dispatch_MultipleEvents_PreservesEventOrder()
    {
        // Arrange
        var handler = new RecordingHandler();

        var dispatcher = new DomainEventDispatcher(
            new[] { handler }
        );

        IDomainEvent[] events =
        {
            new DocumentPublished(1, 1),
            new DocumentArchived(1, 1)
        };

        // Act
        dispatcher.Dispatch(events);

        // Assert
        Assert.Collection(
            handler.ReceivedEvents,

            first =>
                Assert.IsType<DocumentPublished>(first),

            second =>
                Assert.IsType<DocumentArchived>(second)
        );
    }

    [Fact]
    public void Dispatch_NoMatchingHandler_ThrowsException()
    {
        // Arrange
        var dispatcher = new DomainEventDispatcher(
            Array.Empty<IDomainEventHandler>()
        );

        // Act and Assert
        Assert.Throws<InvalidOperationException>(
            () => dispatcher.Dispatch(
                new[] { new DocumentPublished(1, 1) }
            )
        );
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
}