using Renoir.Application.Events;
using Renoir.Application.Interfaces;
using Renoir.Application.Mappings;
using Renoir.Domain.AccessControl;
using Renoir.Domain.Documents;
using Renoir.Domain.Services;

namespace Renoir.Application.Services;

public sealed class DocumentPublicationService
{
    private readonly IProductMembershipStore _membershipStore;
    private readonly ProductPermissionPolicy _permissionPolicy;
    private readonly DomainEventDispatcher _eventDispatcher;

    public DocumentPublicationService(
        IProductMembershipStore membershipStore,
        ProductPermissionPolicy permissionPolicy,
        DomainEventDispatcher eventDispatcher)
    {
        _membershipStore = membershipStore;
        _permissionPolicy = permissionPolicy;
        _eventDispatcher = eventDispatcher;
    }

    public bool Publish(
        string userId,
        Document document
    )
    {
        ArgumentNullException.ThrowIfNull(document);

        if(string.IsNullOrWhiteSpace(userId))
        {
            return false;
        }

        var membership = _membershipStore.FindMembership(
            userId,
            document.ProductId
        );

        bool isAllowed = _permissionPolicy.HasPermission(
            userId,
            document.ProductId,
            membership,
            ProductPermission.Write
        );

        if(!isAllowed)
        {
            return false;
        }

        document.Publish();

        _eventDispatcher.Dispatch(document.DomainEvents);

        document.ClearDomainEvents();

        return true;
    }
}