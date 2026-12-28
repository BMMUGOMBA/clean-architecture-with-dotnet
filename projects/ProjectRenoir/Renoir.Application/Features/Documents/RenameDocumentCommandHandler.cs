using Renoir.Application.Commands;
using Renoir.Application.Modules.AccessControl;
using Renoir.Domain.AccessControl;
using Renoir.Domain.Documents;

namespace Renoir.Application.Features.Documents;

public sealed class RenameDocumentCommandHandler
{
    private readonly IDocumentRepository _repository;

    private readonly IProductAccessModule _accessModule;

    public RenameDocumentCommandHandler(
        IDocumentRepository repository,
        IProductAccessModule accessModule)
    {
        _repository = repository;
        _accessModule = accessModule;
    }

    public RenameDocumentResult Handle(
        RenameDocumentCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);

        bool isAllowed = _accessModule.HasPermission(
            command.UserId,
            command.ProductId,
            ProductPermission.Write
        );

        if (!isAllowed)
        {
            return RenameDocumentResult.AccessDenied;
        }

        var document = _repository.FindById(
            command.ProductId,
            command.DocumentId
        );

        if (document is null)
        {
            return RenameDocumentResult.NotFound;
        }

        document.Rename(
            new DocumentTitle(command.NewTitle)
        );

        _repository.Save(document);

        return RenameDocumentResult.Success;
    }
}