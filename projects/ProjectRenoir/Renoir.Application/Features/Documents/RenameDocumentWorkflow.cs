using Renoir.Application.Commands;
using Renoir.Application.IntegrationEvents;

namespace Renoir.Application.Features.Documents;

public sealed class RenameDocumentWorkflow
{
    private readonly RenameDocumentCommandHandler
        _commandHandler;

    private readonly IIntegrationEventBus<
        DocumentRenamedIntegrationEvent> _eventBus;

    public RenameDocumentWorkflow(
        RenameDocumentCommandHandler commandHandler,
        IIntegrationEventBus<
            DocumentRenamedIntegrationEvent> eventBus)
    {
        _commandHandler = commandHandler;
        _eventBus = eventBus;
    }

    public RenameDocumentResult Execute(
        RenameDocumentCommand command)
    {
        var result = _commandHandler.Handle(command);

        if (result == RenameDocumentResult.Success)
        {
            var integrationEvent =
                new DocumentRenamedIntegrationEvent(
                    Guid.NewGuid(),
                    command.ProductId,
                    command.DocumentId
                );

            _eventBus.Publish(integrationEvent);
        }

        return result;
    }
}