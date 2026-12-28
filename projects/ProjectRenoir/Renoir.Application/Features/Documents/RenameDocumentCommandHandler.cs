using Renoir.Application.Commands;
using Renoir.Application.Interfaces;
using Renoir.Domain.AccessControl;
using Renoir.Domain.Documents;
using Renoir.Domain.Services;

namespace Renoir.Application.Features.Documents;

public sealed class RenameDocumentCommandHandler
{
    private readonly IDocumentRepository _repository;

    private readonly IProductMembershipStore _membershipStore;

    private readonly ProductPermissionPolicy _permissionPolicy;

    public RenameDocumentCommandHandler(
        IDocumentRepository repository,
        IProductMembershipStore membershipStore,
        ProductPermissionPolicy permissionPolicy)
    {
        _repository = repository;
        _membershipStore = membershipStore;
        _permissionPolicy = permissionPolicy;
    }

    public RenameDocumentResult Handle(
        RenameDocumentCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);

        var membership = _membershipStore.FindMembership(
            command.UserId,
            command.ProductId
        );

        bool isAllowed = _permissionPolicy.HasPermission(
            command.UserId,
            command.ProductId,
            membership,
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