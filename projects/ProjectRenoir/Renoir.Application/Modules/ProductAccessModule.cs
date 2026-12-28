using Renoir.Application.Interfaces;
using Renoir.Domain.AccessControl;
using Renoir.Domain.Services;

namespace Renoir.Application.Modules.AccessControl;

public sealed class ProductAccessModule
    : IProductAccessModule
{
    private readonly IProductMembershipStore
        _membershipStore;

    private readonly ProductPermissionPolicy
        _permissionPolicy;

    public ProductAccessModule(
        IProductMembershipStore membershipStore,
        ProductPermissionPolicy permissionPolicy)
    {
        _membershipStore = membershipStore;
        _permissionPolicy = permissionPolicy;
    }

    public bool HasPermission(
        string userId,
        int productId,
        ProductPermission requiredPermission)
    {
        var membership = _membershipStore.FindMembership(
            userId,
            productId
        );

        return _permissionPolicy.HasPermission(
            userId,
            productId,
            membership,
            requiredPermission
        );
    }
}